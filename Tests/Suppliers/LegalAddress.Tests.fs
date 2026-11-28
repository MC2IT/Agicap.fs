namespace Mc2it.Agicap.Suppliers

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `LegalAddress` record.
[<TestClass>]
type LegalAddressTests() =

  [<TestMethod>]
  member _.IsEmpty() =
    Should.beTrue LegalAddress.Default.IsEmpty
    Should.beTrue { LegalAddress.Default with City = Some " "; Country = " "; StreetName = Some " " }.IsEmpty

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Suppliers/LegalAddress.json") |> File.ReadAllText
    let postalAddress = nonNull (JsonSerializer.Deserialize<LegalAddress>(json, JsonSerializerOptions.Web))

    postalAddress.City |> Should.be (Some "Paris")
    postalAddress.Country |> Should.be "FR"
    postalAddress.Number |> Should.be None
    postalAddress.PostalCode |> Should.be (Some "75000")
    postalAddress.State |> Should.be None
    postalAddress.StreetName |> Should.be (Some "Rue de la Paix")

  [<TestMethod>]
  member _.ToJson() =
    let postalAddress = {
      LegalAddress.Default with
        City = Some "Paris"
        Country = "FR"
        PostalCode = Some "75000"
        StreetName = Some "Rue de la Paix"
    }

    let json = JsonSerializer.Serialize(postalAddress, JsonSerializerOptions.Web)
    json |> Should.containString "\"city\":\"Paris\""
    json |> Should.containString "\"postalCode\":\"75000\""
    json |> Should.notContainString "\"number\""
    json |> Should.notContainString "\"state\""
