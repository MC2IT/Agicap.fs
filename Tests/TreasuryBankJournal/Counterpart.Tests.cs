namespace Mc2it.Agicap.TreasuryBankJournal

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `Counterpart` record.
[<TestClass>]
type CounterpartTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/TreasuryBankJournal/Counterpart.json") |> File.ReadAllText
    let counterpart = nonNull (JsonSerializer.Deserialize<Counterpart>(json, JsonSerializerOptions.Web))

    counterpart.AccountingAccountExternalId |> Should.be None
    counterpart.AccountingAccountNumber |> Should.be "140.0000");
    counterpart.AccountingAccountType |> Should.be CounterpartAccountingAccountType.SUPPLIER);
    counterpart.AccountingCurrency |> Should.be "USD");
    counterpart.AnalyticalCodes |> Should.be new Dictionary<string, string>() { ["Country"] = "FR", ["Project"] = "Marketing" });
    counterpart.CreditInAccountingCurrency |> Should.be None
    counterpart.CreditInOriginalCurrency |> Should.be None
    (counterpart.CustomFields ?? []).Count |> Should.be 2);
    counterpart.DebitInAccountingCurrency |> Should.be 200_000);
    counterpart.DebitInOriginalCurrency |> Should.be 300_000);
    counterpart.Document |> Should.notBeNull();
    counterpart.ExchangeRate |> Should.be None
    counterpart.JournalCode |> Should.be "SG1");
    counterpart.LinkedExportedEntry |> Should.be None
    counterpart.Name |> Should.be "ACME Invoice 2");
    counterpart.OriginalCurrency |> Should.be "EUR");
    counterpart.TaxKey |> Should.be None
    counterpart.ThirdPartyCode |> Should.be "S23");
    counterpart.ThirdPartyExternalId |> Should.be None
    counterpart.ThirdPartyName |> Should.be "Supplier 23");
  }
}
