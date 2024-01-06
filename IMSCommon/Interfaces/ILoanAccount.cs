using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon.Interfaces
{
    public interface ILoanAccount
    {
        List<LoanMOPModel> GetModeOfPayment();
        ResultSet InsertLoanAccounts(LoanAccountModel model);
    }
}
