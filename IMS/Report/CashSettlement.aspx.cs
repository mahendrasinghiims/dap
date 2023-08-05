using IMSCommon;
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
    public partial class CashSettlement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        [WebMethod]
        public static string GetCashSettlementReport(string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            List<CashPayoutModel> lstCashPayout = new ReportsProvider().GetCashSettlementReport(siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstCashPayout);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}