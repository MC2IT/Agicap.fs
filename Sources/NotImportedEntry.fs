namespace Mc2it.Agicap

open System
open System.Text.Json.Serialization

/// Provides the error types for a journal entry error.
module NotImportedEntryErrorTypes =

  /// Another type of error.
  [<Literal>]
  let Other = "OTHER"

  /// The accounting account is unknown.
  [<Literal>]
  let UnknownAccountingAccount = "UNKNOWN_ACCOUNTING_ACCOUNT"

  /// The analytical code is unknown.
  [<Literal>]
  let UnknownAnalyticalCode = "UNKNOWN_ANALYTICAL_CODE"

  /// The currency is unknown.
  [<Literal>]
  let UnknownCurrency = "UNKNOWN_CURRENCY"

  /// The expense account is unknown.
  [<Literal>]
  let UnknownExpenseAccount = "UNKNOWN_EXPENSE_ACCOUNT"

  /// The journal code is unknown.
  [<Literal>]
  let UnknownJournalCode = "UNKNOWN_JOURNAL_CODE"

  /// The third-party is unknown.
  [<Literal>]
  let UnknownThirdParty = "UNKNOWN_THIRD_PARTY"

  /// The VAT account is unknown.
  [<Literal>]
  let UnknownVatAccount = "UNKNOWN_VAT_ACCOUNT"

/// Describes an import error for a journal entry.
type NotImportedEntryError = {

  /// A message describing the error.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  ErrorMessage: string option

  /// The error type.
  ErrorType: string
}

/// Identifies a journal entry that was not imported in the client accounting system.
type NotImportedEntry = {

  /// A unique identifier from Agicap.
  EntryAgicapUniqueId: Guid

  /// The errors preventing the journal entry from being imported.
  Errors: NotImportedEntryError list
}
