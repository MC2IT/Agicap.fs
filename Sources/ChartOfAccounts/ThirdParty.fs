namespace Mc2it.Agicap.ChartOfAccounts

open System.Text.Json.Serialization

/// Represents a third-party.
type ThirdParty =
  {
    /// The accounting account number.
    AccountingAccountNumber: string

    /// An optional ERP-specific external identifier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    ExternalId: string option

    /// The code of this third-party.
    ThirdPartyCode: string

    /// The name of this third-party.
    ThirdPartyName: string
  }

  /// Creates a new instance with default values.
  static member Default = {
    AccountingAccountNumber = ""
    ExternalId = None
    ThirdPartyCode = ""
    ThirdPartyName = ""
  }
