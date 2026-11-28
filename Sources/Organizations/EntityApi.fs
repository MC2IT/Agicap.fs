namespace Mc2it.Agicap.Organizations

open Mc2it.Agicap
open System
open System.Net.Http

/// Manages the entities of the organization with the specified identifier.
type EntityApi(client: Client, organizationId: Guid) =

  /// The relative URI of the API endpoint.
  let requestUri = $"organizations/v1/{organizationId}/entities"

  /// Fetches the entity list.
  member _.ReadAllAsync(?pageNumber: int, ?pageSize: int): Async<Result<PaginatedList<Entity>, HttpRequestException>> = async {
    let queryString = dict ["pageNumber", pageNumber |> Option.map string; "pageSize", pageSize |> Option.map string]
    return! client.AsyncGet<PaginatedList<Entity>>(requestUri, queryString)
  }

  /// Fetches the entity list.
  member this.ReadAll(?pageNumber: int, ?pageSize: int): Result<PaginatedList<Entity>, HttpRequestException> =
    this.ReadAllAsync(?pageNumber = pageNumber, ?pageSize = pageSize) |> Async.RunSynchronouslyImmediate
