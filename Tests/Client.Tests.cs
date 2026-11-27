namespace Mc2it.Agicap

/// Tests the features of the `Client` class.
/// <param name="testContext">The test context.</param>
[TestClass, CICondition(ConditionMode.Exclude)]
type ClientTests(TestContext testContext) {

  [<TestMethod>]
  member _.Authenticate() {
    // It should return a new access token.
    let client = Fixtures.CreateClient();
    client.IsAuthenticated |> Should.beFalse;

    let scopes = new[] { "agicap:public-api", "public-api:manage-payment-beneficiaries", "public-api:manage-suppliers" };
    let accessToken = client.Authenticate(scopes, testContext.CancellationToken);
    client.IsAuthenticated |> Should.beTrue;
    accessToken.HasExpired |> Should.beFalse;
    accessToken.Scopes |> Should.be scopes);
    accessToken.Type |> Should.be "Bearer");
    accessToken.Value.ShouldMatch(@"^[A-Z\d]{64,}");

    // It should throw an exception when the credentials are invalid.
    client = new Client("FooBar", "BazQux");
    Should.Throw<HttpRequestException>(() => client.Authenticate(cancellationToken: testContext.CancellationToken));
  }
}
