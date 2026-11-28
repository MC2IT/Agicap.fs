namespace Mc2it.Agicap.Payments

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `PostalAddress` record.
[<TestClass>]
type PostalAddressTests() =

  [<TestMethod>]
  member _.IsEmpty() =
    Should.beTrue PostalAddress.Default.IsEmpty
    { PostalAddress.Default with City = " "; Country = " "; StreetName = " " }.IsEmpty |> Should.beTrue

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/PostalAddress.json") |> File.ReadAllText
    let postalAddress = nonNull (JsonSerializer.Deserialize<PostalAddress>(json, JsonSerializerOptions.Web))

    postalAddress.City |> Should.be "Paris"
    postalAddress.Country |> Should.be "FR"
    postalAddress.Number |> Should.be None
    postalAddress.State |> Should.be None
    postalAddress.StreetName |> Should.be "Rue de la Paix"
    postalAddress.ZipCode |> Should.be (Some "75000")

  [<TestMethod>]
  member _.ToJson() =
    let postalAddress = {
      PostalAddress.Default with
        City = "Paris"
        Country = "FR"
        StreetName = "Rue de la Paix"
        ZipCode = Some "75000"
    }

    let json = JsonSerializer.Serialize(postalAddress, JsonSerializerOptions.Web)
    json |> Should.containString "\"city\":\"Paris\""
    json |> Should.containString "\"zipCode\":\"75000\""
    json |> Should.notContainString "\"number\""
    json |> Should.notContainString "\"state\""
