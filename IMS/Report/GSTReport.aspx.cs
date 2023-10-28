using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace IMS.Report
{
    public partial class GSTReport : System.Web.UI.Page
    {

        static IReport report;
        protected void Page_Load(object sender, EventArgs e) { report = new ReportsProvider(); }

        #region [Web Method - Get GST Report]
        /// <summary>
        /// Get GST Report
        /// </summary>
        /// <param name="isMonthly"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetGSTReport(string isMonthly, string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.Daily : ReportTypeEnum.GSTMonthlyReport;
            List<GSTReportModel> lstGSTReport = report.GetGSTReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstGSTReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
        #region [Web Method - Get Payroll Company]
        /// <summary>
        /// Get Payroll Company
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public static string GetPayrollCompany()
        {
            List<CommonModel> lstPayrollCompany = new CommonProvider().GetPayrollCompany();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstPayrollCompany);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
        #region [Web Method - Get Site By Payroll Company]
        /// <summary>
        /// Get Site By Payroll CompanyId
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetSiteByCompanyId(int companyId)
        {
            List<SiteCommonModel> lstPayrollCompany = report.GetSiteByCompanyId(companyId);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstPayrollCompany);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
    }
}