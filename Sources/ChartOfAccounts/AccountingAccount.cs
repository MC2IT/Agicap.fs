namespace Mc2it.Agicap.ChartOfAccounts;

open System.Text.Json.Serialization

/// Represents an accounting account.
type AccountingAccount {

	/// The accounting account name.
	public string AccountingAccountName { get; set; } = "";

	/// The accounting account number.
	public string AccountingAccountNumber { get; set; } = "";

	/// The accounting account type.
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public AccountingAccountType? AccountingAccountType { get; set; }

	/// An optional ERP-specific external identifier.
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? ExternalId { get; set; }

	/// The tax key.
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? TaxKey { get; set; }

	/// The VAT rate.
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public double? VatRate { get; set; }
}

/// Defines the type of an accounting account.
[JsonConverter(typeof(JsonStringEnumConverter<AccountingAccountType>))]
public enum AccountingAccountType {
	Bank,
	Client,
	Expense,
	Other,
	Product,
	Supplier,
	Vat
}
