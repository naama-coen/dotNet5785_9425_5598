namespace BlApi;

public interface IAdmin
{
    /// <summary>
    /// Retrieves the current system time (clock).
    /// </summary>
    /// <returns>
    /// The current date and time of the system.
    /// </returns>
    DateTime GetClock();

    /// <summary>
    /// Forwards the system clock by a specified time unit.
    /// </summary>
    /// <param name="unit">The time unit (e.g., days, months) by which to advance the clock.</param>
    void ForwardClock(BO.TimeUnit unit);

    /// <summary>
    /// Retrieves the maximum range (time span) allowed in the system.
    /// </summary>
    /// <returns>
    /// The maximum range as a number, usually representing a time limit or boundary.
    /// </returns>
    TimeSpan GetRiskTimeFrame();

    /// <summary>
    /// Sets the maximum time range allowed in the system.
    /// </summary>
    /// <param name="maxRange">The maximum time span to set.</param>
    void SetRiskTimeFrame(TimeSpan maxRange);

    /// <summary>
    /// Resets the database, removing all data and restoring it to its initial state.
    /// </summary>
    void ResetDB();

    /// <summary>
    /// Initializes the database, setting it up with the necessary structures and data.
    /// </summary>
    void InitializeDB();

    /// <summary>
    /// Starts the simulator with a specified interval between updates.
    /// </summary>
    /// <param name="interval">The interval in milliseconds between each simulation update.</param>
    void StartSimulator(int interval);

    /// <summary>
    /// Stops the running simulator.
    /// </summary>
    void StopSimulator();


    /// <summary>
    /// Adds an observer callback that will be notified when configuration changes occur.
    /// </summary>
    /// <param name="configObserver">The callback to register for configuration changes.</param>
    void AddConfigObserver(Action configObserver);
    
    /// <summary>
    /// Removes a previously added configuration observer.
    /// </summary>
    /// <param name="configObserver">The callback to unregister.</param>
    void RemoveConfigObserver(Action configObserver);

    /// <summary>
    /// Adds an observer callback that will be notified when the clock is updated.
    /// </summary>
    /// <param name="clockObserver">The callback to register for clock updates.</param>
    void AddClockObserver(Action clockObserver);

    /// <summary>
    /// Removes a previously added clock observer.
    /// </summary>
    /// <param name="clockObserver">The callback to unregister.</param>
    void RemoveClockObserver(Action clockObserver);

}
