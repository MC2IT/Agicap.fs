namespace Mc2it.Agicap.ChartOfAccounts

open System.Net.Http.Json

/// Manages the third-parties of the chart of accounts.
/// <param name="client">The Agicap API client.</param>
/// <param name="entityId">The entity identifier.</param>
type ThirdPartyApi(Client client, int entityId) {

  /// The relative URI of the API endpoint.
  private readonly string requestUri = $"chart-of-accounts/v1/entities/{entityId}/third-parties";

  /// Creates new third-parties.
  /// <param name="thirdParties">The third-parties to create.</param>
  /// <param name="importId">The identifier to assign to the import.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Metrics about the import of third-parties.</returns>
  public ImportResponse Create(IEnumerable<ThirdParty> thirdParties, Guid? importId = null) =>
    CreateAsync(thirdParties, importId, cancellationToken).GetAwaiter().GetResult();

  /// Creates new third-parties.
  /// <param name="thirdParties">The third-parties to create.</param>
  /// <param name="importId">The identifier to assign to the import.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Metrics about the import of third-parties.</returns>
  public Async<ImportResponse> CreateAsync(IEnumerable<ThirdParty> thirdParties, Guid? importId = null) {
    importId ??= Guid.CreateVersion7();
    use response = await client.AsyncPost($"{requestUri}/import/{importId}", new { ThirdParties = thirdParties }, cancellationToken: cancellationToken);
    return (await response.Content.ReadFromJsonAsync<ImportResponse>(cancellationToken))!;
  }

  /// Deletes the specified third-parties.
  /// <param name="thirdParties">The third-parties to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  public void Delete(IEnumerable<ThirdParty> thirdParties) =>
    AsyncDelete(thirdParties.Select(thirdParty => thirdParty.ThirdPartyCode), cancellationToken).GetAwaiter().GetResult();

  /// Deletes the third-parties with the specified codes.
  /// <param name="thirdPartyCodes">The codes of third-parties to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  public void Delete(IEnumerable<string> thirdPartyCodes) =>
    AsyncDelete(thirdPartyCodes, cancellationToken).GetAwaiter().GetResult();

  /// Deletes the specified third-parties.
  /// <param name="thirdParties">The third-parties to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Completes when the beneficiary has been deleted.</returns>
  public async Task AsyncDelete(IEnumerable<ThirdParty> thirdParties) =>
    await AsyncDelete(thirdParties.Select(thirdParty => thirdParty.ThirdPartyCode), cancellationToken);

  /// Deletes the third-parties with the specified codes.
  /// <param name="thirdPartyCodes">The codes of third-parties to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Completes when the beneficiary has been deleted.</returns>
  public async Task AsyncDelete(IEnumerable<string> thirdPartyCodes) =>
    await client.AsyncPost($"{requestUri}/delete", new { ThirdPartyCodes = thirdPartyCodes }, cancellationToken: cancellationToken);
}
