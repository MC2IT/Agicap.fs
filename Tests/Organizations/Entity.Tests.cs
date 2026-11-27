namespace Mc2it.Agicap.Organizations;

open System.Text.Json

/// Tests the features of the `Entity` class.
[<TestClass>]
type EntityTests() =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/Organizations/Entity.json") |> File.ReadAllText
		let entity = nonNull (JsonSerializer.Deserialize<Entity>(json, JsonSerializerOptions.Web))

		entity.Country |> Should.be "FR");
		entity.Id |> Should.be 666);
		entity.Name |> Should.be "My Entity");
	}
}
