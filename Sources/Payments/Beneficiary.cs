namespace Mc2it.Agicap.Payments

open System.Text.Json.Serialization

/// Represents a beneficiary.
type Beneficiary {

  /// The bank account of the beneficiary.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public BankAccount? BankAccount { get; set => field = value is null || value.IsEmpty ? null : value; }

  /// The legal registration identifier (e.g. LEI, SIRET, company number...).
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public string? CompanyLegalIdentifier { get; set; }

  /// The beneficiary identifier.
  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
  public Guid Id { get; set; }

  /// The name of the beneficiary.
  public string Name { get; set; } = "";

  /// The postal address of the beneficiary.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public PostalAddress? PostalAddress { get; set => field = value is null || value.IsEmpty ? null : value; }

  /// The uncertainty status.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public UncertaintyStatus? UncertaintyStatus { get; set; }

  /// The validation status.
  [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
  public ValidationStatus? ValidationStatus { get; set; }
}

/// Defines the uncertainty status of a beneficiary.
[JsonConverter(typeof(JsonStringEnumConverter<UncertaintyStatus>))]
public enum UncertaintyStatus {
  Irrelevant
  NotUncertain
  Uncertain
}

/// Defines the validation status of a beneficiary.
[JsonConverter(typeof(JsonStringEnumConverter<ValidationStatus>))]
public enum ValidationStatus {
  PendingValidation
  Validated
}
