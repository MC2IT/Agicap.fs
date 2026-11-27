namespace Mc2it.Agicap.ChartOfAccounts;

open System.Text.Json

/// Tests the features of the `ThirdParty` class.
[<TestClass>]
type ThirdPartyTests() =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/ChartOfAccounts/ThirdParty.json") |> File.ReadAllText
		let thirdParty = nonNull (JsonSerializer.Deserialize<ThirdParty>(json, JsonSerializerOptions.Web))

		thirdParty.AccountingAccountNumber |> Should.be "41100000");
		thirdParty.ExternalId |> Should.be None
		thirdParty.ThirdPartyCode |> Should.be "MC2IT-DEVELOPMENT");
		thirdParty.ThirdPartyName |> Should.be "MC2IT Development Department");
	}

	[<TestMethod>]
	public void ToJson() {
		let thirdParty = new ThirdParty {
			AccountingAccountNumber = "41100000",
			ThirdPartyCode = "MC2IT-DEVELOPMENT",
			ThirdPartyName = "MC2IT Development Department"
		};

		let json = JsonSerializer.Serialize(thirdParty, JsonSerializerOptions.Web);
		json.ShouldContain("\"accountingAccountNumber\":\"41100000\"");
		json.ShouldContain("\"thirdPartyCode\":\"MC2IT-DEVELOPMENT\"");
		json.ShouldContain("\"thirdPartyName\":\"MC2IT Development Department\"");
		json.ShouldNotContain("\"externalId\"");
	}
}
