namespace Mc2it.Agicap.Organizations;

open System.Text.Json

/// Tests the features of the `Organization` class.
[<TestClass>]
type OrganizationTests() =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/Organizations/Organization.json") |> File.ReadAllText
		let organization = nonNull (JsonSerializer.Deserialize<Organization>(json, JsonSerializerOptions.Web))

		organization.Id |> Should.be new Guid("3ebb0163-6ac8-449d-a34b-496244f380a1"));
		organization.Name |> Should.be "My Company");
	}
}
