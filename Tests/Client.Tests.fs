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
    client.IsAuthenticated |> Should.beFalse

    let scopes = [| "agicap:public-api"; "public-api:manage-payment-beneficiaries"; "public-api:manage-suppliers" |]
    let result = client.Authenticate scopes
    match result with
    | Error _ -> Should.beFalse result.IsError
    | Ok accessToken ->
      client.IsAuthenticated |> Should.beTrue
      accessToken.HasExpired |> Should.beFalse
      accessToken.Scopes |> Should.beSequence scopes
      accessToken.Type |> Should.be "Bearer"
      accessToken.Value |> Should.matchRegex (Regex @"^[A-Z\d]{64,}")

    // It should throw an exception when the credentials are invalid.
    use client = new Client("FooBar", "BazQux")
    client.Authenticate().IsError |> Should.beTrue
    client.IsAuthenticated |> Should.beFalse
