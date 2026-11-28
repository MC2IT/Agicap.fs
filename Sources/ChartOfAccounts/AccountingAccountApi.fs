namespace Mc2it.Agicap.ChartOfAccounts

open Mc2it.Agicap
open System
open System.Net.Http.Json

/// Manages the accounting accounts of the chart of accounts.
type AccountingAccountApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"chart-of-accounts/v1/entities/{entityId}/accounting-accounts"

  /// Creates new accounting accounts and assigns the specified identifier to the import.
  /// Returns metrics about the import of accounting accounts.
  member _.AsyncCreate(accountingAccounts: AccountingAccount seq, ?importId: Guid): Async<HttpResult<ImportResponse>> = async {
    let importId = defaultArg importId (Guid.CreateVersion7())
    match! client.AsyncPost($"{requestUri}/import/{importId}", {| AccountingAccounts = accountingAccounts |}) with
    | Error ex -> return Error ex
    | Ok disposable ->
      use response = disposable
      let! cancellationToken = Async.CancellationToken
      let! content = response.Content.ReadFromJsonAsync<ImportResponse> cancellationToken |> Async.Await
      return Ok (nonNull content)
  }

  /// Creates new accounting accounts and assigns the specified identifier to the import.
  /// Returns metrics about the import of accounting accounts.
  member this.Create(accountingAccounts: AccountingAccount seq, ?importId: Guid): HttpResult<ImportResponse> =
    this.AsyncCreate(accountingAccounts, ?importId = importId) |> Async.RunSynchronouslyImmediate

  /// Deletes the accounting accounts with the specified numbers.
  member _.AsyncDelete(accountingAccountNumbers: string seq) = async {
    do! client.AsyncPost($"{requestUri}/delete", {| AccountingAccountNumbers = accountingAccountNumbers |}) |> Async.ignore<HttpResult<_>>
  }

  /// Deletes the accounting accounts with the specified numbers.
  member this.Delete(accountingAccountNumbers: string seq) =
    this.AsyncDelete accountingAccountNumbers |> Async.RunSynchronouslyImmediate

  /// Deletes the specified accounting accounts.
  member this.AsyncDelete(accountingAccounts: AccountingAccount seq) = async {
    do! this.AsyncDelete(accountingAccounts |> Seq.map (fun accountingAccount -> accountingAccount.AccountingAccountNumber))
  }

  /// Deletes the specified accounting accounts.
  member this.Delete(accountingAccounts: AccountingAccount seq) =
    this.AsyncDelete(accountingAccounts |> Seq.map (fun accountingAccount -> accountingAccount.AccountingAccountNumber)) |> Async.RunSynchronouslyImmediate
