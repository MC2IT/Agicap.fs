namespace Mc2it.Agicap.Organizations

open Mc2it.Agicap
open System
open System.Net.Http

/// Manages the organizations.
type OrganizationApi(client: Client) =

  /// The relative URI of the API endpoint.
  let requestUri = "organizations/v1"

  /// Gets a new API client for the entities of the organization with the specified identifier.
  member _.Entities(organizationId: Guid) = EntityApi(client, organizationId)

  /// Fetches the organization list.
  member _.ReadAllAsync(?pageNumber: int, ?pageSize: int): Async<Result<PaginatedList<Organization>, HttpRequestException>> = async {
    let queryString = dict ["pageNumber", pageNumber |> Option.map string; "pageSize", pageSize |> Option.map string]
    return! client.AsyncGet<PaginatedList<Organization>>(requestUri, queryString)
  }

  /// Fetches the organization list.
  member this.ReadAll(?pageNumber: int, ?pageSize: int): Result<PaginatedList<Organization>, HttpRequestException> =
    this.ReadAllAsync(?pageNumber = pageNumber, ?pageSize = pageSize) |> Async.RunSynchronouslyImmediate

/// Provides extension members the `Client` class.
[<AutoOpen>]
module OrganizationApi =
  type Client with

    /// Provides access to the organizations.
    member this.Organizations = OrganizationApi this
