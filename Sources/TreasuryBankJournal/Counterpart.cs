namespace Mc2it.Agicap.TreasuryBankJournal

open System.Globalization
open System.Text.Json.Serialization

/// Represents a counterpart in an Agicap treasury bank journal.
type Counterpart {

  /// An optional ERP-specific external identifier for the bank accounting account.
  public string? AccountingAccountExternalId { get; set; }

  /// The accounting account number.
  public string AccountingAccountNumber { get; set; } = "";

  /// The accounting account type.
  public CounterpartAccountingAccountType AccountingAccountType { get; set; } = CounterpartAccountingAccountType.OTHER;

  /// The accounting currency ISO code.
  public string? AccountingCurrency { get; set; }

  /// The list of analytical codes of the counterpart.
  public Dictionary<string, string> AnalyticalCodes { get; set; } = [];

  /// The credit value in accounting currency.
  public decimal? CreditInAccountingCurrency { get; set; }

  /// The credit value in original currency.
  public decimal? CreditInOriginalCurrency { get; set; }

  /// Additional fields coming from the reconciled expected used to initialize the counterpart.
  public List<CustomField>? CustomFields { get; set; }

  /// The debit value in accounting currency.
  public decimal? DebitInAccountingCurrency { get; set; }

  /// The debit value in original currency.
  public decimal? DebitInOriginalCurrency { get; set; }

  /// Information about the associated document.
  public Document? Document { get; set; }

  /// The exchange rate applied between the original currency amount and the accounting currency amount.
  public double? ExchangeRate { get; set; }

  /// The journal code.
  public string? JournalCode { get; set; }

  /// A reference to a previously exported journal entry linked to this counterpart.
  public LinkedEntry? LinkedExportedEntry { get; set; }

  /// The counterpart name.
  public string Name { get; set; } = "";

  /// The original currency ISO code.
  public string OriginalCurrency { get; set; } = RegionInfo.CurrentRegion.ISOCurrencySymbol;

  /// The tax key for VAT accounting account.
  public string? TaxKey { get; set; }

  /// The third-party code.
  public string? ThirdPartyCode { get; set; }

  /// An optional ERP-specific external identifier for the third-party.
  public string? ThirdPartyExternalId { get; set; }

  /// The third-party name.
  public string? ThirdPartyName { get; set; }
}

///	The accounting account type.
[JsonConverter(typeof(JsonStringEnumConverter<CounterpartAccountingAccountType>))]
public enum CounterpartAccountingAccountType {
  BANK,
  CLIENT,
  EXPENSE,
  OTHER,
  PRODUCT,
  SUPPLIER,
  VAT
}
