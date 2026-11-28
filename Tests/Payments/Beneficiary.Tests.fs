namespace Mc2it.Agicap.Payments

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System
open System.IO
open System.Text.Json

/// Tests the features of the `Beneficiary` record.
[<TestClass>]
type BeneficiaryTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/Beneficiary.json") |> File.ReadAllText
    let beneficiary = nonNull (JsonSerializer.Deserialize<Beneficiary>(json, JsonSerializerOptions.Web))

    let bankAccount = Option.get beneficiary.BankAccount
    bankAccount.BankName |> Should.be (Some "My Bank")
    bankAccount.Bic |> Should.be (Some "BNPAFRPPXXX")
    bankAccount.Identifier |> Should.be (Some "FR7630006000011234567890189")

    let postalAddress = Option.get beneficiary.PostalAddress
    postalAddress.City |> Should.be "Paris"
    postalAddress.Country |> Should.be "FR"

    beneficiary.CompanyLegalIdentifier |> Should.be None
    beneficiary.Id |> Should.be (Guid "e4cd6d44-4d22-445f-909b-e55e59ad0436")
    beneficiary.Name |> Should.be "My Company"
    beneficiary.UncertaintyStatus |> Should.be (Some Uncertain)
    beneficiary.ValidationStatus |> Should.be None

  [<TestMethod>]
  member _.ToJson() =
    let beneficiary = Beneficiary(Name = "My Company", PostalAddress = Some PostalAddress.Default)
    let json = JsonSerializer.Serialize(beneficiary, JsonSerializerOptions.Web)
    json |> Should.containString "\"name\":\"My Company\""
    json |> Should.notContainString "\"bankAccount\""
    json |> Should.notContainString "\"id\""
    json |> Should.notContainString "\"postalAddress\""
