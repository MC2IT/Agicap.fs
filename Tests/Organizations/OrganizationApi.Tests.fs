namespace Mc2it.Agicap.Organizations

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting

/// Tests the features of the `OrganizationApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type OrganizationApiTests() =

  /// The client used to query the Agicap API.
  let api: OrganizationApi = Fixtures.createClient().Organizations

  [<TestMethod>]
  member _.ReadAll() =
    match api.ReadAll() with
    | Error _ as result -> Should.beFalse result.IsError
    | Ok list ->
      list.Items.Length |> Should.be 1
      list.Pagination.TotalItemsCount |> Should.be list.Items.Length

      let organization = Seq.exactlyOne list.Items
      organization.Id |> Should.be Fixtures.OrganizationId
      organization.Name |> Should.be "MC2IT"
