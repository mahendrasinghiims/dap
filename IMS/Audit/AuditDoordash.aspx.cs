using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class AuditDoordash : System.Web.UI.Page
    {
        private String sql;
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["date"] != null && Request.QueryString["Siteid"] != null)
                {
                    string param1Value = Request.QueryString["date"];
                    string param2Value = Request.QueryString["Siteid"];
                    Session["DEODt"] = Convert.ToDateTime(param1Value).ToString("yyyy-MM-dd");
                    Session["SId"] = param2Value;
                    FillDoordashSaleList();
                    bool shouldHideButton = true; // Replace with your condition

                    // Hide the button based on the condition
                    btnSubmit.Visible = !shouldHideButton;

                }
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                FillDoordashSaleList();
                fillForwardTo();
                FillConversation();
                if (Session["DEODt"] != null)
                    txtEntryDate.Text = Session["DEODt"].ToString();
                else
                    txtEntryDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                BindEODfile();
            }
        }
        public void BindEODfile()
        {
            string SurveyShift = "EOD Reconciliation";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(SurveyShift, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());


            string saleType = "Bulloach";
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());

            string SkipSale = "SkipSale";
            List<EODFileModel> result3 = new SalesDocProvider().GetEodFileLinksByDate(SkipSale, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());

            List<EODFileModel> combinedResult = result1.Concat(result2).Concat(result3).ToList();

            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        private void FillDoordashSaleList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_getDoordashSaleList] '" + Session["SId"].ToString() + "','" + Convert.ToDateTime(Session["DEODt"].ToString()).ToString("yyyy-MM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {

                txtDoordashSale.Text = dt.Rows[0]["DoordashSale"].ToString();
                txtBottleDeposit.Text = dt.Rows[0]["BottleDeposit"].ToString();
                txtDifference.Text = dt.Rows[0]["Difference"].ToString();
                txtTotal.Text = dt.Rows[0]["Total"].ToString();
                txtTotalRefund.Text = dt.Rows[0]["TotalRefund"].ToString();
                GetCurrentStatusOfTransaction(Convert.ToBoolean(dt.Rows[0]["IsApproved"]));
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBottleDeposit.Text != "" || txtDoordashSale.Text != "" || txtTotalRefund.Text != "")
                {
                    if (Session["EId"] != null)
                    {
                        sql = "";
                        sql = "EXEC [dbo].[usp_InsertDoordashSale] '" + Session["SId"].ToString() + "'," + txtDoordashSale.Text + "," + txtBottleDeposit.Text + "," + txtTotal.Text + "," + txtTotalRefund.Text + ",'" + txtDifference.Text + "','" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MM-dd") + "','" + Session["EId"].ToString() + "'";
                        DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        FillDoordashSaleList();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Your session expired please login again!');", true);
                    }

                }
                else
                { ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Please enter all details !');", true); }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void txtSkipSale_TextChanged(object sender, EventArgs e)
        {
            if (txtBottleDeposit.Text != "" || txtDoordashSale.Text != "")
            {
                txtTotal.Text = (Convert.ToDecimal(txtDoordashSale.Text) + Convert.ToDecimal(txtBottleDeposit.Text)).ToString();
            }
            if (!string.IsNullOrEmpty(txtDifference.Text))
            {
                txtDifference.Text = (Convert.ToDecimal(txtTotalRefund.Text) - Convert.ToDecimal(txtTotal.Text)).ToString();
            }
        }
        protected void txtTotalRefund_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDifference.Text))
            {
                txtDifference.Text = (Convert.ToDecimal(txtTotalRefund.Text) - Convert.ToDecimal(txtTotal.Text)).ToString();
            }
        }

        protected void txtBottleDeposit_TextChanged(object sender, EventArgs e)
        {
            if (txtBottleDeposit.Text != "" || txtDoordashSale.Text != "")
            {
                txtTotal.Text = (Convert.ToDecimal(txtDoordashSale.Text) + Convert.ToDecimal(txtBottleDeposit.Text)).ToString();
            }
            if (!string.IsNullOrEmpty(txtDifference.Text))
            {
                txtDifference.Text = (Convert.ToDecimal(txtTotalRefund.Text) - Convert.ToDecimal(txtTotal.Text)).ToString();
            }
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
                    sql = "update tbl_doordashsale set IsReturned=0,Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ID=" + Request.QueryString["vid"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_doordashsale set IsReturned=0,Status=3,IsApproved=1,ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ID=" + Request.QueryString["vid"];
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ADS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('doordash sales is approved.');", true);
                btnApproved.Visible = false;


            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Request.QueryString["vid"] + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ADS'";
                bool val = Query.ShowResult.DMLanguage(sql);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + Request.QueryString["vid"] + ",'ADS'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true; btnSubmit.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnSubmit.Visible = false; }
                    }
                    else
                    {
                        btnSubmit.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if (IsApproved)
                {
                    btnSubmit.Visible = false;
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

                    sql = "update tbl_doordashsale set IsReturned=0, Status=2 where  ID=" + Request.QueryString["vid"];
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ADS", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('doordash sale is forward to next level.');", true);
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
        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ADS' AND TransactionID=" + Request.QueryString["vid"]+" ORDER BY Datetime DESC";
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