namespace Mc2it.Agicap.PurchaseJournal

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.Globalization
open System.IO
open System.Text.Json

/// Tests the features of the `PurchaseJournalEntry` record.
[<TestClass>]
type PurchaseJournalEntryTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/PurchaseJournal/PurchaseJournalEntry.json") |> File.ReadAllText
    let purchaseJournalEntry = nonNull (JsonSerializer.Deserialize<PurchaseJournalEntry>(json, JsonSerializerOptions.Web))

    purchaseJournalEntry.AccountingLines.Length |> Should.be 3
    purchaseJournalEntry.AccountingLines |> List.sumBy (fun accountingLine -> accountingLine.Credit - accountingLine.Debit) |> Should.be 0m
    purchaseJournalEntry.AccountingLines |> List.forall (fun accountingLine -> accountingLine.Currency = "USD") |> Should.beTrue

    purchaseJournalEntry.AgicapUniqueId |> Should.be (Guid "d3b07384-d9a3-4e5d-8c7c-8f9f1c2b3a4b")
    purchaseJournalEntry.BillingDate |> Should.be (DateTime.Parse("2024-12-16T00:00:00", CultureInfo.InvariantCulture))
    purchaseJournalEntry.DueDate |> Should.be (Some (DateTime.Parse("2024-12-16", CultureInfo.InvariantCulture)))
    // TODO: test the `PurchaseJournalEntry.InvoiceInformation` property when it will be implemented.
    purchaseJournalEntry.InvoiceOrReceiptNumber |> Should.be "20241216"
    purchaseJournalEntry.Note |> Should.be "OVH invoice for december"
    purchaseJournalEntry.OrderNumbers |> Should.beSequence ["20241216"]
    purchaseJournalEntry.OriginalFileExtension |> Should.be (Some "pdf")
    purchaseJournalEntry.OriginalFileUrl |> Should.be (Some (Uri "https://agicap.com/invoice1.pdf"))
    purchaseJournalEntry.PaymentMethod |> Should.be (Some PaymentMethod.DebitCard)
    purchaseJournalEntry.PerformanceDate |> Should.be (Some (DateTime.Parse("2024-12-16T00:00:00", CultureInfo.InvariantCulture)))
    purchaseJournalEntry.PrepaidExpenseEndDate |> Should.be (Some (DateTime.Parse("2024-12-16", CultureInfo.InvariantCulture)))
    purchaseJournalEntry.PrepaidExpenseStartDate |> Should.be (Some (DateTime.Parse("2024-12-16", CultureInfo.InvariantCulture)))
    purchaseJournalEntry.SupplierErpExternalId |> Should.be (Some "ERP-OVH-001")
    purchaseJournalEntry.SupplierOrMerchant |> Should.be "OVH"
    purchaseJournalEntry.Title |> Should.be "Invoice OVH December 2024"
    purchaseJournalEntry.Typology |> Should.be OwedInvoice
    purchaseJournalEntry.UniqueId |> Should.be "78dwxxd5"
