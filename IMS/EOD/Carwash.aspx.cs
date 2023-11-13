using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class Carwash : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["dt"] != null && Request.QueryString["sid"] != null)
                {
                    string param1Value = Request.QueryString["dt"];
                    string param2Value = Request.QueryString["sid"];
                    Session["DEODt"] = param1Value;
                    Session["SId"] = param2Value;
                }
                if (Session["DEODt"] != null)
                {
                    DisableEnable();
                    BindEODfile();
                }
                else
                {
                    Response.Redirect("../Default.aspx");
                }
            }
        }
        public void BindEODfile()
        {
            string saleType = "CarWash";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(saleType, Convert.ToDateTime(Session["DEODt"]), Session["SId"].ToString());
            dlImg.DataSource = result1;
            dlImg.DataBind();
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + Session["DEODt"].ToString() + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        [WebMethod]
        public static string SaveRecord(CarsWashModel model)
        {
            var lst_App = new CommonProvider().GetApproversId("Lotto Sale", model.SiteCode);
            if (Query.ShowResult.DMLanguage("EXEC usp_insertCarwash "
                + model.ItemSalePos + ","
                + model.GSTCollected + ","
                + model.TotalSalePos + ","
                + model.TotalPos + ","
                + model.TapWashPayment + ","
                + model.CanadianCash + ","
                + model.Diff + ","
                + model.AutomativeProdOther + ","
                + model.GSTOnAutomative + ","
                + model.TapWash + ","
                + model.OneMinCarWash + ","
                + model.GSTOnOneMinCarWash + ","
                + model.Total + ","
                + model.SaleDiff + ","
                + model.DummyCoins + ","
                + model.CarWashMoneyCoins + ","
                + model.DummyCoins + ","
                + model.TotalCoins + ","
                + model.CashDiff + ",'"
                + model.SiteCode + "','"
                + Convert.ToDateTime(model.Date).ToString("yyyy-MM-dd") + "','"
                + model.AccupumpTapWash + "','"
                + model.AccupumpCashIncomeIncludeDummy + "','"
                + model.DiffCashAccuVSActual + "','"
                + model.CarwasRentPDI + "','"
                + model.CarwashRentCalculation + "','"
                + model.CarwashDiffLast + "','"
                + model.TotalCarWashSale + "','"
                + model.InitiateBy + "','"
                + DateTime.Now.ToString("yyyy-MM-dd") + "','"
                + lst_App.App1 + "','"
                + lst_App.App2 + "'"
                //+ model.TotalCarWashSale + "'"
                ))
            {
                if (model.Id == 0)
                {
                    return "Record Created Successfully.";
                }
                else
                {
                    return "Record Updated Successfully.";
                }
            }
            else
            {
                return "Something went wrong!";
            }
        }
        [WebMethod]
        public static string GetCarWashRecord(string sitecode, string date)
        {
            CarsWashModel model = new CarWashProvider().GetCarWash(Convert.ToDateTime(date), sitecode);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(model);
            HttpContext.Current.Response.ContentType = "application/json";            
            return jsonData;
        }
    }
}