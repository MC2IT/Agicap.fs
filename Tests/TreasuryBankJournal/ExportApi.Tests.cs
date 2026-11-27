namespace Mc2it.Agicap.TreasuryBankJournal;

/// Tests the features of the `ExportApi` class.
/// <param name="testContext">The test context.</param>
[TestClass, CICondition(ConditionMode.Exclude)]
type ExportApiTests(TestContext testContext) {

	/// The client used to query the Agicap API.
	private readonly ExportApi api = Fixtures.CreateClient().TreasuryBankJournal.Exports(Fixtures.EntityId);

	[TestMethod, Ignore("This test requires an Agicap development environment.")>]
	public void Create() => Assert.Inconclusive();

	[TestMethod, Ignore("This test requires an Agicap development environment.")>]
	public void MarkAsImported() => Assert.Inconclusive();

	[TestMethod, Ignore("This test requires an Agicap development environment.")>]
	public void MarkAsNotImported() => Assert.Inconclusive();

	[<TestMethod>]
	public void Read() {
		let bankJournalExport = api.Read(new Guid("575d62e4-e965-49fd-9a2d-b53bb1ad5434"), testContext.CancellationToken);
		bankJournalExport.EntityName |> Should.be "MC2IT");
		bankJournalExport.Entries.Count |> Should.be 5);
		bankJournalExport.Year |> Should.be 2026);

		let bankJournalEntry = bankJournalExport.Entries.Last();
		bankJournalEntry.AccountingCurrency |> Should.be "EUR");
		bankJournalEntry.Causale.ShouldBeNull();
		bankJournalEntry.Counterparts.Count |> Should.be 1);
		bankJournalEntry.Counterparts.First().Name.ShouldStartWith("MC2IT");
		bankJournalEntry.EntryMemo.ShouldBeNull();
		bankJournalEntry.Name.ShouldStartWith("MC2IT");
		bankJournalEntry.OriginalCurrency |> Should.be "EUR");
	}

	[<TestMethod>]
	public void ReadAll() {
		let list = api.ReadAll(before: new DateTime(2026, 7, 21, 23, 59, 59, DateTimeKind.Utc), cancellationToken: testContext.CancellationToken);
		list.Items.Count |> Should.be 3);

		let exportSummary = list.Items.First();
		exportSummary.ExportDateUtc |> Should.be new DateTime(2026, 7, 21, 13, 52, 44, 861, DateTimeKind.Utc));
		exportSummary.ExportId.ShouldNotBe(Guid.Empty);
		exportSummary.ExportIndexInYear.ShouldBeGreaterThan(1);
		exportSummary.ExportYear |> Should.be 2026);
		exportSummary.IndexInYearOfFirstEntryInBankJournal.ShouldBeGreaterThan(1);
		exportSummary.IndexInYearOfLastEntryInBankJournal.ShouldBeGreaterThan(1);
		exportSummary.NumberOfEntries |> Should.be 222);
	}
}
