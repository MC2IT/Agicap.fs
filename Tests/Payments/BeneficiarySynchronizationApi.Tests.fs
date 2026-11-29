namespace Mc2it.Agicap.Payments

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting
open System

/// Tests the features of the `BeneficiarySynchronizationApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type BeneficiarySynchronizationApiTests() =

  /// The client used to query the Agicap API.
  let api: BeneficiarySynchronizationApi = Fixtures.createClient().Payments.Beneficiaries(Fixtures.EntityId).Synchronization

  [<TestMethod>]
  member _.Create() =
    let beneficiary = SynchronizedBeneficiary(
      ErpId = "MC2IT-DEVELOPMENT",
      Name = "MC2IT Development Department",
      PostalAddress = Some { PostalAddress.Default with City = "Fabrègues"; Country = "FR"; StreetName = "Rue Gine" })

    api.Create [beneficiary] |> Result.defaultValue Guid.Empty |> Should.notBe Guid.Empty

  [<TestMethod>]
  member _.Read() =
    let syncId = Guid "3c648676-e07e-4aca-8e63-ce0802221b57"

    let synchronization = api.Read syncId |> Result.defaultValue BeneficiarySynchronization.Default
    synchronization.CreatedAt.Date |> Should.be (DateTime(2026, 8, 3, 0, 0, 0, DateTimeKind.Utc))
    synchronization.Errors.Length |> Should.be 1
    synchronization.Status |> Should.be CompletedWithErrors
    synchronization.SyncId |> Should.be syncId

    let error = List.head synchronization.Errors
    error.ErrorCode |> Should.be IncompletePostalAddress
    error.ErrorMessage |> Option.get |> Should.startWith "The synchronization failed"
    error.RowIndex |> Should.be 0
