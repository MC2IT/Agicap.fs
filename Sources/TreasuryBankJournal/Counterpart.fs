namespace Mc2it.Agicap.TreasuryBankJournal

open System.Collections.Generic
open System.Globalization
open System.Text.Json.Serialization

///	TODO(Case of... cases!) The accounting account type.
type CounterpartAccountingAccountType =
  | [<JsonPropertyNameAttribute "BANK">] BANK
  | [<JsonPropertyNameAttribute "CLIENT">] CLIENT
  | [<JsonPropertyNameAttribute "EXPENSE">] EXPENSE
  | [<JsonPropertyNameAttribute "OTHER">] OTHER
  | [<JsonPropertyNameAttribute "PRODUCT">] PRODUCT
  | [<JsonPropertyNameAttribute "SUPPLIER">] SUPPLIER
  | [<JsonPropertyNameAttribute "VAT">] VAT

/// Represents a counterpart in an Agicap treasury bank journal.
type Counterpart =
  {
    /// An optional ERP-specific external identifier for the bank accounting account.
    AccountingAccountExternalId: string option

    /// The accounting account number.
    AccountingAccountNumber: string

    /// The accounting account type.
    AccountingAccountType: CounterpartAccountingAccountType

    /// The accounting currency ISO code.
    AccountingCurrency: string option

    /// The list of analytical codes of the counterpart.
    AnalyticalCodes: Dictionary<string, string>

    /// The credit value in accounting currency.
    CreditInAccountingCurrency: decimal option

    /// The credit value in original currency.
    CreditInOriginalCurrency: decimal option

    /// Additional fields coming from the reconciled expected used to initialize the counterpart.
    CustomFields: CustomField list option

    /// The debit value in accounting currency.
    DebitInAccountingCurrency: decimal option

    /// The debit value in original currency.
    DebitInOriginalCurrency: decimal option

    /// Information about the associated document.
    Document: Document option

    /// The exchange rate applied between the original currency amount and the accounting currency amount.
    ExchangeRate: double option

    /// The journal code.
    JournalCode: string option

    /// A reference to a previously exported journal entry linked to this counterpart.
    LinkedExportedEntry: LinkedEntry option

    /// The counterpart name.
    Name: string

    /// The original currency ISO code.
    OriginalCurrency: string

    /// The tax key for VAT accounting account.
    TaxKey: string option

    /// The third-party code.
    ThirdPartyCode: string option

    /// An optional ERP-specific external identifier for the third-party.
    ThirdPartyExternalId: string option

    /// The third-party name.
    ThirdPartyName: string option
  }

  /// Creates a new instance with default values.
  static member Default = {
    AccountingAccountExternalId = None
    AccountingAccountNumber = ""
    AccountingAccountType = OTHER
    AccountingCurrency = None
    AnalyticalCodes = Dictionary<string, string>()
    CreditInAccountingCurrency = None
    CreditInOriginalCurrency = None
    CustomFields = None
    DebitInAccountingCurrency = None
    DebitInOriginalCurrency = None
    Document = None
    ExchangeRate = None
    JournalCode = None
    LinkedExportedEntry = None
    Name = ""
    OriginalCurrency = RegionInfo.CurrentRegion.ISOCurrencySymbol
    TaxKey = None
    ThirdPartyCode = None
    ThirdPartyExternalId = None
    ThirdPartyName = None
  }
