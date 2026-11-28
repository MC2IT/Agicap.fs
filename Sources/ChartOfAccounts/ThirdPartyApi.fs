namespace Mc2it.Agicap.ChartOfAccounts

open Mc2it.Agicap
open System
open System.Net.Http.Json

/// Manages the third-parties of the chart of accounts.
type ThirdPartyApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"chart-of-accounts/v1/entities/{entityId}/third-parties"

  /// Creates new third-parties and assigns the specified identifier to the import.
  /// Returns metrics about the import of third-parties.
  member _.AsyncCreate(thirdParties: ThirdParty seq, ?importId: Guid): Async<HttpResult<ImportResponse>> = async {
    let importId = defaultArg importId (Guid.CreateVersion7())
    match! client.AsyncPost($"{requestUri}/import/{importId}", {| ThirdParties = thirdParties |}) with
    | Error ex -> return Error ex
    | Ok disposable ->
      use response = disposable
      let! cancellationToken = Async.CancellationToken
      let! content = response.Content.ReadFromJsonAsync<ImportResponse> cancellationToken |> Async.Await
      return Ok (nonNull content)
  }

  /// Creates new third-parties and assigns the specified identifier to the import.
  /// Returns metrics about the import of third-parties.
  member this.Create(thirdParties: ThirdParty seq, ?importId: Guid): HttpResult<ImportResponse> =
    this.AsyncCreate(thirdParties, ?importId = importId) |> Async.RunSynchronouslyImmediate

  /// Deletes the third-parties with the specified codes.
  member _.AsyncDelete(thirdPartyCodes: string seq) = async {
    do! client.AsyncPost($"{requestUri}/delete", {| ThirdPartyCodes = thirdPartyCodes |}) |> Async.ignore<HttpResult<_>>
  }

  /// Deletes the third-parties with the specified codes.
  member this.Delete(thirdPartyCodes: string seq) =
    this.AsyncDelete thirdPartyCodes |> Async.RunSynchronouslyImmediate

  /// Deletes the specified third-parties.
  member this.AsyncDelete(thirdParties: ThirdParty seq): Async<unit> = async {
    do! this.AsyncDelete(thirdParties |> Seq.map (fun thirdParty -> thirdParty.ThirdPartyCode))
  }

  /// Deletes the specified third-parties.
  member this.Delete(thirdParties: ThirdParty seq) =
    this.AsyncDelete(thirdParties |> Seq.map (fun thirdParty -> thirdParty.ThirdPartyCode)) |> Async.RunSynchronouslyImmediate
