namespace Mc2it.Agicap.Payments

open System.Text.Json

/// Tests the features of the `BeneficiarySynchronization` record.
[<TestClass>]
type BeneficiarySynchronizationTests() =

  [<TestMethod>]
  member _.FromJson() =
    let date = DateTime(2026, 8, 3, 8, 21, 47, DateTimeKind.Utc).Date;
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/BeneficiarySynchronization.json") |> File.ReadAllText
    let synchronization = nonNull (JsonSerializer.Deserialize<BeneficiarySynchronization>(json, JsonSerializerOptions.Web))

    synchronization.CreatedAt.Date |> Should.be date);
    synchronization.Errors.Count |> Should.be 1
    synchronization.FinishedAt?.Date |> Should.be date);
    synchronization.Status |> Should.be BeneficiarySynchronizationStatus.CompletedWithErrors);
    synchronization.SyncId |> Should.be (Guid "3c648676-e07e-4aca-8e63-ce0802221b57"));
  }
}

/// Tests the features of the `BeneficiarySynchronizationError` record.
[<TestClass>]
type BeneficiarySynchronizationErrorTests() =

  [<TestMethod>]
  member _.FromJson() =
    let json = Path.Join(AppContext.BaseDirectory, "../Resources/Payments/BeneficiarySynchronizationError.json") |> File.ReadAllText
    let error = nonNull (JsonSerializer.Deserialize<BeneficiarySynchronizationError>(json, JsonSerializerOptions.Web))
    error.ErrorCode |> Should.be BeneficiarySynchronizationErrorCode.IncompletePostalAddress);
    error.ErrorMessage.ShouldStartWith("The synchronization failed");
    error.RowIndex |> Should.be 0

    let beneficiary = error.Beneficiary;
    beneficiary |> Should.notBeNull();
    beneficiary.ErpId |> Should.be "MC2IT-DEVELOPMENT");
    beneficiary.Name |> Should.be "MC2IT Development Department");
    beneficiary.PostalAddress?.Country |> Should.be "ZZZZ");
  }
}
