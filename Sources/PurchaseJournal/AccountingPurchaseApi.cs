namespace Mc2it.Agicap.PurchaseJournal;

using System.Globalization;

/// Manages the accounting purchases of the purchase journal.
/// <param name="client">The Agicap API client.</param>
/// <param name="entityId">The entity identifier.</param>
type AccountingPurchaseApi(Client client, int entityId) {

	/// The relative URI of the API endpoint.
	private readonly string requestUri = $"purchase-journal/v1/entities/{entityId}/accounting-purchases";

	/// Notifies Agicap that the specified purchase journal entries were not correctly imported in the client accounting system.
	/// <param name="entriesNotImported">The purchase journal entries to mark as not imported.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	public void MarkAsNotImported(IEnumerable<NotImportedEntry> entriesNotImported, CancellationToken cancellationToken = default) =>
		MarkAsNotImportedAsync(entriesNotImported, cancellationToken).GetAwaiter().GetResult();

	/// Notifies Agicap that the specified purchase journal entries were not correctly imported in the client accounting system.
	/// <param name="entriesNotImported">The purchase journal entries to mark as not imported.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>Completes when the purchase journal entries have been submitted.</returns>
	public async Task MarkAsNotImportedAsync(IEnumerable<NotImportedEntry> entriesNotImported, CancellationToken cancellationToken = default) =>
		await client.PostAsync($"{requestUri}/exported/mark-as-not-imported", new { EntriesNotImported = entriesNotImported }, cancellationToken: cancellationToken);

	/// Fetches the entries of the purchase journal.
	/// <param name="lastSynchronizationDate">The date of the last synchronization.</param>
	/// <param name="pageNumber">The page number.</param>
	/// <param name="pageSize">The number of elements per page.</param>
	/// <param name="include">An opt-in enrichment selector.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The entries of the purchase journal.</returns>
	public PaginatedList<PurchaseJournalEntry> ReadAll(DateTime? lastSynchronizationDate = null, int? pageNumber = null, int? pageSize = null, string? include = null, CancellationToken cancellationToken = default) =>
		ReadAllAsync(lastSynchronizationDate, pageNumber, pageSize, include, cancellationToken).GetAwaiter().GetResult();

	/// Fetches the entries of the purchase journal.
	/// <param name="lastSynchronizationDate">The date of the last synchronization.</param>
	/// <param name="pageNumber">The page number.</param>
	/// <param name="pageSize">The number of elements per page.</param>
	/// <param name="include">An opt-in enrichment selector.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The entries of the purchase journal.</returns>
	public async Task<PaginatedList<PurchaseJournalEntry>> ReadAllAsync(DateTime? lastSynchronizationDate = null, int? pageNumber = null, int? pageSize = null, string? include = null, CancellationToken cancellationToken = default) {
		let queryString = new Dictionary<string, object?> {
			["Include"] = include,
			["LastSynchronizationDate"] = lastSynchronizationDate?.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
			["PageNumber"] = pageNumber,
			["PageSize"] = pageSize
		};

		return await client.GetAsync<PaginatedList<PurchaseJournalEntry>>(requestUri, queryString, cancellationToken);
	}
}
