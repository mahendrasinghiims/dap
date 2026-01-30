using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class PayrollReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e) { report = new ReportsProvider(); }


        #region [Web Method - Get Payroll Report]
        /// <summary>
        /// Get Payroll Report
        /// </summary>
        /// <param name="payrollCompanyId"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="CompId"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetPayrollReport(int payrollCompanyId, int year, int month, string CompId = "", string empId = "")
        {
            List<PayrollReportModel> timesheetReport = report.GetPayrollReport(payrollCompanyId, year, month, CompId, empId);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(timesheetReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Web Method - Get Payroll Companies For Dropdown]
        /// <summary>
        /// Get Company For Dropdown
        /// </summary>
        /// <param name="isMonthly"></param>
        /// <param name="siteCode"></param>
        /// <param name="companyName"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            List<SiteCompanyModel> result = report.GetSiteCompanyForDropdown();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Get Site By CompanyId For Dropdown]
        /// <summary>
        /// Get Site By CompanyId For Dropdown
        /// </summary>
        /// <param name="companyName"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(int companyName)
        {
            List<SiteCommonModel> result = report.GetSiteByCompanyId(companyName);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Get Employee For Dropdown]
        /// <summary>
        /// Get Employee For Dropdown
        /// </summary>
        /// <param name="companyName"></param>
        /// <param name="siteCode"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetEmployeeForDropdown(int companyName = 0, string siteCode = "")
        {
            List<EmployeeModelDropdown> result = report.GetEmployeeFromClockin(companyName, siteCode);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion


        [System.Web.Services.WebMethod]
        public static string GetCurrentAttend(string eid)
        {
            string[] _employeeId = eid.Split('-');
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["payrollPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT [ShiftName],convert(varchar(15),[AttendanceDate],106) AS [AttendanceDate],[InTime],[OutTime],[TotHrs],remark FROM tbl_Attendance WHERE EmpId='" + _employeeId[0].ToString() + "' AND YEAR(AttendanceDate)='" + _employeeId[1].ToString() + "' AND MONTH(AttendanceDate)='" + _employeeId[2].ToString() + "' ORDER BY AttendanceDate DESC");
                string sqlQuery = strBuilder.ToString();
                using (SqlCommand command = new SqlCommand(sqlQuery, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dt);
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }
    }
}