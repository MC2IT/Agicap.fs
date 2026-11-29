namespace Mc2it.Agicap.PurchaseJournal

open System.Text.Json.Serialization

/// Defines the source document type of a purchase journal entry.
type Typology =
  | [<JsonPropertyName "CardExpenseReceipt">] CardExpenseReceipt
  | [<JsonPropertyName "CardRefundReceipt">] CardRefundReceipt
  | [<JsonPropertyName "CreditNote">] CreditNote
  | [<JsonPropertyName "ExpenseClaim">] ExpenseClaim
  | [<JsonPropertyName "OwedInvoice">] OwedInvoice
