using BlApi;
using Helpers;
using System;

namespace BlImplementation;
internal class AdminImplementation : IAdmin
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    /// <summary>
    /// Advances the system clock forward by the specified time unit.
    /// </summary>
    /// <param name="unit">The time unit by which to advance the clock (Minute, Hour, Day, Month, Year).</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an invalid time unit is provided.</exception>
    public void ForwardClock(BO.TimeUnit unit)
    {
        lock (AdminManager.BlMutex)
        {
            switch (unit)
            {
                case BO.TimeUnit.Minute:
                    AdminManager.UpdateClock(AdminManager.Now.AddMinutes(1));
                    break;
                case BO.TimeUnit.Hour:
                    AdminManager.UpdateClock(AdminManager.Now.AddHours(1));
                    break;
                case BO.TimeUnit.Day:
                    AdminManager.UpdateClock(AdminManager.Now.AddDays(1));
                    break;
                case BO.TimeUnit.Month:
                    AdminManager.UpdateClock(AdminManager.Now.AddMonths(1));
                    break;
                case BO.TimeUnit.Year:
                    AdminManager.UpdateClock(AdminManager.Now.AddYears(1));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(unit), "Invalid time unit");
            }
        }
    }

    /// <summary>
    /// Gets the current system clock time.
    /// </summary>
    /// <returns>The current date and time from the ClockManager.</returns>
    public DateTime GetClock()
    {
        return AdminManager.Now;
    }

    /// <summary>
    /// Retrieves the configured risk time frame.
    /// </summary>
    /// <returns>The time span representing the risk range from the configuration.</returns>
    public TimeSpan GetRiskTimeFrame()
    {
        return AdminManager.RiskRange;
    }

    /// <summary>
    /// Initializes the database by resetting it and performing necessary setup operations.
    /// </summary>
    public void InitializeDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning(); 
        AdminManager.InitializeDB(); 
    }

    /// <summary>
    /// Resets the database by clearing all stored data and resetting the configuration.
    /// </summary>
    public void ResetDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning();  
        AdminManager.ResetDB();  
    }

    /// <summary>
    /// Sets the risk time frame in the configuration.
    /// </summary>
    /// <param name="RiskTimeFrame">The time span to define the risk range.</param>
    public void SetRiskTimeFrame(TimeSpan RiskTimeFrame)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        //lock (AdminManager.BlMutex)
            AdminManager.RiskRange = RiskTimeFrame;
    }

    /// <summary>
    /// Starts the simulator with a given update interval.
    /// </summary>
    /// <param name="interval">The interval in milliseconds between simulation updates.</param>
    public void StartSimulator(int interval)  
    {
        AdminManager.ThrowOnSimulatorIsRunning();  
            AdminManager.Start(interval); 
    }

    /// <summary>
    /// Stops the currently running simulator.
    /// </summary>
    public void StopSimulator()
    {
            AdminManager.Stop(); 
    }

    /// <summary>
    /// Adds an observer that will be notified whenever the system clock is updated.
    /// </summary>
    /// <param name="clockObserver">The action to execute when the clock is updated.</param>
    public void AddClockObserver(Action clockObserver) =>
            AdminManager.ClockUpdatedObservers += clockObserver;

    /// <summary>
    /// Removes a previously added clock observer.
    /// </summary>
    /// <param name="clockObserver">The observer action to remove.</param>
    public void RemoveClockObserver(Action clockObserver) =>
            AdminManager.ClockUpdatedObservers -= clockObserver;

    /// <summary>
    /// Adds an observer that will be notified when configuration settings change.
    /// </summary>
    /// <param name="configObserver">The action to execute when configuration changes.</param>
    public void AddConfigObserver(Action configObserver) =>
            AdminManager.ConfigUpdatedObservers += configObserver;

    /// <summary>
    /// Removes a previously added configuration observer.
    /// </summary>
    /// <param name="configObserver">The observer action to remove.</param>
    public void RemoveConfigObserver(Action configObserver) =>
            AdminManager.ConfigUpdatedObservers -= configObserver;
}
