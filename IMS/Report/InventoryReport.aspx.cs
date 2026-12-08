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
    public partial class InventoryReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }

        private static IReport GetReport()
        {
            // Static WebMethods may run without Page_Load; ensure provider is available.
            return report ?? (report = new ReportsProvider());
        }

        [WebMethod]
        public static string GetInventoryReport(DateTime fromDate, DateTime toDate,string siteId, int type,int ItemCategory,int StockPointID,int subcategory,string company)
        {
            report = GetReport();
            var reportEnum = new ReportTypeEnum();
            if (type == 1)
                reportEnum = ReportTypeEnum.InventoryMonthlyReport;
            else if (type == 2)
                reportEnum = ReportTypeEnum.InventoryYearlyReport;
            else
                reportEnum = ReportTypeEnum.InventoryDailyReport;
            List<InventoryReportModel> timesheetReport = report.GetInventoryReport(reportEnum, siteId, fromDate, toDate,ItemCategory, StockPointID, subcategory, company);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(timesheetReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetItemCategory()
        {
            List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdown();
            var itemsToRemove = new List<string> { "Phone Cards", "Gift Card" };
            result = result.Where(item => !itemsToRemove.Contains(item.ItemCategoryName)).ToList();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            try
            {
                var rpt = GetReport();
                List<SiteCompanyModel> result = rpt.GetSiteCompanyForDropdown();
                return Serialize(result);
            }
            catch
            {
                return Serialize(new List<SiteCompanyModel>());
            }
        }

        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(int companyName)
        {
            try
            {
                var rpt = GetReport();
                List<SiteCommonModel> result = rpt.GetSiteByCompanyId(companyName);
                return Serialize(result);
            }
            catch
            {
                return Serialize(new List<SiteCommonModel>());
            }
        }

        private static string Serialize(object obj)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = 5000000 };
            var jsonData = serializer.Serialize(obj);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}