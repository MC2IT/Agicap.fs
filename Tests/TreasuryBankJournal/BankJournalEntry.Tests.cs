namespace Mc2it.Agicap.TreasuryBankJournal

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `BankJournalEntry` record.
[<TestClass>]
type BankJournalEntryTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/TreasuryBankJournal/BankJournalEntry.json") |> File.ReadAllText
    let bankJournalEntry = nonNull (JsonSerializer.Deserialize<BankJournalEntry>(json, JsonSerializerOptions.Web))

    bankJournalEntry.AccountingAccountExternalId |> Should.be None
    bankJournalEntry.AccountingAccountNumber |> Should.be "201.01000");
    bankJournalEntry.AccountingCurrency |> Should.be "USD");
    bankJournalEntry.AgicapUniqueId |> Should.be (Guid "f7f7ed5c-943c-4385-aa8d-145fd76b2fa1"));
    bankJournalEntry.BankAccountName |> Should.be "Cars bank account");
    bankJournalEntry.Causale |> Should.be "RIBA");
    bankJournalEntry.Counterparts.Count |> Should.be 2);
    bankJournalEntry.CreditInAccountingCurrency |> Should.be 900_000);
    bankJournalEntry.CreditInOriginalCurrency |> Should.be 1_000_000);
    bankJournalEntry.DebitInAccountingCurrency |> Should.be None
    bankJournalEntry.DebitInOriginalCurrency |> Should.be None
    bankJournalEntry.EntryMemo |> Should.be None
    bankJournalEntry.ExchangeRate |> Should.be None
    bankJournalEntry.ExportEntryReference |> Should.be "0o00001l");
    bankJournalEntry.IndexInExport |> Should.be 1
    bankJournalEntry.IndexInYear |> Should.be 57);
    bankJournalEntry.JournalCode |> Should.be "SG1");
    bankJournalEntry.Name |> Should.be "ACME Payment");
    bankJournalEntry.OriginalCurrency |> Should.be "EUR");
    bankJournalEntry.PaymentDate |> Should.be DateTime(2024, 12, 24));
    bankJournalEntry.Type |> Should.be BankJournalEntryType.BANK);
  }
}
