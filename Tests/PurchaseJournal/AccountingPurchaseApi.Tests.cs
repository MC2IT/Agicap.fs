namespace Mc2it.Agicap.PurchaseJournal;

/// Tests the features of the `AccountingPurchaseApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type AccountingPurchaseApiTests() =

	/// The client used to query the Agicap API.
	private readonly AccountingPurchaseApi api = Fixtures.createClient().PurchaseJournal.AccountingPurchases(Fixtures.EntityId);

	[TestMethod, Ignore("This test requires an Agicap development environment.")>]
	public void MarkAsNotImported() => Assert.Inconclusive();

	[<TestMethod>]
	member _.ReadAll() =
		let lastSynchronizationDate = DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		let purchaseJournalEntries = api.ReadAll(lastSynchronizationDate, pageSize: 2, ).Items;
		purchaseJournalEntries.Count |> Should.be 2);

		foreach (let purchaseJournalEntry in purchaseJournalEntries) {
			purchaseJournalEntry.AgicapUniqueId.ShouldNotBe(Guid.Empty);
			purchaseJournalEntry.AccountingLines.Count.ShouldBeGreaterThanOrEqualTo(1);
			purchaseJournalEntry.AccountingLines.Sum(accountingLine => accountingLine.Credit - accountingLine.Debit) |> Should.be 0);
			purchaseJournalEntry.AccountingLines.All(accountingLine => accountingLine.Currency = "EUR").ShouldBeTrue();
		}
	}
}
