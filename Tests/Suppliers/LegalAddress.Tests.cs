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
		LegalAddress().IsEmpty |> Should.beTrue
		LegalAddress { City = " ", Country = " ", StreetName = " " }.IsEmpty |> Should.beTrue

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/Suppliers/LegalAddress.json") |> File.ReadAllText
		let postalAddress = nonNull (JsonSerializer.Deserialize<LegalAddress>(json, JsonSerializerOptions.Web))

		postalAddress.City |> Should.be "Paris"
		postalAddress.Country |> Should.be "FR"
		postalAddress.Number |> Should.be None
		postalAddress.PostalCode |> Should.be "75000"
		postalAddress.State |> Should.be None
		postalAddress.StreetName |> Should.be "Rue de la Paix"

	[<TestMethod>]
	member _.ToJson() =
		let postalAddress = {
			LegalAddress.Default with
				City = "Paris"
				Country = "FR"
				PostalCode = "75000"
				StreetName = "Rue de la Paix"
		}

		let json = JsonSerializer.Serialize(postalAddress, JsonSerializerOptions.Web)
		json |> Should.containString "\"city\":\"Paris\""
		json |> Should.containString "\"postalCode\":\"75000\""
		json |> Should.notContainString "\"number\""
		json |> Should.notContainString "\"state\""
