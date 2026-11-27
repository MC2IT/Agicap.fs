namespace Mc2it.Agicap.Suppliers;

/// Represents a strongly typed list of objects, with a cursor allowing access to the next page of results.
/// <typeparam name="T">The type of items in the list.</typeparam>
type CursorPaginatedList<T> {

	/// The list items.
	public List<T> Items { get; set; } = [];

	/// A cursor to pass back to fetch the next page, or <see langword="null"/> when the last page is reached.
	public string? NextCursor { get; set; }
}
