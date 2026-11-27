namespace Mc2it.Agicap

/// Defines the payment method of a purchase journal entry.
[<RequireQualifiedAccess>]
type PaymentMethod =
  | BillOfExchange
  | Cash
  | Check
  | Compensation
  | CreditCard
  | DebitCard
  | DirectDebit
  | Girocard
  | Giropay
  | None
  | Other
  | Paypal
  | RIBA
  | WireTransfer
