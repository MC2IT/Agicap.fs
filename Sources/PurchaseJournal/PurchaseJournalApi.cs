namespace Mc2it.Agicap.PurchaseJournal

/// Manages the purchase journal.
type PurchaseJournalApi(client: Client) =

	/// Gets a new API client for the accounting purchases of the entity with the specified identifier.
	public AccountingPurchaseApi AccountingPurchases(int entityId) => new(client, entityId)
