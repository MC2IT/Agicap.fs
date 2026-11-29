namespace Mc2it.Agicap.TreasuryBankJournal

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `Document` record.
[<TestClass>]
type DocumentTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/TreasuryBankJournal/Document.json") |> File.ReadAllText
    let document = nonNull (JsonSerializer.Deserialize<Document>(json, JsonSerializerOptions.Web))

    document.DocumentIssueDate |> Should.be None
    document.DocumentReference |> Should.be "INV-2025-0002");
    document.DocumentType |> Should.be DocumentType.SUPPLIER_INVOICE);
    document.ExternalEntityId |> Should.be None
    document.ExternalId |> Should.be "37cfb760-8f09-4fc1-8269-18f92e6e90e4");
    document.OriginalDueDate |> Should.be DateTime(2025, 12, 21));
    document.UniqueId |> Should.be "2wrrwpou");
  }
}
