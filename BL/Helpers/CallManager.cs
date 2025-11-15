using DalApi;

namespace Helpers;

internal static class CallManager
{
    internal static ObserverManager Observers = new();

    private static IDal s_dal = Factory.Get;

    /// <summary>
    /// Determines the status of a call based on its details and associated assignment.
    /// </summary>
    /// <param name="callId">The unique identifier of the call.</param>
    /// <returns>
    /// The status of the call as a <see cref="BO.Status"/>:
    /// - Expired: If the call's max finish time has passed without resolution.
    /// - OpenAtRisk: If the call is approaching its max finish time and is at risk.
    /// - Open: If the call is still within the allowed time and has no assignments.
    /// - Closed: If the assignment was completed successfully.
    /// - InTreatment: If the assignment is actively being handled.
    /// </returns>
    internal static BO.Status CallStatus(int callId, int volunteerId=0)
    {
        DO.Call call;
        DO.Assignment assignment;
        call = s_dal.Call.Read(callId);
        if(volunteerId != 0) {
            assignment = s_dal.Assignment.ReadAll(a => a.CallId == callId && a.VolunteerId== volunteerId).LastOrDefault();
        }
        else
        {
            assignment = s_dal.Assignment.ReadAll(a => a.CallId == callId).LastOrDefault();
        }
        if (assignment == null)
        {
            if (call.MaxTimeFinishCall <= AdminManager.Now)
            {
                return BO.Status.Expired;
            }
            if (call.MaxTimeFinishCall - AdminManager.Now <= s_dal.Config.RiskRange)
                return BO.Status.OpenAtRisk;
            return BO.Status.Open;
        }
        if (assignment.TreatmentFinishType == DO.TreatmentFinishType.Treated || assignment.TreatmentFinishType==DO.TreatmentFinishType.AdministratorCancellation||assignment.TreatmentFinishType==DO.TreatmentFinishType.SelfCancellation)
        {
            return BO.Status.Closed;
        }
        if (assignment.TreatmentFinishType == DO.TreatmentFinishType.None && assignment.EntryTimeForTreatment <= AdminManager.Now && assignment.ActualTreatmentEndTime == null)
        {
            return BO.Status.InTreatment;
        }
        if (assignment.ActualTreatmentEndTime > call.MaxTimeFinishCall || (((assignment.TreatmentFinishType != DO.TreatmentFinishType.Treated) || assignment.ActualTreatmentEndTime == null) && AdminManager.Now >= call.MaxTimeFinishCall)||assignment.TreatmentFinishType==DO.TreatmentFinishType.Expired)
        {
            return BO.Status.Expired;
        }
        if (assignment.TreatmentFinishType != DO.TreatmentFinishType.Treated && call.MaxTimeFinishCall - AdminManager.Now <= s_dal.Config.RiskRange)
        {
            return BO.Status.OpenAtRisk;
        }
        return BO.Status.Open; 
    }

}