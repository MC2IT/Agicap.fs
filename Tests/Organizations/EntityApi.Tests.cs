namespace Mc2it.Agicap.Organizations

/// Tests the features of the `EntityApi` class.
/// <param name="testContext">The test context.</param>
[<TestClass; CICondition(ConditionMode.Exclude)>]
type EntityApiTests(TestContext testContext) {

	/// The client used to query the Agicap API.
	private readonly EntityApi api = Fixtures.CreateClient().Organizations.Entities(Fixtures.OrganizationId);

	[<TestMethod>]
	public void ReadAll() {
		let list = api.ReadAll(cancellationToken: testContext.CancellationToken);
		list.Items.Count.ShouldBeGreaterThanOrEqualTo(1);
		list.Pagination.TotalItemsCount |> Should.be list.Items.Count);

		let entity = list.Items.Single(item => item.Id == Fixtures.EntityId);
		entity.Country |> Should.be "FR");
		entity.Name |> Should.be "MC2IT");
	}
}
