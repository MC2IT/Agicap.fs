namespace Mc2it.Agicap.Suppliers

open System
open System.Text.Json.Serialization

/// A contact at a supplier.
type Contact =
  {
    /// The mail address.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Email: string option

    /// The full name.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Name: string option

    /// The phone number.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Phone: string option

    /// The role within the supplier organization.
    [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
    Role: string option
  }

  /// Value indicating whether this contact is empty.
  [<JsonIgnore>]
  member this.IsEmpty: bool =
    String.IsNullOrWhiteSpace (this.Email |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.Name |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.Phone |> Option.defaultValue "") &&
    String.IsNullOrWhiteSpace (this.Role |> Option.defaultValue "")

  /// Creates a new instance with default values.
  static member Default = {
    Email = None
    Name = None
    Phone = None
    Role = None
  }
