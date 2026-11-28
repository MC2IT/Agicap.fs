namespace Mc2it.Agicap.ChartOfAccounts

open System
open System.Text.Json.Serialization

/// Defines the status of an import of accounting accounts or third-parties.
type ImportStatus =
  | [<JsonPropertyNameAttribute "Started">] Started
  | [<JsonPropertyNameAttribute "Failed">] Failed
  | [<JsonPropertyNameAttribute "Done">] Done

/// Provides the summary of an import of accounting accounts or third-parties.
type ImportSummary =
  {
    /// The number of entities imported.
    ImportedCount: int

    /// The number of entities not imported.
    NotImportedCount: int
  }

  /// Creates a new instance with default values.
  static member Default = {
    ImportedCount = 0
    NotImportedCount = 0
  }

/// Provides metrics about the import of accounting accounts or third-parties.
type ImportResponse =
  {
    /// The failure description when the import failed.
    FailureReason: string option

    /// The date at which the import was requested.
    ImportDate: DateTime

    /// The identifier of the import, provided by the caller.
    ImportId: Guid

    /// The status of the import.
    ImportStatus: ImportStatus

    /// The summary of what was imported when the import is finished.
    ImportSummary: ImportSummary option
  }

  /// Creates a new instance with default values.
  static member Default = {
    FailureReason = None
    ImportDate = DateTime.MinValue
    ImportId = Guid.Empty
    ImportStatus = Started
    ImportSummary = None
  }
