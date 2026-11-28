namespace Mc2it.Agicap.TreasuryBankJournal;

open System.Globalization
open System.Net
open System.Net.Http.Json

/// Manages the exports of the treasury bank journal.
/// <param name="client">The Agicap API client.</param>
/// <param name="entityId">The entity identifier.</param>
type ExportApi(Client client, int entityId) {

	/// The relative URI of the API endpoint.
	private readonly string requestUri = $"treasury-bank-journal/v1/entities/{entityId}";

	/// Exports all bank journal entries ready to be exported.
	/// <param name="exportId">The identifier to assign to the export.</param>
	/// <param name="currentExportCounts">Optional export parameters allowing to set where to start.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The bank journal entries ready to be exported, or `null` if there are no entries.</returns>
	public BankJournalExport? Create(Guid? exportId = null, BankJournalExportCounts? currentExportCounts = null) =>
		CreateAsync(exportId, currentExportCounts, cancellationToken).GetAwaiter().GetResult();

	/// Exports all bank journal entries ready to be exported.
	/// <param name="exportId">The identifier to assign to the export.</param>
	/// <param name="currentExportCounts">Optional export parameters allowing to set where to start.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The bank journal entries ready to be exported, or `null` if there are no entries.</returns>
	public Async<BankJournalExport?> CreateAsync(Guid? exportId = null, BankJournalExportCounts? currentExportCounts = null) {
		exportId ??= Guid.CreateVersion7();
		let content = currentExportCounts is null ? null : new { CurrentExportCounts = currentExportCounts };
		use response = await client.AsyncPost($"{requestUri}/exports/{exportId}", content, cancellationToken: cancellationToken);
		return response.StatusCode == HttpStatusCode.NoContent ? null : await response.Content.ReadFromJsonAsync<BankJournalExport>(cancellationToken);
	}

	/// Notifies Agicap that the specified bank journal entries were successfully imported in the client accounting system.
	/// <param name="entriesImported">The identifiers of bank journal entries to mark as imported.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	public void MarkAsImported(IEnumerable<Guid> entriesImported) =>
		MarkAsImportedAsync(entriesImported.Select(guid => new ImportedEntry { EntryAgicapUniqueId = guid }), cancellationToken).GetAwaiter().GetResult();

	/// Notifies Agicap that the specified bank journal entries were successfully imported in the client accounting system.
	/// <param name="entriesImported">The bank journal entries to mark as imported.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	public void MarkAsImported(IEnumerable<ImportedEntry> entriesImported) =>
		MarkAsImportedAsync(entriesImported, cancellationToken).GetAwaiter().GetResult();

	/// Notifies Agicap that the specified bank journal entries were successfully imported in the client accounting system.
	/// <param name="entriesImported">The identifiers of bank journal entries to mark as imported.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>Completes when the bank journal entries have been submitted.</returns>
	public async Task MarkAsImportedAsync(IEnumerable<Guid> entriesImported) =>
		await MarkAsImportedAsync(entriesImported.Select(guid => new ImportedEntry { EntryAgicapUniqueId = guid }), cancellationToken);

	/// Notifies Agicap that the specified bank journal entries were successfully imported in the client accounting system.
	/// <param name="entriesImported">The bank journal entries to mark as imported.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>Completes when the bank journal entries have been submitted.</returns>
	public async Task MarkAsImportedAsync(IEnumerable<ImportedEntry> entriesImported) =>
		await client.AsyncPost($"{requestUri}/exported-bank-journal-entries/mark-as-imported", new { EntriesImported = entriesImported }, cancellationToken: cancellationToken);

	/// Notifies Agicap that the specified bank journal entries were not correctly imported in the client accounting system.
	/// <param name="entriesNotImported">The bank journal entries to mark as not imported.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	public void MarkAsNotImported(IEnumerable<NotImportedEntry> entriesNotImported) =>
		MarkAsNotImportedAsync(entriesNotImported, cancellationToken).GetAwaiter().GetResult();

	/// Notifies Agicap that the specified bank journal entries were not correctly imported in the client accounting system.
	/// <param name="entriesNotImported">The bank journal entries to mark as not imported.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>Completes when the bank journal entries have been submitted.</returns>
	public async Task MarkAsNotImportedAsync(IEnumerable<NotImportedEntry> entriesNotImported) =>
		await client.AsyncPost($"{requestUri}/exported-bank-journal-entries/mark-as-not-imported", new { EntriesNotImported = entriesNotImported }, cancellationToken: cancellationToken);

	/// Fetches the bank journal export with the specified identifier.
	/// <param name="exportId">The identifier to assign to the export.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The bank journal export with the specified identifier.</returns>
	public BankJournalExport Read(Guid exportId) =>
		ReadAsync(exportId, cancellationToken).GetAwaiter().GetResult();

	/// Fetches the bank journal export with the specified identifier.
	/// <param name="exportId">The identifier to assign to the export.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The bank journal export with the specified identifier.</returns>
	public Async<BankJournalExport> ReadAsync(Guid exportId) =>
		await client.AsyncGet<BankJournalExport>($"{requestUri}/exports/{exportId}", cancellationToken: cancellationToken);

	/// Fetches a list of short summaries of bank journal entries from previous exports.
	/// <param name="size">The number of bank journal entries to fetch.</param>
	/// <param name="after">The export start date.</param>
	/// <param name="before">The export end date.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The export list.</returns>
	public CursorPaginatedList<BankJournalExportSummary> ReadAll(int size = 100, DateTime? after = null, DateTime? before = null) =>
		ReadAllAsync(size, after, before, cancellationToken).GetAwaiter().GetResult();

	/// Fetches a list of short summaries of bank journal entries from previous exports.
	/// <param name="size">The number of bank journal entries to fetch.</param>
	/// <param name="after">The export start date.</param>
	/// <param name="before">The export end date.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The export list.</returns>
	public Async<CursorPaginatedList<BankJournalExportSummary>> ReadAllAsync(int size = 100, DateTime? after = null, DateTime? before = null) {
		let queryString = new Dictionary<string, object?> {
			["after"] = after?.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
			["before"] = before?.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
			["size"] = size
		};

		return! client.AsyncGet<CursorPaginatedList<BankJournalExportSummary>>($"{requestUri}/exports", queryString, cancellationToken);
	}
}
