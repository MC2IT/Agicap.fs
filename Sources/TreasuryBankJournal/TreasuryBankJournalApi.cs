namespace Mc2it.Agicap.TreasuryBankJournal

/// Manages the treasury bank journal.
type TreasuryBankJournalApi(client: Client) =

  /// Gets a new API client for the exports of the entity with the specified identifier.
  public ExportApi Exports(int entityId) => new(client, entityId)
