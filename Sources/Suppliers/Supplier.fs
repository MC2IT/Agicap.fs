namespace Mc2it.Agicap.Suppliers

open System
open System.Text.Json.Serialization

/// Represents a supplier.
type Supplier =
  {
    /// The contacts of this supplier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Contacts: Contact list

    /// The date and time at which the supplier was created in Agicap.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)>]
    CreatedAt: DateTime option

    /// The identifier of the supplier in the ERP software.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    ErpId: string option

    /// The supplier identifier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)>]
    Id: Guid

    /// The ISO 639-1 code of the supplier preferred language.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Language: string option

    /// The legal address of this supplier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    LegalAddress: LegalAddress option

    /// The legal registration identifier (e.g. LEI, SIRET, company number...).
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    LegalCompanyId: string option

    /// The legal name of this supplier, when it differs from the display name.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    LegalName: string option

    /// The display name.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Name: string option

    /// The primary contact of this supplier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    PrimaryContact: Contact option

    /// The lifecycle status of this supplier, as pushed by the ERP software.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Status: string option

    /// The tags associated with this supplier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Tags: string list option

    /// The third-party accounting code of this supplier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    ThirdPartyCode: string option

    /// The date and time at which the supplier was updated in Agicap.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)>]
    UpdatedAt: DateTime option

    /// The VAT code of this supplier.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    VatCode: string option
  }

  /// Creates a new instance with default values.
  static member Default = {
    Contacts = []
    CreatedAt = None
    ErpId = None
    Id = Guid.Empty
    Language = None
    LegalAddress = None
    LegalCompanyId = None
    LegalName = None
    Name = None
    PrimaryContact = None
    Status = None
    Tags = None
    ThirdPartyCode = None
    UpdatedAt = None
    VatCode = None
  }
