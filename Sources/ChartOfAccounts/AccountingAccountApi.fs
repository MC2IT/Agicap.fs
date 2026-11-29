namespace Mc2it.Agicap.ChartOfAccounts

open Mc2it.Agicap
open System

/// Manages the accounting accounts of the chart of accounts.
type AccountingAccountApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"chart-of-accounts/v1/entities/{entityId}/accounting-accounts"

  /// Creates new accounting accounts and assigns the specified identifier to the import.
  /// Returns metrics about the import of accounting accounts.
  member _.AsyncCreate(accountingAccounts: AccountingAccount seq, ?importId: Guid): Async<HttpResult<ImportResponse>> = async {
    let importId = defaultArg importId (Guid.CreateVersion7())
    return!
      client.AsyncPost($"{requestUri}/import/{importId}", {| AccountingAccounts = accountingAccounts |})
      |> client.AsyncReadContent<ImportResponse>
  }

  /// Creates new accounting accounts and assigns the specified identifier to the import.
  /// Returns metrics about the import of accounting accounts.
  member this.Create(accountingAccounts: AccountingAccount seq, ?importId: Guid): HttpResult<ImportResponse> =
    this.AsyncCreate(accountingAccounts, ?importId = importId) |> Async.RunSynchronouslyImmediate

  /// Deletes the accounting accounts with the specified numbers.
  member _.AsyncDelete(accountingAccountNumbers: string seq): Async<HttpResult<_>> = async {
    return! client.AsyncPost($"{requestUri}/delete", {| AccountingAccountNumbers = accountingAccountNumbers |})
  }

  /// Deletes the accounting accounts with the specified numbers.
  member this.Delete(accountingAccountNumbers: string seq): HttpResult<_> =
    this.AsyncDelete accountingAccountNumbers |> Async.RunSynchronouslyImmediate

  /// Deletes the specified accounting accounts.
  member this.AsyncDelete(accountingAccounts: AccountingAccount seq): Async<HttpResult<_>> = async {
    return! this.AsyncDelete(accountingAccounts |> Seq.map (fun accountingAccount -> accountingAccount.AccountingAccountNumber))
  }

  /// Deletes the specified accounting accounts.
  member this.Delete(accountingAccounts: AccountingAccount seq): HttpResult<_> =
    this.AsyncDelete(accountingAccounts |> Seq.map (fun accountingAccount -> accountingAccount.AccountingAccountNumber)) |> Async.RunSynchronouslyImmediate
