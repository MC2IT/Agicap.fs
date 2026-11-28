namespace Mc2it.Agicap.Organizations

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting

/// Tests the features of the `EntityApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type EntityApiTests() =

  /// The client used to query the Agicap API.
  let api: EntityApi = Fixtures.createClient().Organizations.Entities Fixtures.OrganizationId

  [<TestMethod>]
  member _.ReadAll() =
    match api.ReadAll() with
    | Error _ as result -> Should.beFalse result.IsError
    | Ok list ->
      list.Items.Length |> Should.beGreaterThanOrEqualTo 1
      list.Pagination.TotalItemsCount |> Should.be list.Items.Length

      let entity = list.Items |> Seq.pick (fun item -> if item.Id = Fixtures.EntityId then Some item else None)
      entity.Country |> Should.be "FR"
      entity.Name |> Should.be "MC2IT"
