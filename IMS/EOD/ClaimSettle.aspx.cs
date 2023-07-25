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
                FillDetail();
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                fillDrop();
            }
        }
        private void fillDrop()
        {
            sql = "EXEC [dbo].[Usp_GetReturnInvoiceFile] '" + txtClaimDate.Text + "','" + Session["SId"].ToString() + "'";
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
                {
                    int InvoiceDetailTwoID = Convert.ToInt32(Request.QueryString["InvoiceDetailTwoID"]);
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
                        ViewState["InvoiceDetailID"]= dt.Rows[0]["InvoiceDetailID"].ToString();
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
            if (Convert.ToDecimal(txtPaidClaimAmt.Text) <= Convert.ToDecimal(txtShortageAmount.Text))
            {
                sql = "";
                sql = "EXEC [dbo].[usp_InsertInvoiceShortageSettlement] " + pk_InvoiceDetailID.Value + "," + txtPaidClaimAmt.Text + ",'" + txtClaimInvoiceNo.Text + "','" + txtClaimInvoiceDate.Text + "'," + ddlStatus.SelectedValue + "," + PK_InvoiceId.Value + ",'" + ddlInvoice.SelectedValue + "',0,'" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','"+txtClaimNo.Text+"','"+txtClaimDate.Text+"','"+ ViewState["InvoiceDetailID"].ToString()+ "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                fillDrop();
                //if (dt.Rows.Count > 0)
                //{
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!'); window.location='" + Request.ApplicationPath + "/EOD/ShortagClaimedList.aspx';", true);
                //}
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Paid claim amount should be less or equal to shortage amount');", true);
            }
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
    }
}