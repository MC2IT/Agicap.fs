namespace Mc2it.Agicap.ChartOfAccounts

open Mc2it.Agicap
open System

/// Manages the chart of accounts.
type ChartOfAccountsApi(client: Client) =

  /// Gets a new API client for the accounting accounts of the entity with the specified identifier.
  member _.AccountingAccounts(entityId: int) = AccountingAccountApi(client, entityId)

  /// Gets a new API client for the analytical plan of the entity with the specified identifier.
  member _.AnalyticalPlan(_: int): obj = raise (NotImplementedException())

  /// Gets a new API client for the third-parties of the entity with the specified identifier.
  member _.ThirdParties(entityId: int) = ThirdPartyApi(client, entityId)

/// Provides extension members the `Client` class.
[<AutoOpen>]
module ChartOfAccountsApi =
  type Client with

    /// Provides access to the chart of accounts.
    member this.ChartOfAccounts = ChartOfAccountsApi this
