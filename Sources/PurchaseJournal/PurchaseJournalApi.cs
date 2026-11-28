namespace Mc2it.Agicap.PurchaseJournal;

/// Manages the purchase journal.
type PurchaseJournalApi(client: Client) =

	/// Gets a new API client for the accounting purchases of the entity with the specified identifier.
	/// <param name="entityId">The entity identifier.</param>
	/// <returns>The API client for the accounting purchases of the specified entity.</returns>
	public AccountingPurchaseApi AccountingPurchases(int entityId) => new(client, entityId);
}
