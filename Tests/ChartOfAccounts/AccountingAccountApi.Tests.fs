namespace Mc2it.Agicap.ChartOfAccounts

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.Threading

/// Tests the features of the `AccountingAccountApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type AccountingAccountApiTests() =

  /// The client used to query the Agicap API.
  let api: AccountingAccountApi = Fixtures.createClient().ChartOfAccounts.AccountingAccounts Fixtures.EntityId

  [<TestMethod; Timeout(30_000, CooperativeCancellation = true)>]
  member _.CreateUpdateDelete() =
    let accountingAccounts = [{
      AccountingAccount.Default with
        AccountingAccountName = $"MC2IT Development Department {Guid.NewGuid()}"
        AccountingAccountNumber = "99999999"
        AccountingAccountType = Some AccountingAccountType.Other
    }]

    // It should create or update the specified accounting account.
    let mutable importResponse = ImportResponse.Default
    while importResponse.ImportStatus = Started do
      importResponse <- api.Create accountingAccounts |> Result.defaultValue ImportResponse.Default
      if importResponse.ImportStatus = Started then Thread.Sleep 2_500

    importResponse.ImportStatus |> Should.be Done
    importResponse.ImportSummary |> Option.map _.NotImportedCount |> Should.be (Some 0)

    // It should delete the specified accounting account.
    api.Delete accountingAccounts |> Result.isOk |> Should.beTrue
