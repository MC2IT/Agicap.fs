namespace Mc2it.Agicap.ChartOfAccounts

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `AccountingAccount` record.
[<TestClass>]
type AccountingAccountTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/ChartOfAccounts/AccountingAccount.json") |> File.ReadAllText
    let accountingAccount = nonNull (JsonSerializer.Deserialize<AccountingAccount>(json, JsonSerializerOptions.Web))

    accountingAccount.AccountingAccountName |> Should.be "MC2IT Development Department"
    accountingAccount.AccountingAccountNumber |> Should.be "99999999"
    accountingAccount.AccountingAccountType |> Should.be (Some AccountingAccountType.Other)
    accountingAccount.ExternalId |> Should.be None
    accountingAccount.TaxKey |> Should.be None
    accountingAccount.VatRate |> Should.be None

  [<TestMethod>]
  member _.ToJson() =
    let accountingAccount = {
      AccountingAccountName = "MC2IT Development Department"
      AccountingAccountNumber = "99999999"
      AccountingAccountType = Some AccountingAccountType.Supplier
      ExternalId = Some "123456"
      TaxKey = None
      VatRate = None
    }

    let json = JsonSerializer.Serialize(accountingAccount, JsonSerializerOptions.Web)
    json |> Should.containString "\"accountingAccountName\":\"MC2IT Development Department\""
    json |> Should.containString "\"accountingAccountNumber\":\"99999999\""
    json |> Should.containString "\"accountingAccountType\":\"Supplier\""
    json |> Should.containString "\"externalId\":\"123456\""
    json |> Should.notContainString "\"taxKey\""
    json |> Should.notContainString "\"vatRate\""
