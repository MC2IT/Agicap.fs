namespace Mc2it.Agicap

// open Mc2it.Agicap.Authentication
open System

/// Provides common objects for the API tests.
module Fixtures =

  /// The identifier of the test entity.
  let EntityId =
    match Environment.GetEnvironmentVariable "AGICAP_ENTITY" with
    | Null -> 0
    | NonNull value -> int value

  /// The identifier of the test organization.
  let OrganizationId =
    match Environment.GetEnvironmentVariable "AGICAP_ORGANIZATION" with
    | Null -> Guid.Empty
    | NonNull value -> Guid.Parse value

  /// Creates a new API client for testing.
  // public static Client CreateClient() => new(
  //   Environment.GetEnvironmentVariable("AGICAP_CLIENT_ID") ?? "FooBar",
  //   Environment.GetEnvironmentVariable("AGICAP_CLIENT_SECRET") ?? "BazQux"
  // ) { DefaultScopes = [.. Scopes.All] }
