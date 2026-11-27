namespace Mc2it.Agicap.ChartOfAccounts;

open System.Text.Json.Serialization

/// Provides metrics about the import of accounting accounts or third-parties.
type ImportResponse {

	/// The failure description when the import failed.
	public string? FailureReason { get; set; }

	/// The date at which the import was requested.
	public DateTime ImportDate { get; set; }

	/// The identifier of the import, provided by the caller.
	public Guid ImportId { get; set; }

	/// The status of the import.
	public ImportStatus ImportStatus { get; set; } = ImportStatus.Started;

	/// The summary of what was imported when the import is finished.
	public ImportSummary? ImportSummary { get; set; }
}

/// Defines the status of an import of accounting accounts or third-parties.
[JsonConverter(typeof(JsonStringEnumConverter<ImportStatus>))]
public enum ImportStatus {
	Started,
	Failed,
	Done
}

/// Provides the summary of an import of accounting accounts or third-parties.
type ImportSummary {

	/// The number of entities imported.
	public int ImportedCount { get; set; }

	/// The number of entities not imported.
	public int NotImportedCount { get; set; }
}
