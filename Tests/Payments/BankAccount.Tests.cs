namespace Mc2it.Agicap.Payments;

open System.Text.Json

/// Tests the features of the `BankAccount` class.
[<TestClass>]
type BankAccountTests() =

	[<TestMethod>]
	public void IsEmpty() {
		new BankAccount().IsEmpty.ShouldBeTrue();
		new BankAccount { BankName = " ", Bic = " ", Identifier = " " }.IsEmpty.ShouldBeTrue();
	}

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/BankAccount.json") |> File.ReadAllText
		let bankAccount = nonNull (JsonSerializer.Deserialize<BankAccount>(json, JsonSerializerOptions.Web))

		bankAccount.BankName |> Should.be "My Bank");
		bankAccount.Bic |> Should.be "BNPAFRPPXXX");
		bankAccount.Country |> Should.be "FR");
		bankAccount.Identifier |> Should.be "FR7630006000011234567890189");
		bankAccount.IntermediaryBankBic |> Should.be None
		bankAccount.LocalClearingCode |> Should.be None
	}

	[<TestMethod>]
	member _.ToJson() =
		let bankAccount = new BankAccount {
			BankName = "My Bank",
			Bic = "BNPAFRPPXXX",
			Country = "FR",
			Identifier = "FR7630006000011234567890189"
		};

		let json = JsonSerializer.Serialize(bankAccount, JsonSerializerOptions.Web);
		json |> Should.containString "\"bankName\":\"My Bank\"");
		json |> Should.containString "\"identifier\":\"FR7630006000011234567890189\"");
		json |> Should.notContainString "\"intermediaryBankBic\"");
		json |> Should.notContainString "\"localClearingCode\"");
	}
}
