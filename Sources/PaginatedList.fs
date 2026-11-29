namespace Mc2it.Agicap

open System.Text.Json.Serialization

/// Represents information relevant to the pagination of data items.
type Pagination() =
  let mutable currentPageItemsCount = 0
  let mutable currentPageNumber = 1
  let mutable pagesCount = 0
  let mutable pageSize = 100
  let mutable totalItemsCount = 0

  /// The number of items of the current page.
  member _.CurrentPageItemsCount
    with get() = currentPageItemsCount
    and set(value: int) = currentPageItemsCount <- max 0 value

  /// The number of the current page.
  member _.CurrentPageNumber
    with get() = currentPageNumber
    and set(value: int) = currentPageNumber <- max 1 value

  /// The total number of pages.
  member _.PagesCount
    with get() = pagesCount
    and set(value: int) = pagesCount <- max 0 value

  /// The number of items per page.
  member _.PageSize
    with get() = pageSize
    and set(value: int) = pageSize <- max 1 value

  /// The total number of items.
  member _.TotalItemsCount
    with get() = totalItemsCount
    and set(value: int) = totalItemsCount <- max 0 value

  /// Value indicating whether a next page exists.
  [<JsonIgnore>]
  member this.HasNextPage: bool = this.CurrentPageNumber < this.PagesCount

  /// Value indicating whether a previous page exists.
  [<JsonIgnore>]
  member this.HasPreviousPage: bool = this.CurrentPageNumber > 1

/// Represents a strongly typed list of objects, with information relevant to the pagination of its items.
type PaginatedList<'T> = {

  /// The list items.
  Items: 'T list

  /// The information relevant to the pagination.
  Pagination: Pagination
}
