namespace Mc2it.Agicap.ChartOfAccounts;

open System.Text.Json

/// Tests the features of the `AccountingAccount` class.
[<TestClass>]
type AccountingAccountTests() =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/ChartOfAccounts/AccountingAccount.json") |> File.ReadAllText
		let accountingAccount = nonNull (JsonSerializer.Deserialize<AccountingAccount>(json, JsonSerializerOptions.Web))

		accountingAccount.AccountingAccountName |> Should.be "MC2IT Development Department");
		accountingAccount.AccountingAccountNumber |> Should.be "99999999");
		accountingAccount.AccountingAccountType |> Should.be AccountingAccountType.Other);
		accountingAccount.ExternalId |> Should.be None
		accountingAccount.TaxKey |> Should.be None
		accountingAccount.VatRate |> Should.be None
	}

	[<TestMethod>]
	public void ToJson() {
		let accountingAccount = new AccountingAccount {
			AccountingAccountName = "MC2IT Development Department",
			AccountingAccountNumber = "99999999",
			AccountingAccountType = AccountingAccountType.Supplier,
			ExternalId = "123456"
		};

		let json = JsonSerializer.Serialize(accountingAccount, JsonSerializerOptions.Web);
		json.ShouldContain("\"accountingAccountName\":\"MC2IT Development Department\"");
		json.ShouldContain("\"accountingAccountNumber\":\"99999999\"");
		json.ShouldContain("\"accountingAccountType\":\"Supplier\"");
		json.ShouldContain("\"externalId\":\"123456\"");
		json.ShouldNotContain("\"taxKey\"");
		json.ShouldNotContain("\"vatRate\"");
	}
}
