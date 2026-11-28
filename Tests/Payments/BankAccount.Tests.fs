namespace Mc2it.Agicap.Payments

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `BankAccount` record.
[<TestClass>]
type BankAccountTests() =

  [<TestMethod>]
  member _.IsEmpty() =
    Should.beTrue BankAccount.Default.IsEmpty
    Should.beTrue { BankAccount.Default with BankName = Some " "; Bic = Some " "; Identifier = Some " " }.IsEmpty

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/BankAccount.json") |> File.ReadAllText
    let bankAccount = nonNull (JsonSerializer.Deserialize<BankAccount>(json, JsonSerializerOptions.Web))

    bankAccount.BankName |> Should.be (Some "My Bank")
    bankAccount.Bic |> Should.be (Some "BNPAFRPPXXX")
    bankAccount.Country |> Should.be (Some "FR")
    bankAccount.Identifier |> Should.be (Some "FR7630006000011234567890189")
    bankAccount.IntermediaryBankBic |> Should.be None
    bankAccount.LocalClearingCode |> Should.be None

  [<TestMethod>]
  member _.ToJson() =
    let bankAccount = {
      BankAccount.Default with
        BankName = Some "My Bank"
        Bic = Some "BNPAFRPPXXX"
        Country = Some "FR"
        Identifier = Some "FR7630006000011234567890189"
    }

    let json = JsonSerializer.Serialize(bankAccount, JsonSerializerOptions.Web)
    json |> Should.containString "\"bankName\":\"My Bank\""
    json |> Should.containString "\"identifier\":\"FR7630006000011234567890189\""
    json |> Should.notContainString "\"intermediaryBankBic\""
    json |> Should.notContainString "\"localClearingCode\""
