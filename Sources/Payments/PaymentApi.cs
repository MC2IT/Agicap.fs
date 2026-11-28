namespace Mc2it.Agicap.Payments

/// Manages the payments.
type PaymentApi(client: Client) =

  /// Gets a new API client for the beneficiaries of the entity with the specified identifier.
  public BeneficiaryApi Beneficiaries(int entityId) => new(client, entityId)

  /// Gets a new API client for the payment files of the entity with the specified identifier.
  public object PaymentFiles(int entityId) => raise (NotImplementedException()
