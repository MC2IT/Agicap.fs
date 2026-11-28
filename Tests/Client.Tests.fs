namespace Mc2it.Agicap

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System.Text.RegularExpressions

/// Tests the features of the `Client` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type ClientTests() =

  [<TestMethod>]
  member _.Authenticate() =
    // It should return a new access token.
    use client = Fixtures.createClient()
    Should.beFalse client.IsAuthenticated

    let scopes = [| "agicap:public-api"; "public-api:manage-payment-beneficiaries"; "public-api:manage-suppliers" |]
    match client.Authenticate scopes with
    | Error _ as result -> Should.beFalse result.IsError
    | Ok accessToken ->
      Should.beTrue client.IsAuthenticated
      Should.beFalse accessToken.HasExpired
      accessToken.Scopes |> Should.beSequence scopes
      accessToken.Type |> Should.be "Bearer"
      accessToken.Value |> Should.matchRegex (Regex @"^[A-Z\d]{64,}")

    // It should throw an exception when the credentials are invalid.
    use client = new Client("FooBar", "BazQux")
    Should.beTrue (client.Authenticate().IsError)
    Should.beFalse client.IsAuthenticated
