using UserManagementAPI.Models; // Imports the Models namespace to use the User class

namespace UserManagementAPI.Data // Declares the namespace that contains data access classes
{
    /// <summary>
    /// In-memory repository for managing users.
    /// </summary>
    public class UserRepository // Defines the UserRepository class for managing User entities
    {
        private readonly List<User> _users = new(); // Holds an in-memory collection of users
        private int _nextId = 1; // Tracks the next available ID to assign to new users

        /// <summary>
        /// Retrieves all users.
        /// </summary>
        /// <returns>An enumerable collection of users.</returns>
        public IEnumerable<User> GetAll() => _users; // Returns all users in the in-memory list

        /// <summary>
        /// Retrieves a user by ID.
        /// </summary>
        /// <param name="id">The ID of the user to retrieve.</param>
        /// <returns>The user if found, or null.</returns>
        public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id); // Finds a user with the specified ID or returns null

        /// <summary>
        /// Adds a new user to the repository.
        /// </summary>
        /// <param name="user">The user to add.</param>
        /// <returns>The created user with an assigned ID.</returns>
        public User Add(User user) // Adds a new user to the in-memory repository
        {
            user.Id = _nextId++; // Assigns a unique ID and increments the ID counter
            _users.Add(user); // Adds the user to the list
            return user; // Returns the newly added user
        } // Ends the Add method

        /// <summary>
        /// Updates an existing user.
        /// </summary>
        /// <param name="id">The ID of the user to update.</param>
        /// <param name="updatedUser">The updated user data.</param>
        /// <returns>True if the user was updated; otherwise, false.</returns>
        public bool Update(int id, User updatedUser) // Updates an existing user with new data
        {
            var existing = GetById(id); // Attempts to find the existing user by ID
            if (existing is null) // Checks if the user does not exist
            {
                return false; // Returns false to indicate update failure
            } // Ends the null check

            existing.FirstName = updatedUser.FirstName; // Updates the first name of the existing user
            existing.LastName = updatedUser.LastName; // Updates the last name of the existing user
            existing.Email = updatedUser.Email; // Updates the email of the existing user

            return true; // Returns true to indicate successful update
        } // Ends the Update method

        /// <summary>
        /// Deletes a user by ID.
        /// </summary>
        /// <param name="id">The ID of the user to delete.</param>
        /// <returns>True if the user was deleted; otherwise, false.</returns>
        public bool Delete(int id) // Deletes a user from the repository by ID
        {
            var user = GetById(id); // Attempts to find the user by ID
            if (user is null) // Checks if the user does not exist
            {
                return false; // Returns false to indicate that deletion failed
            } // Ends the null check

            _users.Remove(user); // Removes the user from the in-memory list
            return true; // Returns true to indicate successful deletion
        } // Ends the Delete method
    } // Ends the UserRepository class definition
} // Ends the namespace declaration
