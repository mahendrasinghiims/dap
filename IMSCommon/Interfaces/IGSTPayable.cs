using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon.Interfaces
{
    public interface IGSTPayable
    {
        string SaveUpdateRecord(GSTPayableModel model);
        decimal GetGSTPayableID(string companyName, int month = 0, string quarter = "");
        GSTPayableModel GetGSTPayableListById(decimal id);
        List<GSTPayableModel> GetGSTPayableReport(string company, string paramName, bool isMonthly);
        List<GSTPayableModel> GetGSTPayableForGrid();
    }
}
