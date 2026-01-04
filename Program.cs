using System.IdentityModel.Tokens.Jwt; // Provides classes for creating and handling JWT tokens
using System.Reflection; // Provides APIs to work with assemblies and their metadata
using System.Security.Claims; // Provides types for representing claims-based identities
using System.Text; // Provides text encoding utilities
using Microsoft.AspNetCore.Authentication.JwtBearer; // Provides JWT Bearer authentication handler and options
using Microsoft.AspNetCore.OpenApi; // Provides OpenAPI helpers for minimal APIs, including WithOpenApi
using Microsoft.Extensions.Options; // Provides support for options pattern
using Microsoft.IdentityModel.Tokens; // Provides classes for token validation and signing
//using Microsoft.OpenApi; // Provides OpenAPI model types used to configure Swagger
using Microsoft.OpenApi.Models;
using UserManagementAPI.Data; // Imports the Data namespace to use UserRepository
using UserManagementAPI.Middleware; // Imports custom middleware for logging and error handling
using UserManagementAPI.Models; // Imports the Models namespace to use the User model

// needed nuget packages:  dotnet list package
//dotnet add package Swashbuckle.AspNetCore
//dotnet add package Microsoft.AspNetCore.OpenApi
//dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
//

var builder = WebApplication.CreateBuilder(args); // Creates a WebApplication builder with configuration, logging, and DI container

builder.Services.AddSingleton<UserRepository>(); // Registers UserRepository as a singleton service in the dependency injection container

var jwtKey = "SuperSecretKeyForJwtTokenDemo123!"; // Defines a symmetric key used for signing JWT tokens (demo only)
var jwtIssuer = "UserManagementAPI"; // Defines the token issuer used in JWT validation
var jwtAudience = "UserManagementAPIClients"; // Defines the token audience used in JWT validation

var keyBytes = Encoding.UTF8.GetBytes(jwtKey); // Encodes the JWT signing key into a byte array using UTF-8

builder.Services // Begins configuration of authentication services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // Registers JWT Bearer as the default authentication scheme
    .AddJwtBearer(options => // Configures JWT Bearer authentication options
    {
        options.TokenValidationParameters = new TokenValidationParameters // Defines token validation parameters
        {
            ValidateIssuer = true, // Enables validation of the token issuer
            ValidIssuer = jwtIssuer, // Sets the expected issuer for tokens
            ValidateAudience = true, // Enables validation of the token audience
            ValidAudience = jwtAudience, // Sets the expected audience for tokens
            ValidateIssuerSigningKey = true, // Enables validation of the token signing key
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes), // Sets the symmetric security key used to validate token signatures
            ValidateLifetime = true // Enables validation of token expiration time
        }; // Ends the TokenValidationParameters initialization
    }); // Ends AddJwtBearer configuration

builder.Services.AddAuthorization(); // Adds authorization services for enforcing access rules on endpoints

builder.Services.AddEndpointsApiExplorer(); // Adds support to discover minimal API endpoints for OpenAPI/Swagger
builder.Services.AddSwaggerGen(options => // Adds and configures Swagger generation services
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"; // Builds the XML documentation file name from the assembly name
    var xmlFilePath = Path.Combine(AppContext.BaseDirectory, xmlFilename); // Combines base directory and file name to get the XML path
    options.IncludeXmlComments(xmlFilePath); // Instructs Swagger to include XML comments for better documentation

    var securityScheme = new OpenApiSecurityScheme // Defines a security scheme for JWT Bearer tokens in Swagger
    {
        Name = "Authorization", // Specifies the HTTP header name used to pass the token
        Description = "Enter 'Bearer' followed by a space and your JWT token.", // Provides instructions for using the authorization header
        In = ParameterLocation.Header, // Specifies that the token is passed in the HTTP header
        Type = SecuritySchemeType.Http, // Indicates that this is an HTTP-based security scheme
        Scheme = "bearer", // Uses the Bearer scheme for JWT
        BearerFormat = "JWT" // Indicates that the token format is JWT
    }; // Ends security scheme definition

    options.AddSecurityDefinition("Bearer", securityScheme); // Registers the defined security scheme with Swagger under the key "Bearer"

    var securityRequirement = new OpenApiSecurityRequirement // Creates a security requirement to apply the Bearer scheme globally
    {
        {
            new OpenApiSecurityScheme // References the Bearer security scheme
            {
                Reference = new OpenApiReference // Defines the reference to an existing security scheme
                {
                    Type = ReferenceType.SecurityScheme, // Indicates the referenced type is a security scheme
                    Id = "Bearer" // References the security scheme with ID "Bearer"
                } // Ends the OpenApiReference initialization
            }, // Ends the OpenApiSecurityScheme reference
            Array.Empty<string>() // Specifies an empty array of scopes for this configuration
        } // Ends the inner security requirement entry
    }; // Ends security requirement initialization

    options.AddSecurityRequirement(securityRequirement); // Registers the security requirement with Swagger so all endpoints can use JWT
}); // Ends Swagger configuration

