namespace Mc2it.Agicap.TreasuryBankJournal

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `CustomField` record.
[<TestClass>]
type CustomFieldTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/TreasuryBankJournal/CustomField.json") |> File.ReadAllText
    let customField = nonNull (JsonSerializer.Deserialize<CustomField>(json, JsonSerializerOptions.Web))

    customField.Name |> Should.be "Company division"
    customField.Value |> Should.be "Cars"
