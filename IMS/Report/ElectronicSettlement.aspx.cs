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
    public partial class ElectronicSettlement : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }

        [WebMethod]
        public static string GetElectronicSettlementReport(string isMonthly, string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.Daily : ReportTypeEnum.ElectronicSettlementReport;
            List<TenderDetailParkModel> lstFuel = report.GetElectronicSettlementReport(reportType,siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstFuel);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

    }
}