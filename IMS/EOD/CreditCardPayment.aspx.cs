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
                if (Session["DEODt"] != null)
                    txtDate.Text = Session["DEODt"].ToString();
                dtmax = Query.ShowResult.FetchDataTable("SELECT ISNULL(MAX(SNo)+1,1) AS SNo FROM [tbl_CrCardPay]");
                txtVNo.Text = "CRP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtmax.Rows[0]["SNo"].ToString();
                Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_creditcardbank] ORDER BY [BankName]", "BankName", "BankId");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                //Query.FillDDNon(ddlVendor, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                Query.FillDDNon(ddlVendor, "SELECT Particular,CrCardNo FROM [CreditCardMaster] CM WHERE [CardStatus]=1 ORDER BY [CrCardNm]", "Particular", "CrCardNo");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                BindGridview();
            }
        }
        private void BindGridview()
        {
            if (Request.QueryString["SId"] != null && Request.QueryString["VId"] != null)
            {
                dtPayment = Query.ShowResult.FetchDataTable("SELECT Cp.[SNo],cp.[SiteId],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],cb.bankname as [Bank],[CrCard],[ChequeNo],CONVERT(VARCHAR(20),[ChequeDate],106) AS [ChequeDate],[Amount],cp.Particular,[InvNo],cp.CreateDt,[EXPLink],[ReconcileStatus],StatementFrom,StatementTo,StatementBalance,AdvancePayment,DueDate,cm.Particular  as CreditCardName FROM [tbl_CrCardPay] cp Inner join CreditcardMaster cm ON cp.CrCard=cm.CrCardNo inner join tbl_creditcardbank cb on cp.[Bank]=cb.BankId WHERE cp.SNO='" + Request.QueryString["VId"] + "' AND cp.SiteId='" + Request.QueryString["SId"] + "' ORDER BY cp.VoucherDate DESC");//("EXEC usp_DeleteInvoice " + ddlVendor.SelectedValue + "");
                gvVendor.DataSource = dtPayment;
                gvVendor.DataBind();
            }
            else
            {
                if (ddlVendor.SelectedIndex > 0)
                {
                    dtPayment = Query.ShowResult.FetchDataTable("SELECT Cp.[SNo],cp.[SiteId],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],cb.bankname as [Bank],[CrCard],[ChequeNo],CONVERT(VARCHAR(20),[ChequeDate],106) AS [ChequeDate],[Amount],cp.Particular,[InvNo],cp.CreateDt,[EXPLink],[ReconcileStatus],StatementFrom,StatementTo,StatementBalance,AdvancePayment,DueDate,cm.Particular  as CreditCardName FROM [tbl_CrCardPay] cp Inner join CreditcardMaster cm ON cp.CrCard=cm.CrCardNo inner join tbl_creditcardbank cb on cp.[Bank]=cb.BankId WHERE cp.CrCard='" + ddlVendor.SelectedValue + "'  ORDER BY cp.VoucherDate DESC");
                }
                else
                {
                    dtPayment = Query.ShowResult.FetchDataTable("SELECT Cp.[SNo],cp.[SiteId],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],cb.bankname as [Bank],[CrCard],[ChequeNo],CONVERT(VARCHAR(20),[ChequeDate],106) AS [ChequeDate],[Amount],cp.Particular,[InvNo],cp.CreateDt,[EXPLink],[ReconcileStatus],StatementFrom,StatementTo,StatementBalance,AdvancePayment,DueDate,cm.Particular  as CreditCardName FROM [tbl_CrCardPay] cp Inner join CreditcardMaster cm ON cp.CrCard=cm.CrCardNo inner join tbl_creditcardbank cb on cp.[Bank]=cb.BankId ORDER BY cp.VoucherDate DESC");
                }
                gvVendor.DataSource = dtPayment;
                gvVendor.DataBind();
            }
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
                //Query.FillDDNon(ddlBank, "SELECT distinct CM.Bank,CB.BankName FROM [CreditCardMaster] CM INNER JOIN tbl_CreditCardBank CB ON CM.Bank = cb.BankId WHERE cm.CrCardNo = '" + ddlVendor.SelectedValue+"' AND[CardStatus] = 1", "BankName", "Bank");
                //ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                BindGridview();
            }
        }
        decimal totalAmount = 0;        
        protected void gvVendor_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                totalAmount += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Amount"));                
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                ((Label)e.Row.FindControl("lblTotalAmount")).Text = totalAmount.ToString("N2");
                
                e.Row.Font.Bold = true;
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

                                    file = (txtVNo.Text).Replace("/", "_") + "_" + fileName;
                                    filePath = Path.Combine(Server.MapPath("/FileUpload/BPayments/".Trim()), file);
                                    if (File.Exists(filePath))
                                        File.Delete(filePath);
                                    flUploadImage.PostedFile.SaveAs(filePath);
                                }
                            }
                        }
                    }
                }
                if (chkadvance.Checked)
                {
                    if (Query.ShowResult.DMLanguage("INSERT INTO [tbl_CrCardPay]([SiteId],[VoucherNo],[VoucherDate],[Bank],[CrCard],[Amount],[Particular],[InvNo],[CreateDt],[EXPLink],[ReconcileStatus],AdvancePayment) VALUES('" + Session["SId"].ToString() + "','" + txtVNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + ddlBank.SelectedValue + "','" + ddlVendor.SelectedValue + "','" + txtAmount.Text + "','" + txtParticular.Text + "','" + "" + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "BPayments/" + file + "',0,'" + chkadvance.Checked + "')")) //ViewState["strInv"].ToString()
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Payment Successfully...!');", true);
                        txtDate.Text = "";
                        ddlBank.SelectedIndex = 0;
                        ddlVendor.SelectedIndex = 0;
                        txtdatefrom.Text = "";
                        txtToDate.Text = "";
                        txtbalance.Text = "";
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
                    if (Query.ShowResult.DMLanguage("INSERT INTO [tbl_CrCardPay]([SiteId],[VoucherNo],[VoucherDate],[Bank],[CrCard],[Amount],[Particular],[InvNo],[CreateDt],[EXPLink],[ReconcileStatus],StatementFrom,StatementTo,AdvancePayment,StatementBalance,DueDate) VALUES('" + Session["SId"].ToString() + "','" + txtVNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + ddlBank.SelectedItem + "','" + ddlVendor.SelectedValue + "','" + txtAmount.Text + "','" + txtParticular.Text + "','" + "" + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "BPayments/" + file + "',0,'" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtdatefrom.Text).ToString("dd-MMM-yyyy") + "','" + chkadvance.Checked + "','" + txtbalance.Text + "','" + txtDueDate.Text + "')")) //ViewState["strInv"].ToString()
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Payment Successfully...!');", true);
                        txtDate.Text = "";
                        ddlBank.SelectedIndex = 0;
                        ddlVendor.SelectedIndex = 0;
                        txtdatefrom.Text = "";
                        txtToDate.Text = "";
                        txtbalance.Text = "";
                        txtToDate.Text = "";
                        txtToDate.Text = "";
                        txtParticular.Text = "";
                        txtAmount.Text = "0.00";
                        txtDueDate.Text = "";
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
            //if (ddlBank.SelectedIndex > 0)
            //{
            //    Query.FillDDNon(ddlVendor, "SELECT Particular,CrCardNo FROM [CreditCardMaster] CM INNER JOIN tbl_SiteCreditCardMapping SRM ON CM.CrCardNo=SRM.CreditCardNo WHERE SRM.[SiteId]='" + Session["SId"].ToString() + "' AND [Bank]='" + ddlBank.SelectedValue + "'  AND [CardStatus]=1 ORDER BY [CrCardNm]", "Particular", "CrCardNo");
            //    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            //}
            //else
            //{
            //    Query.FillDDNon(ddlVendor, "SELECT Particular,CrCardNo FROM [CreditCardMaster] CM INNER JOIN tbl_SiteCreditCardMapping SRM ON CM.CrCardNo=SRM.CreditCardNo WHERE SRM.[SiteId]='" + Session["SId"].ToString() + "'  AND [CardStatus]=1 ORDER BY [CrCardNm]", "Particular", "CrCardNo");
            //    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            //}
        }

        protected void gvVendor_SelectedIndexChanged(object sender, EventArgs e)
        {
            string gvsiteId = (gvVendor.SelectedRow.FindControl("hfSite") as HiddenField).Value;
            //Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + gvsiteId + "' ORDER BY [BankName]", "BankName", "BankName");
            Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_creditcardbank] ORDER BY [BankName]", "BankName", "BankId");
            ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlBank.SelectedValue = (gvVendor.SelectedRow.FindControl("lblVBank") as Label).Text;
            //Query.FillDDNon(ddlVendor, "SELECT Particular,CrCardNo FROM [CreditCardMaster] CM INNER JOIN tbl_SiteCreditCardMapping SRM ON CM.CrCardNo=SRM.CreditCardNo WHERE SRM.[SiteId]='" + Session["SId"].ToString() + "' AND [Bank]='" + ddlBank.SelectedValue + "'  AND [CardStatus]=1 ORDER BY [CrCardNm]", "Particular", "CrCardNo");
            //ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlVendor.SelectedValue = (gvVendor.SelectedRow.FindControl("lblVCard") as Label).Text;
            hfSNo2.Value = (gvVendor.SelectedRow.FindControl("hfSNo") as HiddenField).Value;

            txtVNo.Text = (gvVendor.SelectedRow.FindControl("lblVNo") as Label).Text;
            txtDate.Text = (gvVendor.SelectedRow.FindControl("lblVDate") as Label).Text.Replace(" ", "-");
            //txtCheque.Text = (gvVendor.SelectedRow.FindControl("lblChequeNo") as Label).Text;
            //txtToDate.Text = (gvVendor.SelectedRow.FindControl("lblChequeDate") as Label).Text.Replace(" ", "-");
            txtAmount.Text = (gvVendor.SelectedRow.FindControl("lblChequeAmt") as Label).Text;
            txtParticular.Text = (gvVendor.SelectedRow.FindControl("lblVParti") as Label).Text;
            txtdatefrom.Text = (gvVendor.SelectedRow.FindControl("lblStatementFrom") as Label).Text;
            txtToDate.Text = (gvVendor.SelectedRow.FindControl("lblStatementTo") as Label).Text;
            txtbalance.Text = (gvVendor.SelectedRow.FindControl("lblBalance") as Label).Text;
            txtDueDate.Text = (gvVendor.SelectedRow.FindControl("lblDueDate") as Label).Text;
            string str = (gvVendor.SelectedRow.FindControl("lblAdvancePayment") as Label).Text;
            if (str.Contains("True"))
            {
                chkadvance.Checked = true;
                enabledisable();
            }
            else { chkadvance.Checked = false; enabledisable(); }
            ViewState["hfglink"] = (gvVendor.SelectedRow.FindControl("hfglink") as HiddenField).Value;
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
                    txtdatefrom.Text = "";
                    txtToDate.Text = "";
                    txtbalance.Text = "";
                    txtToDate.Text = "";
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
                                    filePath = Path.Combine(Server.MapPath("/FileUpload/BPayments/".Trim()), file);
                                    if (File.Exists(filePath))
                                        File.Delete(filePath);
                                    flUploadImage.PostedFile.SaveAs(filePath);
                                }
                            }
                        }
                    }
                }
                if (chkadvance.Checked)
                {
                    if (Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [Bank]='" + ddlBank.SelectedValue + "',[CrCard]='" + ddlVendor.SelectedValue + "',[Amount]='" + txtAmount.Text + "',[Particular]='" + txtParticular.Text + "',AdvancePayment='" + chkadvance.Checked + "',EXPLink='" + "BPayments/" + file + "' WHERE [SNo]='" + hfSNo2.Value + "'"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                        txtDate.Text = "";
                        ddlBank.SelectedIndex = 0;
                        ddlVendor.SelectedIndex = 0;
                        txtdatefrom.Text = "";
                        txtToDate.Text = "";
                        txtbalance.Text = "";
                        txtToDate.Text = "";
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
                    if (Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [Bank]='" + ddlBank.SelectedValue + "',[CrCard]='" + ddlVendor.SelectedValue + "',[Amount]='" + txtAmount.Text + "',[Particular]='" + txtParticular.Text + "' ,StatementFrom='" + txtdatefrom.Text + "',StatementTo='" + txtToDate.Text + "',StatementBalance='" + txtbalance.Text + "',AdvancePayment='" + chkadvance.Checked + "',DueDate='" + txtDueDate.Text + "',EXPLink='" + "BPayments/" + file + "' WHERE [SNo]='" + hfSNo2.Value + "'"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                        txtDate.Text = "";
                        ddlBank.SelectedIndex = 0;
                        ddlVendor.SelectedIndex = 0;
                        txtdatefrom.Text = "";
                        txtToDate.Text = "";
                        txtbalance.Text = "";
                        txtToDate.Text = "";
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

        protected void chkadvance_CheckedChanged(object sender, EventArgs e)
        {
            enabledisable();
        }
        private void enabledisable()
        {
            if (chkadvance.Checked)
            {
                txtdatefrom.ReadOnly = true;
                txtToDate.ReadOnly = true;
                txtDueDate.ReadOnly = true;
                txtbalance.ReadOnly = true;
            }
            else
            {
                txtdatefrom.ReadOnly = false;
                txtToDate.ReadOnly = false;
                txtDueDate.ReadOnly = false;
                txtbalance.ReadOnly = false;
            }
        }
    }
}