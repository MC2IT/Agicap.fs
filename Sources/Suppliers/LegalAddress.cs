namespace Mc2it.Agicap.Suppliers

open System.Text.Json.Serialization

/// The legal address of a supplier.
type LegalAddress =
	{
		/// The name of the city.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? City { get; set; }

		/// The ISO 3166 alpha-2 code of the country in which the supplier is located.
		public string Country { get; set; } = "";

		/// Value indicating whether this legal address is empty.
		[<JsonIgnore>]
		public bool IsEmpty =>
			string.IsNullOrWhiteSpace(City) &&
			string.IsNullOrWhiteSpace(Country) &&
			string.IsNullOrWhiteSpace(Number) &&
			string.IsNullOrWhiteSpace(PostalCode) &&
			string.IsNullOrWhiteSpace(State) &&
			string.IsNullOrWhiteSpace(StreetName);

		/// The address number.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? Number { get; set; }

		/// The postal code of the supplier location.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? PostalCode { get; set; }

		/// The state in which the supplier is located.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? State { get; set; }

		/// The street name.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? StreetName { get; set; }
	}
