using System.Collections.Generic;

namespace IMSCommon.Interfaces
{
    public interface IPSTPayable
    {
        List<PSTPayableModel> GetPSTPayableReport(string company, string paramName, bool isMonthly);
    }
}
