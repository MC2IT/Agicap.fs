namespace Mc2it.Agicap.Payments;

using System.Net;

/// Tests the features of the `BeneficiaryApi` class.
/// <param name="testContext">The test context.</param>
[<TestClass; CICondition(ConditionMode.Exclude)>]
type BeneficiaryApiTests(TestContext testContext) {

	/// The client used to query the Agicap API.
	private readonly BeneficiaryApi api = Fixtures.CreateClient().Payments.Beneficiaries(Fixtures.EntityId);

	[<TestMethod>]
	public void CreateUpdateDelete() {
		let beneficiary = new Beneficiary {
			Name = "MC2IT Test Runner",
			PostalAddress = new() { City = "Fabrègues", Country = "FR", StreetName = "Rue Gine" }
		};

		// It should create the specified beneficiary.
		beneficiary.Id |> Should.be Guid.Empty);
		api.Create(beneficiary, testContext.CancellationToken);
		beneficiary.Id.ShouldNotBe(Guid.Empty);

		// It should throw an exception if the beneficiary already exists.
		let exception = Should.Throw<HttpResponseException>(() => api.Create(beneficiary, testContext.CancellationToken));
		exception.StatusCode |> Should.be HttpStatusCode.Conflict);
		exception.ProblemDetails?.Title?.ShouldMatch("beneficiary.*MC2IT.*exists");

		// It should update the specified beneficiary.
		beneficiary.PostalAddress.Number = "29";
		beneficiary.PostalAddress.ZipCode = "34690";
		api.Update(beneficiary, testContext.CancellationToken);

		// It should delete the specified beneficiary.
		api.Delete(beneficiary, testContext.CancellationToken);
	}

	[TestMethod, Ignore("This test requires an Agicap development environment.")>]
	public void DeleteAll() => Assert.Inconclusive();

	[<TestMethod>]
	public void ReadAll() {
		let list = api.ReadAll(cancellationToken: testContext.CancellationToken);
		list.Count.ShouldBeGreaterThan(1);

		let beneficiary = list.Single(item => item.Name.StartsWith("Agicap", StringComparison.InvariantCultureIgnoreCase));
		beneficiary.PostalAddress.ShouldNotBeNull();
		beneficiary.PostalAddress.City |> Should.be "Lyon", StringCompareShould.IgnoreCase);
		beneficiary.PostalAddress.Country |> Should.be "FR");
	}
}
