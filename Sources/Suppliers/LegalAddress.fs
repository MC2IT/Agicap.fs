namespace Mc2it.Agicap.Suppliers

open System
open System.Text.Json.Serialization

/// The legal address of a supplier.
type LegalAddress =
  {
    /// The name of the city.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    City: string option

    /// The ISO 3166 alpha-2 code of the country in which the supplier is located.
    Country: string

    /// The address number.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Number: string option

    /// The postal code of the supplier location.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    PostalCode: string option

    /// The state in which the supplier is located.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    State: string option

    /// The street name.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    StreetName: string option
  }

  /// Value indicating whether this legal address is empty.
  [<JsonIgnore>]
  member this.IsEmpty: bool =
    String.IsNullOrWhiteSpace (this.City |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace this.Country &&
    String.IsNullOrWhiteSpace (this.Number |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.PostalCode |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.State |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.StreetName |> Option.defaultValue "");

  /// Creates a new instance with default values.
  static member Default = {
    City = None
    Country = ""
    Number = None
    PostalCode = None
    State = None
    StreetName = None
  }
