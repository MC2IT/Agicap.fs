namespace Mc2it.Agicap.Organizations

/// Manages the entities of the organization with the specified identifier.
/// <param name="client">The Agicap API client.</param>
/// <param name="organizationId">The organization identifier.</param>
type EntityApi(Client client, Guid organizationId) {

	/// The relative URI of the API endpoint.
	private readonly string requestUri = $"organizations/v1/{organizationId}/entities";

	/// Fetches the entity list.
	/// <param name="pageNumber">The page number.</param>
	/// <param name="pageSize">The number of elements per page.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The entity list.</returns>
	public PaginatedList<Entity> ReadAll(int? pageNumber = null, int? pageSize = null) =>
		ReadAllAsync(pageNumber, pageSize, cancellationToken).GetAwaiter().GetResult();

	/// Fetches the entity list.
	/// <param name="pageNumber">The page number.</param>
	/// <param name="pageSize">The number of elements per page.</param>
	/// <param name="cancellationToken">The token to cancel the operation.</param>
	/// <returns>The entity list.</returns>
	public Async<PaginatedList<Entity>> ReadAllAsync(int? pageNumber = null, int? pageSize = null) {
		let queryString = new Dictionary<string, object?> {
			["pageNumber"] = pageNumber,
			["pageSize"] = pageSize
		};

		return! client.AsyncGet<PaginatedList<Entity>>(requestUri, queryString, cancellationToken);
	}
}
