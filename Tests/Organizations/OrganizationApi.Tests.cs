namespace Mc2it.Agicap.Organizations

/// Tests the features of the `OrganizationApi` class.
/// <param name="testContext">The test context.</param>
[<TestClass; CICondition(ConditionMode.Exclude)>]
type OrganizationApiTests(TestContext testContext) {

	/// The client used to query the Agicap API.
	private readonly OrganizationApi api = Fixtures.CreateClient().Organizations;

	[<TestMethod>]
	public void ReadAll() {
		let list = api.ReadAll(cancellationToken: testContext.CancellationToken);
		list.Items.Count |> Should.be 1);
		list.Pagination.TotalItemsCount |> Should.be list.Items.Count);

		let organization = list.Items.Single();
		organization.Id |> Should.be Fixtures.OrganizationId);
		organization.Name |> Should.be "MC2IT");
	}
}