var app = builder.Build(); // Builds the WebApplication from the configured builder

app.UseGlobalErrorHandling(); // Adds the custom error handling middleware to the pipeline for standardized error responses
app.UseRequestResponseLogging(); // Adds the custom request/response logging middleware for auditing purposes

if (app.Environment.IsDevelopment()) // Checks if the current environment is Development
{
    app.UseSwagger(); // Enables the Swagger middleware to expose the generated OpenAPI JSON
    app.UseSwaggerUI(); // Enables the Swagger UI middleware to provide an interactive API documentation page
} // Ends the Development environment condition

app.UseHttpsRedirection(); // Configures middleware to redirect HTTP requests to HTTPS

app.UseAuthentication(); // Adds the authentication middleware to validate incoming tokens
app.UseAuthorization(); // Adds the authorization middleware to enforce access policies

/// <summary>
/// Authenticates a user and returns a JWT token.
/// </summary>
/// <param name="loginRequest">The login credentials.</param>
/// <returns>A JWT token if authentication succeeds.</returns>
app.MapPost("/api/auth/token", (LoginRequest loginRequest) => // Maps a POST endpoint for obtaining a JWT token using login credentials
{
    if (loginRequest.Username != "admin" || loginRequest.Password != "password") // Checks if the provided credentials are invalid (demo validation)
    {
        return Results.Unauthorized(); // Returns HTTP 401 Unauthorized when credentials are invalid
    } // Ends the credential check

    var claims = new List<Claim> // Creates a list of claims to be included in the JWT
    {
        new Claim(ClaimTypes.Name, loginRequest.Username), // Adds a claim for the username
        new Claim(ClaimTypes.Role, "Administrator") // Adds a claim indicating the user role as Administrator
    }; // Ends the claims list initialization

    var signingKey = new SymmetricSecurityKey(keyBytes); // Creates a symmetric security key from the signing key bytes
    var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256); // Creates signing credentials using HMAC-SHA256

    var token = new JwtSecurityToken( // Creates a new JWT token instance
        issuer: jwtIssuer, // Sets the issuer value for the token
        audience: jwtAudience, // Sets the audience value for the token
        claims: claims, // Includes the specified claims in the token
        expires: DateTime.UtcNow.AddHours(1), // Sets an expiration time one hour from now
        signingCredentials: credentials // Applies the signing credentials to sign the token
    ); // Ends JwtSecurityToken initialization

    var tokenString = new JwtSecurityTokenHandler().WriteToken(token); // Serializes the JWT token to a string representation
    return Results.Ok(new { token = tokenString }); // Returns HTTP 200 OK with the token in the response body
}) // Ends the endpoint definition
.WithName("GetAuthToken") // Assigns a name to the authentication endpoint
.WithOpenApi(); // Enables OpenAPI/Swagger metadata generation for this endpoint

