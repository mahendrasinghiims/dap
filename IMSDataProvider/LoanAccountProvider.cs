using IMSCommon;
using IMSCommon.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSDataProvider
{
    public class LoanAccountProvider : BaseDataProvider, ILoanAccount
    {
        string str = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
        public List<LoanMOPModel> GetModeOfPayment()
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@ProcId",Value=3},
                          new SqlParameter {ParameterName="@CompanyId",Value=0},
                          new SqlParameter {ParameterName="@SiteCode",Value=""}
                    };
                var _proc = @"sp_GetCommonData @ProcId,@CompanyId,@SiteCode";
                var queryResult = ExecuteSQLQueryToList<LoanMOPModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<LoanMOPModel>(); }
        }

        public ResultSet InsertLoanAccounts(LoanAccountModel model)
        {
            try
            {
                var sqlparams = new SqlParameter[] {
                    new SqlParameter{ParameterName="@LoanAccountID",Value=1},
                    new SqlParameter{ParameterName="@ConsultantName",Value=model.ConsultantName},
                    new SqlParameter{ParameterName="@LoanAmount",Value=model.LoanAmount},
                    new SqlParameter{ParameterName="@Discount",Value=model.Discount},
                    new SqlParameter{ParameterName="@FinalTotal",Value=model.FinalTotal},
                    new SqlParameter{ParameterName="@LoanAccountRemark",Value=model.LoanAccountRemark},
                    new SqlParameter{ParameterName="@CreatedBy",Value=model.CreatedBy},
                    new SqlParameter{ParameterName="@UpdatedBy",Value=model.CreatedBy??string.Empty},
                    new SqlParameter{ParameterName="@AccountID",Value=model.AccountId},
                    new SqlParameter{ParameterName="@xmlDept",Value=model.StrXML},
                    new SqlParameter{ParameterName="@success",Value=0},
                    new SqlParameter{ParameterName="@TransactionDate",Value=model.TransactionDate},
                    new SqlParameter{ParameterName="@SiteCode",Value=model.SiteCode},
            };

                var _proc = @"proc_LoanAccount @LoanAccountID,@ConsultantName,@LoanAmount,@Discount,@FinalTotal,@LoanAccountRemark,@CreatedBy,@UpdatedBy,@AccountID,@xmldept,@success,@TransactionDate,@SiteCode";
                ResultSet result = ExecuteSQLQuerySingle<ResultSet>(_proc, sqlparams);
                return result;
            }
            catch (System.Exception ex)
            {
                string errorMessage = ex.Message;
                return new ResultSet();
            }
        }

        public List<LoanAccountModel> GetLoanAccountDetails(string siteCode,DateTime transactionDate, string consultantName)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                         new SqlParameter{ParameterName="@LoanAccountID",Value=2},
                    new SqlParameter{ParameterName="@ConsultantName",Value=consultantName},
                    new SqlParameter{ParameterName="@LoanAmount",Value=0M},
                    new SqlParameter{ParameterName="@Discount",Value=0M},
                    new SqlParameter{ParameterName="@FinalTotal",Value=0M},
                    new SqlParameter{ParameterName="@LoanAccountRemark",Value=""},
                    new SqlParameter{ParameterName="@CreatedBy",Value=""},
                    new SqlParameter{ParameterName="@UpdatedBy",Value=""},
                    new SqlParameter{ParameterName="@AccountID",Value=""},
                    new SqlParameter{ParameterName="@xmlDept",Value=""},
                    new SqlParameter{ParameterName="@success",Value=0},
                    new SqlParameter{ParameterName="@TransactionDate",Value=transactionDate},
                    new SqlParameter{ParameterName="@SiteCode",Value=siteCode},
                    };
                var _proc = @"proc_LoanAccount @LoanAccountID,@ConsultantName,@LoanAmount,@Discount,@FinalTotal,@LoanAccountRemark,@CreatedBy,@UpdatedBy,@AccountID,@xmldept,@success,@TransactionDate,@SiteCode";
                var queryResult = ExecuteSQLQueryToList<LoanAccountModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<LoanAccountModel>(); }
        }
    }
}
