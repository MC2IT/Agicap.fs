namespace Mc2it.Agicap.ChartOfAccounts

/// Tests the features of the `AccountingAccountApi` class.
/// <param name="testContext">The test context.</param>
[<TestClass; CICondition(ConditionMode.Exclude)>]
type AccountingAccountApiTests(TestContext testContext) {

	/// The client used to query the Agicap API.
	private readonly AccountingAccountApi api = Fixtures.CreateClient().ChartOfAccounts.AccountingAccounts(Fixtures.EntityId);

	[<TestMethod>]
	public void CreateUpdateDelete() {
		let accountingAccounts = new List<AccountingAccount> {
			new() {
				AccountingAccountName = $"MC2IT Development Department {Guid.NewGuid()}",
				AccountingAccountNumber = "99999999",
				AccountingAccountType = AccountingAccountType.Other
			}
		};

		// It should create or update the specified accounting account.
		let importResponse = api.Create(accountingAccounts, cancellationToken: testContext.CancellationToken);
		while (importResponse.ImportStatus == ImportStatus.Started) {
			Thread.Sleep(2_500);
			importResponse = api.Create(accountingAccounts, importResponse.ImportId, testContext.CancellationToken);
		}

		importResponse.ImportStatus |> Should.be ImportStatus.Done);
		importResponse.ImportSummary?.NotImportedCount |> Should.be 0);

		// It should delete the specified accounting account.
		api.Delete(accountingAccounts, testContext.CancellationToken);
	}
}
