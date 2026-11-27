namespace Mc2it.Agicap

open System

/// Identifies a journal entry that was imported in the client accounting system.
type ImportedEntry = {

  /// A unique identifier from Agicap.
  EntryAgicapUniqueId: Guid
}
