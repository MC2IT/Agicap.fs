namespace Mc2it.Agicap

open System.Net.Http

/// An exception to enable returning an HTTP error response.
exception HttpResponseException of
  message: string
  * response: HttpResponseMessage
  * problemDetails: ProblemDetails option
