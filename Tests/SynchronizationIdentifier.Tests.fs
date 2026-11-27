namespace Mc2it.Agicap

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `SynchronizationIdentifier` record.
[<TestClass>]
type SynchronizationIdentifierTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/SynchronizationIdentifier.json") |> File.ReadAllText
    let synchronizationIdentifier = nonNull (JsonSerializer.Deserialize<SynchronizationIdentifier>(json, JsonSerializerOptions.Web))
    synchronizationIdentifier.SyncId |> Should.be (Guid "cacc91f4-e9af-45b3-8fc5-8b2524c47d70")
