namespace Mc2it.Agicap.PurchaseJournal

open System.Text.Json.Serialization

/// Defines the source document type of a purchase journal entry.
type Typology =
  | [<JsonPropertyNameAttribute "CardExpenseReceipt">] CardExpenseReceipt
  | [<JsonPropertyNameAttribute "CardRefundReceipt">] CardRefundReceipt
  | [<JsonPropertyNameAttribute "CreditNote">] CreditNote
  | [<JsonPropertyNameAttribute "ExpenseClaim">] ExpenseClaim
  | [<JsonPropertyNameAttribute "OwedInvoice">] OwedInvoice
