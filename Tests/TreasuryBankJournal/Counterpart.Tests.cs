namespace Mc2it.Agicap.TreasuryBankJournal;

open System.Text.Json

/// Tests the features of the `Counterpart` class.
[<TestClass>]
type CounterpartTests() =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/TreasuryBankJournal/Counterpart.json") |> File.ReadAllText
		let counterpart = nonNull (JsonSerializer.Deserialize<Counterpart>(json, JsonSerializerOptions.Web))

		counterpart.AccountingAccountExternalId.ShouldBeNull();
		counterpart.AccountingAccountNumber |> Should.be "140.0000");
		counterpart.AccountingAccountType |> Should.be CounterpartAccountingAccountType.SUPPLIER);
		counterpart.AccountingCurrency |> Should.be "USD");
		counterpart.AnalyticalCodes |> Should.be new Dictionary<string, string>() { ["Country"] = "FR", ["Project"] = "Marketing" });
		counterpart.CreditInAccountingCurrency.ShouldBeNull();
		counterpart.CreditInOriginalCurrency.ShouldBeNull();
		(counterpart.CustomFields ?? []).Count |> Should.be 2);
		counterpart.DebitInAccountingCurrency |> Should.be 200_000);
		counterpart.DebitInOriginalCurrency |> Should.be 300_000);
		counterpart.Document.ShouldNotBeNull();
		counterpart.ExchangeRate.ShouldBeNull();
		counterpart.JournalCode |> Should.be "SG1");
		counterpart.LinkedExportedEntry.ShouldBeNull();
		counterpart.Name |> Should.be "ACME Invoice 2");
		counterpart.OriginalCurrency |> Should.be "EUR");
		counterpart.TaxKey.ShouldBeNull();
		counterpart.ThirdPartyCode |> Should.be "S23");
		counterpart.ThirdPartyExternalId.ShouldBeNull();
		counterpart.ThirdPartyName |> Should.be "Supplier 23");
	}
}
