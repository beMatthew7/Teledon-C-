using TeledonModel.Domain;

namespace TeledonPersistence.Repository;

/// <summary>
/// Generic CRUD contract for entities.
/// </summary>
/// <typeparam name="TId">the type of the identifier</typeparam>
/// <typeparam name="TE">the type of the entity extending Entity</typeparam>
public interface IRepository<TId, TE> where TE : Entity<TId>
{
    /// <summary>
    /// Returns the entity with the specified id.
    /// </summary>
    /// <param name="id">id must not be null</param>
    /// <returns>the entity or null if not found</returns>
    TE FindOne(TId id);

    /// <summary>
    /// Returns all entities.
    /// </summary>
    IEnumerable<TE> FindAll();

    /// <summary>
    /// Saves the given entity.
    /// </summary>
    /// <returns>null if saved, otherwise the entity (e.g. id already exists)</returns>
    TE Save(TE entity);

    /// <summary>
    /// Removes the entity with the specified id.
    /// </summary>
    /// <returns>the removed entity or null if not found</returns>
    TE Delete(TId id);

    /// <summary>
    /// Updates the given entity.
    /// </summary>
    /// <returns>null if updated, otherwise the entity (e.g. id does not exist)</returns>
    TE Update(TE entity);
}