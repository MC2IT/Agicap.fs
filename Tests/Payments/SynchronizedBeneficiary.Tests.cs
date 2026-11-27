namespace Mc2it.Agicap.Payments;

open System.Text.Json

/// Tests the features of the `SynchronizedBeneficiary` class.
[<TestClass>]
type SynchronizedBeneficiaryTests() =

	[<TestMethod>]
	public void FromBeneficiary() {
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/Beneficiary.json") |> File.ReadAllText
		let synchronizedBeneficiary = new SynchronizedBeneficiary("MC2IT-DEVELOPMENT", JsonSerializer.Deserialize<Beneficiary>(json, JsonSerializerOptions.Web))!);

		synchronizedBeneficiary.AccountNumber |> Should.be "FR7630006000011234567890189");
		synchronizedBeneficiary.BankCountry |> Should.be "FR");
		synchronizedBeneficiary.BankIdentifier |> Should.be "BNPAFRPPXXX");
		synchronizedBeneficiary.BankName |> Should.be "My Bank");
		synchronizedBeneficiary.CompanyLegalId |> Should.be None
		synchronizedBeneficiary.ErpId |> Should.be "MC2IT-DEVELOPMENT");
		synchronizedBeneficiary.Name |> Should.be "My Company");
		synchronizedBeneficiary.PostalAddress?.Country |> Should.be "FR");
		synchronizedBeneficiary.SupplierErpIds |> Should.be None
	}

	[<TestMethod>]
	public void ToJson() {
		let synchronizedBeneficiary = new SynchronizedBeneficiary {
			BankAccount = new() { BankName = "My Bank" },
			ErpId = "MC2IT-DEVELOPMENT",
			Name = "My Company",
			PostalAddress = new(),
			SupplierErpIds = ["FOO", "BAR"]
		};

		let json = JsonSerializer.Serialize(synchronizedBeneficiary, JsonSerializerOptions.Web);
		json.ShouldContain("\"bankName\":\"My Bank\"");
		json.ShouldContain("\"erpId\":\"MC2IT-DEVELOPMENT\"");
		json.ShouldContain("\"name\":\"My Company\"");
		json.ShouldContain("\"supplierErpIds\":[\"FOO\",\"BAR\"]");
		json.ShouldNotContain("\"accountNumber\"");
		json.ShouldNotContain("\"postalAddress\"");
	}
}
