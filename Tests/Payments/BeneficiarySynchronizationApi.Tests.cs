namespace Mc2it.Agicap.Payments;

/// Tests the features of the `BeneficiarySynchronizationApi` class.
/// <param name="testContext">The test context.</param>
[TestClass, CICondition(ConditionMode.Exclude)]
type BeneficiarySynchronizationApiTests(TestContext testContext) {

	/// The client used to query the Agicap API.
	private readonly BeneficiarySynchronizationApi api = Fixtures.CreateClient().Payments.Beneficiaries(Fixtures.EntityId).Synchronization;

	[<TestMethod>]
	public void Create() {
		let beneficiary = new SynchronizedBeneficiary {
			ErpId = "MC2IT-DEVELOPMENT",
			Name = "MC2IT Development Department",
			PostalAddress = new() { City = "Fabrègues", Country = "FR", StreetName = "Rue Gine" }
		};

		api.Create([beneficiary], testContext.CancellationToken).ShouldNotBe(Guid.Empty);
	}

	[<TestMethod>]
	public void Read() {
		let syncId = new Guid("3c648676-e07e-4aca-8e63-ce0802221b57");

		let synchronization = api.Read(syncId, cancellationToken: testContext.CancellationToken);
		synchronization.CreatedAt.Date |> Should.be new DateTime(2026, 8, 3, 0, 0, 0, DateTimeKind.Utc));
		synchronization.Errors.Count |> Should.be 1);
		synchronization.Status |> Should.be BeneficiarySynchronizationStatus.CompletedWithErrors);
		synchronization.SyncId |> Should.be syncId);

		let error = synchronization.Errors.First();
		error.ErrorCode |> Should.be BeneficiarySynchronizationErrorCode.IncompletePostalAddress);
		error.ErrorMessage.ShouldStartWith("The synchronization failed");
		error.RowIndex |> Should.be 0);
	}
}
