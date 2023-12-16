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

namespace IMS.Audit
{
    public partial class AuditReturnInventoryList : System.Web.UI.Page
    {
        private SqlDatabase db; string sql = "";
        SqlConnection contran; SqlCommand cmd;
        String field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;
        static decimal ReturnInventoryID = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] != null)
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (!IsPostBack)
                {
                    fillDrop();
                    ReturnInventoryID = Convert.ToDecimal(Request.QueryString["vid"].ToString());
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    BindGridview();
                    //GetCurrentStatusOfTransaction();
                    FillConversation();
                    fillForwardTo();
                }
            }
            else { Response.Redirect("../default.aspx"); }
        }
        private void fillDrop()
        {

            sql = "EXEC [dbo].[Usp_GetAuditReturnInvoiceFileReturnInvoice] '" + Session["SId"].ToString() + "'";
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
            string Date = Request.QueryString["Date"].ToString();
            string vid = Request.QueryString["vid"].ToString();
            sql = "EXEC [dbo].[Usp_GetReturnInventoryListForAudit] '" + Session["SId"].ToString() + "','" + Date + "'," + vid + "";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                GetCurrentStatusOfTransaction(Convert.ToBoolean(ds.Tables[0].Rows[0]["isapproved"].ToString()));
                gvReturnInventory.DataSource = ds.Tables[0];
                gvReturnInventory.DataBind();
                txtInvNo.Text = ds.Tables[0].Rows[0]["InvoiceNo"].ToString();
                txtInvDate.Text = ds.Tables[0].Rows[0]["InvoiceDate"].ToString();
                txtInvAmt.Text = ds.Tables[0].Rows[0]["InvoiceAmount"].ToString();
                txtTotalInvAmount.Text = ds.Tables[0].Rows[0]["TotalInvoiceAmount"].ToString();
                txtInvGSTAmt.Text = ds.Tables[0].Rows[0]["InvoiceGST"].ToString();
                ddlInvoiceList.SelectedValue = ds.Tables[0].Rows[0]["EODFileID"].ToString();
                ddlInvoiceList_SelectedIndexChanged(null, null);
            }
            //if (ds.Tables[1].Rows.Count > 0)
            //{
            //    gvReturnSummary.DataSource = ds.Tables[1];
            //    gvReturnSummary.DataBind();
            //}
        }
        private void UploadFile()
        {
            //string filePath = null;
            //string file = "";
            //string fileName = null;
            //if (fuInv.PostedFile != null)
            //{
            //    if (fuInv.PostedFile.FileName != "" && fuInv.PostedFile.FileName != null)
            //    {
            //        string imgType = fuInv.PostedFile.ContentType;
            //        string imgName = fuInv.PostedFile.FileName.ToString();
            //        if (imgName != "" && fuInv.PostedFile.FileName != null)
            //        {
            //            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //            {
            //                fileName = fuInv.PostedFile.FileName.ToString().Substring(fuInv.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                file = DateTime.Now.ToString("yyMMddhhmmss") + "_Return_Invoices" + Path.GetExtension(fileName);
            //                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                if (File.Exists(filePath))
            //                    File.Delete(filePath);
            //                fuInv.PostedFile.SaveAs(filePath);

            //            }

            //        }
            //    }
            //}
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
                        if (txtReturnSettleQty.Text != "")
                            ReturnSettleQty = Convert.ToDecimal(txtReturnSettleQty.Text) * Convert.ToDecimal(lblComvalue.Text);
                        else
                            ReturnSettleQty = 0;
                    }
                    //}
                    rowcount++;
                    Query.ShowResult.DMLanguage("INSERT INTO Tbl_ReturnInventory(PhysicalInventoryDetailID,InvoiceFile,InvoiceNo,InvoiceDate,InvoiceGST,InvoiceAmount,TotalInvoiceAmount,CreatedDate,EODFileID,ReturnSettleQty,Pk_ItemId,SiteCode,PhysicalInventoryDocDate) VALUES('" + item.Cells[8].Text + "','" + ddlInvoiceList.SelectedItem + "','" + txtInvNo.Text + "','" + txtInvDate.Text + "','" + txtInvGSTAmt.Text + "','" + txtInvAmt.Text + "','" + txtTotalInvAmount.Text + "','" + System.DateTime.Now.ToString("yyyy-MM-dd") + "','" + ddlInvoiceList.SelectedValue + "','" + ReturnSettleQty + "','" + lblItem.Text + "','" + Session["SId"].ToString() + "','" + item.Cells[7].Text + "')");
                    //UpdateSalesStatus();
                }

            }
            if (rowcount > 0)

            {
                BindGridview();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record saved successfylly !');", true);
            }
            else { ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('please select at leat one row !');", true); }
            //txtInvAmt.Text = "";
            //txtInvDate.Text = "";
            //txtInvGSTAmt.Text = "";
            //txtInvNo.Text = "";
            //txtTotalInvAmount.Text = "";
        }
        protected void btnInvAttach_Click(object sender, EventArgs e)
        {
            UploadFile();
            fillDrop();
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
                    sql = "update Tbl_ReturnInventory set IsReturn=0,App1Comment='" + txtInit.Text + "', AuditStatus=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ReturnInventoryID=" + ReturnInventoryID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_ReturnInventory set IsReturn=0,App2Comment='" + txtInit.Text + "', AuditStatus=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ReturnInventoryID=" + ReturnInventoryID;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ACI", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Credit Invoice is approved.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update Tbl_ReturnInventory set IsReturn=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',AuditStatus=1 where  ReturnInventoryID=" + ReturnInventoryID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_ReturnInventory set IsReturn=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',AuditStatus=1 where  ReturnInventoryID=" + ReturnInventoryID;
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ACI", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Credit Invoice is returned back to initiator.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch
            {
                tran.Rollback();
                contran.Close();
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

                    sql = "update Tbl_ReturnInventory set IsReturn=0,App1Comment='" + txtInit.Text + "', AuditStatus=2 where  ReturnInventoryID=" + ReturnInventoryID;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ACI", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Credit Invoice is forward to next level.');", true);
                    btnApproved.Visible = false;
                    //btnReturn.Visible = false;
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
                sql = "EXEC [dbo].[usp_InsertConversation]  " + ReturnInventoryID + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ACI'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ACI' AND TransactionID=" + ReturnInventoryID;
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
        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                sql = "update Tbl_ReturnInventory set IsReturn=0, AuditStatus=4 where  ReturnInventoryID=" + ReturnInventoryID;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ACI", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Credit Invoice is forward  to next level.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void DisableControl()
        {
            txtInvNo.Enabled = false;
            txtInvDate.Enabled = false;
            txtInvAmt.Enabled = false;
            txtInvGSTAmt.Enabled = false;
            txtTotalInvAmount.Enabled = false;
            ddlInvoiceList.Enabled = false;
            foreach (GridViewRow fr in gvReturnInventory.Rows)
            {
                ((TextBox)fr.FindControl("txtReturnSettleQty")).ReadOnly=true;
            }
        }        
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + ReturnInventoryID + ",'ACI'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true;
                            btnInvAttach.Visible = true;
                            DisableControl();


                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnInvAttach.Visible = false; }
                    }
                    else
                    {
                        btnInvAttach.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else
                {
                    btnInvAttach.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if (IsApproved)
                {
                    btnInvAttach.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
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
    }
}