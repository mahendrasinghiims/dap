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

namespace IMS.Audit
{
    public partial class AuditCarWash : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                CarsWashModel model = new CarWashProvider().GetCarWash(Convert.ToDateTime(Request.QueryString["Date"]), Session["SId"].ToString());
                if (model != null)
                {
                    fillForwardTo();
                    FillConversation();
                    GetCurrentStatusOfTransaction(Convert.ToBoolean(model.IsApproved));
                    BindEODfile(Convert.ToDateTime(Request.QueryString["Date"]));
                }
            }
        }
        public void BindEODfile(DateTime date)
        {
            string saleType = "CarWash";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(saleType, date, Session["SId"].ToString());
            dlImg.DataSource = result1;
            dlImg.DataBind();
        }
        private void fillForwardTo()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_getforwardto '" + Session["EId"].ToString() + "','" + Session["SId"].ToString() + "'");
            if (dt.Rows.Count > 0)
            {

                ddlForwardTo.Items.Clear();
                ddlForwardTo.DataSource = dt;
                ddlForwardTo.DataTextField = "EmpName";
                ddlForwardTo.DataValueField = "ForwardedTo";
                ddlForwardTo.DataBind();
                ddlForwardTo.Items.Insert(0, "<-Select->");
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
                + Convert.ToDateTime(model.Date) + "','"
                + model.AccupumpTapWash + "','"
                + model.AccupumpCashIncomeIncludeDummy + "','"
                + model.DiffCashAccuVSActual + "','"
                + model.CarwasRentPDI + "','"
                + model.CarwashRentCalculation + "','"
                + model.CarwashDiffLast + "','"
                + model.TotalCarWashSale + "','"
                + model.InitiateBy + "','"
                + DateTime.Now + "','"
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
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update tbl_carwash set IsReturn=0,Status=3,IsApproved=1,ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ID=" + Request.QueryString["vid"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_carwash set IsReturn=0,Status=3,IsApproved=1,ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ID=" + Request.QueryString["vid"];
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ACW", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Car Wash  is approved.');", true);
                divbtnSubmit.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;


            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();

            }
        }
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + Request.QueryString["vid"] + ",'ACW'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true;
                            divbtnSubmit.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; divbtnSubmit.Visible = false; }
                    }
                    else
                    {
                        divbtnSubmit.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //EnableDisable();
                    divbtnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    divbtnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if (IsApproved)
                {
                    divbtnSubmit.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            if (ddlForwardTo.SelectedIndex > 0 && txtInit.Text != "")
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    sql = "update tbl_carwash set IsReturn=0,Status=2 where  ID=" + Request.QueryString["vid"];
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ACW", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Car Wash is forward to next lavel.');", true);
                    divbtnSubmit.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    contran.Close();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select forward to and enter remark');", true);
            }
        }
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {

                sql = "";
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Request.QueryString["vid"] + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ACW'";
                bool val = Query.ShowResult.DMLanguage(sql);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ACW' AND TransactionID=" + Request.QueryString["vid"]+ " ORDER BY Datetime DESC";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvConversation.DataSource = dt;
                    gvConversation.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}