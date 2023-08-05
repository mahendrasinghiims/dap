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
    public partial class Fuel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        [WebMethod]
        public static string GetFuelReport(string siteCode,DateTime? fromDate = null, DateTime? toDate = null)
        {
            List<TenderDetailParkModel> lstFuel = new ReportsProvider().GetFuelReport(siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstFuel);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}