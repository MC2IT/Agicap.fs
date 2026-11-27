namespace Mc2it.Agicap.Authentication

/// Provides the list of supported OAuth scopes.
module Scopes =

  /// Authorize to import payment files.
  [<Literal>]
  let ImportPaymentFiles = "public-api:import_payment_files"

  /// Authorize to import payment files with mandatory signed IBANs.
  [<Literal>]
  let ImportPaymentFilesWithSignedBeneficiaries = "public-api:import_payment_files_with_signed_beneficiaries"

  /// Authorize to manage payment beneficiaries.
  [<Literal>]
  let ManagePaymentBeneficiaries = "public-api:manage-payment-beneficiaries"

  /// Authorize to manage suppliers.
  [<Literal>]
  let ManageSuppliers = "public-api:manage-suppliers"

  /// Authorize calls to Agicap API.
  [<Literal>]
  let PublicApi = "agicap:public-api"

  /// The list of all scopes.
  let All: string array = [|
    PublicApi
    ImportPaymentFiles
    ImportPaymentFilesWithSignedBeneficiaries
    ManagePaymentBeneficiaries
    ManageSuppliers
  |]
