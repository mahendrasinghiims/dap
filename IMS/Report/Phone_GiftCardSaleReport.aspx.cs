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
    public partial class Phone_GiftCardSaleReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }
        [WebMethod]
        public static string GetPhoneCardGiftCardSaleReport(string isMonthly, int categorId, string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            int reportType = isMonthly == "False" ? (int)ReportTypeEnum.Daily : (int)ReportTypeEnum.Mothly;
            List<PhoneCardGiftCardSaleReportModel> result = report.GetPhoneCardGiftCardSaleReport(reportType, categorId, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

    }
}