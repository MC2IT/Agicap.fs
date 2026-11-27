namespace Mc2it.Agicap.PurchaseJournal;

using System.Globalization;
open System.Text.Json

/// Tests the features of the `PurchaseJournalEntry` class.
[<TestClass>]
type PurchaseJournalEntryTests() =

	[<TestMethod>]
	member _.FromJson() =
		let json = Path.Join(AppContext.BaseDirectory, "../Resources/PurchaseJournal/PurchaseJournalEntry.json") |> File.ReadAllText
		let purchaseJournalEntry = nonNull (JsonSerializer.Deserialize<PurchaseJournalEntry>(json, JsonSerializerOptions.Web))

		purchaseJournalEntry.AccountingLines.Count |> Should.be 3);
		purchaseJournalEntry.AccountingLines.Sum(accountingLine => accountingLine.Credit - accountingLine.Debit) |> Should.be 0);
		purchaseJournalEntry.AccountingLines.All(accountingLine => accountingLine.Currency == "USD").ShouldBeTrue();

		purchaseJournalEntry.AgicapUniqueId |> Should.be new Guid("d3b07384-d9a3-4e5d-8c7c-8f9f1c2b3a4b"));
		purchaseJournalEntry.BillingDate |> Should.be DateTime.Parse("2024-12-16T00:00:00", CultureInfo.InvariantCulture));
		purchaseJournalEntry.DueDate |> Should.be DateTime.Parse("2024-12-16", CultureInfo.InvariantCulture));
		purchaseJournalEntry.InvoiceOrReceiptNumber |> Should.be "20241216");
		purchaseJournalEntry.Note |> Should.be "OVH invoice for december");
		purchaseJournalEntry.OrderNumbers |> Should.be ["20241216"]);
		purchaseJournalEntry.OriginalFileExtension |> Should.be "pdf");
		purchaseJournalEntry.OriginalFileUrl |> Should.be new Uri("https://agicap.com/invoice1.pdf"));
		purchaseJournalEntry.PaymentMethod |> Should.be PaymentMethod.DebitCard);
		purchaseJournalEntry.PerformanceDate |> Should.be DateTime.Parse("2024-12-16T00:00:00", CultureInfo.InvariantCulture));
		purchaseJournalEntry.PrepaidExpenseEndDate |> Should.be DateTime.Parse("2024-12-16", CultureInfo.InvariantCulture));
		purchaseJournalEntry.PrepaidExpenseStartDate |> Should.be DateTime.Parse("2024-12-16", CultureInfo.InvariantCulture));
		purchaseJournalEntry.SupplierErpExternalId |> Should.be "ERP-OVH-001");
		purchaseJournalEntry.SupplierOrMerchant |> Should.be "OVH");
		purchaseJournalEntry.Title |> Should.be "Invoice OVH December 2024");
		purchaseJournalEntry.Typology |> Should.be Typology.OwedInvoice);
		purchaseJournalEntry.UniqueId |> Should.be "78dwxxd5");

		// TODO: test the `PurchaseJournalEntry.InvoiceInformation` property when it will be implemented.
	}
}
