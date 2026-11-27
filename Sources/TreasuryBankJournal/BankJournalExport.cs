namespace Mc2it.Agicap.TreasuryBankJournal;

/// Represents an export of the bank journal.
type BankJournalExport {

	/// The index of the bank journal export in the current year.
	public int BankJournalExportIndexInYear { get; set; }

	/// The entity name.
	public string EntityName { get; set; } = "";

	/// The entries in the bank journal export.
	public List<BankJournalEntry> Entries { get; set; } = [];

	/// The identifier of the export as specified in the request.
	public Guid ExportId { get; set; }

	/// The current year when the bank journal has been exported.
	public int Year { get; set; }
}

/// Optional export parameters allowing to set where to start.
type BankJournalExportCounts {

	/// The number of bank journal entries previously created (starts at 1).
	public int CurrentBankJournalEntriesCountInYear { get; set => field = Math.Max(1, value); } = 1;

	/// The number of bank journal previously created (starts at 1).
	public int CurrentBankJournalsCountInYear { get; set => field = Math.Max(1, value); } = 1;
}

/// A bank journal export description.
type BankJournalExportSummary {

	/// The export date.
	public DateTime ExportDateUtc { get; set; }

	/// The unique ID of the export.
	public Guid ExportId { get; set; }

	/// The index of the bank journal export in the <see cref="ExportYear"/> (starts at 1).
	public int ExportIndexInYear { get; set => field = Math.Max(1, value); } = 1;

	/// The year the export was done.
	public int ExportYear { get; set; }

	/// The index in <see cref="ExportYear"/> of the first entry in the bank journal export (starts at 1).
	public int IndexInYearOfFirstEntryInBankJournal { get; set => field = Math.Max(1, value); } = 1;

	/// The index in <see cref="ExportYear"/> of the last entry in the bank journal export (starts at 1).
	public int IndexInYearOfLastEntryInBankJournal { get; set => field = Math.Max(1, value); } = 1;

	/// The number of entries in the bank journal export.
	public int NumberOfEntries { get; set; }
}
