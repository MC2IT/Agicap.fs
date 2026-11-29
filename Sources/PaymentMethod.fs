namespace Mc2it.Agicap

open System.Text.Json.Serialization

/// Defines the payment method of a purchase journal entry.
[<RequireQualifiedAccess>]
type PaymentMethod =
  | [<JsonPropertyName "BillOfExchange">] BillOfExchange
  | [<JsonPropertyName "Cash">] Cash
  | [<JsonPropertyName "Check">] Check
  | [<JsonPropertyName "Compensation">] Compensation
  | [<JsonPropertyName "CreditCard">] CreditCard
  | [<JsonPropertyName "DebitCard">] DebitCard
  | [<JsonPropertyName "DirectDebit">] DirectDebit
  | [<JsonPropertyName "Girocard">] Girocard
  | [<JsonPropertyName "Giropay">] Giropay
  | [<JsonPropertyName "None">] None
  | [<JsonPropertyName "Other">] Other
  | [<JsonPropertyName "Paypal">] Paypal
  | [<JsonPropertyName "RIBA">] Riba
  | [<JsonPropertyName "WireTransfer">] WireTransfer
