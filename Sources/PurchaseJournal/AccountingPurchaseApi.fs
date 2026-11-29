namespace Mc2it.Agicap.PurchaseJournal
// fsharplint:disable MaxCharactersOnLine

open Mc2it.Agicap
open System
open System.Globalization

/// Manages the accounting purchases of the purchase journal.
type AccountingPurchaseApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"purchase-journal/v1/entities/{entityId}/accounting-purchases"

  /// Notifies Agicap that the specified purchase journal entries were not correctly imported in the client accounting system.
  member _.AsyncMarkAsNotImported(entriesNotImported: NotImportedEntry seq): Async<HttpResult<_>> = async {
    return! client.AsyncPost($"{requestUri}/exported/mark-as-not-imported", {| EntriesNotImported = entriesNotImported |})
  }

  /// Notifies Agicap that the specified purchase journal entries were not correctly imported in the client accounting system.
  member this.MarkAsNotImported(entriesNotImported: NotImportedEntry seq): HttpResult<_> =
    this.AsyncMarkAsNotImported entriesNotImported |> Async.RunSynchronouslyImmediate

  /// Fetches the entries of the purchase journal.
  member _.AsyncReadAll(?lastSynchronizationDate: DateTime, ?pageNumber: int, ?pageSize: int, ?enrichment: string): Async<HttpResult<PaginatedList<PurchaseJournalEntry>>> = async {
    return! client.AsyncGet<PaginatedList<PurchaseJournalEntry>>(requestUri, dict [
      "Include", enrichment
      "LastSynchronizationDate", lastSynchronizationDate |> Option.map _.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
      "PageNumber", pageNumber |> Option.map string
      "PageSize", pageSize |> Option.map string
    ])
  }

  /// Fetches the entries of the purchase journal.
  member this.ReadAll(?lastSynchronizationDate: DateTime, ?pageNumber: int, ?pageSize: int, ?enrichment: string): HttpResult<PaginatedList<PurchaseJournalEntry>> =
    this.AsyncReadAll(?lastSynchronizationDate = lastSynchronizationDate, ?pageNumber = pageNumber, ?pageSize = pageSize, ?enrichment = enrichment) |> Async.RunSynchronouslyImmediate
