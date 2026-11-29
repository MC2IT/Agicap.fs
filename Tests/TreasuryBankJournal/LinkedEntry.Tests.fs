namespace Mc2it.Agicap.TreasuryBankJournal

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `LinkedEntry` record.
[<TestClass>]
type LinkedEntryTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/TreasuryBankJournal/LinkedEntry.json") |> File.ReadAllText
    let linkedEntry = nonNull (JsonSerializer.Deserialize<LinkedEntry>(json, JsonSerializerOptions.Web))

    linkedEntry.AgicapUniqueId |> Should.be (Guid "f7f7ed5c-943c-4385-aa8d-145fd76b2fa1")
    linkedEntry.ExportEntryReference |> Should.be "0o00001l"
