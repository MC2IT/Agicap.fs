namespace Mc2it.Agicap.ChartOfAccounts

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.Threading

/// Tests the features of the `ThirdPartyApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type ThirdPartyApiTests() =

  /// The client used to query the Agicap API.
  let api: ThirdPartyApi = Fixtures.createClient().ChartOfAccounts.ThirdParties Fixtures.EntityId

  [<TestMethod; Timeout(30_000, CooperativeCancellation = true)>]
  member _.CreateUpdateDelete() =
    let thirdParties = [{
      ThirdParty.Default with
        AccountingAccountNumber = "41100000"
        ThirdPartyCode = "MC2IT-DEVELOPMENT"
        ThirdPartyName = $"MC2IT Development Department {Guid.NewGuid()}"
    }]

    // It should create or update the specified third-party.
    let mutable importResponse = ImportResponse.Default
    while importResponse.ImportStatus = Started do
      importResponse <- api.Create thirdParties |> Result.defaultValue ImportResponse.Default
      if importResponse.ImportStatus = Started then Thread.Sleep 2_500

    importResponse.ImportStatus |> Should.be Done
    importResponse.ImportSummary |> Option.map _.NotImportedCount |> Should.be (Some 0)

    // It should delete the specified third-party.
    api.Delete thirdParties |> Result.isOk |> Should.beTrue
