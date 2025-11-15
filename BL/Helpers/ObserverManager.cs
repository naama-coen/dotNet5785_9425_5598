namespace Helpers;

/// <summary>
/// This class is a helper class allowing to manage observers for different logical entities
/// in the Business Logic (BL) layer.
/// It offers infrastructure to support observers as follows:
/// <list type="bullet">
/// <item>an event delegate for list observers - wherever there may be a change in the
/// presentation of the list of entities</item>
/// <item>a hash table of delegates for individual entity observers - indexed by appropriate entity ID</item>
/// </list>
/// </summary>
class ObserverManager 
{
    /// <summary>
    /// event delegate for list observers - it's called whenever there may be need to update the presentation
    /// of the list of entities
    /// </summary>
    private event Action? _listObservers;

    /// <summary>
    /// Hash table (Dictionary) of individual entity delegates.<br/>
    /// The index (key) is the ID of an entity.<br/>
    /// If there are no observers for a specific entity instance - there will not be entry in the hash
    /// table for it, thus providing memory effective storage for these observers
    /// </summary>
    private readonly Dictionary<int, Action?> _specificObservers = new();

    /// <summary>
    /// Add an observer on change in list of entities that may effect the list presentation
    /// </summary>
    /// <param name="observer">Observer method (usually from Presentation Layer) to be added</param>
    internal void AddListObserver(Action observer) => _listObservers += observer;

    /// <summary>
    /// Remove an observer on change in list of entities that may effect the list presentation
    /// </summary>
    /// <param name="observer">Observer method (usually from Presentation Layer) to be removed</param>
    internal void RemoveListObserver(Action observer) => _listObservers -= observer;

    /// <summary>
    /// Add an observer on change in an instance of entity that may effect the entity instance presentation
    /// </summary>
    /// <param name="id">the ID value for the entity instance to be observed</param>
    /// <param name="observer">Observer method (usually from Presentation Layer) to be added</param>
    internal void AddObserver(int id, Action observer)
    {
        if (_specificObservers.ContainsKey(id)) 
            _specificObservers[id] += observer; 
        else 
            _specificObservers[id] = observer; 
    }

    /// <summary>
    /// Remove an observer on change in an instance of entity that may effect the entity instance presentation
    /// </summary>
    /// <param name="id">the ID value for the observed entity instance</param>
    /// <param name="observer">Observer method (usually from Presentation Layer) to be removed</param>
    internal void RemoveObserver(int id, Action observer)
    {
        if (_specificObservers.ContainsKey(id) && _specificObservers[id] is not null)
        {
            Action? specificObserver = _specificObservers[id]; 
            specificObserver -= observer;
            if (specificObserver?.GetInvocationList().Length == 0) 
                _specificObservers.Remove(id); 
        }
    }

    /// <summary>
    /// Notify all the observers that there is a change for one or more entities in the list
    /// that may affect the whole list presentation
    /// </summary>
    internal void NotifyListUpdated() => _listObservers?.Invoke();

    /// <summary>
    /// Notify observers of an e specific entity  that there was some change in the entity
    /// </summary>
    /// <param name="id">a specific entity ID</param>
    internal void NotifyItemUpdated(int id)
    {
        if (_specificObservers.ContainsKey(id))
            _specificObservers[id]?.Invoke();
    }

}