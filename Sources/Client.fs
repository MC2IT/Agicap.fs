namespace Mc2it.Agicap

open Mc2it.Agicap.Authentication
open System
open System.Collections.Generic
open System.Collections.Specialized
open System.Net
open System.Net.Http
open System.Net.Http.Json
open System.Text.Json
open System.Web

/// Retrieves and manages Agicap data with HTTP requests.
type Client(credential: NetworkCredential) =

  /// The assembly version.
  static let version = nonNull (typeof<Client>.Assembly.GetName().Version)

  /// The current access token.
  let mutable accessToken = AccessToken()

  /// Value indicating whether this object has been disposed.
  let mutable disposed = false

  /// The underlying HTTP client.
  let httpClient = new HttpClient(Timeout = TimeSpan.FromMinutes 1L)

  /// Creates a new client.
  new (clientId: string, clientSecret: string) = new Client(NetworkCredential(clientId, clientSecret))

  /// The base URL of the remote API endpoint.
  member val BaseUrl = Uri "https://api.agicap.com/public/" with get, set

  /// Provides access to the chart of accounts.
  // public ChartOfAccounts.ChartOfAccountsApi ChartOfAccounts => Api this

  /// The client identifier and secret.
  member val Credential: NetworkCredential = credential with get, set

  /// The scopes to use by default when invoking the `AsyncAuthenticate` method.
  member val DefaultScopes: string array = [| Scopes.PublicApi |] with get, set

  /// Value indicating whether this client is authenticated.
  member _.IsAuthenticated = not accessToken.HasExpired

  /// Provides access to the organizations.
  member this.Organizations = Organizations.OrganizationApi this

  /// Provides access to the payments.
  // public Payments.PaymentApi Payments => Api this

  /// Provides access to the purchase journal.
  // public PurchaseJournal.PurchaseJournalApi PurchaseJournal => Api this

  /// Provides access to the treasury bank journal.
  // public TreasuryBankJournal.TreasuryBankJournalApi TreasuryBankJournal => Api this

  /// The user agent string to use when making requests.
  member val UserAgent = $".NET/{Environment.Version} | Mc2it.Agicap.FSharp/{version.ToString 3}" with get, set

  interface IDisposable with
    /// Releases any resources associated with this object.
    member this.Dispose() =
      this.Dispose(disposing = true)
      GC.SuppressFinalize this

  /// Generates a new access token for the given delegated permissions.
  member this.AsyncAuthenticate(?scopes: string array): Async<Result<AccessToken, HttpRequestException>> = async {
    let oauthScopes = defaultArg scopes [||]
    use request = this.NewHttpRequest(HttpMethod.Post, "auth/v1/token", content = new FormUrlEncodedContent(dict [
      "client_id", this.Credential.UserName
      "client_secret", this.Credential.Password
      "grant_type", "client_credentials"
      "scope", (if oauthScopes.Length > 0 then oauthScopes else this.DefaultScopes) |> String.concat " "
    ]))

    try
      let! cancellationToken = Async.CancellationToken
      use! response = httpClient.SendAsync(request, cancellationToken) |> Async.Await
      do! Client.EnsureSuccessStatusCode response |> Async.ignore<HttpResponseMessage>

      let! oauthToken = response.Content.ReadFromJsonAsync<AccessToken> cancellationToken |> Async.Await
      accessToken <- nonNull oauthToken
      return Ok accessToken
    with
      :? HttpRequestException as ex -> return Error ex
  }

  /// Generates a new access token for the given delegated permissions.
  member this.Authenticate(?scopes: string array): Result<AccessToken, HttpRequestException> =
    this.AsyncAuthenticate(?scopes = scopes) |> Async.RunSynchronouslyImmediate

  /// Sends a <c>DELETE</c> request to the specified URI.
  member internal this.AsyncDelete(requestUri: string, ?query: IDictionary<string, string option>): Async<Result<HttpResponseMessage, HttpRequestException>> = async {
    use request = this.NewHttpRequest(HttpMethod.Delete, requestUri, ?query = query)
    return! this.SendAsync request
  }

  /// Sends a <c>GET</c> request to the specified URI and returns the value that results from deserializing the response body as JSON.
  member internal this.AsyncGet<'T when 'T: not null and 'T: not struct>(requestUri: string, ?query: IDictionary<string, string option>): Async<Result<'T, HttpRequestException>> = async {
    use request = this.NewHttpRequest(HttpMethod.Get, requestUri, ?query = query)
    match! this.SendAsync request with
    | Error ex -> return Error ex
    | Ok response ->
      let! cancellationToken = Async.CancellationToken
      let! object = response.Content.ReadFromJsonAsync<'T> cancellationToken |> Async.Await
      return Ok (nonNull object)
  }

  /// Sends a <c>PATCH</c> request to the specified URI containing the `value` serialized as JSON in the request body.
  member internal this.AsyncPatch<'T>(requestUri: string, value: 'T, ?query: IDictionary<string, string option>): Async<Result<HttpResponseMessage, HttpRequestException>> = async {
    use request = this.NewHttpRequest(HttpMethod.Patch, requestUri, ?query = query, content = JsonContent.Create value)
    return! this.SendAsync request
  }

  /// Sends a <c>POST</c> request to the specified URI containing the `value` serialized as JSON in the request body.
  member internal this.AsyncPost<'T>(requestUri: string, value: 'T, ?query: IDictionary<string, string option>): Async<Result<HttpResponseMessage, HttpRequestException>> = async {
    use request = this.NewHttpRequest(HttpMethod.Post, requestUri, ?query = query, content = JsonContent.Create value)
    return! this.SendAsync request
  }

  /// Sends a <c>PUT</c> request to the specified URI containing the `value` serialized as JSON in the request body.
  member internal this.AsyncPut<'T>(requestUri: string, value: 'T, ?query: IDictionary<string, string option>): Async<Result<HttpResponseMessage, HttpRequestException>> = async {
    use request = this.NewHttpRequest(HttpMethod.Put, requestUri, ?query = query, content = JsonContent.Create value)
    return! this.SendAsync request
  }

  /// Releases any resources associated with this object.
  member private _.Dispose(disposing: bool) =
    if not disposed then
      if disposing then httpClient.Dispose()
      disposed <- true

  /// Raises an exception if the `HttpResponseMessage.IsSuccessStatusCode` property for the HTTP response is `false`.
  static member private EnsureSuccessStatusCode(response: HttpResponseMessage): Async<HttpResponseMessage> = async {
    if response.IsSuccessStatusCode then
      return response
    else
      let! cancellationToken = Async.CancellationToken
      let! problemDetails = async {
        try
          match! response.Content.ReadFromJsonAsync<ProblemDetails> cancellationToken |> Async.Await with
          | Null -> return None
          | NonNull content -> return Some content
        with
          :? JsonException -> return None
      }

      let reasonPhrase =
        problemDetails
        |> Option.bind _.Title
        |> Option.defaultValue ""
        |> fun title -> if String.IsNullOrWhiteSpace title then response.ReasonPhrase else title

      return raise (HttpResponseException ($"{int response.StatusCode} {reasonPhrase}".TrimEnd(), response, ?problemDetails = problemDetails))
  }

  /// Creates a new HTTP request.
  member private this.NewHttpRequest(method: HttpMethod, requestUri: string, ?query: IDictionary<string, string option>, ?content: HttpContent): HttpRequestMessage =
    let request = new HttpRequestMessage(method, Uri(this.BaseUrl, $"{requestUri}?{Client.NewQueryString(?parameters = query)}"))
    match content with None -> () | Some content -> request.Content <- content
    if this.IsAuthenticated then request.Headers.Authorization <- Headers.AuthenticationHeaderValue("Bearer", accessToken.Value)
    request.Headers.Add("User-Agent", this.UserAgent)
    request

  /// Creates a new collection encapsulating a query string.
  static member private NewQueryString(?parameters: IDictionary<string, string option>): NameValueCollection =
    let queryString = HttpUtility.ParseQueryString ""
    match parameters with
    | None -> ()
    | Some collection -> collection |> Seq.iter (fun parameter ->
      queryString.Add(parameter.Key, match parameter.Value with None -> null | Some value -> string value))

    queryString

  /// Sends an HTTP request message.
  /// Returns the received HTTP response message.
  member private this.SendAsync(request: HttpRequestMessage): Async<Result<HttpResponseMessage, HttpRequestException>> = async {
    if not this.IsAuthenticated then do! this.AsyncAuthenticate() |> Async.ignore<Result<AccessToken, HttpRequestException>>

    try
      let! cancellationToken = Async.CancellationToken
      let! response = httpClient.SendAsync(request, cancellationToken) |> Async.Await
      do! Client.EnsureSuccessStatusCode response |> Async.ignore<HttpResponseMessage>
      return Ok response
    with
      :? HttpRequestException as ex -> return Error ex
  }
