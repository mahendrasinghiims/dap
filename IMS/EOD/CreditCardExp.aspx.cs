using Data_Access;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace IMS.EOD
{
    public partial class CreditCardExp : System.Web.UI.Page
    {
        DataTable dtCard = new DataTable();
        DataTable dtNo = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["DEODt"] != null)
                    txtDate.Text = Session["DEODt"].ToString();
                //Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                //ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                //if (Session["SId"].ToString() != string.Empty)
                //    ddlSite.SelectedValue = Session["SId"].ToString();
                dtNo = Query.ShowResult.FetchDataTable("SELECT MAX(SNo)+1 AS SNo FROM [CreditCardExp]");
                if (dtNo != null)
                {
                    if (dtNo.Rows.Count > 0)
                    {
                        txtVNo.Text = "BD" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtNo.Rows[0]["SNo"].ToString();
                    }
                    else
                    {
                        txtVNo.Text = "BD" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
                    }
                    dtNo.Clear();
                    dtNo.Dispose();
                }
                //if (ddlSite.SelectedIndex > 0)
                //{
                //    Query.FillDDNon(ddlCrCard, "SELECT Particular,CrCardNo FROM [CreditCardMaster] CM INNER JOIN tbl_SiteCreditCardMapping SRM ON CM.CrCardNo=SRM.CreditCardNo WHERE SRM.[SiteId]='" + ddlSite.SelectedValue + "' AND [CardStatus]=1 ORDER BY [CrCardNm]", "Particular", "CrCardNo");
                //    ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
                //    Query.FillDDNon(ddlVendor, "SELECT [VendorCode],[VendorName] FROM [tbl_LocalVendor] ORDER BY [VendorName]", "VendorName", "VendorCode");
                //    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                //}
                //else
                //{
                //    ddlCrCard.Items.Clear();
                //    ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
                //    ddlVendor.Items.Clear();
                //    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                //}
                Query.FillDDNon(ddlCrCard, "SELECT Particular,CrCardNo FROM [CreditCardMaster] ORDER BY [CrCardNm]", "Particular", "CrCardNo");
                ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.ShowResult.DMLanguage("IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CreditCardExp' AND COLUMN_NAME = 'Tips') BEGIN ALTER TABLE [CreditCardExp] ADD [Tips] DECIMAL(18,2) DEFAULT 0 END");
                Query.FillDDNon(ddlVendor, "SELECT [VendorCode],[VendorName] FROM [tbl_LocalVendor] ORDER BY [VendorName]", "VendorName", "VendorCode");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                BindGridview();
                //ddlSite.Enabled = false;
            }
        }
        decimal totalAmount = 0;
        decimal totalGST = 0;
        decimal totalPST = 0;
        decimal totalTips = 0;
        decimal totalNetAmount = 0;
        protected void gvVendor_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                totalAmount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "TransAmt"));
                totalGST += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "GST"));
                totalPST += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PST"));
                totalTips += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Tips"));
                totalNetAmount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "NetAmt"));
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                ((Label)e.Row.FindControl("lblTotalAmount")).Text = totalAmount.ToString("N2");
                ((Label)e.Row.FindControl("lblTotalGST")).Text = totalGST.ToString("N2");
                ((Label)e.Row.FindControl("lblTotalPST")).Text = totalPST.ToString("N2");
                ((Label)e.Row.FindControl("lblTotalTips")).Text = totalTips.ToString("N2");
                ((Label)e.Row.FindControl("lblTotalNetAmount")).Text = totalNetAmount.ToString("N2");

                e.Row.Font.Bold = true;
            }
        }
        private void BindGridview()
        {
            if (Request.QueryString["SId"] != null && Request.QueryString["VId"] != null)
            {
                dtCard = Query.ShowResult.FetchDataTable("SELECT cc.[SNo],cc.[Company],[dbo].[udf_Site](cc.[SiteId]) AS [SiteId],cc.[SiteId] AS [SiteIds],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],CONVERT(VARCHAR(20),[TransDate],106) AS [TransDate],cc.[CrCardNm],cc.[CrCardNo],[dbo].[udf_LocalVendor]([Vendor]) AS [Vendor],[Vendor] AS [Vendors],[VendorDocNo],[TransAmt],[GST],[PST],[Tips],[NetAmt],cc.[Particular],cc.[CreateDt],cc.[CardStatus],[ReconcileStatus],[EXPLink],cm.Particular as CreditCardName FROM [CreditCardExp] cc Inner join CreditcardMaster cm ON cc.CrCardNo=cm.CrCardNo  WHERE cc.SIteId='" + Request.QueryString["SId"] + "' and cc.SNo='" + Request.QueryString["VId"] + "' Order By cc.TransDate DESC ");
                gvCrCard.DataSource = dtCard;
                gvCrCard.DataBind();
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
            }
            else
            {
                if (ddlCrCard.SelectedValue != "0")
                {
                    dtCard = Query.ShowResult.FetchDataTable("SELECT cc.[SNo],cc.[Company],[dbo].[udf_Site](cc.[SiteId]) AS [SiteId],cc.[SiteId] AS [SiteIds],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],CONVERT(VARCHAR(20),[TransDate],106) AS [TransDate],cc.[CrCardNm],cc.[CrCardNo],[dbo].[udf_LocalVendor]([Vendor]) AS [Vendor],[Vendor] AS [Vendors],[VendorDocNo],[TransAmt],[GST],[PST],[Tips],[NetAmt],cc.[Particular],cc.[CreateDt],cc.[CardStatus],[ReconcileStatus],[EXPLink],cm.Particular as CreditCardName FROM [CreditCardExp] cc Inner join CreditcardMaster cm ON cc.CrCardNo=cm.CrCardNo WHERE cc.CrCardNo='" + ddlCrCard.SelectedValue + "' Order By TransDate DESC");
                }
                else
                {
                    if (ddlVendor.SelectedIndex > 0)
                    {
                        dtCard = Query.ShowResult.FetchDataTable("SELECT cc.[SNo],cc.[Company],[dbo].[udf_Site](cc.[SiteId]) AS [SiteId],cc.[SiteId] AS [SiteIds],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],CONVERT(VARCHAR(20),[TransDate],106) AS [TransDate],cc.[CrCardNm],cc.[CrCardNo],[dbo].[udf_LocalVendor]([Vendor]) AS [Vendor],[Vendor] AS [Vendors],[VendorDocNo],[TransAmt],[GST],[PST],[Tips],[NetAmt],cc.[Particular],cc.[CreateDt],cc.[CardStatus],[ReconcileStatus],[EXPLink],cm.Particular as CreditCardName FROM [CreditCardExp] cc Inner join CreditcardMaster cm ON cc.CrCardNo=cm.CrCardNo WHERE cc.CrCardNo='" + ddlVendor.SelectedValue + "'  Order by TransDate DESC");
                    }
                    else
                    {
                        dtCard = Query.ShowResult.FetchDataTable("SELECT cc.[SNo],cc.[Company],[dbo].[udf_Site](cc.[SiteId]) AS [SiteId],cc.[SiteId] AS [SiteIds],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],CONVERT(VARCHAR(20),[TransDate],106) AS [TransDate],cc.[CrCardNm],cc.[CrCardNo],[dbo].[udf_LocalVendor]([Vendor]) AS [Vendor],[Vendor] AS [Vendors],[VendorDocNo],[TransAmt],[GST],[PST],[Tips],[NetAmt],cc.[Particular],cc.[CreateDt],cc.[CardStatus],[ReconcileStatus],[EXPLink],cm.Particular as CreditCardName FROM [CreditCardExp] cc Inner join CreditcardMaster cm ON cc.CrCardNo=cm.CrCardNo Order by TransDate DESC");
                    }
                }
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
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && txtTransDate.Text.Trim() != "" && ddlCrCard.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtCrCardNo.Text.Trim() != "" && txtTransAmount.Text.Trim() != "" && txtGST.Text.Trim() != "" && txtPST.Text.Trim() != "" && txtTips.Text.Trim() != "" && txtNetAmt.Text.Trim() != "")
            {
                DataTable dts = Query.ShowResult.FetchDataTable("SELECT SNo FROM [CreditCardMaster] where [CrCardNo]='" + ddlCrCard.SelectedValue + "'");
                if (dts != null && dts.Rows.Count > 0)
                {
                    string filePath = "";
                    string file = "";
                    string fileName = null;
                    if (flUploadImage != null)
                    {
                        if (flUploadImage.PostedFile != null)
                        {
                            if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
                            {
                                string imgType = flUploadImage.PostedFile.ContentType;
                                string imgName = flUploadImage.PostedFile.FileName.ToString();
                                if (imgName != "" && flUploadImage.PostedFile.FileName != null)
                                {
                                    if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                                    {
                                        fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                        file = (txtVNo.Text).Replace("/", "_") + "_" + fileName;
                                        filePath = Path.Combine(Server.MapPath("/FileUpload/CPayments/".Trim()), file);
                                        if (File.Exists(filePath))
                                            File.Delete(filePath);
                                        flUploadImage.PostedFile.SaveAs(filePath);
                                    }
                                }
                            }
                        }
                    }
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardExp] ([Company],[SiteId],[VoucherNo],[VoucherDate],[TransDate],[CrCardNm],[CrCardNo],[Vendor],[VendorDocNo],[TransAmt],[GST],[PST],[Tips],[NetAmt],[Particular],[CreateDt],[CardStatus],[ReconcileStatus],[CrCardSNo],[EXPLink]) VALUES('" + "V001" + "','0','" + txtVNo.Text + "','" + txtDate.Text + "','" + txtTransDate.Text + "','" + ddlCrCard.SelectedValue + "','" + txtCrCardNo.Text + "','" + ddlVendor.SelectedValue + "','" + txtVDocNo.Text + "','" + txtTransAmount.Text + "','" + txtGST.Text + "','" + txtPST.Text + "','" + txtTips.Text + "','" + txtNetAmt.Text + "','" + txtParticular.Text + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "'," + 0 + "," + 0 + ",'" + dts.Rows[0]["SNo"] + "','" + "CPayments/" + file + "')"))
                    {
                        BindGridview();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Successfully.');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
                }
            }
        }
        //protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlSite.SelectedIndex > 0)
        //    {
        //        Query.FillDDNon(ddlCrCard, "SELECT Particular,CrCardNo FROM [CreditCardMaster] CM INNER JOIN tbl_SiteCreditCardMapping SRM ON CM.CrCardNo=SRM.CreditCardNo WHERE SRM.[SiteId]='" + ddlSite.SelectedValue + "' AND [CardStatus]=1 ORDER BY [CrCardNm]", "Particular", "CrCardNo");
        //        ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
        //        Query.FillDDNon(ddlVendor, "SELECT [VendorCode],[VendorName] FROM [tbl_LocalVendor]  ORDER BY [VendorName]", "VendorName", "VendorCode");
        //        ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
        //    }
        //    else
        //    {
        //        ddlCrCard.Items.Clear();
        //        ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
        //        ddlVendor.Items.Clear();
        //        ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
        //        txtCrCardNo.Text = "";
        //    }
        //}

        protected void ddlCrCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCrCard.SelectedIndex > 0)
            {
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
                    BindGridview();
                }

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
            ddlCrCard.SelectedValue = (gvCrCard.SelectedRow.FindControl("hfgcrCard") as HiddenField).Value;
            txtCrCardNo.Text = (gvCrCard.SelectedRow.FindControl("lblgCrCardNo") as Label).Text;
            txtVNo.Text = (gvCrCard.SelectedRow.FindControl("hfgVNo") as HiddenField).Value;
            txtDate.Text = (gvCrCard.SelectedRow.FindControl("hfgVDate") as HiddenField).Value.Replace(" ", "-");
            txtVDocNo.Text = (gvCrCard.SelectedRow.FindControl("lblgDocNo") as Label).Text;
            txtTransAmount.Text = (gvCrCard.SelectedRow.FindControl("lblgAmt") as Label).Text;
            txtGST.Text = (gvCrCard.SelectedRow.FindControl("lblgGst") as Label).Text;
            txtPST.Text = (gvCrCard.SelectedRow.FindControl("lblgPst") as Label).Text;
            txtTips.Text = (gvCrCard.SelectedRow.FindControl("hfgTips") as HiddenField).Value;
            txtNetAmt.Text = (gvCrCard.SelectedRow.FindControl("lblgNetAmt") as Label).Text;
            txtParticular.Text = (gvCrCard.SelectedRow.FindControl("lblgParticular") as Label).Text;
            ViewState["hfglink"] = (gvCrCard.SelectedRow.FindControl("hfglink") as HiddenField).Value;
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
                string fileName = null;
                if (ViewState["hfglink"] != null)
                {
                    file = ViewState["hfglink"].ToString();
                }
                if (flUploadImage != null)
                {
                    if (flUploadImage.PostedFile != null)
                    {
                        if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
                        {
                            string imgType = flUploadImage.PostedFile.ContentType;
                            string imgName = flUploadImage.PostedFile.FileName.ToString();
                            if (imgName != "" && flUploadImage.PostedFile.FileName != null)
                            {
                                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                                {
                                    fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                    file = (txtVNo.Text).Replace("/", "_") + "_" + fileName;
                                    filePath = Path.Combine(Server.MapPath("/FileUpload/CPayments/".Trim()), file);
                                    if (File.Exists(filePath))
                                        File.Delete(filePath);
                                    flUploadImage.PostedFile.SaveAs(filePath);
                                }
                            }
                        }
                    }
                }

                if (Query.ShowResult.DMLanguage("UPDATE [CreditCardExp] SET [SiteId]='0',[TransDate]='" + txtTransDate.Text + "',[CrCardNo]='" + ddlCrCard.SelectedValue + "',[Vendor]='" + ddlVendor.SelectedValue + "',[VendorDocNo]='" + txtVDocNo.Text + "',[TransAmt]='" + txtTransAmount.Text + "',[GST]='" + txtGST.Text + "',[PST]='" + txtPST.Text + "',[Tips]='" + txtTips.Text + "',[NetAmt]='" + txtNetAmt.Text + "',[Particular]='" + txtParticular.Text + "',EXPLink='" + "CPayments/" + file + "' WHERE [SNo]='" + hfSNo.Value + "'"))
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

    }
}