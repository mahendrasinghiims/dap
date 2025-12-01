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
using PayrollDataAccess;

namespace IMS.EOD
{
    public partial class OtherCreditInvoice : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        private SqlDatabase db; private SqlConnection contran; private SqlCommand cmd;
        private String sql, field; private DataSet ds; private IDataReader DataReader = null;//IDataReader
        private string companyId = string.Empty;
        private string siteId = string.Empty;
        decimal InvoiceId = 0M;
        static string _RoleId = string.Empty;
        private DateTime sessionEntryDate = DateTime.MinValue;
        private DateTime sessionDateByQueryString = DateTime.MinValue;
        private string _EmployeeId = string.Empty;
        public List<InvoiceDetailModel> invoiceShortageDetailList
        {
            get
            {
                if (ViewState["MyViewState"] == null)
                {
                    return new List<InvoiceDetailModel>();
                }
                return ViewState["MyViewState"] as List<InvoiceDetailModel>;
            }
            set
            {
                ViewState["MyViewState"] = value;
            }
        }
        public List<InvoiceDetailModel> invoiceDetailList
        {
            get
            {
                if (ViewState["MyViewStateINV"] == null)
                {
                    return new List<InvoiceDetailModel>();
                }
                return ViewState["MyViewStateINV"] as List<InvoiceDetailModel>;
            }
            set
            {
                ViewState["MyViewStateINV"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Session["SId"].ToString() != string.Empty)
                        siteId = Session["SId"].ToString();
                    if (Session["VId"].ToString() != string.Empty)
                        companyId = Session["VId"].ToString();
                    _RoleId = Session["mRoleID"].ToString();
                    if (Session["EId"].ToString() != string.Empty)
                        _EmployeeId = Session["EId"].ToString();
                    if (Session["EODDt"] != null)
                        txtReceiptDate.Text = Session["EODDt"].ToString(); //DateTime.Now.ToString("dd-MMM-yyyy");
                    else
                    {
                        if (Request.QueryString["date"] != null)
                        {
                            txtReceiptDate.Text = Request.QueryString["date"].ToString();
                        }
                        else
                        {
                            if (Session["DEODt"] != null)
                            {
                                txtReceiptDate.Text = Session["DEODt"].ToString();
                            }
                            else
                            {
                                txtReceiptDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                            }
                        }
                    }
                    BindInvoicesForCurrentDate();
                    if (!string.IsNullOrWhiteSpace(txtReceiptDate.Text))
                    { BindEODfile(); }
                    BindIVendors();
                    BindInvoiceDropdown();

                    PayrollQuery.FillDDNon(ddlCheckedBy, "EXEC usp_GetEmployeeApp'" + Session["SId"].ToString() + "','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "'", "EmpName", "EmpId");
                    ddlCheckedBy.Items.Insert(0, new ListItem("---Select---", "0"));
                    PayrollQuery.FillDDNon(ddlVerifiedBy, "EXEC usp_GetEmployeeApp'" + Session["SId"].ToString() + "','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "'", "EmpName", "EmpId");
                    ddlVerifiedBy.Items.Insert(0, new ListItem("---Select---", "0"));
                    if (Request.QueryString["VId"] != null)
                    {
                        decimal id = 0M;
                        decimal.TryParse(Request.QueryString["VId"], out id);
                        ViewState["_InvoiceId"] = id;
                        if (id > 0M)
                        { PopulateRacordByQueryString(); }

                    }
                    else if (Request.QueryString["otherinvoiceid"] != null)
                    {
                        decimal id = 0M;
                        decimal.TryParse(Request.QueryString["otherinvoiceid"], out id);
                        ViewState["_InvoiceId"] = id;
                        Session["SId"] = Request.QueryString["SId"];
                        if (id > 0M)
                        { PopulateRacordByQueryString(); }

                    }
                    else if (Request.QueryString["date"] != null)
                    {
                        string date = Request.QueryString["date"].ToString();
                        string file = Request.QueryString["file"].ToString();
                        string EODFileID = Request.QueryString["EODFileID"].ToString();
                        txtReceiptDate.Text = date;
                        ddlInvoices.SelectedValue = EODFileID;
                        //                        ddlInvoices.DataBind();
                        //BindEODfile();
                        //  BindInvoiceDropdown();
                        btnUpdate.Style["display"] = "none";
                        btnSubmit.Style["display"] = "inline-block";
                        ddlInvoices_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        if (Session["EODDt"] != null)
                            sessionEntryDate = Convert.ToDateTime(Session["EODDt"]);
                        if (Session["DEODt"] != null)
                            sessionEntryDate = Convert.ToDateTime(Session["DEODt"]);
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter entry date on dashboard');", true);
                            return;
                        }
                        string str = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtReceiptNo.Text = new InvoiceProvider().GenerateRecieptNoBySiteId(str);

                        btnSubmit.Style["display"] = "inline-block";
                        //cbInvShort.Checked = false;
                        //dvItem.Style["display"] = "none";
                    }
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtReceiptDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        public void BindEODfile()
        {
            //string saleType = "Purchase/invoice";
            //List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtReceiptDate.Text));

            if (ViewState["_InvoiceId"] != null)
            {
                sql = "EXEC [dbo].[usp_GetOtherInvoiceFileList] 'OtherInvoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["_InvoiceId"].ToString()) + "','" + Session["SId"].ToString() + "'";
            }
            else
                sql = "EXEC [dbo].[usp_GetOtherInvoiceFileList] 'OtherInvoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "',null,'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0 && dt != null)
            {
                dlImg.DataSource = dt;
                dlImg.DataBind();
            }

            //dlImg.DataSource = result;
            //dlImg.DataBind();
        }
        public void BindInvoiceDropdown()
        {
            //string saleType = "Purchase/invoice";
            ddlInvoices.Items.Clear();
            sql = "";
            if (ViewState["_InvoiceId"] != null)
            {
                sql = "EXEC [dbo].[usp_GetOtherInvoiceList] 'OtherInvoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["_InvoiceId"].ToString()) + "','" + Session["SId"].ToString() + "'";
            }
            else
                sql = "EXEC [dbo].[usp_GetOtherInvoiceList] 'OtherInvoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "',null,'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {

                ddlInvoices.Items.Clear();
                ddlInvoices.DataSource = dt;
                ddlInvoices.DataTextField = "PhysicalName";
                ddlInvoices.DataValueField = "EODFileID";
                ddlInvoices.DataBind();
                ddlInvoices.Items.Insert(0, "<-Select->");
            }
        }
        public void BindIVendors()
        {
            List<VendorModel> result = VendorProvider.VendorListForDropdown(Session["SId"].ToString());
            result.Insert(0, new VendorModel
            {
                VendorId = 0,
                VendorName = "<-Select->"
            });
            ddlVendor.DataSource = result;
            ddlVendor.DataTextField = "VendorName";
            ddlVendor.DataValueField = "VendorId";
            ddlVendor.SelectedIndex = 0;
            ddlVendor.DataBind();
        }
        void PopulateRacordByQueryString()
        {
            if (ViewState["_InvoiceId"] != null)
                decimal.TryParse(ViewState["_InvoiceId"].ToString(), out InvoiceId);
            InvoiceModel model = new InvoiceProvider().GetOtherInvoicesByInvoiceId(InvoiceId, Session["SId"].ToString());
            if (model != null)
            {
                BindInvoiceDropdown();
                txtInvDate.Text = model.InvoiceDate.ToString("dd-MMM-yyyy");
                txtInvNo.Text = model.InvoiceNo;
                txtReceiptNo.Text = model.ReceiptNo;
                txtReceiptDate.Text = model.ReceiptDate.ToString("dd-MMM-yyyy");
                txtDlvDocNo.Text = model.DeliveryDocumentNo;
                txtDlvDate.Text = model.DeliveryDocumentDate.ToString("dd-MMM-yyyy");
                // chkCashPaid.Checked = model.IsCashPaid;
                string id = model.VendorId.ToString();
                ddlVendor.SelectedItem.Value = id;
                ddlVendor.SelectedItem.Text = model.Vendor;
                ddlInvoices.SelectedValue = model.EODFileID;
                BindEODfile();
                BindInvoiceDropdown();
                txtAddress.Text = model.Address;
                txtInvAmt.Text = model.InvoiceAmount.ToString();
                txtInvGSTAmt.Text = model.InvoiceGstAmount.ToString();
                txtTotalInvAmount.Text = model.InvoiceTotalAmount.ToString();
                //txtDrawerAmount.Text = model.AmountPaidByDrawer.ToString();
                //txtSafeAmount.Text = model.AmountPaidBySafe.ToString();
                ddlCheckedBy.SelectedValue = model.CheckedBy;
                ddlVerifiedBy.SelectedValue = model.VerifiedBy;
                sessionDateByQueryString = model.SessionEntryDate;
                invoiceDetailList = model.InvoiceModelList.ToList();

                //invoiceShortageDetailList = model.InvoiceModelList.Where(cc => cc.IsShortage).ToList();



                if ((_RoleId == "1" || _RoleId == "2") && (model.Status == 0))
                {
                    btnUpdate.Style["display"] = "inline-block";
                    btnSubmit.Style["display"] = "none";
                }
                else if (_RoleId == "3")
                {

                    btnSubmit.Style["display"] = "none";
                    btnUpdate.Style["display"] = "none";
                }
                if (Session["EId"].ToString() == model.InitiateBy)
                {
                    btnDelete.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "inline-block";
                }
                if (Session["EId"].ToString() == model.InitiateBy)
                {
                    btnDelete.Style["display"] = "inline-block";
                }


            }
        }
        void BindInvoicesForCurrentDate()
        {
            string loginid = Session["EId"].ToString();
            string sessionDate = txtReceiptDate.Text.Trim();
            List<InvoiceModel> lstInvoices = new List<InvoiceModel>();
            if (Session["mRoleID"].ToString() == "1")
                lstInvoices = new InvoiceProvider().GetOtherInvoicesByLoginIdandDate(loginid, sessionDate, Session["SId"].ToString());//InvoiceProvider.GetInvoicesByLoginId(loginid, invoiceDate);
            else
                lstInvoices = new InvoiceProvider().GetOtherInvoicesByDate(sessionDate, Session["SId"].ToString());//InvoiceProvider.GetInvoicesByLoginId(loginid, invoiceDate);
            gvInvoice.DataSource = lstInvoices;
            gvInvoice.DataBind();

            if (lstInvoices.Count > 0)
            {
                Label lblInvAmtF = (Label)gvInvoice.FooterRow.FindControl("lblInvAmtF");
                Label lblInvGSTAmtF = (Label)gvInvoice.FooterRow.FindControl("lblInvGSTAmtF");
                Label lblTotalInvAmtF = (Label)gvInvoice.FooterRow.FindControl("lblTotalInvAmtF");
                lblInvAmtF.Text = "0.00"; lblInvGSTAmtF.Text = "0.00"; lblTotalInvAmtF.Text = "0.00";
                foreach (GridViewRow rw in gvInvoice.Rows)
                {
                    Label lblInvAmt = (Label)rw.FindControl("lblInvAmt");
                    Label lblInvGSTAmt = (Label)rw.FindControl("lblInvGSTAmt");
                    Label lblTotalInvAmt = (Label)rw.FindControl("lblTotalInvAmt");
                    if (lblInvAmt.Text.Trim() == "") lblInvAmt.Text = "0.00";
                    if (lblInvGSTAmt.Text.Trim() == "") lblInvGSTAmt.Text = "0.00";
                    if (lblTotalInvAmt.Text.Trim() == "") lblTotalInvAmt.Text = "0.00";
                    lblInvAmtF.Text = (Convert.ToDouble(lblInvAmtF.Text) + Convert.ToDouble(lblInvAmt.Text)).ToString("0.00");
                    lblInvGSTAmtF.Text = (Convert.ToDouble(lblInvGSTAmtF.Text) + Convert.ToDouble(lblInvGSTAmt.Text)).ToString("0.00");
                    lblTotalInvAmtF.Text = (Convert.ToDouble(lblTotalInvAmtF.Text) + Convert.ToDouble(lblTotalInvAmt.Text)).ToString("0.00");
                }
            }
        }
        protected void ddlVendor_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (ddlVendor.SelectedIndex > 0)
            {
                int vId = 0, mopId = 0;
                int.TryParse(ddlVendor.SelectedValue, out vId);
                mopId = new VendorProvider().GetMOPIdbyVendorId(vId);
                DataTable srch = Query.ShowResult.FetchDataTable("SELECT [VendorAdd] FROM [tbl_Vendor] WHERE [VendorId]='" + ddlVendor.SelectedValue + "'");
                if (srch != null)
                {
                    if (srch.Rows.Count > 0)
                    {
                        txtAddress.Text = srch.Rows[0]["VendorAdd"].ToString();
                    }
                    else
                    {
                        txtAddress.Text = "";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
                else
                {
                    txtAddress.Text = "";
                }
            }
            else
            {
                txtAddress.Text = "";
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            btnSubmit.Enabled = false;
            if (txtReceiptNo.Text.Trim() != "" && txtReceiptDate.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvDate.Text.Trim() != "" && Convert.ToInt32(ddlVendor.SelectedValue) > 0 && ddlCheckedBy.SelectedIndex > 0 && ddlVerifiedBy.SelectedIndex > 0 && ddlInvoices.SelectedIndex > 0)
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Invoice' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                if (DataReader.Read())
                {
                    arr.Add(DataReader.GetValue(5).ToString().Trim());
                    arr.Add(DataReader.GetValue(6).ToString().Trim());
                    arr.Add(DataReader.GetValue(7).ToString().Trim());
                    arr.Add(DataReader.GetValue(8).ToString().Trim());
                    arr.Add(DataReader.GetValue(9).ToString().Trim());
                    arr.Add(DataReader.GetValue(10).ToString().Trim());
                    arr.Add(DataReader.GetValue(14).ToString().Trim());
                    arr.Add(DataReader.GetValue(15).ToString().Trim());

                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                    return;
                }
                DataReader.Close();


                InvoiceModel model = new InvoiceModel();
                InvoiceDetailModel invoiceDetailModel = new InvoiceDetailModel();
                if (ViewState["_InvoiceId"] != null)
                    decimal.TryParse(ViewState["_InvoiceId"].ToString(), out InvoiceId);
                model.InvoiceId = InvoiceId;
                model.CompanyId = companyId;
                model.SiteId = Session["SId"].ToString();
                decimal drawerAmout, safeAmount, invoiceAmount, invoiceGSTAmount, totalInvoiceAmount = 0M;
                //decimal.TryParse(txtDrawerAmount.Text.Trim(), out drawerAmout);
                //decimal.TryParse(txtSafeAmount.Text.Trim(), out safeAmount);
                decimal.TryParse(txtInvAmt.Text.Trim(), out invoiceAmount);
                decimal.TryParse(txtInvGSTAmt.Text.Trim(), out invoiceGSTAmount);
                decimal.TryParse(txtTotalInvAmount.Text.Trim(), out totalInvoiceAmount);
                DateTime docDeliveryDate = DateTime.MinValue;
                DateTime.TryParse(txtDlvDate.Text, out docDeliveryDate);
                model.ReceiptNo = txtReceiptNo.Text.Trim();
                if (!string.IsNullOrEmpty(ddlInvoices.SelectedValue))
                    model.InvoiceFileName = ddlInvoices.SelectedItem.Text;
                model.ReceiptDate = Convert.ToDateTime(txtReceiptDate.Text.Trim());
                if (!string.IsNullOrWhiteSpace(txtReceiptDate.Text))
                    model.StrReceiptDate = txtReceiptDate.Text.Trim();
                model.InvoiceNo = txtInvNo.Text.Trim();
                model.InvoiceDate = Convert.ToDateTime(txtInvDate.Text.Trim());
                if (!string.IsNullOrWhiteSpace(txtDlvDate.Text))
                    model.DeliveryDocumentDate = docDeliveryDate;
                model.DeliveryDocumentNo = txtDlvDocNo.Text.Trim();
                model.VendorId = Convert.ToInt32(ddlVendor.SelectedValue);
                model.Address = txtAddress.Text.Trim();

                //model.AmountPaidBySafe = safeAmount;
                //model.AmountPaidByDrawer = drawerAmout;
                //if (safeAmount > 0M || drawerAmout > 0M)
                //    model.IsCashPaid = true;
                //else
                //    model.IsCashPaid = false;
                if (_RoleId == "1")
                {
                    model.Status = 1;
                    model.IsApproved = true;
                }
                else if (_RoleId == "2")
                {
                    model.Status = 0;
                    model.IsApproved = true;
                }
                decimal.TryParse(txtInvAmt.Text, out invoiceAmount);
                decimal.TryParse(txtInvGSTAmt.Text, out invoiceGSTAmount);
                decimal.TryParse(txtTotalInvAmount.Text, out totalInvoiceAmount);
                model.InvoiceAmount = invoiceAmount;
                model.InvoiceTotalAmount = totalInvoiceAmount;
                model.InvoiceGstAmount = invoiceGSTAmount;
                model.InitiateBy = Session["EId"].ToString(); 
                model.EODFileID = ddlInvoices.SelectedValue;
                model.CreatedBy = Convert.ToInt32(Session["SNo"].ToString());
                if (Request.QueryString["VId"] != null)
                {
                    model.SessionEntryDate = Convert.ToDateTime(txtReceiptDate.Text);
                }
                else
                {
                    model.SessionEntryDate = Convert.ToDateTime(txtReceiptDate.Text);
                }
                if (Request.QueryString["date"] != null) { model.SessionEntryDate = Convert.ToDateTime(Request.QueryString["date"]); }


                if (ddlCheckedBy.SelectedIndex > 0 && ddlVerifiedBy.SelectedIndex > 0)
                {
                    model.CheckedBy = ddlCheckedBy.SelectedValue;
                    model.VerifiedBy = ddlVerifiedBy.SelectedValue;

                    model.App1 = arr[0].ToString();
                    model.App2 = arr[1].ToString();
                    model.App3 = arr[2].ToString();
                    var msgCode = new InvoiceProvider().SaveUpdateOtherInvoice(model);
                    ResetItems();
                    BindInvoicesForCurrentDate();
                    btnUpdate.Style["display"] = "none";
                    btnSubmit.Style["display"] = "inline-block";

                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Successfully saved !');", true);
                }
                else
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select checked by and verified by...!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter mandatory fields...!');", true);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            decimal InvoiceID = 0M;
            decimal.TryParse(ViewState["_InvoiceId"].ToString(), out InvoiceID);
            if (InvoiceID > 0M)
            {
                bool val = false;
                val = Query.ShowResult.DMLanguage("EXEC usp_DeleteOtherInvoice " + InvoiceID + "");
                if (val == true)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Invoice Successfully Deleted !'); window.location='" + Request.ApplicationPath + "/EOD/Invoice.aspx';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Oops Error Occurred , Please Contact Administrator !'); window.location='" + Request.ApplicationPath + "/EOD/Invoice.aspx';", true);
                }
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
            if (txtTotalInvAmount.Text.Trim() == "") txtTotalInvAmount.Text = "0.00";
            txtInvAmt.Text = (Convert.ToDouble(txtTotalInvAmount.Text) - Convert.ToDouble(txtInvGSTAmt.Text)).ToString("0.00");
        }
        protected void gvInvoice_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //int Str1;
            if (e.CommandName == "Select")
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                //BindInvoiceDropdown();
                //Str1 = Convert.ToInt32(gvInvoice.DataKeys[e.ro.ItemIndex]);
                Label lblInvNo = (Label)gvInvoice.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvNo");
                HiddenField hfIvoiceId = (HiddenField)gvInvoice.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfIvoiceId");
                //decimal.TryParse(ViewState["_InvoiceId"].ToString(), out InvoiceId);
                InvoiceId = Convert.ToDecimal(hfIvoiceId.Value);
                ViewState["_InvoiceId"] = InvoiceId;
                BindInvoiceDropdown();
                BindEODfile();
                InvoiceModel model = new InvoiceProvider().GetOtherInvoicesByInvoiceId(InvoiceId, Session["SId"].ToString());
                if (model != null)
                {
                    if (model.Status == 1) { btnUpdate.Enabled = false; }
                    txtInvDate.Text = model.InvoiceDate.ToString("dd-MMM-yyyy");
                    txtInvNo.Text = model.InvoiceNo;
                    txtReceiptNo.Text = model.ReceiptNo;
                    txtReceiptDate.Text = model.ReceiptDate.ToString("dd-MMM-yyyy");
                    txtDlvDocNo.Text = model.DeliveryDocumentNo;
                    txtDlvDate.Text = model.DeliveryDocumentDate.ToString("dd-MMM-yyyy");
                    if (ddlVendor.Items.FindByValue(model.VendorId.ToString()) != null)
                    {
                        ddlVendor.SelectedValue = model.VendorId.ToString();
                    }

                    //ddlVendor.SelectedValue = model.VendorId.ToString();
                    txtAddress.Text = model.Address;
                    txtInvAmt.Text = model.InvoiceAmount.ToString();
                    txtInvGSTAmt.Text = model.InvoiceGstAmount.ToString();
                    txtTotalInvAmount.Text = model.InvoiceTotalAmount.ToString();
                    //txtDrawerAmount.Text = model.AmountPaidByDrawer.ToString();
                    //txtSafeAmount.Text = model.AmountPaidBySafe.ToString();
                    if (ddlCheckedBy.Items.FindByValue(model.CheckedBy.ToString()) != null)
                    {
                        ddlCheckedBy.SelectedValue = model.CheckedBy.ToString();
                    }
                    if (ddlVerifiedBy.Items.FindByValue(model.VerifiedBy.ToString()) != null)
                    {
                        ddlVerifiedBy.SelectedValue = model.VerifiedBy;
                    }

                    invoiceShortageDetailList = model.InvoiceModelList.Where(cc => cc.IsShortage).ToList();

                    btnUpdate.Style["display"] = "inline-block";
                    btnSubmit.Style["display"] = "none";
                    if (Session["EId"].ToString() == model.InitiateBy)
                    {
                        btnDelete.Style["display"] = "inline-block";
                    }
                    try
                    {
                        if (model.InvoiceFileName == "<-Select->")
                            ddlInvoices.SelectedIndex = 0;
                        else
                            if (ddlInvoices.Items.FindByValue(model.EODFileID.ToString()) != null)
                        { ddlInvoices.SelectedValue = model.EODFileID; }

                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }
            }
        }

        protected void ddlInvoices_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                sql = "EXEC [dbo].[usp_GetInvoiceFileListByEOD] '" + ddlInvoices.SelectedValue + "','" + Session["SId"].ToString() + "'";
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
        private void ResetItems()
        {

            txtInvNo.Text = txtInvDate.Text = txtDlvDocNo.Text = txtDlvDate.Text = txtAddress.Text = string.Empty;
            //txtDrawerAmount.Text = txtSafeAmount.Text = string.Empty;
            ddlVendor.SelectedIndex = 0;
            BindIVendors();
            string str = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
            txtReceiptNo.Text = new InvoiceProvider().GenerateRecieptNoBySiteId(str);
            txtInvAmt.Text = txtInvGSTAmt.Text = txtTotalInvAmount.Text = string.Empty;
            ddlCheckedBy.SelectedIndex = 0;
            ddlVerifiedBy.SelectedIndex = 0;


        }


        protected void txtTotalInvAmount_TextChanged(object sender, EventArgs e)
        {
            try
            {

                if (txtTotalInvAmount.Text.Trim() == "") txtTotalInvAmount.Text = "0.00"; if (txtInvGSTAmt.Text.Trim() == "") txtInvGSTAmt.Text = "0.00";
                txtInvAmt.Text = (Convert.ToDouble(txtTotalInvAmount.Text) - Convert.ToDouble(txtInvGSTAmt.Text)).ToString("0.00");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    }
}