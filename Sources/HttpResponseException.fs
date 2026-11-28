namespace Mc2it.Agicap

open System.Net.Http

/// An exception to enable returning an HTTP error response.
type HttpResponseException(message: string, response: HttpResponseMessage, ?problemDetails: ProblemDetails) =
  inherit HttpRequestException(message, inner = null, statusCode = response.StatusCode)

  /// Additional details about the error that caused this exception.
  member _.ProblemDetails: ProblemDetails option = problemDetails

  /// The response from the HTTP server.
  member _.Response: HttpResponseMessage = response
