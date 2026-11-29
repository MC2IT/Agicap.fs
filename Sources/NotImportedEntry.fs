namespace Mc2it.Agicap

open System
open System.Text.Json.Serialization

/// Provides the error types for a journal entry error.
type NotImportedEntryErrorType =
  | [<JsonPropertyNameAttribute "OTHER">] Other
  | [<JsonPropertyNameAttribute "UNKNOWN_ACCOUNTING_ACCOUNT">] UnknownAccountingAccount
  | [<JsonPropertyNameAttribute "UNKNOWN_ANALYTICAL_CODE">] UnknownAnalyticalCode
  | [<JsonPropertyNameAttribute "UNKNOWN_CURRENCY">] UnknownCurrency
  | [<JsonPropertyNameAttribute "UNKNOWN_EXPENSE_ACCOUNT">] UnknownExpenseAccount
  | [<JsonPropertyNameAttribute "UNKNOWN_JOURNAL_CODE">] UnknownJournalCode
  | [<JsonPropertyNameAttribute "UNKNOWN_THIRD_PARTY">] UnknownThirdParty
  | [<JsonPropertyNameAttribute "UNKNOWN_VAT_ACCOUNT">] UnknownVatAccount

/// Describes an import error for a journal entry.
type NotImportedEntryError = {

  /// A message describing the error.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  ErrorMessage: string option

  /// The error type.
  ErrorType: NotImportedEntryErrorType
}

/// Identifies a journal entry that was not imported in the client accounting system.
type NotImportedEntry = {

  /// A unique identifier from Agicap.
  EntryAgicapUniqueId: Guid

  /// The errors preventing the journal entry from being imported.
  Errors: NotImportedEntryError list
}
