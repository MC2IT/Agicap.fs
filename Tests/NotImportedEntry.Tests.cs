namespace Mc2it.Agicap

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.Text.Json

/// Tests the features of the `NotImportedEntry` class.
[<TestClass>]
type NotImportedEntryTests() =

  [<TestMethod>]
  member _.ToJson() =
    let guid = Guid.NewGuid()
    let notImportedEntry = new NotImportedEntry {
      EntryAgicapUniqueId = guid,
      Errors = { new() { ErrorMessage = "An error occurred.", ErrorType = NotImportedEntryErrorTypes.UnknownVatAccount } }
    };

    let json = JsonSerializer.Serialize(notImportedEntry, JsonSerializerOptions.Web)
    json.ShouldContain($"\"entryAgicapUniqueId\":\"{guid}\"");
    json.ShouldContain("\"errors\":[{");
    json.ShouldContain("\"errorType\":\"UNKNOWN_VAT_ACCOUNT\"");

/// Tests the features of the `NotImportedEntryError` class.
[<TestClass>]
type NotImportedEntryErrorTests() =

  [<TestMethod>]
  member _.ToJson() =
    let notImportedEntryError = new NotImportedEntryError { ErrorType = NotImportedEntryErrorTypes.UnknownCurrency };
    let json = JsonSerializer.Serialize(notImportedEntryError, JsonSerializerOptions.Web)
    json.ShouldContain("\"errorType\":\"UNKNOWN_CURRENCY\"");
    json.ShouldNotContain("\"errorMessage\"");
