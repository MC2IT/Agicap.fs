namespace Mc2it.Agicap.Payments

open System
open System.Text.Json.Serialization

/// The postal address of a beneficiary.
type PostalAddress =
  {
    /// The name of the city.
    City: string

    /// The ISO 3166 alpha-2 code of the country in which the beneficiary is located.
    Country: string

    /// The address number.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Number: string option

    /// The state in which the beneficiary is located.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    State: string option

    /// The street name.
    StreetName: string

    /// The postal code of the beneficiary location.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    ZipCode: string option
  }

  /// Value indicating whether this postal address is empty.
  [<JsonIgnore>]
  member this.IsEmpty: bool =
    String.IsNullOrWhiteSpace this.City &&
    String.IsNullOrWhiteSpace this.Country &&
    String.IsNullOrWhiteSpace (this.Number |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.State |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace this.StreetName &&
    String.IsNullOrWhiteSpace (this.ZipCode |> Option.defaultValue "")

  /// Creates a new instance with default values.
  static member Default = {
    City = ""
    Country = ""
    Number = None
    State = None
    StreetName = ""
    ZipCode = None
  }
