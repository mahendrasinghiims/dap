using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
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
            List<PayrollCompanyModel> result = report.GetCompanyForDropdown();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Get Site By CompanyName For Dropdown]
        /// <summary>
        /// Get Site By CompanyName For Dropdown
        /// </summary>
        /// <param name="companyName"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(string companyName = "")
        {
            List<SiteCommonModel> result = report.GetSiteByCompanyNameForDropdown(companyName);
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
    }
}