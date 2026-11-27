namespace Mc2it.Agicap.Payments;

/// Manages the payments.
/// <param name="client">The Agicap API client.</param>
type PaymentApi(Client client) {

	/// Gets a new API client for the beneficiaries of the entity with the specified identifier.
	/// <param name="entityId">The entity identifier.</param>
	/// <returns>The API client for the beneficiaries of the specified entity.</returns>
	public BeneficiaryApi Beneficiaries(int entityId) => new(client, entityId);

	/// Gets a new API client for the payment files of the entity with the specified identifier.
	/// <param name="entityId">The entity identifier.</param>
	/// <returns>The API client for the payment files of the specified entity.</returns>
	/// <exception cref="NotImplementedException">This API is not implemented.</exception>
	public object PaymentFiles(int entityId) => throw new NotImplementedException();
}
