namespace DalApi;

public interface IConfig
{
    /// <summary>
    /// Gets or sets the current clock time in the system configuration.
    /// </summary>
    DateTime Clock { get; set; }

    /// <summary>
    /// Gets or sets the risk range time span in the system configuration.
    /// </summary>
    TimeSpan RiskRange { get; set; }

    /// <summary>
    /// Resets the system configuration to its default values.
    /// </summary>
    void Reset();
}
