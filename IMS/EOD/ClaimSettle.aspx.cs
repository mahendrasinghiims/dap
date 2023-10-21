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

namespace IMS.EOD
{
    public partial class ClaimSettle : System.Web.UI.Page
    {
        private String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["SId"] != null)
                {
                    FillDetail();
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    fillDrop();
                }
            }
        }
        private void fillDrop()
        {
            sql = "EXEC [dbo].[Usp_GetReturnInvoiceFile] '" + Convert.ToDateTime(txtClaimDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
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
                if (Request.QueryString["InvoiceDetailTwoID"] != null)
                {  int InvoiceDetailTwoID = Convert.ToInt32(Request.QueryString["InvoiceDetailTwoID"]);
                    sql = "";
                    sql = "EXEC [dbo].[usp_GetShortageInvoiceDetailsTwo] " + InvoiceDetailTwoID + ",'" + Session["SId"].ToString() + "'";
            
                          DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    if (dt.Rows.Count > 0)
                    {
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
                        ViewState["InvoiceDetailID"] = dt.Rows[0]["InvoiceDetailID"].ToString();
                        FillShortageList();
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
            if (txtPaidClaimAmt.Text != ""&& txtClaimInvoiceDate.Text != "")
            {
                if (Convert.ToDecimal(txtPaidClaimAmt.Text) <= Convert.ToDecimal(txtShortageAmount.Text))
                {
                    int ShortageSettlementID = 0;
                    if (ViewState["ShortageSettlementID"] != null)
                    {
                        ShortageSettlementID = Convert.ToInt32(ViewState["ShortageSettlementID"]);
                    }
                    sql = "";
                    sql = "EXEC [dbo].[usp_InsertInvoiceShortageSettlement] " + pk_InvoiceDetailID.Value + "," + txtPaidClaimAmt.Text + ",'" + txtClaimInvoiceNo.Text + "','" + Convert.ToDateTime(txtClaimInvoiceDate.Text).ToString("yyyy-MM-dd") + "'," + ddlStatus.SelectedValue + "," + PK_InvoiceId.Value + ",'" + ddlInvoice.SelectedValue + "'," + ShortageSettlementID + ",'" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','" + txtClaimNo.Text + "','" + Convert.ToDateTime(txtClaimDate.Text).ToString("yyyy-MM-dd") + "','" + ViewState["InvoiceDetailID"].ToString() + "','Insert'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    fillDrop();
                    //if (dt.Rows.Count > 0)
                    //{
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!'); window.location='" + Request.ApplicationPath + "../EOD/ShortagClaimedList.aspx';", true);
                    //}
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Paid claim amount should be less or equal to shortage amount');", true);
                }
            }
            else
            { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter Paid claim amount.');", true); }
        }
        private void FillShortageList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetShortageInvoiceSettlementDetail] " + pk_InvoiceDetailID.Value + ",'" + Session["SId"].ToString() + "'";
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
        protected void lnkSelect(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            try
            {
                int ShortageSettlementID = Convert.ToInt32(e.CommandArgument.ToString());
                if (Request.QueryString["InvoiceDetailTwoID"] != null)
                {
                    int InvoiceDetailTwoID = Convert.ToInt32(Request.QueryString["InvoiceDetailTwoID"]);
                    sql = "";
                    sql = "EXEC [dbo].[usp_GetShortageInvoiceListDetail] " + InvoiceDetailTwoID + ",'" + Session["SId"].ToString() + "'," + ShortageSettlementID + "";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    if (dt.Rows.Count > 0)
                    {
                        fillDrop();
                        txtinvoiveNo.Text = dt.Rows[0]["InvoiceNo"].ToString();
                        txtClaimNo.Text = dt.Rows[0]["ClaimNo"].ToString();
                        txtClaimDate.Text = dt.Rows[0]["ClaimDate"].ToString();
                        txtShortageAmount.Text = dt.Rows[0]["ShortageAmount"].ToString();
                        txtItemName.Text = dt.Rows[0]["Item"].ToString();
                        pk_InvoiceDetailID.Value = InvoiceDetailTwoID.ToString();
                        PK_InvoiceId.Value = dt.Rows[0]["InvoiceId"].ToString();
                        txtPaidClaimAmt.Text = dt.Rows[0]["PaidClaimAmount"].ToString();
                        txtClaimInvoiceNo.Text = dt.Rows[0]["ClaimInvoiceNo"].ToString();
                        txtClaimInvoiceDate.Text = dt.Rows[0]["ClaimInvoiceDate"].ToString();
                        ddlStatus.SelectedValue = dt.Rows[0]["Status"].ToString();
                        ddlInvoice.SelectedValue = dt.Rows[0]["EODFileId"].ToString();
                        ViewState["ShortageSettlementID"] = ShortageSettlementID;
                        btnDeleet.Visible = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        protected void btnDeleet_Click(object sender, EventArgs e)
        {
            try
            {
                int ShortageSettlementID = 0;
                if (ViewState["ShortageSettlementID"] != null)
                {
                    ShortageSettlementID = Convert.ToInt32(ViewState["ShortageSettlementID"]);
                    sql = "";
                    sql = "EXEC [dbo].[usp_InsertInvoiceShortageSettlement] " + pk_InvoiceDetailID.Value + "," + txtPaidClaimAmt.Text + ",'" + txtClaimInvoiceNo.Text + "','" + Convert.ToDateTime(txtClaimInvoiceDate.Text).ToString("yyyy-MM-dd") + "'," + ddlStatus.SelectedValue + "," + PK_InvoiceId.Value + ",'" + ddlInvoice.SelectedValue + "'," + ShortageSettlementID + ",'" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','" + txtClaimNo.Text + "','" + Convert.ToDateTime(txtClaimDate.Text).ToString("yyyy-MM-dd") + "','" + ViewState["InvoiceDetailID"].ToString() + "','Delete'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    fillDrop();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record delete successfully!'); window.location='" + Request.ApplicationPath + "../EOD/ShortagClaimedList.aspx';", true);
                }
               else
                { ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Please select row!');", true); }

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}