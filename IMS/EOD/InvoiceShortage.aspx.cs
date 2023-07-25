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
    public partial class InvoiceShortage : System.Web.UI.Page
    {
        private String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                FillShortageList();
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtClaimDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        private void FillShortageList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetShortageList] '"+Session["SId"].ToString()+"'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grdShortageItem.DataSource = dt;
                grdShortageItem.DataBind();
            }
        }
        protected void grdShortageItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    string[] InvoiceDetailId = e.CommandArgument.ToString().Split(new char[] { ',' });
                    int InvoiceDetailsId = Convert.ToInt32(InvoiceDetailId[0]);
                    int InvoiceId = Convert.ToInt32(InvoiceDetailId[1]);
                    sql = "";
                    sql = "EXEC [dbo].[usp_GetShortageInvoiceDetails] " + InvoiceId + "," + InvoiceDetailsId + ",'"+Session["SId"].ToString()+"'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    if (dt.Rows.Count > 0)
                    {
                        txtinvoiveNo.Text = dt.Rows[0]["InvoiceNo"].ToString();
                        txtOrderedQty.Text = dt.Rows[0]["Qty"].ToString();
                        txtReceivedQty.Text = dt.Rows[0]["RecievedQty"].ToString();
                        txtShortQty.Text = (Convert.ToDecimal(txtOrderedQty.Text) - Convert.ToDecimal(txtReceivedQty.Text)).ToString();
                        ViewState["ShortQty"] = (Convert.ToDecimal(txtOrderedQty.Text) - Convert.ToDecimal(txtReceivedQty.Text)).ToString();
                        pk_InvoiceDetailID.Value = InvoiceDetailId[0];
                        PK_InvoiceId.Value = InvoiceDetailId[1];
                        txtItemName.Text = dt.Rows[0]["Item"].ToString();
                        //txtinvoiveNo.Text = dt.Rows[0]["InvoiceNo"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void txtGST_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtShortQty.Text != "" && txtItemRate.Text != "" && txtGST.Text != "")
                {
                    txtTotalAmt.Text = ((Convert.ToDecimal(txtShortQty.Text) * Convert.ToDecimal(txtItemRate.Text)) + Convert.ToDecimal(txtGST.Text)).ToString();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToDecimal(txtShortQty.Text) <= (Convert.ToDecimal(ViewState["ShortQty"])))
                {
                    sql = "";
                    sql = "EXEC [dbo].[usp_InsertInvoiceShortageTwo] " + pk_InvoiceDetailID.Value + "," + PK_InvoiceId.Value + "," + txtShortQty.Text + "," + txtItemRate.Text + "," + txtGST.Text + "," + txtTotalAmt.Text + ",'" + txtClaimNo.Text + "','" + txtClaimDate.Text + "'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    if (dt.Rows.Count > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!'); window.location='" + Request.ApplicationPath + "/EOD/InvoiceShortage.aspx';", true);
                    }
                    FillShortageList();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Please check short qty !'); window.location='" + Request.ApplicationPath + "/EOD/InvoiceShortage.aspx';", true);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void grdShortageItem_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdShortageItem.PageIndex = e.NewPageIndex;
            FillShortageList();
        }
    }
}