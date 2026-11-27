namespace Mc2it.Agicap

/// The cursor current state as returned after a query.
type Cursor = {

  /// The export date in UTC of the newest returned bank journal export.
  public DateTime? After { get; set; }

  /// The export date in UTC of the oldest returned bank journal export.
  public DateTime? Before { get; set; }

  /// The number of exported bank journals returned.
  public int Size { get; set; }
}

/// Represents a strongly typed list of objects, with a cursor allowing access to the next/previous page of results.
/// <typeparam name="T">The type of items in the list.</typeparam>
type CursorPaginatedList<T> {

  /// The cursor current state as returned after a query.
  public Cursor Cursor { get; set; } = new();

  /// The list items.
  public List<T> Items { get; set; } = [];
}
