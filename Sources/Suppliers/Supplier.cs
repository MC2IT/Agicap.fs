namespace Mc2it.Agicap.Suppliers

open System.Text.Json.Serialization

/// Represents a supplier.
type Supplier = {

	/// The contacts of this supplier.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public List<Contact>? Contacts { get; set; }

	/// The date and time at which the supplier was created in Agicap.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)>]
	public DateTime? CreatedAt { get; set; }

	/// The identifier of the supplier in the ERP software.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? ErpId { get; set; }

	/// The supplier identifier.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)>]
	public Guid Id { get; set; }

	/// The ISO 639-1 code of the supplier preferred language.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? Language { get; set; }

	/// The legal address of this supplier.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public LegalAddress? LegalAddress { get; set; }

	/// The legal registration identifier (e.g. LEI, SIRET, company number...).
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? LegalCompanyId { get; set; }

	/// The legal name of this supplier, when it differs from the display name.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? LegalName { get; set; }

	/// The display name.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? Name { get; set; }

	/// The primary contact of this supplier.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public Contact? PrimaryContact { get; set; }

	/// The lifecycle status of this supplier, as pushed by the ERP software.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? Status { get; set; }

	/// The tags associated with this supplier.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public List<string>? Tags { get; set; }

	/// The third-party accounting code of this supplier.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? ThirdPartyCode { get; set; }

	/// The date and time at which the supplier was updated in Agicap.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)>]
	public DateTime? UpdatedAt { get; set; }

	/// The VAT code of this supplier.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? VatCode { get; set; }
