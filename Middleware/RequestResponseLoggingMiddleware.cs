using System.Text; // Provides support for text encoding and StringBuilder
using Microsoft.AspNetCore.Http; // Provides types for HTTP context and middleware abstractions
using Microsoft.Extensions.Logging; // Provides logging abstractions

namespace UserManagementAPI.Middleware // Declares the namespace for custom middleware components
{
    /// <summary>
    /// Middleware to log incoming requests and outgoing responses for auditing.
    /// </summary>
    public class RequestResponseLoggingMiddleware // Defines the middleware class responsible for request/response logging
    {
        private readonly RequestDelegate _next; // Holds the reference to the next middleware in the pipeline
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger; // Logger instance for writing log entries

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger) // Constructor to inject the next middleware and logger
        {
            _next = next; // Assigns the next middleware delegate
            _logger = logger; // Assigns the logger instance
        } // Ends the constructor

        public async Task InvokeAsync(HttpContext context) // Core method executed for each HTTP request
        {
            _logger.LogInformation("Incoming request: {method} {path}", context.Request.Method, context.Request.Path); // Logs HTTP method and path of incoming request

            var originalBodyStream = context.Response.Body; // Stores the original response body stream
            using var responseBody = new MemoryStream(); // Creates a temporary memory stream to capture the response
            context.Response.Body = responseBody; // Replaces the response body stream with the temporary memory stream

            try // Begins the try block for executing downstream middleware
            {
                await _next(context); // Invokes the next middleware in the pipeline
            } // Ends the try block
            finally // Ensures response logging and body restoration even if an exception occurs
            {
                context.Response.Body.Seek(0, SeekOrigin.Begin); // Rewinds the response stream to the beginning
                var text = await new StreamReader(context.Response.Body, Encoding.UTF8).ReadToEndAsync(); // Reads the response body as text
                context.Response.Body.Seek(0, SeekOrigin.Begin); // Rewinds the response stream again for further processing

                _logger.LogInformation("Outgoing response: {statusCode} - Body: {body}", context.Response.StatusCode, text); // Logs the HTTP status code and response body

                await responseBody.CopyToAsync(originalBodyStream); // Copies the captured response back to the original response stream
                context.Response.Body = originalBodyStream; // Restores the original response body stream
            } // Ends the finally block
        } // Ends the InvokeAsync method
    } // Ends the RequestResponseLoggingMiddleware class

    public static class RequestResponseLoggingMiddlewareExtensions // Defines extension methods for easier middleware registration
    {
        public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder builder) // Extension method to add the middleware to the pipeline
        {
            return builder.UseMiddleware<RequestResponseLoggingMiddleware>(); // Registers the RequestResponseLoggingMiddleware in the application pipeline
        } // Ends the extension method
    } // Ends the RequestResponseLoggingMiddlewareExtensions class
} // Ends the namespace declaration
