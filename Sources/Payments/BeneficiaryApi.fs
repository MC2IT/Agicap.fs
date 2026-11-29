namespace Mc2it.Agicap.Payments

open Mc2it.Agicap
open System

/// Manages the beneficiaries of the entity with the specified identifier.
type BeneficiaryApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"payments/v2/entities/{entityId}/Beneficiaries"

  /// The API client for the beneficiary synchronization.
  member _.Synchronization = BeneficiarySynchronizationApi(client, entityId)

  /// Creates a new beneficiary.
  /// Returns the identifier of the newly created beneficiary.
  member _.AsyncCreate(beneficiary: Beneficiary): Async<HttpResult<Guid>> = async {
    let! beneficiaryId =
      client.AsyncPost(requestUri, beneficiary)
      |> client.AsyncReadContent<string>
      |> Async.map (fun result -> result |> Result.map Guid.Parse)

    beneficiaryId |> Result.iter (fun guid -> beneficiary.Id <- guid)
    return beneficiaryId
  }

  /// Creates a new beneficiary.
  /// Returns the identifier of the newly created beneficiary.
  member this.Create(beneficiary: Beneficiary): HttpResult<Guid> =
    this.AsyncCreate beneficiary |> Async.RunSynchronouslyImmediate

  /// Deletes the beneficiary with the specified identifier.
  member _.AsyncDelete(beneficiaryId: Guid): Async<HttpResult<_>> = async {
    return! client.AsyncDelete $"{requestUri}/{beneficiaryId}"
  }

  /// Deletes the beneficiary with the specified identifier.
  member this.Delete(beneficiaryId: Guid): HttpResult<_> =
    this.AsyncDelete beneficiaryId |> Async.RunSynchronouslyImmediate

  /// Deletes the specified beneficiary.
  member this.AsyncDelete(beneficiary: Beneficiary): Async<HttpResult<_>> = async {
    return! this.AsyncDelete beneficiary.Id
  }

  /// Deletes the specified beneficiary.
  member this.Delete(beneficiary: Beneficiary): HttpResult<_> =
    this.AsyncDelete beneficiary.Id |> Async.RunSynchronouslyImmediate

  /// Deletes all beneficiaries.
  member _.AsyncDeleteAll(): Async<HttpResult<_>> = async {
    return! client.AsyncDelete requestUri
  }

  /// Deletes all beneficiaries.
  member this.DeleteAll(): HttpResult<_> =
    this.AsyncDeleteAll() |> Async.RunSynchronouslyImmediate

  /// Fetches the list of all beneficiaries.
  member _.AsyncReadAll(): Async<HttpResult<Beneficiary list>> = async {
    return! client.AsyncGet<Beneficiary list> requestUri
  }

  /// Fetches the list of all beneficiaries.
  member this.ReadAll(): HttpResult<Beneficiary list> =
    this.AsyncReadAll() |> Async.RunSynchronouslyImmediate

  /// Updates the specified beneficiary.
  member _.AsyncUpdate(beneficiary: Beneficiary): Async<HttpResult<_>> = async {
    return! client.AsyncPut($"{requestUri}/{beneficiary.Id}", beneficiary)
  }

  /// Updates the specified beneficiary.
  member this.Update(beneficiary: Beneficiary): HttpResult<_> =
    this.AsyncUpdate beneficiary |> Async.RunSynchronouslyImmediate
