using Data_Access;
using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class SmokeMargin : System.Web.UI.Page
    {
        static ISmokeMargin smokeMargin;
        protected void Page_Load(object sender, EventArgs e)
        {
            smokeMargin = new SmokeMarginProvider();
        }

        [WebMethod]
        public static string BindItems(int categoryId)
        {
            List<ItemModel> report = smokeMargin.GetItemList(categoryId);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(report);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string SaveRecords(SmokeMarginModel model)
        {
            var abc = model.LstSmokeMarginModels;
            var report =smokeMargin.SaveRecords(model);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(report);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetRecordBySiteAndDate(DateTime transactionDate, string siteCode, int itemCategoryId)
        {
            List<SmokeMarginModel> report = smokeMargin.GetRecordBySiteAndDate(transactionDate, siteCode, itemCategoryId);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(report);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}