namespace Mc2it.Agicap.Payments

open System.Net.Http.Json

/// Manages the beneficiaries of the entity with the specified identifier.
type BeneficiaryApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"payments/v2/entities/{entityId}/Beneficiaries";

  /// The API client for the beneficiary synchronization.
  public BeneficiarySynchronizationApi Synchronization => new(client, entityId);

  /// Creates a new beneficiary.
  /// <param name="beneficiary">The beneficiary to create.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>The identifier of the newly created beneficiary.</returns>
  public Guid Create(Beneficiary beneficiary) =>
    AsyncCreate(beneficiary) |> Async.RunSynchronouslyImmediate

  /// Creates a new beneficiary.
  /// <param name="beneficiary">The beneficiary to create.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>The identifier of the newly created beneficiary.</returns>
  public Async<Guid> AsyncCreate(Beneficiary beneficiary) {
    use! response = client.AsyncPost(requestUri, beneficiary);
    return beneficiary.Id = await response.Content.ReadFromJsonAsync<Guid>();
  }

  /// Deletes the specified beneficiary.
  /// <param name="beneficiary">The beneficiary to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  member _.Delete(Beneficiary beneficiary) =>
    AsyncDelete(beneficiary.Id) |> Async.RunSynchronouslyImmediate

  /// Deletes the beneficiary with the specified identifier.
  /// <param name="beneficiaryId">The beneficiary identifier.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  member _.Delete(Guid beneficiaryId) =>
    AsyncDelete(beneficiaryId) |> Async.RunSynchronouslyImmediate

  /// Deletes the specified beneficiary.
  /// <param name="beneficiary">The beneficiary to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Completes when the beneficiary has been deleted.</returns>
  public async Task AsyncDelete(Beneficiary beneficiary) =>
    await AsyncDelete(beneficiary.Id);

  /// Deletes the beneficiary with the specified identifier.
  /// <param name="beneficiaryId">The beneficiary identifier.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Completes when the beneficiary has been deleted.</returns>
  public async Task AsyncDelete(Guid beneficiaryId) =>
    await client.AsyncDelete($"{requestUri}/{beneficiaryId}");

  /// Deletes all beneficiaries.
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  member _.DeleteAll(CancellationToken cancellationToken = default) =>
    DeleteAllAsync() |> Async.RunSynchronouslyImmediate

  /// Deletes all beneficiaries.
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Completes when the beneficiaries have been deleted.</returns>
  public async Task DeleteAllAsync(CancellationToken cancellationToken = default) =>
    await client.AsyncDelete(requestUri);

  /// Fetches all beneficiaries.
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>The beneficiary list.</returns>
  public List<Beneficiary> ReadAll(CancellationToken cancellationToken = default) =>
    AsyncReadAll() |> Async.RunSynchronouslyImmediate

  /// Fetches all beneficiaries.
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>The beneficiary list.</returns>
  public Async<List<Beneficiary>> AsyncReadAll(CancellationToken cancellationToken = default) =>
    await client.AsyncGet<List<Beneficiary>>(requestUri);

  /// Updates the specified beneficiary.
  /// <param name="beneficiary">The beneficiary to update.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  member _.Update(Beneficiary beneficiary) =>
    UpdateAsync(beneficiary) |> Async.RunSynchronouslyImmediate

  /// Updates the specified beneficiary.
  /// <param name="beneficiary">The beneficiary to update.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Completes when the beneficiary has been updated.</returns>
  public async Task UpdateAsync(Beneficiary beneficiary) =>
    await client.AsyncPut($"{requestUri}/{beneficiary.Id}", beneficiary);
}
