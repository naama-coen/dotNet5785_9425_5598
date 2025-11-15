using DO;

namespace DalApi;
/// <summary>
/// Defines a generic interface for CRUD (Create, Read, Update, Delete) operations.
/// </summary>
/// <typeparam name="T">The type of the entity, constrained to reference types (class).</typeparam>
public interface ICrud<T> where T : class
{
    void Create(T item);
    T? Read (int id);
    T? Read(Func<T, bool> filter);
    IEnumerable<T> ReadAll(Func<T, bool>? filter = null);
    void Update(T item);
    void Delete(int id);
    void DeleteAll();
}

