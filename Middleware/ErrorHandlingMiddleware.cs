using System.Net; // Provides HTTP status code definitions
using System.Text.Json; // Provides JSON serialization features
using Microsoft.AspNetCore.Http; // Provides HTTP abstractions
using Microsoft.Extensions.Logging; // Provides logging abstractions

namespace UserManagementAPI.Middleware // Declares the namespace for middleware components
{
    /// <summary>
    /// Middleware to handle exceptions and produce standardized error responses.
    /// </summary>
    public class ErrorHandlingMiddleware // Defines middleware responsible for centralized error handling
    {
        private readonly RequestDelegate _next; // Reference to the next middleware in the pipeline
        private readonly ILogger<ErrorHandlingMiddleware> _logger; // Logger instance used to log exceptions

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger) // Constructor to inject next middleware and logger
        {
            _next = next; // Assigns the next middleware delegate
            _logger = logger; // Assigns the logger instance
        } // Ends the constructor

        public async Task InvokeAsync(HttpContext context) // Method executed for each HTTP request
        {
            try // Attempts to execute the next middleware
            {
                await _next(context); // Invokes the next middleware in the pipeline
            } // Ends the try block
            catch (Exception ex) // Catches any unhandled exceptions thrown downstream
            {
                _logger.LogError(ex, "An unhandled exception occurred."); // Logs the exception with an error message
                await HandleExceptionAsync(context, ex); // Handles the exception and generates a standardized error response
            } // Ends the catch block
        } // Ends the InvokeAsync method

        private static Task HandleExceptionAsync(HttpContext context, Exception exception) // Handles an exception by writing a JSON error response
        {
            var statusCode = (int)HttpStatusCode.InternalServerError; // Uses HTTP 500 as the default status code for unhandled exceptions

            var problemDetails = new // Creates an anonymous object representing standardized error details
            {
                type = "https://httpstatuses.io/500", // A URI reference that identifies the error type
                title = "An unexpected error occurred.", // A short, human-readable title for the error
                status = statusCode, // The HTTP status code of the response
                detail = exception.Message, // Detailed error message from the exception
                traceId = context.TraceIdentifier // Unique trace identifier for correlating logs and errors
            }; // Ends the anonymous object initialization

            var result = JsonSerializer.Serialize(problemDetails); // Serializes the problem details object to a JSON string
            context.Response.ContentType = "application/json"; // Sets the response content type to JSON
            context.Response.StatusCode = statusCode; // Sets the HTTP status code on the response

            return context.Response.WriteAsync(result); // Writes the JSON error to the response body and returns the task
        } // Ends the HandleExceptionAsync method
    } // Ends the ErrorHandlingMiddleware class

    public static class ErrorHandlingMiddlewareExtensions // Defines extension methods for registering the error handling middleware
    {
        public static IApplicationBuilder UseGlobalErrorHandling(this IApplicationBuilder builder) // Extension method to add the error handling middleware
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>(); // Registers ErrorHandlingMiddleware in the application pipeline
        } // Ends the extension method
    } // Ends the ErrorHandlingMiddlewareExtensions class
} // Ends the namespace declaration
