namespace Mc2it.Agicap

open System

/// The cursor current state as returned after a query.
type Cursor =
  {
    /// The export date in UTC of the newest returned bank journal export.
    After: DateTime option

    /// The export date in UTC of the oldest returned bank journal export.
    Before: DateTime option

    /// The number of exported bank journals returned.
    Size: int
  }

  /// Creates a new instance with default values.
  static member Default = {
    After = None
    Before = None
    Size = 0
  }

/// Represents a strongly typed list of objects, with a cursor allowing access to the next/previous page of results.
type CursorPaginatedList<'T> = {

  /// The cursor current state as returned after a query.
  Cursor: Cursor

  /// The list items.
  Items: 'T list
}
