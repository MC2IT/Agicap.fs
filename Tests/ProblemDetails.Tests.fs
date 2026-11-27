namespace Mc2it.Agicap

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `ProblemDetails` class.
[<TestClass>]
type ProblemDetailsTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/ProblemDetails.json") |> File.ReadAllText
    let problemDetails = nonNull (JsonSerializer.Deserialize<ProblemDetails>(json, JsonSerializerOptions.Web))

    problemDetails.Detail |> Should.be (Some "The request body is invalid and not meeting business rules.")
    problemDetails.Extensions.Count |> Should.be 2
    problemDetails.Status |> Should.be (Some 422)
    problemDetails.Title |> Should.be (Some "Business Rule Violation")
    problemDetails.Type |> Should.be (Some (Uri "https://problems-registry.smartbear.com/business-rule-violation"))

    let code = problemDetails.Extensions["code"]
    code.ValueKind |> Should.be JsonValueKind.String
    code.GetString() |> Should.be "422-01"

    let errors = problemDetails.Extensions["errors"]
    errors.ValueKind |> Should.be JsonValueKind.Object
    errors.GetProperty("quantity").GetString() |> Should.be "maximum quantity is 999"
