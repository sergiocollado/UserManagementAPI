namespace UserManagementAPI.Models // Declares the namespace that contains model entities
{
    /// <summary>
    /// Represents a user in the system.
    /// </summary>
    public class User // Defines the User class used to represent user data
    {
        /// <summary>
        /// The unique identifier of the user.
        /// </summary>
        public int Id { get; set; } // User ID property, typically assigned by the system

        /// <summary>
        /// The first name of the user.
        /// </summary>
        public string FirstName { get; set; } = string.Empty; // Stores the user's first name, defaulting to an empty string

        /// <summary>
        /// The last name of the user.
        /// </summary>
        public string LastName { get; set; } = string.Empty; // Stores the user's last name, defaulting to an empty string

        /// <summary>
        /// The email address of the user.
        /// </summary>
        public string Email { get; set; } = string.Empty; // Stores the user's email address, defaulting to an empty string
    } // Ends the User class definition
} // Ends the namespace declaration
