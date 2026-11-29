namespace Mc2it.Agicap.TreasuryBankJournal

open Mc2it.Agicap
open System
open System.Globalization
open System.Net
open System.Net.Http.Json

/// Manages the exports of the treasury bank journal.
type ExportApi(client: Client, entityId: int) =

  /// The relative URI of the API endpoint.
  let requestUri = $"treasury-bank-journal/v1/entities/{entityId}"

  /// Exports all bank journal entries ready to be exported and assigns the specified identifier to the export.
  /// Returns the entries ready to be exported, or `None` if there are no entries.
  member _.AsyncCreate(?exportId: Guid, ?currentExportCounts: BankJournalExportCounts): Async<HttpResult<BankJournalExport option>> = async {
    let exportId = defaultArg exportId (Guid.CreateVersion7())
    let body: objnull = match currentExportCounts with None -> null | Some record -> {| CurrentExportCounts = record |}
    match! client.AsyncPost($"{requestUri}/exports/{exportId}", body) with
    | Error ex -> return Error ex
    | Ok disposable ->
      use response = disposable
      if response.StatusCode = HttpStatusCode.NoContent then
        return Ok None
      else
        let! cancellationToken = Async.CancellationToken
        let! content = response.Content.ReadFromJsonAsync<BankJournalExport> cancellationToken |> Async.Await
        return Ok (Some (nonNull content))
  }

  /// Exports all bank journal entries ready to be exported and assigns the specified identifier to the export.
  /// Returns the entries ready to be exported, or `None` if there are no entries.
  member this.Create(?exportId: Guid, ?currentExportCounts: BankJournalExportCounts): HttpResult<BankJournalExport option> =
    this.AsyncCreate(?exportId = exportId, ?currentExportCounts = currentExportCounts) |> Async.RunSynchronouslyImmediate

  /// Notifies Agicap that the specified bank journal entries were successfully imported in the client accounting system.
  member _.AsyncMarkAsImported(entriesImported: ImportedEntry seq): Async<HttpResult<_>> = async {
    return! client.AsyncPost($"{requestUri}/exported-bank-journal-entries/mark-as-imported", {| EntriesImported = entriesImported |})
  }

  /// Notifies Agicap that the specified bank journal entries were successfully imported in the client accounting system.
  member this.MarkAsImported(entriesImported: ImportedEntry seq): HttpResult<_> =
    this.AsyncMarkAsImported entriesImported |> Async.RunSynchronouslyImmediate

  /// Notifies Agicap that the specified bank journal entries were successfully imported in the client accounting system.
  member this.AsyncMarkAsImported(entriesImported: Guid seq): Async<HttpResult<_>> =
    this.AsyncMarkAsImported(entriesImported |> Seq.map (fun guid -> { EntryAgicapUniqueId = guid }))

  /// Notifies Agicap that the specified bank journal entries were successfully imported in the client accounting system.
  member this.MarkAsImported(entriesImported: Guid seq): HttpResult<_> =
    this.MarkAsImported(entriesImported |> Seq.map (fun guid -> { EntryAgicapUniqueId = guid }))

  /// Notifies Agicap that the specified bank journal entries were not correctly imported in the client accounting system.
  member _.AsyncMarkAsNotImported(entriesNotImported: NotImportedEntry seq): Async<HttpResult<_>> = async {
    return! client.AsyncPost($"{requestUri}/exported-bank-journal-entries/mark-as-not-imported", {| EntriesNotImported = entriesNotImported |})
  }

  /// Notifies Agicap that the specified bank journal entries were not correctly imported in the client accounting system.
  member this.MarkAsNotImported(entriesNotImported: NotImportedEntry seq): HttpResult<_> =
    this.AsyncMarkAsNotImported entriesNotImported |> Async.RunSynchronouslyImmediate

  /// Fetches the bank journal export with the specified identifier.
  member _.AsyncRead(exportId: Guid): Async<HttpResult<BankJournalExport>> = async {
    return! client.AsyncGet<BankJournalExport> $"{requestUri}/exports/{exportId}"
  }

  /// Fetches the bank journal export with the specified identifier.
  member this.Read(exportId: Guid): HttpResult<BankJournalExport> =
    this.AsyncRead exportId |> Async.RunSynchronouslyImmediate

  /// Fetches a list of short summaries of bank journal entries from previous exports.
  member _.AsyncReadAll(?size: int, ?after: DateTime, ?before: DateTime): Async<HttpResult<CursorPaginatedList<BankJournalExportSummary>>> = async {
    let queryString = dict [
      "after", after |> Option.map _.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
      "before", before |> Option.map _.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
      "size", size |> Option.orElse (Some 100) |> Option.map string
    ]

    return! client.AsyncGet<CursorPaginatedList<BankJournalExportSummary>>($"{requestUri}/exports", queryString)
  }

  /// Fetches a list of short summaries of bank journal entries from previous exports.
  member this.ReadAll(?size: int, ?after: DateTime, ?before: DateTime): HttpResult<CursorPaginatedList<BankJournalExportSummary>> =
    this.AsyncReadAll(?size = size, ?after = after, ?before = before) |> Async.RunSynchronouslyImmediate
