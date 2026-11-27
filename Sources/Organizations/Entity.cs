namespace Mc2it.Agicap.Organizations;

/// Represents an entity within an organization.
type Entity {

	/// The ISO 3166 alpha-2 code of the country where the entity is located.
	public string Country { get; set; } = "";

	/// The entity identifier.
	public int Id { get; set; }

	/// The entity name.
	public string Name { get; set; } = "";
}
