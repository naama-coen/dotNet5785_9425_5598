using BO;
using System.Collections;
using System.Collections.Generic;
namespace PL
{
    internal class VolunteerStatusOption : IEnumerable
    {
        static readonly IEnumerable<BO.VolunteerStatus> s_enums =
            (Enum.GetValues(typeof(BO.VolunteerStatus)) as IEnumerable<BO.VolunteerStatus>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }

    public class ClosedCallFieldsCollection : IEnumerable
    {
        static readonly IEnumerable<BO.ClosedCallFields> s_enums =
    (Enum.GetValues(typeof(BO.ClosedCallFields)) as IEnumerable<BO.ClosedCallFields>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();

    }

    public class VolunteerSortFieldsCollection : IEnumerable
    {
        static readonly IEnumerable<BO.VolunteerSortField> s_enums =
    (Enum.GetValues(typeof(BO.VolunteerSortField)) as IEnumerable<BO.VolunteerSortField>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();

    }

    public class CallTypesCollection : IEnumerable
    {
        static readonly IEnumerable<BO.CallType> s_enums =
    (Enum.GetValues(typeof(BO.CallType)) as IEnumerable<BO.CallType>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();

    }

    public class PositionCollection : IEnumerable
    {
        static readonly IEnumerable<BO.Position> s_enums =
    (Enum.GetValues(typeof(BO.Position)) as IEnumerable<BO.Position>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();

    }

    public class DistanceTypesCollection : IEnumerable
    {
        static readonly IEnumerable<BO.DistanceType> s_enums =
(Enum.GetValues(typeof(BO.DistanceType)) as IEnumerable<BO.DistanceType>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();

    }

    public class OpenCallFieldsCollection : IEnumerable
    {
        static readonly IEnumerable<BO.OpenCallFields> s_enums =
            (Enum.GetValues(typeof(BO.OpenCallFields)) as IEnumerable<BO.OpenCallFields>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }

    public class CallSortFieldsCollection : IEnumerable
    {
        static readonly IEnumerable<BO.CallFields> s_enums =
            (System.Enum.GetValues(typeof(BO.CallFields)) as IEnumerable<BO.CallFields>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }

    public class CallFilterFieldsCollection : IEnumerable
    {
        static readonly BO.CallFields[] s_fields =
        {
        BO.CallFields.Id,
        BO.CallFields.CallId,
        BO.CallFields.CType
    };

        public IEnumerator GetEnumerator() => s_fields.GetEnumerator();
    }

    public class CallGroupFieldsCollection : IEnumerable
    {
        static readonly IEnumerable<GroupByOptions> s_enums =
            (Enum.GetValues(typeof(GroupByOptions)) as IEnumerable<GroupByOptions>)!;

        public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
    }
}