namespace Mc2it.Agicap.Payments

open System.Text.Json.Serialization

/// Represents a beneficiary from a synchronization request.
type SynchronizedBeneficiary() =
  let mutable postalAddress = None

  /// The bank account number (IBAN/BBAN/Other).
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val AccountNumber: string option = None with get, set

  /// The bank account of the beneficiary.
  [<JsonIgnore>]
  member this.BankAccount
    with get() =
      let bankAccount = {
        BankName = this.BankName; Country = this.BankCountry;
        Bic = this.BankIdentifier; Identifier = this.AccountNumber;
        IntermediaryBankBic = this.IntermediaryBankBic; LocalClearingCode = this.LocalClearingCode }
      if bankAccount.IsEmpty then None else Some bankAccount

    and set(value: BankAccount option) =
      match value with
      | None -> this.ResetBankAccount()
      | Some bankAccount when bankAccount.IsEmpty -> this.ResetBankAccount()
      | Some bankAccount ->
        this.AccountNumber <- bankAccount.Identifier
        this.BankCountry <- bankAccount.Country
        this.BankIdentifier <- bankAccount.Bic
        this.BankName <- bankAccount.BankName
        this.IntermediaryBankBic <- bankAccount.IntermediaryBankBic
        this.LocalClearingCode <- bankAccount.LocalClearingCode

  /// The ISO 3166 alpha-2 code of the country where the bank account is located.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val BankCountry: string option = None with get, set

  /// The bank identifier code (BIC) of the bank where the bank account is located.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val BankIdentifier: string option = None with get, set

  /// The name of the bank where the bank account is located.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val BankName: string option = None with get, set

  /// The legal registration identifier (e.g. LEI, SIRET, company number...).
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val CompanyLegalId: string option = None with get, set

  /// The identifier of the beneficiary in the ERP software.
  member val ErpId = "" with get, set

  /// The bank identifier code (BIC) of the intermediary bank processing the payments.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val IntermediaryBankBic: string option = None with get, set

  /// The local identifier of the bank.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val LocalClearingCode: string option = None with get, set

  /// The name of the beneficiary.
  member val Name = "" with get, set

  /// The postal address of the beneficiary.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member _.PostalAddress
    with get() = postalAddress
    and set(value: PostalAddress option) = postalAddress <- value |> Option.filter (fun record -> not record.IsEmpty)

  /// The ERP identifiers of the suppliers to associate with this beneficiary.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  member val SupplierErpIds: string list option = None with get, set

  /// Resets the bank account properties.
  member private this.ResetBankAccount() =
    this.AccountNumber <- None
    this.BankCountry <- None
    this.BankIdentifier <- None
    this.BankName <- None
    this.IntermediaryBankBic <- None
    this.LocalClearingCode <- None

// Contains operations for working with synchronized beneficiaries.
module SynchronizedBeneficiary =

  /// Creates a new synchronized beneficiary from the specified `Beneficiary`.
  let ofBeneficiary (erpId: string) (beneficiary: Beneficiary): SynchronizedBeneficiary =
    SynchronizedBeneficiary(
      BankAccount = beneficiary.BankAccount,
      CompanyLegalId = beneficiary.CompanyLegalIdentifier,
      ErpId = erpId,
      Name = beneficiary.Name,
      PostalAddress = beneficiary.PostalAddress)
