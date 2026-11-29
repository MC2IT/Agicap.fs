namespace Mc2it.Agicap.Payments

open Mc2it.Agicap
open System

/// Manages the payments.
type PaymentApi(client: Client) =

  /// Gets a new API client for the beneficiaries of the entity with the specified identifier.
  member _.Beneficiaries(entityId: int) = BeneficiaryApi(client, entityId)

  /// Gets a new API client for the payment files of the entity with the specified identifier.
  member _.PaymentFiles(_: int): obj = raise (NotImplementedException())

/// Provides extension members the `Client` class.
[<AutoOpen>]
module PaymentApi =
  type Client with

    /// Provides access to the payments.
    member this.Payments = PaymentApi this
