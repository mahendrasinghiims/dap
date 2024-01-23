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
    public partial class AuditClaimSettle : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;
        static decimal ShortageSettlementID = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShortageSettlementID = Convert.ToInt32(Request.QueryString["vid"]);
                if (Request.QueryString["Date"] != null)
                {
                    txtClaimDate.Text = Request.QueryString["Date"].ToString();
                }
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                fillDrop();
                FillDetail();
                FillConversation();
                fillForwardTo();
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
        private void fillDrop()
        {
            sql = "EXEC [dbo].[Usp_GetAuditReturnInvoiceFile] '" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                ddlInvoice.DataSource = dt;
                ddlInvoice.DataValueField = "EODFileID";
                ddlInvoice.DataTextField = "PhysicalName";
                ddlInvoice.DataBind();
                ddlInvoice.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }
        private void FillDetail()
        {
            try
            {
                if (Request.QueryString["vid"] != null)
                {
                    int InvoiceDetailTwoID = Convert.ToInt32(Request.QueryString["vid"]);
                    sql = "";
                    sql = "EXEC [dbo].[usp_GetShortageInvoiceDetailByShortageSettlementID] " + InvoiceDetailTwoID + ",'" + Session["SId"].ToString() + "'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    if (dt.Rows.Count > 0)
                    {
                        GetCurrentStatusOfTransaction(Convert.ToBoolean(dt.Rows[0]["IsApproved"].ToString()));
                        txtinvoiveNo.Text = dt.Rows[0]["InvoiceNo"].ToString();
                        txtClaimNo.Text = dt.Rows[0]["ClaimNo"].ToString();
                        txtClaimDate.Text = dt.Rows[0]["ClaimDate"].ToString();
                        txtShortageAmount.Text = dt.Rows[0]["ShortageAmount"].ToString();
                        //ViewState["ShortQty"] = (Convert.ToDecimal(txtOrderedQty.Text) - Convert.ToDecimal(txtReceivedQty.Text)).ToString();
                        //pk_InvoiceDetailID.Value = InvoiceDetailId[0];
                        //PK_InvoiceId.Value = InvoiceDetailId[1];
                        txtItemName.Text = dt.Rows[0]["Item"].ToString();
                        //txtinvoiveNo.Text = dt.Rows[0]["InvoiceNo"].ToString();
                        pk_InvoiceDetailID.Value = InvoiceDetailTwoID.ToString();
                        PK_InvoiceId.Value = dt.Rows[0]["InvoiceId"].ToString();
                        txtClaimInvoiceNo.Text = dt.Rows[0]["ClaimInvoiceNo"].ToString();
                        txtClaimInvoiceDate.Text = dt.Rows[0]["ClaimInvoiceDate"].ToString();
                        txtPaidClaimAmt.Text = dt.Rows[0]["PaidClaimAmount"].ToString();
                        ddlStatus.SelectedValue = dt.Rows[0]["Status"].ToString();
                        ddlInvoice.SelectedValue = dt.Rows[0]["EODFileID"].ToString();
                        ddlInvoice_SelectedIndexChanged(null, null);
                        //FillShortageList();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtShortageAmount.Text != "")
            {
                if (Convert.ToDecimal(txtPaidClaimAmt.Text) <= Convert.ToDecimal(txtShortageAmount.Text))
                {
                    sql = "";
                    sql = "EXEC [dbo].[usp_InsertInvoiceShortageSettlement] " + pk_InvoiceDetailID.Value + "," + txtPaidClaimAmt.Text + ",'" + txtClaimInvoiceNo.Text + "','" + txtClaimInvoiceDate.Text + "'," + ddlStatus.SelectedValue + "," + PK_InvoiceId.Value + ",'" + ddlInvoice.SelectedValue + "'," + ShortageSettlementID + ",'" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    fillDrop();
                    //UpdateSalesStatus();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record saved successfully!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Paid claim amount should be less or equal to shortage amount');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Paid claim amount should be less or equal to shortage amount');", true);
            }
        }
        private void FillShortageList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetShortageInvoiceSettlementDetail] " + pk_InvoiceDetailID.Value + "";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grdShortageItem.DataSource = dt;
                grdShortageItem.DataBind();
            }
            //HighlightDuplicate(this.grdShortageItem);
        }
        protected void ddlInvoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                sql = "EXEC [dbo].[usp_GetInvoiceFileListByEOD] '" + ddlInvoice.SelectedValue + "','" + Session["SId"].ToString() + "'";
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
                    sql = "update Tbl_InvoiceShortageSettlement set IsReturn=0,App1Comment='" + txtInit.Text + "', AuditStatus=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ShortageSettlementID=" + ShortageSettlementID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_InvoiceShortageSettlement set IsReturn=0,App2Comment='" + txtInit.Text + "', AuditStatus=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ShortageSettlementID=" + ShortageSettlementID;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ARI", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Return Invoice is approved.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch (Exception ex)
            {
                tran.Rollback();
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
                    sql = "update Tbl_InvoiceShortageSettlement set IsReturn=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',AuditStatus=1 where  ShortageSettlementID=" + ShortageSettlementID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_InvoiceShortageSettlement set IsReturn=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',AuditStatus=1 where  ShortageSettlementID=" + ShortageSettlementID;
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ARI", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Return Invoice is returned back to initiator.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch
            {
                tran.Rollback();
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

                    sql = "update Tbl_InvoiceShortageSettlement set IsReturn=0,App1Comment='" + txtInit.Text + "', AuditStatus=2 where  ShortageSettlementID=" + ShortageSettlementID;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ARI", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Return Invoice is forward to next level.');", true);
                    btnApproved.Visible = false;
                    //btnReturn.Visible = false;
                    btnForwardToManagement.Visible = false;

                }
                catch (Exception ex)
                {
                    tran.Rollback();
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
                sql = "EXEC [dbo].[usp_InsertConversation]  " + ShortageSettlementID + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ARI'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ARI' AND TransactionID=" + ShortageSettlementID;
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

                sql = "update Tbl_InvoiceShortageSettlement set IsReturn=0, AuditStatus=4 where  ShortageSettlementID=" + ShortageSettlementID;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ARI", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Return Invoice is forward to next level.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
            }
        }
        private void DisableControl()
        {
            txtClaimInvoiceNo.Enabled = false;
            txtClaimInvoiceDate.Enabled = false;
            txtPaidClaimAmt.Enabled = false;
            ddlStatus.Enabled = false;
            ddlInvoice.Enabled = false;
        }
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + ShortageSettlementID + ",'ARI'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true;
                            btnSubmit.Visible = true;
                            DisableControl();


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
    }
}