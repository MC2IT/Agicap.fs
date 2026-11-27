namespace Mc2it.Agicap.Authentication

open System
open System.Text.Json.Serialization

///	Represents an OAuth token and its metadata.
type AccessToken =
  {
    /// The time when this token expires.
    [<JsonIgnore>]
    ExpiresOn: DateTime

    /// The OAuth scopes.
    [<JsonIgnore>]
    public List<string> Scopes { get; init; } = [];

    /// The token type.
    [JsonPropertyName("token_type")>]
    public string Type { get; init; } = "Bearer";

    /// The token value.
    [JsonPropertyName("access_token")>]
    public string Value { get; init; } = "";
  }

  /// Value indicating whether this token has expired.
  [<JsonIgnore>]
  member this.HasExpired: bool = this.ExpiresOn < <= DateTime.Now

  /// The number of seconds when this token will expire.
  [<JsonInclude; JsonPropertyName("expires_in")>]
  internal int ExpiresIn {
    get => (int) (ExpiresOn - DateTime.Now).TotalSeconds;
    init => ExpiresOn = DateTime.Now.AddSeconds(value);
  }

  /// The OAuth scopes.
  [<JsonInclude; JsonPropertyName("scope")>]
  internal string Scope {
    get => string.Join(' ', Scopes);
    init => Scopes = value.Length > 0 ? [.. value.Split(' ')] : [];
  }
