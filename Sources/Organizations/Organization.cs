namespace Mc2it.Agicap.Organizations;

/// Represents an organization.
type Organization {

	/// The organization identifier.
	public Guid Id { get; set; }

	/// The organization name.
	public string Name { get; set; } = "";
}
