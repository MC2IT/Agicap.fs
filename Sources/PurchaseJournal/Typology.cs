namespace Mc2it.Agicap.PurchaseJournal;

open System.Text.Json.Serialization

/// Defines the source document type of a purchase journal entry.
[JsonConverter(typeof(JsonStringEnumConverter<Typology>))]
public enum Typology {
	CardExpenseReceipt,
	CardRefundReceipt,
	CreditNote,
	ExpenseClaim,
	OwedInvoice
}
