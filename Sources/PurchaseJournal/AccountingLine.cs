namespace Mc2it.Agicap.PurchaseJournal;

using System.Globalization;
open System.Text.Json.Serialization

/// Represents an accounting line of a purchase journal.
type AccountingLine {

	/// The accounting currency
	public string AccountingCurrency { get; set; } = RegionInfo.CurrentRegion.ISOCurrencySymbol;

	/// The number of the account posted.
	public string AccountNumber { get; set; } = "";

	/// The type of bookkeeping account.
	public AccountingLineAccountType AccountType { get; set; } = AccountingLineAccountType.ExpenseAccount;

	/// The analytical codes which are related to the cost bearer.
	public Dictionary<string, string> AdditionalAnalyticalCodes { get; set; } = [];

	/// The analytical codes linked to the expense account.
	public Dictionary<string, string> AnalyticalCodes { get; set; } = [];

	/// The conversion rate applied to the amounts.
	public double ConversionRate { get; set; }

	/// The amount applied to the converted credit column.
	public decimal ConvertedCreditAmount { get; set; }

	/// The amount applied to the converted debit column.
	public decimal ConvertedDebitAmount { get; set; }

	/// The amount applied to the credit column.
	public decimal Credit { get; set; }

	/// The currency of the document provided.
	public string Currency { get; set; } = RegionInfo.CurrentRegion.ISOCurrencySymbol;

	/// The amount applied to the debit column.
	public decimal Debit { get; set; }

	/// The identifier of the line item for invoice accounting purchase typology.
	/// <see langword="null"/> for lines of type <see cref="AccountingLineAccountType.SupplierAccount"/>.
	public Guid? LineItemId { get; set; }

	/// The tax key of VAT account if the <see cref="AccountType"/> is <see cref="AccountingLineAccountType.VatAccount"/>.
	public string? TaxKey { get; set; }

	/// The label for the supplier account.
	public string? ThirdPartyAccount { get; set; }

	/// The string "G" for "General".
	public string Type { get; set; } = "G";

	/// The name of the VAT account (or of the reverse charge for reverse-charge entries).
	/// <see langword="null"/> for lines of type <see cref="AccountingLineAccountType.SupplierAccount"/>.
	public string? VatAccountName { get; set; }
}

/// Defines the account type of an accounting line
[JsonConverter(typeof(JsonStringEnumConverter<AccountingLineAccountType>))]
public enum AccountingLineAccountType {
	ExpenseAccount,
	SupplierAccount,
	VatAccount
}
