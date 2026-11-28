namespace Mc2it.Agicap.ChartOfAccounts

open System.Net.Http.Json

/// Manages the accounting accounts of the chart of accounts.
/// <param name="client">The Agicap API client.</param>
/// <param name="entityId">The entity identifier.</param>
type AccountingAccountApi(Client client, int entityId) {

  /// The relative URI of the API endpoint.
  private readonly string requestUri = $"chart-of-accounts/v1/entities/{entityId}/accounting-accounts";

  /// Creates new accounting accounts.
  /// <param name="accountingAccounts">The accounting accounts to create.</param>
  /// <param name="importId">The identifier to assign to the import.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Metrics about the import of accounting accounts.</returns>
  public ImportResponse Create(IEnumerable<AccountingAccount> accountingAccounts, Guid? importId = null) =>
    CreateAsync(accountingAccounts, importId, cancellationToken).GetAwaiter().GetResult();

  /// Creates new accounting accounts.
  /// <param name="accountingAccounts">The accounting accounts to create.</param>
  /// <param name="importId">The identifier to assign to the import.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Metrics about the import of accounting accounts.</returns>
  public Async<ImportResponse> CreateAsync(IEnumerable<AccountingAccount> accountingAccounts, Guid? importId = null) {
    importId ??= Guid.CreateVersion7();
    use response = await client.AsyncPost($"{requestUri}/import/{importId}", new { AccountingAccounts = accountingAccounts }, cancellationToken: cancellationToken);
    return (await response.Content.ReadFromJsonAsync<ImportResponse>(cancellationToken))!;
  }

  /// Deletes the specified accounting accounts.
  /// <param name="accountingAccounts">The accounting accounts to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  public void Delete(IEnumerable<AccountingAccount> accountingAccounts) =>
    AsyncDelete(accountingAccounts.Select(accountingAccount => accountingAccount.AccountingAccountNumber), cancellationToken).GetAwaiter().GetResult();

  /// Deletes the accounting accounts with the specified numbers.
  /// <param name="accountingAccountNumbers">The numbers of accounting accounts to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  public void Delete(IEnumerable<string> accountingAccountNumbers) =>
    AsyncDelete(accountingAccountNumbers, cancellationToken).GetAwaiter().GetResult();

  /// Deletes the specified accounting accounts.
  /// <param name="accountingAccounts">The accounting accounts to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Completes when the beneficiary has been deleted.</returns>
  public async Task AsyncDelete(IEnumerable<AccountingAccount> accountingAccounts) =>
    await AsyncDelete(accountingAccounts.Select(accountingAccount => accountingAccount.AccountingAccountNumber), cancellationToken);

  /// Deletes the accounting accounts with the specified numbers.
  /// <param name="accountingAccountNumbers">The numbers of accounting accounts to delete.</param>
  /// <param name="cancellationToken">The token to cancel the operation.</param>
  /// <returns>Completes when the beneficiary has been deleted.</returns>
  public async Task AsyncDelete(IEnumerable<string> accountingAccountNumbers) =>
    await client.AsyncPost($"{requestUri}/delete", new { AccountingAccountNumbers = accountingAccountNumbers }, cancellationToken: cancellationToken);
}
