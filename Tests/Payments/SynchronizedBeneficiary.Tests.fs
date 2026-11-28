namespace Mc2it.Agicap.Payments

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `SynchronizedBeneficiary` record.
[<TestClass>]
type SynchronizedBeneficiaryTests() =

  [<TestMethod>]
  member _.OfBeneficiary() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/Beneficiary.json") |> File.ReadAllText
    let beneficiary = nonNull (JsonSerializer.Deserialize<Beneficiary>(json, JsonSerializerOptions.Web))
    let synchronizedBeneficiary = SynchronizedBeneficiary.ofBeneficiary "MC2IT-DEVELOPMENT" beneficiary

    synchronizedBeneficiary.AccountNumber |> Should.be (Some "FR7630006000011234567890189")
    synchronizedBeneficiary.BankCountry |> Should.be (Some "FR")
    synchronizedBeneficiary.BankIdentifier |> Should.be (Some "BNPAFRPPXXX")
    synchronizedBeneficiary.BankName |> Should.be (Some "My Bank")
    synchronizedBeneficiary.CompanyLegalId |> Should.be None
    synchronizedBeneficiary.ErpId |> Should.be "MC2IT-DEVELOPMENT"
    synchronizedBeneficiary.Name |> Should.be "My Company"
    synchronizedBeneficiary.PostalAddress |> Option.map _.Country |> Should.be (Some "FR")
    synchronizedBeneficiary.SupplierErpIds |> Should.be None

  [<TestMethod>]
  member _.ToJson() =
    let synchronizedBeneficiary = SynchronizedBeneficiary(
      BankAccount = Some { BankAccount.Default with BankName = Some "My Bank" },
      ErpId = "MC2IT-DEVELOPMENT",
      Name = "My Company",
      PostalAddress = Some PostalAddress.Default,
      SupplierErpIds = Some ["FOO"; "BAR"])

    let json = JsonSerializer.Serialize(synchronizedBeneficiary, JsonSerializerOptions.Web)
    json |> Should.containString "\"bankName\":\"My Bank\""
    json |> Should.containString "\"erpId\":\"MC2IT-DEVELOPMENT\""
    json |> Should.containString "\"name\":\"My Company\""
    json |> Should.containString "\"supplierErpIds\":[\"FOO\",\"BAR\"]"
    json |> Should.notContainString "\"accountNumber\""
    json |> Should.notContainString "\"postalAddress\""
