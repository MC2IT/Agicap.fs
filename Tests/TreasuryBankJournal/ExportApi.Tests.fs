namespace Mc2it.Agicap.TreasuryBankJournal

open Belin.Should
open Mc2it.Agicap
open Microsoft.VisualStudio.TestTools.UnitTesting
open System

/// Tests the features of the `ExportApi` class.
[<TestClass; CICondition(ConditionMode.Exclude)>]
type ExportApiTests() =

  /// The client used to query the Agicap API.
  let api: ExportApi = Fixtures.createClient().TreasuryBankJournal.Exports Fixtures.EntityId

  [<TestMethod; Ignore("This test requires an Agicap development environment.")>]
  member _.Create() =
    Assert.Inconclusive()

  [<TestMethod; Ignore("This test requires an Agicap development environment.")>]
  member _.MarkAsImported() =
    Assert.Inconclusive()

  [<TestMethod; Ignore("This test requires an Agicap development environment.")>]
  member _.MarkAsNotImported() =
    Assert.Inconclusive()

  [<TestMethod>]
  member _.Read() =
    let bankJournalExport = api.Read(Guid "575d62e4-e965-49fd-9a2d-b53bb1ad5434") |> Result.defaultValue BankJournalExport.Default
    bankJournalExport.EntityName |> Should.be "MC2IT"
    bankJournalExport.Entries.Length |> Should.be 5
    bankJournalExport.Year |> Should.be 2026

    let bankJournalEntry = List.last bankJournalExport.Entries
    bankJournalEntry.AccountingCurrency |> Should.be "EUR"
    bankJournalEntry.Causale |> Should.be None
    bankJournalEntry.Counterparts.Length |> Should.be 1
    bankJournalEntry.Counterparts |> List.head |> _.Name |> Should.startWith "MC2IT"
    bankJournalEntry.EntryMemo |> Should.be None
    bankJournalEntry.Name |> Should.startWith "MC2IT"
    bankJournalEntry.OriginalCurrency |> Should.be "EUR"

  [<TestMethod>]
  member _.ReadAll() =
    let list = api.ReadAll(before = DateTime(2026, 7, 21, 23, 59, 59, DateTimeKind.Utc)) |> Result.defaultValue { Cursor = Cursor.Default; Items = [] }
    list.Items.Length |> Should.be 3

    let exportSummary = List.head list.Items
    exportSummary.ExportDateUtc |> Should.be (DateTime(2026, 7, 21, 13, 52, 44, 861, DateTimeKind.Utc))
    exportSummary.ExportId |> Should.notBe Guid.Empty
    exportSummary.ExportIndexInYear |> Should.beGreaterThan 1
    exportSummary.ExportYear |> Should.be 2026
    exportSummary.IndexInYearOfFirstEntryInBankJournal |> Should.beGreaterThan 1
    exportSummary.IndexInYearOfLastEntryInBankJournal |> Should.beGreaterThan 1
    exportSummary.NumberOfEntries |> Should.be 222
