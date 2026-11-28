namespace Mc2it.Agicap.Payments

open System
open System.Text.Json.Serialization

/// Represents the bank account of a beneficiary.
type BankAccount =
  {
    /// The name of the bank where the bank account is located.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    BankName: string option

    /// The bank identifier code (BIC) of the bank where the bank account is located.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Bic: string option

    /// The ISO 3166 alpha-2 code of the country where the bank account is located.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Country: string option

    /// The bank account number (IBAN/BBAN/Other).
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Identifier: string option

    /// The bank identifier code (BIC) of the intermediary bank processing the payments.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    IntermediaryBankBic: string option

    /// The local identifier of the bank.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    LocalClearingCode: string option
  }

  /// Value indicating whether this bank account is empty.
  [<JsonIgnore>]
  member this.IsEmpty: bool =
    String.IsNullOrWhiteSpace (this.BankName |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.Bic |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.Country |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.Identifier |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.IntermediaryBankBic |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.LocalClearingCode |> Option.defaultValue "")

  /// Creates a new instance with default values.
  static member Default = {
    BankName = None
    Bic = None
    Country = None
    Identifier = None
    IntermediaryBankBic = None
    LocalClearingCode = None
  }
