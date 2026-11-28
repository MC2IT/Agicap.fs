namespace Mc2it.Agicap.Suppliers

open System.Text.Json.Serialization

/// A contact at a supplier.
type Contact =
	{
		/// The mail address.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? Email { get; set; }

		/// Value indicating whether this contact is empty.
		[<JsonIgnore>]
		public bool IsEmpty =>
			string.IsNullOrWhiteSpace(Email) &&
			string.IsNullOrWhiteSpace(Name) &&
			string.IsNullOrWhiteSpace(Phone) &&
			string.IsNullOrWhiteSpace(Role);

		/// The full name.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? Name { get; set; }

		/// The phone number.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? Phone { get; set; }

		/// The role within the supplier organization.
		[<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
		public string? Role { get; set; }
	}
