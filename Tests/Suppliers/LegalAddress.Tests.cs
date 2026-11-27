namespace Mc2it.Agicap.Suppliers;

open System.Text.Json

/// Tests the features of the `LegalAddress` class.
[<TestClass>]
type LegalAddressTests() =

	[<TestMethod>]
	public void IsEmpty() {
		new LegalAddress().IsEmpty.ShouldBeTrue();
		new LegalAddress { City = " ", Country = " ", StreetName = " " }.IsEmpty.ShouldBeTrue();
	}

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/Suppliers/LegalAddress.json") |> File.ReadAllText
		let postalAddress = nonNull (JsonSerializer.Deserialize<LegalAddress>(json, JsonSerializerOptions.Web))

		postalAddress.City |> Should.be "Paris");
		postalAddress.Country |> Should.be "FR");
		postalAddress.Number |> Should.be None
		postalAddress.PostalCode |> Should.be "75000");
		postalAddress.State |> Should.be None
		postalAddress.StreetName |> Should.be "Rue de la Paix");
	}

	[<TestMethod>]
	member _.ToJson() =
		let postalAddress = new LegalAddress {
			City = "Paris",
			Country = "FR",
			PostalCode = "75000",
			StreetName = "Rue de la Paix"
		};

		let json = JsonSerializer.Serialize(postalAddress, JsonSerializerOptions.Web);
		json |> Should.containString "\"city\":\"Paris\"");
		json |> Should.containString "\"postalCode\":\"75000\"");
		json |> Should.notContainString "\"number\"");
		json |> Should.notContainString "\"state\"");
	}
}
