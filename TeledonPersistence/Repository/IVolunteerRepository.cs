using TeledonModel.Domain;

namespace TeledonPersistence.Repository;

/// <summary>
/// Specialized repository for Volunteer entities.
/// </summary>
public interface IVolunteerRepository : IRepository<long, Volunteer>
{
    /// <summary>
    /// Finds a volunteer by username and password (for login).
    /// </summary>
    /// <param name="username">the volunteer's username</param>
    /// <param name="password">the volunteer's password</param>
    /// <returns>the volunteer if found, or null if no match exists</returns>
    Volunteer FindByUsernameAndPassword(string username, string password);
    
    Volunteer FindByUsername(string username);
}