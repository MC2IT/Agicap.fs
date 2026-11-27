namespace Mc2it.Agicap.ChartOfAccounts

/// Manages the chart of accounts.
/// <param name="client">The Agicap API client.</param>
type ChartOfAccountsApi(Client client) {

  /// Gets a new API client for the accounting accounts of the entity with the specified identifier.
  /// <param name="entityId">The entity identifier.</param>
  /// <returns>The API client for the accounting accounts of the specified entity.</returns>
  public AccountingAccountApi AccountingAccounts(int entityId) => new(client, entityId);

  /// Gets a new API client for the analytical plan of the entity with the specified identifier.
  /// <param name="entityId">The entity identifier.</param>
  /// <returns>The API client for the analytical plan of the specified entity.</returns>
  /// <exception cref="NotImplementedException">This API is not implemented.</exception>
  public object AnalyticalPlan(int entityId) => throw new NotImplementedException();

  /// Gets a new API client for the third-parties of the entity with the specified identifier.
  /// <param name="entityId">The entity identifier.</param>
  /// <returns>The API client for the third-parties of the specified entity.</returns>
  public ThirdPartyApi ThirdParties(int entityId) => new(client, entityId);
}
