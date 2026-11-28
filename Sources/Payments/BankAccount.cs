namespace Mc2it.Agicap.Payments

open System
open System.Text.Json.Serialization

/// Represents the bank account of a beneficiary.
type BankAccount =
  {
    /// The name of the bank where the bank account is located.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    public string? BankName { get; set; }

    /// The bank identifier code (BIC) of the bank where the bank account is located.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    public string? Bic { get; set; }

    /// The ISO 3166 alpha-2 code of the country where the bank account is located.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    public string? Country { get; set; }

    /// The bank account number (IBAN/BBAN/Other).
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    public string? Identifier { get; set; }

    /// Value indicating whether this bank account is empty.
    [<JsonIgnore>]
    member this.IsEmpty: bool =
      String.IsNullOrWhiteSpace this.BankName) &&
      String.IsNullOrWhiteSpace this.Bic) &&
      String.IsNullOrWhiteSpace this.Country) &&
      String.IsNullOrWhiteSpace this.Identifier) &&
      String.IsNullOrWhiteSpace this.IntermediaryBankBic) &&
      String.IsNullOrWhiteSpace this.LocalClearingCode);

    /// The bank identifier code (BIC) of the intermediary bank processing the payments.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    public string? IntermediaryBankBic { get; set; }

    /// The local identifier of the bank.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    public string? LocalClearingCode { get; set; }
  }
