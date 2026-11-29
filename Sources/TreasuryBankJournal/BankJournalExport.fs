namespace Mc2it.Agicap.TreasuryBankJournal

open System

/// Represents an export of the bank journal.
type BankJournalExport =
  {
    /// The index of the bank journal export in the current year (starts at 1).
    BankJournalExportIndexInYear: int

    /// The entity name.
    EntityName: string

    /// The entries in the bank journal export.
    Entries: BankJournalEntry list

    /// The identifier of the export as specified in the request.
    ExportId: Guid

    /// The current year when the bank journal has been exported.
    Year: int
  }

  /// Creates a new instance with default values.
  static member Default = {
    BankJournalExportIndexInYear = 1
    EntityName = ""
    Entries = []
    ExportId = Guid.Empty
    Year = DateTime.Now.Year
  }

/// Optional export parameters allowing to set where to start.
type BankJournalExportCounts =
  {
    /// The number of bank journal entries previously created (starts at 1).
    CurrentBankJournalEntriesCountInYear: int

    /// The number of bank journal previously created (starts at 1).
    CurrentBankJournalsCountInYear: int
  }

  /// Creates a new instance with default values.
  static member Default = {
    CurrentBankJournalEntriesCountInYear = 1
    CurrentBankJournalsCountInYear = 1
  }

/// A bank journal export description.
type BankJournalExportSummary =
  {
    /// The export date.
    ExportDateUtc: DateTime

    /// The unique ID of the export.
    ExportId: Guid

    /// The index of the bank journal export in the `ExportYear` (starts at 1).
    ExportIndexInYear: int

    /// The year the export was done.
    ExportYear: int

    /// The index in `ExportYear` of the first entry in the bank journal export (starts at 1).
    IndexInYearOfFirstEntryInBankJournal: int

    /// The index in `ExportYear` of the last entry in the bank journal export (starts at 1).
    IndexInYearOfLastEntryInBankJournal: int

    /// The number of entries in the bank journal export.
    NumberOfEntries: int
  }

  /// Creates a new instance with default values.
  static member Default = {
    ExportDateUtc = DateTime.MinValue
    ExportId = Guid.Empty
    ExportIndexInYear = 1
    ExportYear = DateTime.Now.Year
    IndexInYearOfFirstEntryInBankJournal = 1
    IndexInYearOfLastEntryInBankJournal = 1
    NumberOfEntries = 0
  }
