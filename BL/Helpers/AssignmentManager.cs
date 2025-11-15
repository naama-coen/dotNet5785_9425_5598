using DalApi;

namespace Helpers;

internal static class AssignmentManager
{
    internal static ObserverManager Observers = new();

    private static IDal s_dal = Factory.Get;

    /// <summary>
    /// Updates assignments periodically based on the new clock time. If an assignment's treatment has ended 
    /// and the new time is beyond the end time, the assignment is marked as expired.
    /// </summary>
    /// <param name="oldClock">The previous time before the update.</param>
    /// <param name="newClock">The current time to compare against the assignment end time.</param>
    internal static void PeriodicAssignmentsUpdates(DateTime oldClock, DateTime newClock)
    {
        bool assignmentUpdated;
        assignmentUpdated = false;
        IEnumerable<DO.Assignment> list;
        lock (AdminManager.BlMutex)
        {
            list = s_dal.Assignment.ReadAll().ToList();
        }
        foreach (var doAssignment in list)
        {
            if (doAssignment.ActualTreatmentEndTime.HasValue && newClock >= doAssignment.ActualTreatmentEndTime.Value&&doAssignment.TreatmentFinishType!=DO.TreatmentFinishType.Treated)
            {
                assignmentUpdated = true;
                lock (AdminManager.BlMutex)
                    s_dal.Assignment.Update(doAssignment with { TreatmentFinishType = DO.TreatmentFinishType.Expired });
                Observers.NotifyItemUpdated(doAssignment.Id);
            }
        }
        bool yearChanged = oldClock.Year != newClock.Year;
        if (yearChanged || assignmentUpdated)
            Observers.NotifyListUpdated();
    }
}