/// <summary>
/// Retrieves all users.
/// </summary>
app.MapGet("/api/users", (UserRepository repo) => // Maps a GET endpoint for retrieving all users
{
    var users = repo.GetAll(); // Retrieves all users from the repository
    return Results.Ok(users); // Returns HTTP 200 OK with the list of users
}) // Ends the endpoint definition
.RequireAuthorization() // Requires a valid authenticated user (JWT token) to access this endpoint
.WithName("GetUsers") // Assigns a name to the users list endpoint
.WithOpenApi(); // Enables OpenAPI/Swagger metadata generation for this endpoint

/// <summary>
/// Retrieves a user by ID.
/// </summary>
/// <param name="id">The user ID.</param>
app.MapGet("/api/users/{id:int}", (int id, UserRepository repo) => // Maps a GET endpoint for retrieving a user by ID
{
    var user = repo.GetById(id); // Attempts to retrieve the user with the given ID from the repository
    if (user is null) // Checks if the user was not found
    {
        return Results.NotFound(); // Returns HTTP 404 Not Found if no user exists with the given ID
    } // Ends the null check
    return Results.Ok(user); // Returns HTTP 200 OK with the retrieved user
}) // Ends the endpoint definition
.RequireAuthorization() // Requires authentication via JWT token to access this endpoint
.WithName("GetUserById") // Assigns a name to the single user retrieval endpoint
.WithOpenApi(); // Enables OpenAPI/Swagger metadata generation for this endpoint

/// <summary>
/// Creates a new user.
/// </summary>
/// <param name="user">The user data to create.</param>
app.MapPost("/api/users", (User user, UserRepository repo) => // Maps a POST endpoint to create a new user
{
    var createdUser = repo.Add(user); // Adds the new user to the repository and gets the created instance
    return Results.Created($"/api/users/{createdUser.Id}", createdUser); // Returns HTTP 201 Created with the location and data of the new user
}) // Ends the endpoint definition
.RequireAuthorization() // Requires authentication via JWT token to create a user
.WithName("CreateUser") // Assigns a name to the user creation endpoint
.WithOpenApi(); // Enables OpenAPI/Swagger metadata generation for this endpoint

/// <summary>
/// Updates an existing user.
/// </summary>
/// <param name="id">The ID of the user to update.</param>
/// <param name="user">The updated user data.</param>
app.MapPut("/api/users/{id:int}", (int id, User user, UserRepository repo) => // Maps a PUT endpoint to update an existing user
{
    var updated = repo.Update(id, user); // Attempts to update the user in the repository
    if (!updated) // Checks if the update failed (user not found)
    {
        return Results.NotFound(); // Returns HTTP 404 Not Found if no user exists with the given ID
    } // Ends the update failure check
    return Results.NoContent(); // Returns HTTP 204 No Content to indicate successful update without a response body
}) // Ends the endpoint definition
.RequireAuthorization() // Requires authentication via JWT token to update a user
.WithName("UpdateUser") // Assigns a name to the user update endpoint
.WithOpenApi(); // Enables OpenAPI/Swagger metadata generation for this endpoint

/// <summary>
/// Deletes a user by ID.
/// </summary>
/// <param name="id">The ID of the user to delete.</param>
app.MapDelete("/api/users/{id:int}", (int id, UserRepository repo) => // Maps a DELETE endpoint to remove a user by ID
{
    var deleted = repo.Delete(id); // Attempts to delete the user from the repository
    if (!deleted) // Checks if the delete operation failed (user not found)
    {
        return Results.NotFound(); // Returns HTTP 404 Not Found if no user exists with the given ID
    } // Ends the deletion failure check
    return Results.NoContent(); // Returns HTTP 204 No Content to indicate successful deletion
}) // Ends the endpoint definition
.RequireAuthorization() // Requires authentication via JWT token to delete a user
.WithName("DeleteUser") // Assigns a name to the user deletion endpoint
.WithOpenApi(); // Enables OpenAPI/Swagger metadata generation for this endpoint

app.Run(); // Starts the web application and begins listening for incoming HTTP requests

/// <summary>
/// Represents a login request for obtaining a JWT token.
/// </summary>
public record LoginRequest(string Username, string Password); // Defines a record type to hold login credentials with Username and Password properties
