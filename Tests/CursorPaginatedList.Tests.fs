namespace Mc2it.Agicap

open Belin.Should
open Mc2it.Agicap.Organizations
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `Cursor` record.
[<TestClass>]
type CursorTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Cursor.json") |> File.ReadAllText
    let cursor = nonNull (JsonSerializer.Deserialize<Cursor>(json, JsonSerializerOptions.Web))

    cursor.After |> Should.be None
    cursor.Before |> Should.be (Some (DateTime(2026, 6, 25, 8, 14, 52, DateTimeKind.Utc)))
    cursor.Size |> Should.be 247

/// Tests the features of the `CursorPaginatedList` record.
[<TestClass>]
type CursorPaginatedListTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/CursorPaginatedList.json") |> File.ReadAllText
    let list = nonNull (JsonSerializer.Deserialize<CursorPaginatedList<Organization>>(json, JsonSerializerOptions.Web))
    list.Items.Length |> Should.be 2

    let firstItem = List.head list.Items
    firstItem.Id |> Should.be (Guid "3ebb0163-6ac8-449d-a34b-496244f380a1")
    firstItem.Name |> Should.be "Company #1"

    let lastItem = List.last list.Items
    lastItem.Id |> Should.be (Guid "866faf6e-19c3-4131-97da-c50ff9a92961")
    lastItem.Name |> Should.be "Company #2"

    let cursor = list.Cursor
    cursor.After |> Should.be None
    cursor.Before |> Should.be (Some (DateTime(2026, 6, 25, 8, 14, 52, DateTimeKind.Utc)))
    cursor.Size |> Should.be 247
