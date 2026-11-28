namespace Mc2it.Agicap.ChartOfAccounts

open System.Text.Json.Serialization

/// Defines the type of an accounting account.
type AccountingAccountType =
  | [<JsonPropertyNameAttribute "Bank">] Bank
  | [<JsonPropertyNameAttribute "Client">] Client
  | [<JsonPropertyNameAttribute "Expense">] Expense
  | [<JsonPropertyNameAttribute "Other">] Other
  | [<JsonPropertyNameAttribute "Product">] Product
  | [<JsonPropertyNameAttribute "Supplier">] Supplier
  | [<JsonPropertyNameAttribute "Vat">] Vat

/// Represents an accounting account.
type AccountingAccount =
  {
    /// The accounting account name.
    AccountingAccountName: string

    /// The accounting account number.
    AccountingAccountNumber: string

    /// The accounting account type.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    AccountingAccountType: AccountingAccountType option

    /// An optional ERP-specific external identifier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    ExternalId: string option

    /// The tax key.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    TaxKey: string option

    /// The VAT rate.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    VatRate: double option
  }

  /// Creates a new instance with default values.
  static member Default = {
    AccountingAccountName = ""
    AccountingAccountNumber = ""
    AccountingAccountType = None
    ExternalId = None
    TaxKey = None
    VatRate = None
  }
