namespace Mc2it.Agicap.Authentication

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `BadRequest` record.
[<TestClass>]
type BadRequestTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Authentication/BadRequest.json") |> File.ReadAllText
    let badRequest = nonNull (JsonSerializer.Deserialize<BadRequest>(json, JsonSerializerOptions.Web))
    badRequest.Error |> Should.be "An error occurred."
