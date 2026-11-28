namespace Mc2it.Agicap.Payments

open System
open System.Text.Json
open System.Text.Json.Serialization

/// Represents an error that occurred during the synchronization of a beneficiary.
type BeneficiarySynchronizationErrorCode =
  | [<JsonPropertyNameAttribute "AccountNumberAlreadyUsed">] AccountNumberAlreadyUsed
  | [<JsonPropertyNameAttribute "IncompletePostalAddress">] IncompletePostalAddress
  | [<JsonPropertyNameAttribute "InvalidBankIdentifier">] InvalidBankIdentifier
  | [<JsonPropertyNameAttribute "InvalidBic">] InvalidBic
  | [<JsonPropertyNameAttribute "InvalidCountry">] InvalidCountry
  | [<JsonPropertyNameAttribute "InvalidIban">] InvalidIban
  | [<JsonPropertyNameAttribute "InvalidLocalClearingCode">] InvalidLocalClearingCode
  | [<JsonPropertyNameAttribute "InvalidName">] InvalidName
  | [<JsonPropertyNameAttribute "MissingBankCountry">] MissingBankCountry
  | [<JsonPropertyNameAttribute "NameAlreadyUsed">] NameAlreadyUsed
  | [<JsonPropertyNameAttribute "NameAndAccountNumberAlreadyUsed">] NameAndAccountNumberAlreadyUsed
  | [<JsonPropertyNameAttribute "SupplierNotFound">] SupplierNotFound
  | [<JsonPropertyNameAttribute "UnsupportedCountry">] UnsupportedCountry

/// Defines the status of a beneficiary synchronization.
type BeneficiarySynchronizationStatus =
  | [<JsonPropertyNameAttribute "Running">] Running
  | [<JsonPropertyNameAttribute "Completed">] Completed
  | [<JsonPropertyNameAttribute "CompletedWithErrors">] CompletedWithErrors

/// Represents an error that occurred during the synchronization of a beneficiary.
type BeneficiarySynchronizationError =
  {
    /// An error code identifying the reason the beneficiary failed.
    ErrorCode: BeneficiarySynchronizationErrorCode

    /// A human-readable description of the error, when available.
    ErrorMessage: string option

    /// The raw JSON data of the submitted beneficiary.
    RawData: string

    /// The zero-based index of the failing beneficiary in the submitted payload.
    RowIndex: int
  }

  /// The deserialized beneficiary.
  member this.Beneficiary: SynchronizedBeneficiary option =
    JsonSerializer.Deserialize<SynchronizedBeneficiary>(this.RawData, JsonSerializerOptions.Web) |> Option.ofObj

  /// Creates a new instance with default values.
  static member Default = {
    ErrorCode = UnsupportedCountry
    ErrorMessage = None
    RawData = "null"
    RowIndex = 0
  }

/// Represents a beneficiary synchronization report.
type BeneficiarySynchronization =
  {
    /// The date and time the synchronization was started.
    CreatedAt: DateTime

    /// The list of synchronization errors.
    Errors: BeneficiarySynchronizationError list

    /// The date and time the synchronization finished.
    FinishedAt: DateTime option

    /// The status of the synchronization.
    Status: BeneficiarySynchronizationStatus

    /// The identifier of the synchronization.
    SyncId: Guid
  }

  /// Creates a new instance with default values.
  static member Default = {
    CreatedAt = DateTime.MinValue
    Errors = []
    FinishedAt = None
    Status = Running
    SyncId = Guid.Empty
  }
