namespace Mc2it.Agicap.Payments

open System.Net.Http.Json

/// Manages the sychronization of beneficiaries of the entity with the specified identifier.
type BeneficiarySynchronizationApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"payments/v2/entities/{entityId}/Beneficiaries/sync";

  /// Starts a bulk synchronization of beneficiaries from the ERP software.
  /// <param name="beneficiaries">The beneficiaries to synchronize.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>The identifier of the newly started synchronization.</returns>
  public Guid Create(IEnumerable<SynchronizedBeneficiary> beneficiaries) =>
    AsyncCreate(beneficiaries) |> Async.RunSynchronouslyImmediate

  /// Starts a bulk synchronization of beneficiaries from the ERP software.
  /// <param name="beneficiaries">The beneficiaries to synchronize.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>The identifier of the newly started synchronization.</returns>
  public Async<Guid> AsyncCreate(IEnumerable<SynchronizedBeneficiary> beneficiaries) {
    use! response = client.AsyncPost(requestUri, {| Items = beneficiaries });
    return! response.Content.ReadFromJsonAsync<SynchronizationIdentifier>())!.SyncId;
  }

  /// Fetches the synchronization report with the specified identifier.
  /// <param name="syncId">The identifier of the synchronization report.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>The synchronization report with the specified identifier.</returns>
  public BeneficiarySynchronization Read(Guid syncId) =>
    ReadAsync(syncId) |> Async.RunSynchronouslyImmediate

  /// Fetches the synchronization report with the specified identifier.
  /// <param name="syncId">The identifier of the synchronization report.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>The synchronization report with the specified identifier.</returns>
  public Async<BeneficiarySynchronization> ReadAsync(Guid syncId) =>
    await client.AsyncGet<BeneficiarySynchronization>($"{requestUri}/{syncId}");
}
