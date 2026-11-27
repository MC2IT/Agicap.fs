namespace Mc2it.Agicap

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.Text.Json

/// Tests the features of the `NotImportedEntry` record.
[<TestClass>]
type NotImportedEntryTests() =

  [<TestMethod>]
  member _.ToJson() =
    let guid = Guid.NewGuid()
    let notImportedEntry = {
      EntryAgicapUniqueId = guid
      Errors = [{ ErrorMessage = Some "An error occurred."; ErrorType = NotImportedEntryErrorTypes.UnknownVatAccount }]
    }

    let json = JsonSerializer.Serialize(notImportedEntry, JsonSerializerOptions.Web)
    json |> Should.containString $"\"entryAgicapUniqueId\":\"{guid}\""
    json |> Should.containString "\"errors\":[{"
    json |> Should.containString "\"errorType\":\"UNKNOWN_VAT_ACCOUNT\""

/// Tests the features of the `NotImportedEntryError` record.
[<TestClass>]
type NotImportedEntryErrorTests() =

  [<TestMethod>]
  member _.ToJson() =
    let notImportedEntryError = { ErrorMessage = None; ErrorType = NotImportedEntryErrorTypes.UnknownCurrency }
    let json = JsonSerializer.Serialize(notImportedEntryError, JsonSerializerOptions.Web)
    json |> Should.containString "\"errorType\":\"UNKNOWN_CURRENCY\""
    json |> Should.notContainString "\"errorMessage\""
