namespace Mc2it.Agicap.Organizations

/// Represents an entity within an organization.
type Entity = {

  /// The ISO 3166 alpha-2 code of the country where the entity is located.
  Country: string

  /// The entity identifier.
  Id: int

  /// The entity name.
  Name: string
}
