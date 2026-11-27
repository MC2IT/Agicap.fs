namespace Mc2it.Agicap

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.Text.Json

/// Tests the features of the `ImportedEntry` record.
[<TestClass>]
type ImportedEntryTests() =

  [<TestMethod>]
  member _.ToJson() =
    let guid = Guid.NewGuid()
    let notImportedEntry = { EntryAgicapUniqueId = guid }
    let json = JsonSerializer.Serialize(notImportedEntry, JsonSerializerOptions.Web)
    json |> Should.containString $"\"entryAgicapUniqueId\":\"{guid}\""
