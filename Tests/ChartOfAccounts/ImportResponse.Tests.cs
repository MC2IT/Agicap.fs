namespace Mc2it.Agicap.ChartOfAccounts;

open System.Text.Json

/// Tests the features of the `ImportResponse` class.
[<TestClass>]
type ImportResponseTests() =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/ChartOfAccounts/ImportResponse.json") |> File.ReadAllText
		let importResponse = nonNull (JsonSerializer.Deserialize<ImportResponse>(json, JsonSerializerOptions.Web))

		importResponse.FailureReason.ShouldBeNull();
		importResponse.ImportDate |> Should.be new DateTime(2026, 8, 6, 8, 35, 21, DateTimeKind.Utc));
		importResponse.ImportId.ShouldNotBe(Guid.Empty);
		importResponse.ImportStatus |> Should.be ImportStatus.Done);
		importResponse.ImportSummary.ShouldNotBeNull();
		importResponse.ImportSummary.ImportedCount |> Should.be 1);
		importResponse.ImportSummary.NotImportedCount |> Should.be 3);
	}
}
