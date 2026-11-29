namespace Mc2it.Agicap

open System.Text.Json.Serialization

/// Defines the payment method of a purchase journal entry.
[<RequireQualifiedAccess>]
type PaymentMethod =
  | [<JsonPropertyNameAttribute "BillOfExchange">] BillOfExchange
  | [<JsonPropertyNameAttribute "Cash">] Cash
  | [<JsonPropertyNameAttribute "Check">] Check
  | [<JsonPropertyNameAttribute "Compensation">] Compensation
  | [<JsonPropertyNameAttribute "CreditCard">] CreditCard
  | [<JsonPropertyNameAttribute "DebitCard">] DebitCard
  | [<JsonPropertyNameAttribute "DirectDebit">] DirectDebit
  | [<JsonPropertyNameAttribute "Girocard">] Girocard
  | [<JsonPropertyNameAttribute "Giropay">] Giropay
  | [<JsonPropertyNameAttribute "None">] None
  | [<JsonPropertyNameAttribute "Other">] Other
  | [<JsonPropertyNameAttribute "Paypal">] Paypal
  | [<JsonPropertyNameAttribute "RIBA">] Riba
  | [<JsonPropertyNameAttribute "WireTransfer">] WireTransfer
