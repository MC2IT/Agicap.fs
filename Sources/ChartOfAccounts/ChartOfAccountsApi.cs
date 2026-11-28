namespace Mc2it.Agicap.ChartOfAccounts

/// Manages the chart of accounts.
type ChartOfAccountsApi(client: Client) =

  /// Gets a new API client for the accounting accounts of the entity with the specified identifier.
  public AccountingAccountApi AccountingAccounts(int entityId) => new(client, entityId)

  /// Gets a new API client for the analytical plan of the entity with the specified identifier.
  public object AnalyticalPlan(int entityId) => raise (NotImplementedException())

  /// Gets a new API client for the third-parties of the entity with the specified identifier.
  public ThirdPartyApi ThirdParties(int entityId) => new(client, entityId)
