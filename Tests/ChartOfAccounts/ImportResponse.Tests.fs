namespace Mc2it.Agicap.ChartOfAccounts

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `ImportResponse` record.
[<TestClass>]
type ImportResponseTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/ChartOfAccounts/ImportResponse.json") |> File.ReadAllText
    let importResponse = nonNull (JsonSerializer.Deserialize<ImportResponse>(json, JsonSerializerOptions.Web))

    importResponse.FailureReason |> Should.be None
    importResponse.ImportDate |> Should.be (DateTime(2026, 8, 6, 8, 35, 21, DateTimeKind.Utc))
    importResponse.ImportId |> Should.notBe Guid.Empty
    importResponse.ImportStatus |> Should.be Done

    match importResponse.ImportSummary with
    | None as option -> Should.beFalse option.IsNone
    | Some importSummary ->
      importSummary.ImportedCount |> Should.be 1
      importSummary.NotImportedCount |> Should.be 3
