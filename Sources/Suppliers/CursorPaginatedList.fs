namespace Mc2it.Agicap.Suppliers

/// Represents a strongly typed list of objects, with a cursor allowing access to the next page of results.
type CursorPaginatedList<'T> = {

  /// The list items.
  Items: 'T list

  /// A cursor to pass back to fetch the next page, or `null` when the last page is reached.
  NextCursor: string option
}
