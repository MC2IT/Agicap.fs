namespace Mc2it.Agicap.Payments

open Mc2it.Agicap
open System

/// Manages the sychronization of beneficiaries of the entity with the specified identifier.
type BeneficiarySynchronizationApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"payments/v2/entities/{entityId}/Beneficiaries/sync"

  /// Starts a bulk synchronization of beneficiaries from the ERP software.
  /// The identifier of the newly started synchronization.
  member _.AsyncCreate(beneficiaries: SynchronizedBeneficiary seq): Async<HttpResult<Guid>> = async {
    return!
      client.AsyncPost(requestUri, {| Items = beneficiaries |})
      |> client.AsyncReadContent<SynchronizationIdentifier>
      |> Async.map (fun result -> result |> Result.map _.SyncId)
  }

  /// Starts a bulk synchronization of beneficiaries from the ERP software.
  /// The identifier of the newly started synchronization.
  member this.Create(beneficiaries: SynchronizedBeneficiary seq): HttpResult<Guid> =
    this.AsyncCreate beneficiaries |> Async.RunSynchronouslyImmediate

  /// Fetches the synchronization report with the specified identifier.
  member _.ReadAsync(syncId: Guid): Async<HttpResult<BeneficiarySynchronization>> = async {
    return! client.AsyncGet<BeneficiarySynchronization> $"{requestUri}/{syncId}"
  }

  /// Fetches the synchronization report with the specified identifier.
  member this.Read(syncId: Guid): HttpResult<BeneficiarySynchronization> =
    this.ReadAsync syncId |> Async.RunSynchronouslyImmediate
