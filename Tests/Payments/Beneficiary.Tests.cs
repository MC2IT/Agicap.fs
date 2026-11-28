namespace Mc2it.Agicap.Payments

open System.Text.Json

/// Tests the features of the `Beneficiary` record.
[<TestClass>]
type BeneficiaryTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/Beneficiary.json") |> File.ReadAllText
    let beneficiary = nonNull (JsonSerializer.Deserialize<Beneficiary>(json, JsonSerializerOptions.Web))

    beneficiary.BankAccount?.BankName |> Should.be "My Bank");
    beneficiary.BankAccount?.Bic |> Should.be "BNPAFRPPXXX");
    beneficiary.BankAccount?.Identifier |> Should.be "FR7630006000011234567890189");
    beneficiary.PostalAddress?.City |> Should.be "Paris");
    beneficiary.PostalAddress?.Country |> Should.be "FR");
    beneficiary.CompanyLegalIdentifier |> Should.be None
    beneficiary.Id |> Should.be (Guid "e4cd6d44-4d22-445f-909b-e55e59ad0436"));
    beneficiary.Name |> Should.be "My Company");
    beneficiary.UncertaintyStatus |> Should.be UncertaintyStatus.Uncertain);
    beneficiary.ValidationStatus |> Should.be None
  }

  [<TestMethod>]
  member _.ToJson() =
    let beneficiary = new Beneficiary { Name = "My Company", PostalAddress = new() };
    let json = JsonSerializer.Serialize(beneficiary, JsonSerializerOptions.Web);
    json |> Should.containString "\"name\":\"My Company\"");
    json |> Should.notContainString "\"bankAccount\"");
    json |> Should.notContainString "\"id\"");
    json |> Should.notContainString "\"postalAddress\"");
  }
}
