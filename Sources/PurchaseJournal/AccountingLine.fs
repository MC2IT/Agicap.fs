namespace Mc2it.Agicap.PurchaseJournal

open System
open System.Collections.Generic
open System.Globalization
open System.Text.Json.Serialization

/// Defines the account type of an accounting line
type AccountingLineAccountType =
  | [<JsonPropertyNameAttribute "ExpenseAccount">] ExpenseAccount
  | [<JsonPropertyNameAttribute "SupplierAccount">] SupplierAccount
  | [<JsonPropertyNameAttribute "VatAccount">] VatAccount

/// Represents an accounting line of a purchase journal.
type AccountingLine =
  {
    /// The accounting currency
    AccountingCurrency: string

    /// The number of the account posted.
    AccountNumber: string

    /// The type of bookkeeping account.
    AccountType: AccountingLineAccountType

    /// The analytical codes which are related to the cost bearer.
    AdditionalAnalyticalCodes: Dictionary<string, string>

    /// The analytical codes linked to the expense account.
    AnalyticalCodes: Dictionary<string, string>

    /// The conversion rate applied to the amounts.
    ConversionRate: double

    /// The amount applied to the converted credit column.
    ConvertedCreditAmount: decimal

    /// The amount applied to the converted debit column.
    ConvertedDebitAmount: decimal

    /// The amount applied to the credit column.
    Credit: decimal

    /// The currency of the document provided.
    Currency: string

    /// The amount applied to the debit column.
    Debit: decimal

    /// The identifier of the line item for invoice accounting purchase typology.
    /// `null` for lines of type `AccountingLineAccountType.SupplierAccount`.
    LineItemId: Guid option

    /// The tax key of VAT account if the `AccountType` is `AccountingLineAccountType.VatAccount`.
    TaxKey: string option

    /// The label for the supplier account.
    ThirdPartyAccount: string option

    /// The string "G" for "General".
    Type: string

    /// The name of the VAT account (or of the reverse charge for reverse-charge entries).
    /// `null` for lines of type `AccountingLineAccountType.SupplierAccount`.
    VatAccountName: string option
  }

  /// Creates a new instance with default values.
  static member Default = {
    AccountingCurrency = RegionInfo.CurrentRegion.ISOCurrencySymbol
    AccountNumber = ""
    AccountType = ExpenseAccount
    AdditionalAnalyticalCodes = Dictionary<string, string>()
    AnalyticalCodes = Dictionary<string, string>()
    ConversionRate = 0.0
    ConvertedCreditAmount = 0m
    ConvertedDebitAmount = 0m
    Credit = 0m
    Currency = RegionInfo.CurrentRegion.ISOCurrencySymbol
    Debit = 0m
    LineItemId = None
    TaxKey = None
    ThirdPartyAccount = None
    Type = "G"
    VatAccountName = None
  }
