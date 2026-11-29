namespace Mc2it.Agicap.TreasuryBankJournal

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `BankJournalExport` record.
[<TestClass>]
type BankJournalExportTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/TreasuryBankJournal/BankJournalExport.json") |> File.ReadAllText
    let bankJournalExport = nonNull (JsonSerializer.Deserialize<BankJournalExport>(json, JsonSerializerOptions.Web))

    bankJournalExport.BankJournalExportIndexInYear |> Should.be 1
    bankJournalExport.EntityName |> Should.be "Contoso");
    bankJournalExport.Entries.Count |> Should.be 1
    bankJournalExport.ExportId |> Should.be (Guid "7397d1b5-d76d-43d2-a153-2bcff5e57455"));
    bankJournalExport.Year |> Should.be 2024);
  }
}

/// Tests the features of the `BankJournalExportCounts` record.
[<TestClass>]
type BankJournalExportCountsTests() =

  [<TestMethod>]
  member _.ToJson() =
    let exportCounts = new BankJournalExportCounts {
      CurrentBankJournalEntriesCountInYear = 666,
      CurrentBankJournalsCountInYear = 123
    };

    let json = JsonSerializer.Serialize(exportCounts, JsonSerializerOptions.Web);
    json |> Should.containString "\"currentBankJournalEntriesCountInYear\":666");
    json |> Should.containString "\"currentBankJournalsCountInYear\":123");
  }
}

/// Tests the features of the `BankJournalExportSummary` record.
[<TestClass>]
type BankJournalExportSummaryTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/TreasuryBankJournal/BankJournalExportSummary.json") |> File.ReadAllText
    let exportSummary = nonNull (JsonSerializer.Deserialize<BankJournalExportSummary>(json, JsonSerializerOptions.Web))

    exportSummary.ExportDateUtc |> Should.be DateTime(2026, 6, 25, 8, 14, 52, DateTimeKind.Utc));
    exportSummary.ExportId |> Should.notBe(Guid.Empty);
    exportSummary.ExportIndexInYear |> Should.be 1
    exportSummary.ExportYear |> Should.be 2026);
    exportSummary.IndexInYearOfFirstEntryInBankJournal |> Should.be 1
    exportSummary.IndexInYearOfLastEntryInBankJournal |> Should.be 5);
    exportSummary.NumberOfEntries |> Should.be 5);
  }
}
