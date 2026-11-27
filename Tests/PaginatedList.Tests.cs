namespace Mc2it.Agicap

open Belin.Should
open Mc2it.Agicap.Organizations
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `Pagination` class.
[<TestClass>]
type PaginationTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Pagination.json") |> File.ReadAllText
    let pagination = nonNull (JsonSerializer.Deserialize<Pagination>(json, JsonSerializerOptions.Web))

    pagination.CurrentPageItemsCount |> Should.be 18
    pagination.CurrentPageNumber |> Should.be 2
    pagination.HasNextPage |> Should.beFalse
    pagination.HasPreviousPage |> Should.beTrue
    pagination.PagesCount |> Should.be 2
    pagination.PageSize |> Should.be 33
    pagination.TotalItemsCount |> Should.be 51

/// Tests the features of the `PaginatedList` record.
[<TestClass>]
type PaginatedListTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/PaginatedList.json") |> File.ReadAllText
    let list = nonNull (JsonSerializer.Deserialize<PaginatedList<Organization>>(json, JsonSerializerOptions.Web))
    list.Items.Count |> Should.be 2

    let firstItem = list.Items.First()
    firstItem.Id |> Should.be new Guid("3ebb0163-6ac8-449d-a34b-496244f380a1"))
    firstItem.Name |> Should.be "Company #1")

    let lastItem = list.Items.Last()
    lastItem.Id |> Should.be new Guid("866faf6e-19c3-4131-97da-c50ff9a92961"))
    lastItem.Name |> Should.be "Company #2")

    let pagination = list.Pagination
    pagination.CurrentPageItemsCount |> Should.be 2
    pagination.CurrentPageNumber |> Should.be 1
    pagination.PagesCount |> Should.be 1
    pagination.PageSize |> Should.be 10
    pagination.TotalItemsCount |> Should.be 2
