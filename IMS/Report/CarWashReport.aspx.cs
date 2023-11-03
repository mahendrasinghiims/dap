using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class CarWashReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }
        [WebMethod]
        public static string GetCarWashReport(string isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            DateTime fmDate = Convert.ToDateTime(fromDate).Date;
            DateTime tDate = Convert.ToDateTime(toDate).Date;
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.Daily : ReportTypeEnum.CarWashMonthlyReport;
            List<CarWashModel> lstCarwash = report.GetCarWashReport(reportType, siteCode, fmDate, tDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstCarwash);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetSiteNameByCode(string code)
        {
            var name = report.GetSiteNameByCode(code);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(name);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}