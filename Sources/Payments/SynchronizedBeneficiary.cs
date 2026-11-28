namespace Mc2it.Agicap.Payments

open System.Text.Json.Serialization

/// Represents a beneficiary from a synchronization request.
type SynchronizedBeneficiary() {

  /// The bank account number (IBAN/BBAN/Other).
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public string? AccountNumber { get; set; }

  /// The bank account of the beneficiary.
  [<JsonIgnore>]
  public BankAccount? BankAccount {
    get {
      let bankAccount = new BankAccount {
        BankName = BankName, Country = BankCountry,
        Bic = BankIdentifier, Identifier = AccountNumber,
        IntermediaryBankBic = IntermediaryBankBic, LocalClearingCode = LocalClearingCode
      };

      return bankAccount.IsEmpty ? null : bankAccount;
    }
    set {
      if (value is null || value.IsEmpty)
        AccountNumber = BankCountry = BankIdentifier = BankName = IntermediaryBankBic = LocalClearingCode = null;
      else {
        AccountNumber = value.Identifier;
        BankCountry = value.Country;
        BankIdentifier = value.Bic;
        BankName = value.BankName;
        IntermediaryBankBic = value.IntermediaryBankBic;
        LocalClearingCode = value.LocalClearingCode;
      }
    }
  }

  /// The ISO 3166 alpha-2 code of the country where the bank account is located.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public string? BankCountry { get; set; }

  /// The bank identifier code (BIC) of the bank where the bank account is located.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public string? BankIdentifier { get; set; }

  /// The name of the bank where the bank account is located.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public string? BankName { get; set; }

  /// The legal registration identifier (e.g. LEI, SIRET, company number...).
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public string? CompanyLegalId { get; set; }

  /// The identifier of the beneficiary in the ERP software.
  public string ErpId { get; set; } = "";

  /// The bank identifier code (BIC) of the intermediary bank processing the payments.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public string? IntermediaryBankBic { get; set; }

  /// The local identifier of the bank.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public string? LocalClearingCode { get; set; }

  /// The name of the beneficiary.
  public string Name { get; set; } = "";

  /// The postal address of the beneficiary.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public PostalAddress? PostalAddress { get; set => field = value is null || value.IsEmpty ? null : value; }

  /// The ERP identifiers of the suppliers to associate with this beneficiary.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public List<string>? SupplierErpIds { get; set; }

  /// Creates a new synchronized beneficiary from the specified `Beneficiary`.
  /// <param name="erpId">The identifier of the beneficiary in the ERP software.</param>
  /// <param name="beneficiary">The beneficiary providing the properties of the instance to create.</param>
  public SynchronizedBeneficiary(string erpId, Beneficiary beneficiary): this() {
    BankAccount = beneficiary.BankAccount;
    CompanyLegalId = beneficiary.CompanyLegalIdentifier;
    ErpId = erpId;
    Name = beneficiary.Name;
    PostalAddress = beneficiary.PostalAddress;
  }
}
