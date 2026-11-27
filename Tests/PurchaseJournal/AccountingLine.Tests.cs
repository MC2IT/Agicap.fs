namespace Mc2it.Agicap.PurchaseJournal;

open System.Text.Json

/// Tests the features of the `AccountingLine` class.
[<TestClass>]
type AccountingLineTests() =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/PurchaseJournal/AccountingLine.json") |> File.ReadAllText
		let accountingLine = nonNull (JsonSerializer.Deserialize<AccountingLine>(json, JsonSerializerOptions.Web))

		accountingLine.AccountingCurrency |> Should.be "EUR");
		accountingLine.AccountNumber |> Should.be "6263");
		accountingLine.AccountType |> Should.be AccountingLineAccountType.ExpenseAccount);
		accountingLine.AdditionalAnalyticalCodes.ShouldBeEmpty();
		accountingLine.AnalyticalCodes |> Should.be new Dictionary<string, string>() { ["BusinessScope"] = "R&D", ["PurchaseType"] = "Cloud servers" });
		accountingLine.ConversionRate |> Should.be 0.8);
		accountingLine.ConvertedCreditAmount |> Should.be 0);
		accountingLine.ConvertedDebitAmount |> Should.be 80);
		accountingLine.Credit |> Should.be 0);
		accountingLine.Currency |> Should.be "USD");
		accountingLine.Debit |> Should.be 100);
		accountingLine.LineItemId |> Should.be (Guid "a1b2c3d4-e5f6-7890-abcd-ef1234567890"));
		accountingLine.TaxKey |> Should.be None
		accountingLine.ThirdPartyAccount |> Should.be None
		accountingLine.Type |> Should.be "G");
		accountingLine.VatAccountName |> Should.be "VAT 20%");
	}
}
