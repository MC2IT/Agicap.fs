namespace Mc2it.Agicap.ChartOfAccounts;

open System.Text.Json.Serialization

/// Represents a third-party.
type ThirdParty {

	/// The accounting account number.
	public string AccountingAccountNumber { get; set; } = "";

	/// An optional ERP-specific external identifier.
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? ExternalId { get; set; }

	/// The code of this third-party.
	public string ThirdPartyCode { get; set; } = "";

	/// The name of this third-party.
	public string ThirdPartyName { get; set; } = "";
}
