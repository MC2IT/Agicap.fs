namespace Mc2it.Agicap.Organizations

open Mc2it.Agicap
open System

/// Manages the entities of the organization with the specified identifier.
type EntityApi(client: Client, organizationId: Guid) =

  /// The relative URI of the API endpoint.
  let requestUri = $"organizations/v1/{organizationId}/entities"

  /// Fetches the entity list.
  member _.ReadAllAsync(?pageNumber: int, ?pageSize: int): Async<HttpResult<PaginatedList<Entity>>> = async {
    let queryString = dict ["pageNumber", pageNumber |> Option.map string; "pageSize", pageSize |> Option.map string]
    return! client.AsyncGet<PaginatedList<Entity>>(requestUri, queryString)
  }

  /// Fetches the entity list.
  member this.ReadAll(?pageNumber: int, ?pageSize: int): HttpResult<PaginatedList<Entity>> =
    this.ReadAllAsync(?pageNumber = pageNumber, ?pageSize = pageSize) |> Async.RunSynchronouslyImmediate
