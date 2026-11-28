namespace Mc2it.Agicap.PurchaseJournal

open Mc2it.Agicap

/// Manages the purchase journal.
type PurchaseJournalApi(client: Client) =

  /// Gets a new API client for the accounting purchases of the entity with the specified identifier.
  member _.AccountingPurchases(entityId: int) = AccountingPurchaseApi(client, entityId)

/// Provides extension members the `Client` class.
[<AutoOpen>]
module PurchaseJournalApi =
  type Client with

    /// Provides access to the chart of accounts.
    member this.PurchaseJournal = PurchaseJournalApi this
