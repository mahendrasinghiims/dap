using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Mobile
{
    public partial class CreditCardVoucher : System.Web.UI.Page
    {
        DataTable dtCard = new DataTable();
        DataTable dtNo = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserId"] != null)
                {                   
                    Query.ShowResult.DMLanguage("IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CreditCardExp' AND COLUMN_NAME = 'Tips') BEGIN ALTER TABLE [CreditCardExp] ADD [Tips] DECIMAL(18,2) DEFAULT 0 END");
                    dtNo = Query.ShowResult.FetchDataTable("SELECT MAX(SNo)+1 AS SNo FROM [CreditCardExp]");
                    if (dtNo != null)
                    {
                        if (dtNo.Rows.Count > 0)
                        {
                            txtVNo.Text = "BD" +  DateTime.Now.ToString("yyMMdd") + "/" + dtNo.Rows[0]["SNo"].ToString();
                        }
                        else
                        {
                            txtVNo.Text = "BD" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
                        }
                        dtNo.Clear();
                        dtNo.Dispose();
                    }
                    
                    Query.FillDDNon(ddlCrCard, "SELECT Particular,CM.CrCardNo FROM [CreditCardMaster] CM INNER JOIN tbl_UserCreditCardMappin SRM ON CM.CrCardNo=SRM.CrCardNo WHERE SRM.UserId = '" + Session["UserId"] + "' ", "Particular", "CrCardNo");
                    ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
                    Query.FillDDNon(ddlVendor, "SELECT [VendorCode],[VendorName] FROM [tbl_LocalVendor] ORDER BY [VendorName]", "VendorName", "VendorCode");
                    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                    if(Session["creditcard"]!=null)
                    {
                        ddlCrCard.SelectedValue = Session["creditcard"].ToString();
                        ddlCrCard_SelectedIndexChanged(null,null);
                    }
                    BindGridview();
                }
                else
                {
                    Response.Redirect("../Default.aspx");
                }                
            }
        }
        private void BindGridview()
        {
            dtCard = Query.ShowResult.FetchDataTable("SELECT CE.[SNo],[Company],[dbo].[udf_Site](CE.[SiteId]) AS [SiteId],CE.[SiteId] AS [SiteIds],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],23) AS [VoucherDate],CONVERT(VARCHAR(20),[TransDate], 23) AS[TransDate], CM.Particular AS[CrCardNm], CE.[CrCardNo],[dbo].[udf_LocalVendor]([Vendor]) AS[Vendor],[Vendor] AS[Vendors],[VendorDocNo],[TransAmt],[GST],[PST],[Tips],[NetAmt],CE.[Particular],CE.[CreateDt],CE.[CardStatus],[ReconcileStatus],[EXPLink] FROM CreditCardExp CE Inner Join CreditCardMaster CM ON CE.CrCardNo = CM.CrCardNo WHERE CE.CrCardNo='" + ddlCrCard.SelectedValue + "' Order by TransDate DESC");
            if (dtCard != null)
            {
                gvCrCard.DataSource = dtCard;
                gvCrCard.DataBind();

            }
            else
            {
                gvCrCard.DataSource = gvCrCard.EmptyDataText;
                gvCrCard.DataBind();
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && txtTransDate.Text.Trim() != "" && ddlCrCard.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtCrCardNo.Text.Trim() != "" && txtTransAmount.Text.Trim() != "" && txtGST.Text.Trim() != "" && txtPST.Text.Trim() != "" && txtTips.Text.Trim() != "" && txtNetAmt.Text.Trim() != "")
            {
                DataTable dts = Query.ShowResult.FetchDataTable("SELECT SNo FROM [CreditCardMaster] WHERE [CrCardNo]='" + ddlCrCard.SelectedValue + "' AND [CrCardNo]='" + txtCrCardNo.Text + "'");
                if (dts != null && dts.Rows.Count > 0)
                {
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardExp] ([Company],[SiteId],[VoucherNo],[VoucherDate],[TransDate],[CrCardNm],[CrCardNo],[Vendor],[VendorDocNo],[TransAmt],[GST],[PST],[Tips],[NetAmt],[Particular],[CreateDt],[CardStatus],[ReconcileStatus],[CrCardSNo],[EXPLink]) VALUES('" + "V001" + "','0','" + txtVNo.Text + "','" + txtDate.Text + "','" + txtTransDate.Text + "','" + ddlCrCard.SelectedValue + "','" + txtCrCardNo.Text + "','" + ddlVendor.SelectedValue + "','V001','" + txtTransAmount.Text + "','" + txtGST.Text + "','" + txtPST.Text + "','" + txtTips.Text + "','" + txtNetAmt.Text + "','" + txtParticular.Text + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "'," + 0 + "," + 0 + ",'" + dts.Rows[0]["SNo"] + "','NA')"))
                    {
                        BindGridview();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Successfully saved !');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
                }
            }
        }

        protected void ddlCrCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCrCard.SelectedIndex > 0)
            {
                //Query.FillDDNon(ddlSite, "SELECT distinct SRM.SiteId AS SiteCode,dbo.udf_Site(SRM.SiteId)SiteName FROM [CreditCardMaster] CM INNER JOIN tbl_SiteCreditCardMapping SRM ON CM.CrCardNo=SRM.CreditCardNo WHERE cm.CrCardNo = '" + ddlCrCard.SelectedValue + "' AND[CardStatus] = 1", "SiteName", "SiteCode");
                //Query.FillDDNon(ddlSite, "SELECT distinct SiteId AS SiteCode,dbo.udf_Site(SiteId)SiteName FROM [CreditCardMaster] WHERE CrCardNo = '" + ddlCrCard.SelectedValue + "' AND[CardStatus] = 1", "SiteName", "SiteCode");
                //ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                dtCard = Query.ShowResult.FetchDataTable("SELECT [CrCardNo] FROM [CreditCardMaster] WHERE  [CrCardNo]='" + ddlCrCard.SelectedValue + "'");
                if (dtCard != null)
                {
                    if (dtCard.Rows.Count > 0)
                    {
                        txtCrCardNo.Text = dtCard.Rows[0]["CrCardNo"].ToString();
                    }
                    else
                    {
                        txtCrCardNo.Text = "";
                    }
                }
                Session["creditcard"] = ddlCrCard.SelectedValue;
                BindGridview();
            }
            else
            {
                txtCrCardNo.Text = "";
            }
        }

        protected void txtTransAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTransAmount.Text.Trim() == "") txtTransAmount.Text = "0.00";
            if (txtGST.Text.Trim() == "") txtGST.Text = "0.00";
            if (txtPST.Text.Trim() == "") txtPST.Text = "0.00";
            if (txtTips.Text.Trim() == "") txtTips.Text = "0.00";

            if (sender != null && ((Control)sender).ID == "txtTransAmount")
            {
                // Formula: Gst = Gross amount/105*5
                double gross = Convert.ToDouble(txtTransAmount.Text);
                txtGST.Text = (gross / 105 * 5).ToString("0.00");
            }
            
            // Formula: Net amount = Gross amount - (GST+PST+Tip)
            txtNetAmt.Text = (Convert.ToDouble(txtTransAmount.Text) - (Convert.ToDouble(txtGST.Text) + Convert.ToDouble(txtPST.Text) + Convert.ToDouble(txtTips.Text))).ToString("0.00");
        }

        protected void gvCrCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ddlSite.SelectedValue = (gvCrCard.SelectedRow.FindControl("hfgSite") as HiddenField).Value;
            Query.FillDDNon(ddlVendor, "SELECT [VendorCode],[VendorName] FROM [tbl_LocalVendor]  ORDER BY [VendorName]", "VendorName", "VendorCode");
            ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlVendor.SelectedValue = (gvCrCard.SelectedRow.FindControl("hfgVendor") as HiddenField).Value;
            hfSNo.Value = (gvCrCard.SelectedRow.FindControl("hfgSNo") as HiddenField).Value;
            txtTransDate.Text = (gvCrCard.SelectedRow.FindControl("lblgTransDate") as Label).Text.Replace(" ", "-");
            //Query.FillDDNon(ddlCrCard, "SELECT [CrCardNm],[CrCardNm] AS [crCode] FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [CrCardNm]", "CrCardNm", "crCode");
            //ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlCrCard.SelectedValue = (gvCrCard.SelectedRow.FindControl("hfgcrCard") as HiddenField).Value;
            txtCrCardNo.Text = (gvCrCard.SelectedRow.FindControl("lblgCrCardNo") as Label).Text;
            txtVNo.Text = (gvCrCard.SelectedRow.FindControl("hfgVNo") as HiddenField).Value;
            txtDate.Text = (gvCrCard.SelectedRow.FindControl("hfgVDate") as HiddenField).Value.Replace(" ", "-");
            //txtVDocNo.Text = (gvCrCard.SelectedRow.FindControl("lblgDocNo") as Label).Text;
            txtTransAmount.Text = (gvCrCard.SelectedRow.FindControl("lblgAmt") as Label).Text;
            txtGST.Text = (gvCrCard.SelectedRow.FindControl("lblgGst") as Label).Text;
            txtPST.Text = (gvCrCard.SelectedRow.FindControl("lblgPst") as Label).Text;
            txtTips.Text = (gvCrCard.SelectedRow.FindControl("hfgTips") as HiddenField).Value;
            txtNetAmt.Text = (gvCrCard.SelectedRow.FindControl("lblgNetAmt") as Label).Text;
            txtParticular.Text = (gvCrCard.SelectedRow.FindControl("lblgParticular") as Label).Text;
            //ViewState["explink"] = (gvCrCard.SelectedRow.FindControl("hfglink") as HiddenField).Value;
            btnCreate.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDelete.Style["display"] = "inline-block";
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && txtTransDate.Text.Trim() != "" && ddlCrCard.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtCrCardNo.Text.Trim() != "" && txtTransAmount.Text.Trim() != "" && txtGST.Text.Trim() != "" && txtPST.Text.Trim() != "" && txtTips.Text.Trim() != "" && txtNetAmt.Text.Trim() != "")
            {
                if (Query.ShowResult.DMLanguage("DELETE FROM [CreditCardExp] WHERE [SNo]='" + hfSNo.Value + "'"))
                {
                    BindGridview();
                    btnCreate.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "none";
                    btnDelete.Style["display"] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully.');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && txtTransDate.Text.Trim() != "" && ddlCrCard.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtCrCardNo.Text.Trim() != "" && txtTransAmount.Text.Trim() != "" && txtGST.Text.Trim() != "" && txtPST.Text.Trim() != "" && txtTips.Text.Trim() != "" && txtNetAmt.Text.Trim() != "")
            {
                string filePath = "";
                string file = "";
                
                if (Query.ShowResult.DMLanguage("UPDATE [CreditCardExp] SET [TransDate]='" + txtTransDate.Text + "',[CrCardNo]='" + ddlCrCard.SelectedValue + "',[Vendor]='" + ddlVendor.SelectedValue + "',[TransAmt]='" + txtTransAmount.Text + "',[GST]='" + txtGST.Text + "',[PST]='" + txtPST.Text + "',[Tips]='" + txtTips.Text + "',[NetAmt]='" + txtNetAmt.Text + "',[Particular]='" + txtParticular.Text + "',EXPLink='" + "CPayments/" + file + "' WHERE [SNo]='" + hfSNo.Value + "'"))
                {
                    BindGridview();
                    btnCreate.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "none";
                    btnDelete.Style["display"] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }

        }
        private void Reset()
        {

        }
        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.RemoveAll();
            Session.Abandon();
            Response.Redirect("default.aspx");
        }

        protected void gvCrCard_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCrCard.PageIndex = e.NewPageIndex;
            BindGridview();
        }
    }
}