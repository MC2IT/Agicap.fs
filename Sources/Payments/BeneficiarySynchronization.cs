namespace Mc2it.Agicap.Payments

open System.Text.Json
open System.Text.Json.Serialization

/// Represents a beneficiary synchronization report.
type BeneficiarySynchronization = {

  /// The date and time the synchronization was started.
  public DateTime CreatedAt { get; set; }

  /// The list of synchronization errors.
  public List<BeneficiarySynchronizationError> Errors { get; set; } = [];

  /// The date and time the synchronization finished.
  public DateTime? FinishedAt { get; set; }

  /// The status of the synchronization.
  public BeneficiarySynchronizationStatus Status { get; set; } = BeneficiarySynchronizationStatus.Running;

  /// The identifier of the synchronization.
  public Guid SyncId { get; set; }
}

/// Represents an error that occurred during the synchronization of a beneficiary.
type BeneficiarySynchronizationError = {

  /// The deserialized beneficiary.
  public SynchronizedBeneficiary? Beneficiary => JsonSerializer.Deserialize<SynchronizedBeneficiary>(RawData, JsonSerializerOptions.Web);

  /// An error code identifying the reason the beneficiary failed.
  public BeneficiarySynchronizationErrorCode ErrorCode { get; set; }

  /// A human-readable description of the error, when available.
  public string? ErrorMessage { get; set; }

  /// The raw JSON data of the submitted beneficiary.
  public string RawData { get; set; } = "null";

  /// The zero-based index of the failing beneficiary in the submitted payload.
  public int RowIndex { get; set; }
}

/// Represents an error that occurred during the synchronization of a beneficiary.
[JsonConverter(typeof(JsonStringEnumConverter<BeneficiarySynchronizationErrorCode>))]
public enum BeneficiarySynchronizationErrorCode {
  AccountNumberAlreadyUsed,
  IncompletePostalAddress,
  InvalidBankIdentifier,
  InvalidBic,
  InvalidCountry,
  InvalidIban,
  InvalidLocalClearingCode,
  InvalidName,
  MissingBankCountry,
  NameAlreadyUsed,
  NameAndAccountNumberAlreadyUsed,
  SupplierNotFound,
  UnsupportedCountry
}

/// Defines the status of a beneficiary synchronization.
[JsonConverter(typeof(JsonStringEnumConverter<BeneficiarySynchronizationStatus>))]
public enum BeneficiarySynchronizationStatus {
  Running,
  Completed,
  CompletedWithErrors
}
