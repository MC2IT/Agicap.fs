namespace Mc2it.Agicap.Payments

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.Net
open System.Text.RegularExpressions

/// Tests the features of the `BeneficiaryApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type BeneficiaryApiTests() =

  /// The client used to query the Agicap API.
  let api: BeneficiaryApi = Fixtures.createClient().Payments.Beneficiaries Fixtures.EntityId

  [<TestMethod>]
  member _.CreateUpdateDelete() =
    let beneficiary = Beneficiary(
      Name = "MC2IT Test Runner",
      PostalAddress = Some { PostalAddress.Default with City = "Fabrègues"; Country = "FR"; StreetName = "Rue Gine" })

    // It should create the specified beneficiary.
    beneficiary.Id |> Should.be Guid.Empty
    api.Create beneficiary |> Result.isOk |> Should.beTrue
    beneficiary.Id |> Should.notBe Guid.Empty

    // It should return an error if the beneficiary already exists.
    match api.Create beneficiary with
    | Ok _ as result -> Should.beFalse result.IsOk
    | Error ex ->
      ex.StatusCode |> defaultIfNullV HttpStatusCode.OK |> Should.be HttpStatusCode.Conflict
      match ex with
      | :? HttpResponseException as ex ->
        ex.ProblemDetails |> Option.bind _.Title |> Option.get |> Should.matchRegex (Regex "beneficiary.*MC2IT.*exists")
      | _ -> ()

    // It should update the specified beneficiary.
    let postalAddress = Option.get beneficiary.PostalAddress
    beneficiary.PostalAddress <- Some { postalAddress with Number = Some "29"; ZipCode = Some "34690" }
    api.Update beneficiary |> Result.isOk |> Should.beTrue

    // It should delete the specified beneficiary.
    api.Delete beneficiary |> Result.isOk |> Should.beTrue

  [<TestMethod; Ignore("This test requires an Agicap development environment.")>]
  member _.DeleteAll() =
    Assert.Inconclusive()

  [<TestMethod>]
  member _.ReadAll() =
    let list = api.ReadAll() |> Result.defaultValue []
    list.Length |> Should.beGreaterThan 1

    let postalAddress =
      list
      |> Seq.pick (fun item -> if item.Name.StartsWith "AGICAP" then Some item else None)
      |> _.PostalAddress
      |> Option.get

    postalAddress.City |> Should.be "LYON"
    postalAddress.Country |> Should.be "FR"
