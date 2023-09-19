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
    public partial class CompanyReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e) { report = new ReportsProvider(); }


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

        #region [Web Method - Get Company Report]
        /// <summary>
        /// Get Company Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="companyName"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetCompanyReport(string siteCode, string companyName)
        {
            List<CompanyReportModel> lstCompanyReport = report.GetCompanyReport(siteCode, companyName);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstCompanyReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        [WebMethod]
        public static string GetSite(string name)
        {
            List<CommonModel> lstSite = new CommonProvider().GetSiteByCompanyName(name);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstSite);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}