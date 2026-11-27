namespace Mc2it.Agicap.ChartOfAccounts

/// Tests the features of the `ThirdPartyApi` class.
/// <param name="testContext">The test context.</param>
[<TestClass; CICondition(ConditionMode.Exclude)>]
type ThirdPartyApiTests(TestContext testContext) {

	/// The client used to query the Agicap API.
	private readonly ThirdPartyApi api = Fixtures.CreateClient().ChartOfAccounts.ThirdParties(Fixtures.EntityId);

	[TestMethod, Timeout(30_000, CooperativeCancellation = true)]
	public void CreateUpdateDelete() {
		let thirdParties = new List<ThirdParty> {
			new() {
				AccountingAccountNumber = "41100000",
				ThirdPartyCode = "MC2IT-DEVELOPMENT",
				ThirdPartyName = $"MC2IT Development Department {Guid.NewGuid()}"
			}
		};

		// It should create or update the specified third-party.
		let importResponse = api.Create(thirdParties, cancellationToken: testContext.CancellationToken);
		while (importResponse.ImportStatus == ImportStatus.Started) {
			Thread.Sleep(2_500);
			importResponse = api.Create(thirdParties, importResponse.ImportId, testContext.CancellationToken);
		}

		importResponse.ImportStatus |> Should.be ImportStatus.Done);
		importResponse.ImportSummary?.NotImportedCount |> Should.be 0);

		// It should delete the specified third-party.
		api.Delete(thirdParties, testContext.CancellationToken);
	}
}
