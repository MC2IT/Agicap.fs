namespace Mc2it.Agicap.PurchaseJournal

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `AccountingLine` record.
[<TestClass>]
type AccountingLineTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/PurchaseJournal/AccountingLine.json") |> File.ReadAllText
    let accountingLine = nonNull (JsonSerializer.Deserialize<AccountingLine>(json, JsonSerializerOptions.Web))

    accountingLine.AccountingCurrency |> Should.be "EUR"
    accountingLine.AccountNumber |> Should.be "6263"
    accountingLine.AccountType |> Should.be ExpenseAccount
    Should.beEmpty accountingLine.AdditionalAnalyticalCodes
    accountingLine.AnalyticalCodes |> Should.beSequence (dict ["BusinessScope", "R&D"; "PurchaseType", "Cloud servers"])
    accountingLine.ConversionRate |> Should.be 0.8
    accountingLine.ConvertedCreditAmount |> Should.be 0m
    accountingLine.ConvertedDebitAmount |> Should.be 80m
    accountingLine.Credit |> Should.be 0m
    accountingLine.Currency |> Should.be "USD"
    accountingLine.Debit |> Should.be 100m
    accountingLine.LineItemId |> Should.be (Some (Guid "a1b2c3d4-e5f6-7890-abcd-ef1234567890"))
    accountingLine.TaxKey |> Should.be None
    accountingLine.ThirdPartyAccount |> Should.be None
    accountingLine.Type |> Should.be "G"
    accountingLine.VatAccountName |> Should.be (Some "VAT 20%")
