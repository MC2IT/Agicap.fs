namespace Mc2it.Agicap.ChartOfAccounts

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `ThirdParty` record.
[<TestClass>]
type ThirdPartyTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/ChartOfAccounts/ThirdParty.json") |> File.ReadAllText
    let thirdParty = nonNull (JsonSerializer.Deserialize<ThirdParty>(json, JsonSerializerOptions.Web))

    thirdParty.AccountingAccountNumber |> Should.be "41100000"
    thirdParty.ExternalId |> Should.be None
    thirdParty.ThirdPartyCode |> Should.be "MC2IT-DEVELOPMENT"
    thirdParty.ThirdPartyName |> Should.be "MC2IT Development Department"

  [<TestMethod>]
  member _.ToJson() =
    let thirdParty = {
      AccountingAccountNumber = "41100000"
      ExternalId = None
      ThirdPartyCode = "MC2IT-DEVELOPMENT"
      ThirdPartyName = "MC2IT Development Department"
    }

    let json = JsonSerializer.Serialize(thirdParty, JsonSerializerOptions.Web)
    json |> Should.containString "\"accountingAccountNumber\":\"41100000\""
    json |> Should.containString "\"thirdPartyCode\":\"MC2IT-DEVELOPMENT\""
    json |> Should.containString "\"thirdPartyName\":\"MC2IT Development Department\""
    json |> Should.notContainString "\"externalId\""
