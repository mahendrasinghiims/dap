using Data_Access;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class CreditCardPayment : System.Web.UI.Page
    {
        DataTable dtPayment = new DataTable();
        DataTable dtlstInv = new DataTable();
        DataTable dtmax = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["EODDt"].ToString() != string.Empty)
                    txtDate.Text = Session["EODDt"].ToString();
                dtmax = Query.ShowResult.FetchDataTable("SELECT ISNULL(MAX(SNo)+1,1) AS SNo FROM [tbl_CrCardPay]");
                txtVNo.Text = "CRP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtmax.Rows[0]["SNo"].ToString();
                Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [BankName]", "BankName", "BankName");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlVendor, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                BindGridview();
            }
        }
        private void BindGridview()
        {
            dtPayment = Query.ShowResult.FetchDataTable("SELECT [SNo],[SiteId],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],[Bank],[CrCard],[ChequeNo],CONVERT(VARCHAR(20),[ChequeDate],106) AS [ChequeDate],[Amount],[Particular],[InvNo],[CreateDt],[EXPLink],[ReconcileStatus] FROM [tbl_CrCardPay] WHERE [CrCard]='" + ddlVendor.SelectedValue + "' ORDER BY [CreateDt]");//("EXEC usp_DeleteInvoice " + ddlVendor.SelectedValue + "");
            
            gvVendor.DataSource = dtPayment;
            gvVendor.DataBind();
            foreach (GridViewRow rw in gvVendor.Rows)
            {
                //HtmlAnchor fulink = (HtmlAnchor)rw.FindControl("fulink");
                Label lblFileName = (Label)rw.FindControl("lblFileName");
                HiddenField hfLink = (HiddenField)rw.FindControl("hfLink");
                string[] strUp = hfLink.Value.Split('.');
                if (strUp.Length == 1)
                {
                    //fulink.HRef = "#";
                    lblFileName.Text = "";
                }
            }
        }

        protected void ddlVendor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlVendor.SelectedIndex > 0)
            {
                BindGridview();
            }
        }

        protected void chkRow_CheckedChanged(object sender, EventArgs e)
        {
            //BindGridview();
            //double totAmt = 0.00;
            ViewState["strInv"] = "";
            txtAmount.Text = "0.00";
            foreach (DataListItem itm in dlforms.Items)
            {
                CheckBox chkRow = (CheckBox)itm.FindControl("chkRow");
                Label lblCAmount = (Label)itm.FindControl("lblCAmount");
                if (chkRow.Checked)
                {
                    txtAmount.Text = (Convert.ToDouble(txtAmount.Text) + Convert.ToDouble(lblCAmount.Text)).ToString("0.00");
                    if (ViewState["strInv"].ToString().Trim() != "")
                    {
                        ViewState["strInv"] = ViewState["strInv"].ToString() + "," + chkRow.Text;
                    }
                    else
                    {
                        ViewState["strInv"] = chkRow.Text;
                    }
                }
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && ddlBank.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtAmount.Text.Trim() != "0.00" && txtParticular.Text.Trim() != "")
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

                                    file = (txtVNo.Text).Replace("/", " ") + "_" + fileName;
                                    filePath = Path.Combine(Server.MapPath("/FileUpload/BPayments/".Trim()), file);
                                    if (File.Exists(filePath))
                                        File.Delete(filePath);
                                    flUploadImage.PostedFile.SaveAs(filePath);
                                }
                            }
                        }
                    }
                }
                if (txtToDate.Text.Trim() != "")
                {
                    if (Query.ShowResult.DMLanguage("INSERT INTO [tbl_CrCardPay]([SiteId],[VoucherNo],[VoucherDate],[Bank],[CrCard],[ChequeNo],[ChequeDate],[Amount],[Particular],[InvNo],[CreateDt],[EXPLink],[ReconcileStatus]) VALUES('" + Session["SId"].ToString() + "','" + txtVNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + ddlBank.SelectedItem + "','" + ddlVendor.SelectedValue + "','" + txtCheque.Text + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + txtAmount.Text + "','" + txtParticular.Text + "','" + "" + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "BPayments/" + file + "',0)")) //ViewState["strInv"].ToString()
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Payment Successfully...!');", true);
                        txtDate.Text = "";
                        ddlBank.SelectedIndex = 0;
                        ddlVendor.SelectedIndex = 0;
                        txtCheque.Text = "";
                        txtToDate.Text = "";
                        txtParticular.Text = "";
                        txtAmount.Text = "0.00";
                        dtmax = Query.ShowResult.FetchDataTable("SELECT MAX(SNo)+1 AS SNo FROM [tbl_CrCardPay]");
                        txtVNo.Text = "CRP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtmax.Rows[0]["SNo"].ToString();
                        BindGridview();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter bank name of cheque...!');", true);
                    }
                }
                else
                {
                    if (Query.ShowResult.DMLanguage("INSERT INTO [tbl_CrCardPay]([SiteId],[VoucherNo],[VoucherDate],[Bank],[CrCard],[ChequeNo],[ChequeDate],[Amount],[Particular],[InvNo],[CreateDt],[EXPLink],[ReconcileStatus]) VALUES('" + Session["SId"].ToString() + "','" + txtVNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + ddlBank.SelectedItem + "','" + ddlVendor.SelectedValue + "','" + txtCheque.Text + "',NULL,'" + txtAmount.Text + "','" + txtParticular.Text + "','" + "" + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "BPayments/" + file + "',0)")) //ViewState["strInv"].ToString()
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Payment Successfully...!');", true);
                        txtDate.Text = "";
                        ddlBank.SelectedIndex = 0;
                        ddlVendor.SelectedIndex = 0;
                        txtCheque.Text = "";
                        txtToDate.Text = "";
                        txtParticular.Text = "";
                        txtAmount.Text = "0.00";
                        dtmax = Query.ShowResult.FetchDataTable("SELECT MAX(SNo)+1 AS SNo FROM [tbl_CrCardPay]");
                        txtVNo.Text = "CRP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtmax.Rows[0]["SNo"].ToString();
                        BindGridview();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter bank name of cheque...!');", true);
                    }

                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select And Enter Mandatory Fields...!');", true);
            }
        }

        protected void ddlBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlBank.SelectedIndex > 0)
            {
                //ddlVendor.Items.Clear();
                Query.FillDDNon(ddlVendor, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + Session["SId"].ToString() + "' AND [Bank]='"+ddlBank.SelectedValue+"' ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                //ddlVendor.Items.Clear();
                Query.FillDDNon(ddlVendor, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }

        protected void gvVendor_SelectedIndexChanged(object sender, EventArgs e)
        {
            string gvsiteId = (gvVendor.SelectedRow.FindControl("hfSite") as HiddenField).Value; 
            Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + gvsiteId + "' ORDER BY [BankName]", "BankName", "BankName");
            ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlBank.SelectedValue = (gvVendor.SelectedRow.FindControl("lblVBank") as Label).Text;
            Query.FillDDNon(ddlVendor, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + Session["SId"].ToString() + "' AND [Bank]='" + ddlBank.SelectedValue + "' ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
            ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlVendor.SelectedValue = (gvVendor.SelectedRow.FindControl("lblVCard") as Label).Text;
            hfSNo2.Value = (gvVendor.SelectedRow.FindControl("hfSNo") as HiddenField).Value;
           
            txtVNo.Text = (gvVendor.SelectedRow.FindControl("lblVNo") as Label).Text;
            txtDate.Text = (gvVendor.SelectedRow.FindControl("lblVDate") as Label).Text.Replace(" ", "-");
            txtCheque.Text = (gvVendor.SelectedRow.FindControl("lblChequeNo") as Label).Text;
            txtToDate.Text = (gvVendor.SelectedRow.FindControl("lblChequeDate") as Label).Text.Replace(" ", "-");
            txtAmount.Text = (gvVendor.SelectedRow.FindControl("lblChequeAmt") as Label).Text;
            txtParticular.Text = (gvVendor.SelectedRow.FindControl("lblVParti") as Label).Text;
            btnCreate.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDelete.Style["display"] = "inline-block";
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && ddlBank.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtAmount.Text.Trim() != "")
            {
                if (Query.ShowResult.DMLanguage("DELETE FROM [tbl_CrCardPay] WHERE [SNo]='" + hfSNo2.Value + "'"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully.');", true);
                    txtDate.Text = "";
                    ddlBank.SelectedIndex = 0;
                    ddlVendor.SelectedIndex = 0;
                    txtCheque.Text = "";
                    txtToDate.Text = "";
                    txtParticular.Text = "";
                    txtAmount.Text = "0.00";
                    dtmax = Query.ShowResult.FetchDataTable("SELECT MAX(SNo)+1 AS SNo FROM [tbl_CrCardPay]");
                    txtVNo.Text = "CRP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtmax.Rows[0]["SNo"].ToString();
                    BindGridview();
                    btnCreate.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "none";
                    btnDelete.Style["display"] = "none";
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && ddlBank.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtAmount.Text.Trim() != "" && txtParticular.Text.Trim() != "")
            {
                if (txtToDate.Text.Trim() != "")
                {
                    if (Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [Bank]='" + ddlBank.SelectedValue + "',[CrCard]='" + ddlVendor.SelectedValue + "',[ChequeNo]='" + txtCheque.Text + "',[ChequeDate]='" + txtToDate.Text + "',[Amount]='" + txtAmount.Text + "',[Particular]='" + txtParticular.Text + "' WHERE [SNo]='" + hfSNo2.Value + "'"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                        txtDate.Text = "";
                        ddlBank.SelectedIndex = 0;
                        ddlVendor.SelectedIndex = 0;
                        txtCheque.Text = "";
                        txtToDate.Text = "";
                        txtParticular.Text = "";
                        txtAmount.Text = "0.00";
                        dtmax = Query.ShowResult.FetchDataTable("SELECT MAX(SNo)+1 AS SNo FROM [tbl_CrCardPay]");
                        txtVNo.Text = "CRP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtmax.Rows[0]["SNo"].ToString();
                        BindGridview();
                        btnCreate.Style["display"] = "inline-block";
                        btnUpdate.Style["display"] = "none";
                        btnDelete.Style["display"] = "none";
                    }
                }
                else
                {
                    if (Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [Bank]='" + ddlBank.SelectedValue + "',[CrCard]='" + ddlVendor.SelectedValue + "',[ChequeNo]='" + txtCheque.Text + "',[ChequeDate]=NULL,[Amount]='" + txtAmount.Text + "',[Particular]='" + txtParticular.Text + "' WHERE [SNo]='" + hfSNo2.Value + "'"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                        txtDate.Text = "";
                        ddlBank.SelectedIndex = 0;
                        ddlVendor.SelectedIndex = 0;
                        txtCheque.Text = "";
                        txtToDate.Text = "";
                        txtParticular.Text = "";
                        txtAmount.Text = "0.00";
                        dtmax = Query.ShowResult.FetchDataTable("SELECT MAX(SNo)+1 AS SNo FROM [tbl_CrCardPay]");
                        txtVNo.Text = "CRP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtmax.Rows[0]["SNo"].ToString();
                        BindGridview();
                        btnCreate.Style["display"] = "inline-block";
                        btnUpdate.Style["display"] = "none";
                        btnDelete.Style["display"] = "none";
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }

        }

    }
}