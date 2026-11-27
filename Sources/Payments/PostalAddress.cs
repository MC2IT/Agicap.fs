namespace Mc2it.Agicap.Payments;

open System.Text.Json.Serialization

/// The postal address of a beneficiary.
type PostalAddress {

	/// The name of the city.
	public string City { get; set; } = "";

	/// The ISO 3166 alpha-2 code of the country in which the beneficiary is located.
	public string Country { get; set; } = "";

	/// Value indicating whether this postal address is empty.
	[<JsonIgnore>]
	public bool IsEmpty =>
		string.IsNullOrWhiteSpace(City) &&
		string.IsNullOrWhiteSpace(Country) &&
		string.IsNullOrWhiteSpace(Number) &&
		string.IsNullOrWhiteSpace(State) &&
		string.IsNullOrWhiteSpace(StreetName) &&
		string.IsNullOrWhiteSpace(ZipCode);

	/// The address number.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? Number { get; set; }

	/// The state in which the beneficiary is located.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? State { get; set; }

	/// The street name.
	public string StreetName { get; set; } = "";

	/// The postal code of the beneficiary location.
	[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
	public string? ZipCode { get; set; }
}
