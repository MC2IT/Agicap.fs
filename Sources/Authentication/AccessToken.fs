namespace Mc2it.Agicap.Authentication

open System
open System.Text.Json.Serialization

/// Represents an OAuth token and its metadata.
type AccessToken() =

  /// The time when this token expires.
  [<JsonIgnore>]
  member val ExpiresOn = DateTime.MinValue with get, set

  /// Value indicating whether this token has expired.
  [<JsonIgnore>]
  member this.HasExpired: bool = this.ExpiresOn <= DateTime.Now

  /// The OAuth scopes.
  [<JsonIgnore>]
  member val Scopes: string list = [] with get, set

  /// The token type.
  [<JsonPropertyName("token_type")>]
  member val Type = "Bearer" with get, set

  /// The token value.
  [<JsonPropertyName("access_token")>]
  member val Value = "" with get, set

  /// The number of seconds when this token will expire.
  [<JsonInclude; JsonPropertyName("expires_in")>]
  member internal this.ExpiresIn
    with get() = int (this.ExpiresOn - DateTime.Now).TotalSeconds
    and set(value: int) = this.ExpiresOn <- DateTime.Now.AddSeconds value

  /// The OAuth scopes.
  [<JsonInclude; JsonPropertyName("scope")>]
  member internal this.Scope
    with get() = this.Scopes |> String.concat " "
    and set(value: string) =
      let splitOptions = StringSplitOptions.RemoveEmptyEntries ||| StringSplitOptions.TrimEntries
      this.Scopes <- value.Split(' ', splitOptions) |> List.ofArray
