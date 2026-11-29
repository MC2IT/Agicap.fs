namespace Mc2it.Agicap.ChartOfAccounts

open Mc2it.Agicap
open System

/// Manages the third-parties of the chart of accounts.
type ThirdPartyApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"chart-of-accounts/v1/entities/{entityId}/third-parties"

  /// Creates new third-parties and assigns the specified identifier to the import.
  /// Returns metrics about the import of third-parties.
  member _.AsyncCreate(thirdParties: ThirdParty seq, ?importId: Guid): Async<HttpResult<ImportResponse>> = async {
    let importId = defaultArg importId (Guid.CreateVersion7())
    return!
      client.AsyncPost($"{requestUri}/import/{importId}", {| ThirdParties = thirdParties |})
      |> client.AsyncReadContent<ImportResponse>
  }

  /// Creates new third-parties and assigns the specified identifier to the import.
  /// Returns metrics about the import of third-parties.
  member this.Create(thirdParties: ThirdParty seq, ?importId: Guid): HttpResult<ImportResponse> =
    this.AsyncCreate(thirdParties, ?importId = importId) |> Async.RunSynchronouslyImmediate

  /// Deletes the third-parties with the specified codes.
  member _.AsyncDelete(thirdPartyCodes: string seq): Async<HttpResult<_>> = async {
    return! client.AsyncPost($"{requestUri}/delete", {| ThirdPartyCodes = thirdPartyCodes |})
  }

  /// Deletes the third-parties with the specified codes.
  member this.Delete(thirdPartyCodes: string seq): HttpResult<_> =
    this.AsyncDelete thirdPartyCodes |> Async.RunSynchronouslyImmediate

  /// Deletes the specified third-parties.
  member this.AsyncDelete(thirdParties: ThirdParty seq): Async<HttpResult<_>> = async {
    return! this.AsyncDelete(thirdParties |> Seq.map (fun thirdParty -> thirdParty.ThirdPartyCode))
  }

  /// Deletes the specified third-parties.
  member this.Delete(thirdParties: ThirdParty seq): HttpResult<_> =
    this.AsyncDelete(thirdParties |> Seq.map (fun thirdParty -> thirdParty.ThirdPartyCode)) |> Async.RunSynchronouslyImmediate
