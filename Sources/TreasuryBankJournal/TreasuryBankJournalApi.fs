namespace Mc2it.Agicap.TreasuryBankJournal

open Mc2it.Agicap

/// Manages the treasury bank journal.
type TreasuryBankJournalApi(client: Client) =

  /// Gets a new API client for the exports of the entity with the specified identifier.
  member _.Exports(entityId: int) = ExportApi(client, entityId)

/// Provides extension members the `Client` class.
[<AutoOpen>]
module TreasuryBankJournalApi =
  type Client with

    /// Provides access to the treasury bank journal.
    member this.TreasuryBankJournal = TreasuryBankJournalApi this
