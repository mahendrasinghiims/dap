using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;
using System.IO;


namespace IMS.EOD
{
    public partial class ReturnInventoryList : System.Web.UI.Page
    {
        private SqlDatabase db; string sql = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] != null)
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (!IsPostBack)
                {
                    DateTime date = new DateTime();
                    if (Request.QueryString["returninvoiceId"] != null)
                    {
                        if (Request.QueryString["SId"] != null && Session["SId"] == null || Session["SId"].ToString() == "0") { Session["SId"] = Request.QueryString["SId"]; }
                        sql = "EXEC [dbo].[usp_GetReturnInvoiceDetails] '" + Request.QueryString["returninvoiceId"] + "'";
                        DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        if (dt.Rows.Count > 0)
                        {
                            Session["EODDt"] = dt.Rows[0]["InvoiceDate"].ToString();
                            BindGridview();
                            fillDrop();
                            txtInvNo.Text = dt.Rows[0]["InvoiceNo"].ToString();
                            txtInvDate.Text = dt.Rows[0]["InvoiceDate"].ToString();
                            txtInvAmt.Text = dt.Rows[0]["InvoiceAmount"].ToString();
                            txtInvGSTAmt.Text = dt.Rows[0]["InvoiceGST"].ToString();
                            txtTotalInvAmount.Text = dt.Rows[0]["TotalInvoiceAmount"].ToString();
                            ddlInvoiceList.SelectedValue = dt.Rows[0]["EODFileID"].ToString();
                            date = Convert.ToDateTime(dt.Rows[0]["InvoiceDate"].ToString());
                           
                        }
                    }
                    else
                    {
                        if (Session["EODDt"] != null || Session["DEODt"] != null)
                        {
                            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                            BindGridview();
                            fillDrop();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('please select the date from dashboard !');", true);
                        }

                        if (Session["EODDt"] != null)
                        {
                            date = Convert.ToDateTime(Session["EODDt"]);
                        }
                        if (Session["DEODt"] != null)
                        {
                            date = Convert.ToDateTime(Session["DEODt"]);
                        }
                    }
                    DisableEnable(date);
                }
            }
            else { Response.Redirect("../default.aspx"); }
        }
        private void DisableEnable(DateTime dt)
        {
            
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + dt + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        private void fillDrop()
        {
            if (Session["EODDt"] != null || Session["DEODt"] != null)
            {
                sql = "EXEC [dbo].[Usp_GetReturnInvoiceFileReturnInvoice] '" + Session["SId"].ToString() + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                ddlInvoiceList.Items.Clear();
                if (dt.Rows.Count > 0)
                {
                    ddlInvoiceList.DataSource = dt;
                    ddlInvoiceList.DataValueField = "EODFileID";
                    ddlInvoiceList.DataTextField = "PhysicalName";
                    ddlInvoiceList.DataBind();
                    ddlInvoiceList.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                else
                { ddlInvoiceList.Items.Insert(0, new ListItem("---Select---", "0")); }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('please select the date from dashboard !');", true);
            }
        }
        private void BindGridview()
        {
            //string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            //using (SqlConnection con = new SqlConnection(CS))
            //{
            //    SqlCommand cmd = new SqlCommand("Usp_GetReturnInventoryList", con);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    con.Open();
            //    DataSet ds = new DataSet();                
            //    gvReturnInventory.DataSource = cmd.ExecuteReader();
            //    gvReturnInventory.DataBind();
            //}

            sql = "EXEC [dbo].[Usp_GetReturnInventoryList] '" + Session["SId"].ToString() + "'";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvReturnInventory.DataSource = ds.Tables[0];
                gvReturnInventory.DataBind();
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                gvReturnSummary.DataSource = ds.Tables[1];
                gvReturnSummary.DataBind();
            }
        }
        private void UploadFile()
        {

            int rowcount = 0;
            foreach (GridViewRow item in gvReturnInventory.Rows)
            {
                CheckBox chk = (CheckBox)item.FindControl("chk");
                if (chk.Checked == true)
                {
                    decimal ReturnSettleQty = 0M;
                    TextBox txtReturnSettleQty = (TextBox)item.FindControl("txtReturnSettleQty");
                    Label lblItem = (Label)item.FindControl("lblItem");
                    Label lblComvalue = (Label)item.FindControl("lblComvalue");
                    Label lblCategory = (Label)item.FindControl("lblCategory");
                    Label lblStockPointID = (Label)item.FindControl("lblStockPointID");
                    //if (lblStockPointID.Text.Trim() == "1")
                    //{
                    if (lblCategory.Text.Trim() == "2")
                    {
                        ReturnSettleQty = Convert.ToDecimal(txtReturnSettleQty.Text);
                    }
                    else
                    {
                        ReturnSettleQty = Convert.ToDecimal(txtReturnSettleQty.Text) * Convert.ToDecimal(lblComvalue.Text);
                    }
                    //}
                    rowcount++;
                    if (ReturnSettleQty > 0)
                    {
                        Query.ShowResult.DMLanguage("INSERT INTO Tbl_ReturnInventory(PhysicalInventoryDetailID,InvoiceFile,InvoiceNo,InvoiceDate,InvoiceGST,InvoiceAmount,TotalInvoiceAmount,CreatedDate,EODFileID,ReturnSettleQty,Pk_ItemId,SiteCode,PhysicalInventoryDocDate,App1,App2,InitiateBy,IsApproved,AuditStatus) VALUES('" + item.Cells[10].Text + "','" + ddlInvoiceList.SelectedItem + "','" + txtInvNo.Text + "','" + txtInvDate.Text + "','" + txtInvGSTAmt.Text + "','" + txtInvAmt.Text + "','" + txtTotalInvAmount.Text + "','" + System.DateTime.Now.ToString("yyyy-MM-dd") + "','" + ddlInvoiceList.SelectedValue + "','" + ReturnSettleQty + "','" + lblItem.Text + "','" + Session["SId"].ToString() + "','" + item.Cells[9].Text + "','EMP00005','EMP000030','" + Session["EId"].ToString() + "',0,0)");
                    }
                }
            }
            if (rowcount > 0)

            {
                BindGridview();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record saved successfylly !');", true);
            }
            else { ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('please select at leat one row !');", true); }
            txtInvAmt.Text = "";
            txtInvDate.Text = "";
            txtInvGSTAmt.Text = "";
            txtInvNo.Text = "";
            txtTotalInvAmount.Text = "";
        }
        protected void btnInvAttach_Click(object sender, EventArgs e)
        {
            int row = 0;
            foreach (GridViewRow item in gvReturnInventory.Rows)
            {
                CheckBox chk = (CheckBox)item.FindControl("chk");
                if (chk.Checked == true)
                {
                    TextBox txtReturnSettleQty = (TextBox)item.FindControl("txtReturnSettleQty");
                    if (String.IsNullOrEmpty(txtReturnSettleQty.Text))
                    {
                        row++;
                    }
                }
            }
            if (row == 0)
            {
                UploadFile();
                fillDrop();
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('please enter settle qty !');", true);
            }
        }
        protected void txtInvAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtInvAmt.Text.Trim() == "") txtInvAmt.Text = "0.00"; if (txtInvGSTAmt.Text.Trim() == "") txtInvGSTAmt.Text = "0.00";
            txtTotalInvAmount.Text = (Convert.ToDouble(txtInvAmt.Text) + Convert.ToDouble(txtInvGSTAmt.Text)).ToString("0.00");
        }
        protected void txtInvGSTAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtInvAmt.Text.Trim() == "") txtInvAmt.Text = "0.00"; if (txtInvGSTAmt.Text.Trim() == "") txtInvGSTAmt.Text = "0.00";
            txtTotalInvAmount.Text = (Convert.ToDouble(txtInvAmt.Text) + Convert.ToDouble(txtInvGSTAmt.Text)).ToString("0.00");
        }

        protected void ddlInvoiceList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                sql = "EXEC [dbo].[usp_GetInvoiceFileListByEOD] '" + ddlInvoiceList.SelectedValue + "','" + Session["SId"].ToString() + "'";
                dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0 && dt != null)
                {
                    dlImg.DataSource = dt;
                    dlImg.DataBind();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}