namespace Mc2it.Agicap.Payments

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
    public bool IsEmpty =>
      string.IsNullOrWhiteSpace(BankName) &&
      string.IsNullOrWhiteSpace(Bic) &&
      string.IsNullOrWhiteSpace(Country) &&
      string.IsNullOrWhiteSpace(Identifier) &&
      string.IsNullOrWhiteSpace(IntermediaryBankBic) &&
      string.IsNullOrWhiteSpace(LocalClearingCode);

    /// The bank identifier code (BIC) of the intermediary bank processing the payments.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    public string? IntermediaryBankBic { get; set; }

    /// The local identifier of the bank.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    public string? LocalClearingCode { get; set; }
  }
