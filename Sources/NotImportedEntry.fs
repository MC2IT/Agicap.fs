namespace Mc2it.Agicap

open System
open System.Text.Json.Serialization

/// Provides the error types for a journal entry error.
type NotImportedEntryErrorType =
  | [<JsonPropertyName "OTHER">] Other
  | [<JsonPropertyName "UNKNOWN_ACCOUNTING_ACCOUNT">] UnknownAccountingAccount
  | [<JsonPropertyName "UNKNOWN_ANALYTICAL_CODE">] UnknownAnalyticalCode
  | [<JsonPropertyName "UNKNOWN_CURRENCY">] UnknownCurrency
  | [<JsonPropertyName "UNKNOWN_EXPENSE_ACCOUNT">] UnknownExpenseAccount
  | [<JsonPropertyName "UNKNOWN_JOURNAL_CODE">] UnknownJournalCode
  | [<JsonPropertyName "UNKNOWN_THIRD_PARTY">] UnknownThirdParty
  | [<JsonPropertyName "UNKNOWN_VAT_ACCOUNT">] UnknownVatAccount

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
