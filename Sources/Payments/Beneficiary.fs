namespace Mc2it.Agicap.Payments

open System
open System.Text.Json.Serialization

/// Defines the uncertainty status of a beneficiary.
type UncertaintyStatus =
  | [<JsonPropertyNameAttribute "Irrelevant">] Irrelevant
  | [<JsonPropertyNameAttribute "NotUncertain">] NotUncertain
  | [<JsonPropertyNameAttribute "Uncertain">] Uncertain

/// Defines the validation status of a beneficiary.
type ValidationStatus =
  | [<JsonPropertyNameAttribute "PendingValidation">] PendingValidation
  | [<JsonPropertyNameAttribute "Validated">] Validated

/// Represents a beneficiary.
type Beneficiary() =
  let mutable bankAccount = None
  let mutable postalAddress = None

  /// The bank account of the beneficiary.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member _.BankAccount
    with get() = bankAccount
    and set(value: BankAccount option) = bankAccount <- value |> Option.filter (fun record -> not record.IsEmpty)

  /// The legal registration identifier (e.g. LEI, SIRET, company number...).
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val CompanyLegalIdentifier: string option = None with get, set

  /// The beneficiary identifier.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)>]
  member val Id = Guid.Empty with get, set

  /// The name of the beneficiary.
  member val Name = "" with get, set

  /// The postal address of the beneficiary.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member _.PostalAddress
    with get() = postalAddress
    and set(value: PostalAddress option) = postalAddress <- value |> Option.filter (fun record -> not record.IsEmpty)

  /// The uncertainty status.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val UncertaintyStatus: UncertaintyStatus option = None with get, set

  /// The validation status.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val ValidationStatus: ValidationStatus option = None with get, set
