namespace Mc2it.Agicap.Payments;

open System.Net.Http.Json

/// Manages the beneficiaries of the entity with the specified identifier.
/// <param name="client">The Agicap API client.</param>
/// <param name="entityId">The entity identifier.</param>
type BeneficiaryApi(Client client, int entityId) {

	/// The relative URI of the API endpoint.
	private readonly string requestUri = $"payments/v2/entities/{entityId}/Beneficiaries";

	/// The API client for the beneficiary synchronization.
	public BeneficiarySynchronizationApi Synchronization => new(client, entityId);

	/// Creates a new beneficiary.
	/// <param name="beneficiary">The beneficiary to create.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The identifier of the newly created beneficiary.</returns>
	public Guid Create(Beneficiary beneficiary) =>
		CreateAsync(beneficiary, cancellationToken).GetAwaiter().GetResult();

	/// Creates a new beneficiary.
	/// <param name="beneficiary">The beneficiary to create.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The identifier of the newly created beneficiary.</returns>
	public Async<Guid> CreateAsync(Beneficiary beneficiary) {
		use response = await client.AsyncPost(requestUri, beneficiary, cancellationToken: cancellationToken);
		return beneficiary.Id = await response.Content.ReadFromJsonAsync<Guid>(cancellationToken);
	}

	/// Deletes the specified beneficiary.
	/// <param name="beneficiary">The beneficiary to delete.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	public void Delete(Beneficiary beneficiary) =>
		AsyncDelete(beneficiary.Id, cancellationToken).GetAwaiter().GetResult();

	/// Deletes the beneficiary with the specified identifier.
	/// <param name="beneficiaryId">The beneficiary identifier.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	public void Delete(Guid beneficiaryId) =>
		AsyncDelete(beneficiaryId, cancellationToken).GetAwaiter().GetResult();

	/// Deletes the specified beneficiary.
	/// <param name="beneficiary">The beneficiary to delete.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>Completes when the beneficiary has been deleted.</returns>
	public async Task AsyncDelete(Beneficiary beneficiary) =>
		await AsyncDelete(beneficiary.Id, cancellationToken);

	/// Deletes the beneficiary with the specified identifier.
	/// <param name="beneficiaryId">The beneficiary identifier.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>Completes when the beneficiary has been deleted.</returns>
	public async Task AsyncDelete(Guid beneficiaryId) =>
		await client.AsyncDelete($"{requestUri}/{beneficiaryId}", cancellationToken: cancellationToken);

	/// Deletes all beneficiaries.
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	public void DeleteAll(CancellationToken cancellationToken = default) =>
		DeleteAllAsync(cancellationToken).GetAwaiter().GetResult();

	/// Deletes all beneficiaries.
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>Completes when the beneficiaries have been deleted.</returns>
	public async Task DeleteAllAsync(CancellationToken cancellationToken = default) =>
		await client.AsyncDelete(requestUri, cancellationToken: cancellationToken);

	/// Fetches all beneficiaries.
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The beneficiary list.</returns>
	public List<Beneficiary> ReadAll(CancellationToken cancellationToken = default) =>
		ReadAllAsync(cancellationToken).GetAwaiter().GetResult();

	/// Fetches all beneficiaries.
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The beneficiary list.</returns>
	public Async<List<Beneficiary>> ReadAllAsync(CancellationToken cancellationToken = default) =>
		await client.AsyncGet<List<Beneficiary>>(requestUri, cancellationToken: cancellationToken);

	/// Updates the specified beneficiary.
	/// <param name="beneficiary">The beneficiary to update.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	public void Update(Beneficiary beneficiary) =>
		UpdateAsync(beneficiary, cancellationToken).GetAwaiter().GetResult();

	/// Updates the specified beneficiary.
	/// <param name="beneficiary">The beneficiary to update.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>Completes when the beneficiary has been updated.</returns>
	public async Task UpdateAsync(Beneficiary beneficiary) =>
		await client.AsyncPut($"{requestUri}/{beneficiary.Id}", beneficiary, cancellationToken: cancellationToken);
}
