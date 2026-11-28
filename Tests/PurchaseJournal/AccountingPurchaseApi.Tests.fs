namespace Mc2it.Agicap.PurchaseJournal

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting
open System

/// Tests the features of the `AccountingPurchaseApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type AccountingPurchaseApiTests() =

  /// The client used to query the Agicap API.
  let api: AccountingPurchaseApi = Fixtures.createClient().PurchaseJournal.AccountingPurchases Fixtures.EntityId

  [<TestMethod; Ignore("This test requires an Agicap development environment.")>]
  member _.MarkAsNotImported() =
    Assert.Inconclusive()

  [<TestMethod>]
  member _.ReadAll() =
    let lastSynchronizationDate = DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    let purchaseJournalEntries = api.ReadAll(lastSynchronizationDate, pageSize = 2) |> Result.map _.Items |> Result.defaultValue []
    purchaseJournalEntries.Length |> Should.be 2

    for purchaseJournalEntry in purchaseJournalEntries do
      purchaseJournalEntry.AgicapUniqueId |> Should.notBe Guid.Empty
      purchaseJournalEntry.AccountingLines.Length |> Should.beGreaterThanOrEqualTo 1
      purchaseJournalEntry.AccountingLines |> List.sumBy (fun accountingLine -> accountingLine.Credit - accountingLine.Debit) |> Should.be 0m
      purchaseJournalEntry.AccountingLines |> List.forall (fun accountingLine -> accountingLine.Currency = "EUR") |> Should.beTrue
