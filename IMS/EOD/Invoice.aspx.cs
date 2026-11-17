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
    public partial class Invoice : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        private SqlDatabase db; private SqlConnection contran; private SqlCommand cmd;
        private String sql, field; private DataSet ds; private IDataReader DataReader = null;//IDataReader
        private int itemCategoryId = 0;
        private string companyId = string.Empty;
        private string siteId = string.Empty;
        private static List<InvoiceDetailModel> finaDetailList = new List<InvoiceDetailModel>();
        decimal InvoiceId = 0M;
        static string _RoleId = string.Empty;
        private static DateTime sessionEntryDate = DateTime.MinValue;
        private static DateTime sessionDateByQueryString = DateTime.MinValue;
        private static string _EmployeeId = string.Empty;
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
                if (Request.QueryString["EODDt"] != null && Request.QueryString["SId"] != null)
                {
                    string param1Value = Request.QueryString["EODDt"];
                    string param2Value = Request.QueryString["sid"];
                    Session["EODDt"] = param1Value;
                    Session["SId"] = param2Value;
                    bool shouldHideButton = true; // Replace with your condition

                    // Hide the button based on the condition
                    btnUpdate.Visible = !shouldHideButton;

                }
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
                    BindItemCategory();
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
                    else if (Request.QueryString["date"] != null)
                    {
                        string date = Request.QueryString["date"].ToString();
                        string file = Request.QueryString["file"].ToString();
                        string EODFileID = Request.QueryString["EODFileID"].ToString();
                        txtReceiptDate.Text = date;
                        ddlInvoices.SelectedValue = EODFileID;
                        btnUpdate.Style["display"] = "none";
                        btnSubmit.Style["display"] = "inline-block";
                        ddlInvoices_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        if (Session["EODDt"] != null)
                            sessionEntryDate = Convert.ToDateTime(Session["EODDt"]);
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter entry date on dashboard');", true);
                            return;
                        }
                        string str = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtReceiptNo.Text = new InvoiceProvider().GenerateRecieptNoBySiteId(str);

                        btnSubmit.Style["display"] = "inline-block";
                    }
                    if (Session["EODDt"] != null)
                        txtReceiptDate.Text = Session["EODDt"].ToString(); //DateTime.Now.ToString("dd-MMM-yyyy");
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            if (Session["mRoleID"].ToString() == "2")
            {
                if (Request.QueryString["VId"] == null)
                {
                    DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtReceiptDate.Text + "','" + Session["SId"].ToString() + "'");
                    if (dtCon.Rows[0][0].ToString() != "0")
                    {
                        form.Style["pointer-events"] = "none";
                    }
                }
            }
            else if (Session["mRoleID"].ToString() == "1")
            {
                if (Request.QueryString["VId"] == null)
                {
                    DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtReceiptDate.Text + "','" + Session["SId"].ToString() + "'");
                    if (dtCon.Rows[0][0].ToString() != "0")
                    {
                        form.Style["pointer-events"] = "none";
                    }
                }
            }
            else if (Session["mRoleID"].ToString() == "10" || Session["mRoleID"].ToString() == "9")
            {
                form.Style["pointer-events"] = "none";
            }
            else
            {

            }
        }
        public void BindEODfile()
        {
            if (ViewState["_InvoiceId"] != null)
            {
                if (Request.QueryString["SId"] != null)
                    sql = "EXEC [dbo].[usp_GetInvoiceFileList] 'Purchase/Invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["_InvoiceId"].ToString()) + "','" + Request.QueryString["SId"].ToString() + "'";
                else
                    sql = "EXEC [dbo].[usp_GetInvoiceFileList] 'Purchase/Invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["_InvoiceId"].ToString()) + "','" + Session["SId"].ToString() + "'";
            }
            else
                sql = "EXEC [dbo].[usp_GetInvoiceFileList] 'Purchase/Invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "',null,'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0 && dt != null)
            {
                dlImg.DataSource = dt;
                dlImg.DataBind();
            }

        }
        public void BindInvoiceSummary()
        {
            if (ViewState["_InvoiceId"] != null)
            {
                if (Request.QueryString["SId"] != null)
                    sql = "EXEC [dbo].[usp_GetInvoiceItemSummary] '" + Convert.ToInt32(ViewState["_InvoiceId"].ToString()) + "','" + Request.QueryString["SId"].ToString() + "'";
                else
                    sql = "EXEC [dbo].[usp_GetInvoiceItemSummary] '" + Convert.ToInt32(ViewState["_InvoiceId"].ToString()) + "','" + Session["SId"].ToString() + "'";
            }
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvInvoiceSummary.DataSource = dt;
                gvInvoiceSummary.DataBind();
            }
            else
            {
                gvInvoiceSummary.DataSource = null;
                gvInvoiceSummary.DataBind();
            }

        }
        public void BindInvoiceDropdown()
        {
            //string saleType = "Purchase/invoice";
            ddlInvoices.Items.Clear();
            sql = "";
            if (ViewState["_InvoiceId"] != null)
            {
                if (Request.QueryString["SId"] != null)
                    sql = "EXEC [dbo].[usp_GetInvoiceList] 'Purchase/Invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["_InvoiceId"].ToString()) + "','" + Request.QueryString["SId"].ToString() + "'";
                else
                    sql = "EXEC [dbo].[usp_GetInvoiceList] 'Purchase/Invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["_InvoiceId"].ToString()) + "','" + Session["SId"].ToString() + "'";
            }
            else
            {
                if (Request.QueryString["SId"] != null)
                    sql = "EXEC [dbo].[usp_GetInvoiceList] 'Purchase/Invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "',null,'" + Request.QueryString["SId"] + "'";
                else
                    sql = "EXEC [dbo].[usp_GetInvoiceList] 'Purchase/Invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "',null,'" + Session["SId"].ToString() + "'";
            }
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                //{
                //    dlImg.DataSource = dt;
                //    ddlInvoices.DataBind();
                //}
                //List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtReceiptDate.Text));
                //result.Insert(0, new EODFileModel
                //{
                //    SaleLink = "<-Select->",
                //    PhysicalName = "<-Select->"
                //});

                //item category binding for Inventory Items
                ddlInvoices.Items.Clear();
                ddlInvoices.DataSource = dt;
                ddlInvoices.DataTextField = "PhysicalName";
                ddlInvoices.DataValueField = "EODFileID";
                ddlInvoices.DataBind();
                ddlInvoices.Items.Insert(0, "<-Select->");
            }
        }
        public void BindItemCategory()
        {
            List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdown();
            result.Insert(0, new ItemCategoryModel
            {
                ItemCategoryId = 0,
                ItemCategoryName = "<-Select->"
            });

            //item category binding for Inventory Items
            ddlItemCat.DataSource = result.OrderBy(cc => cc.ItemCategoryName);
            ddlItemCat.DataTextField = "ItemCategoryName";
            ddlItemCat.DataValueField = "ItemCategoryId";
            ddlItemCat.SelectedIndex = 0;
            ddlItemCat.DataBind();

            //item category binding for shortage Items
            //ddlCategory.DataSource = result;
            //ddlCategory.DataTextField = "ItemCategoryName";
            //ddlCategory.DataValueField = "ItemCategoryId";
            //ddlCategory.SelectedIndex = 0;
            //ddlCategory.DataBind();
        }
        private void BindSubCategory()
        {
            int categoryId = 0;
            int.TryParse(ddlItemCat.SelectedValue, out categoryId);
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == categoryId).OrderBy(cc => cc.ItemSubCategoryName).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCategory);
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
            string siteid = Session["SId"].ToString();
            InvoiceModel model = new InvoiceModel();
            if (!string.IsNullOrEmpty(siteid) && siteid != "0")
                model = new InvoiceProvider().GetInvoicesByInvoiceId(InvoiceId, siteid);
            else
            {
                model = new InvoiceProvider().GetInvoicesDetailByInvoiceId(InvoiceId);
            }
            if (model != null)
            {
                BindInvoiceDropdown();
                txtGcomment.Text = model.GeneralComment;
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
                txtInvPSTAmt.Text = model.InvoicePstAmount.ToString();
                txtTotalInvAmount.Text = model.InvoiceTotalAmount.ToString();
                txtDrawerAmount.Text = model.AmountPaidByDrawer.ToString();
                txtSafeAmount.Text = model.AmountPaidBySafe.ToString();
                ddlCheckedBy.SelectedValue = model.CheckedBy;
                ddlVerifiedBy.SelectedValue = model.VerifiedBy;
                sessionDateByQueryString = model.SessionEntryDate;
                invoiceDetailList = model.InvoiceModelList.ToList();
                gvInventoryItems.DataSource = invoiceDetailList;
                gvInventoryItems.DataBind();
                invoiceShortageDetailList = model.InvoiceModelList.Where(cc => cc.IsShortage).ToList();
                GVClaimedItems.DataSource = invoiceShortageDetailList;
                GVClaimedItems.DataBind();
                GridRowColor();
                btnAddInventoryItem.Style["display"] = "none";
                if ((_RoleId == "1" || _RoleId == "2") && (model.Status == 0))
                {
                    btnUpdate.Style["display"] = "inline-block";
                    btnSubmit.Style["display"] = "none";
                    btnAddInventoryItem.Style["display"] = "inline-block";
                }
                else if (_RoleId == "3")
                {
                    btnApproved.Style["display"] = "none";
                    btnSubmit.Style["display"] = "none";
                    btnUpdate.Style["display"] = "none";
                    btnAddInventoryItem.Style["display"] = "none";
                }
                if (Session["EId"].ToString() == model.InitiateBy)
                {
                    btnDelete.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "inline-block";
                    btnAddInventoryItem.Style["display"] = "inline-block";
                    if (Request.QueryString["initby"] != null)
                    {
                        FillConversation();
                        audit.Visible = true;
                    }
                    else
                    {
                        audit.Visible = false;
                    }
                }
                if (Session["EId"].ToString() == model.InitiateBy)
                {
                    btnDelete.Style["display"] = "inline-block";
                }
                BindShortageGrid();
                BindInvoiceSummary();
            }
        }
        void BindInvoicesForCurrentDate()
        {
            string loginid = Session["EId"].ToString();
            string sessionDate = txtReceiptDate.Text.Trim();
            List<InvoiceModel> lstInvoices = new List<InvoiceModel>();
            if (Request.QueryString["VId"] != null && Request.QueryString["SId"] != null)
            {
                lstInvoices = new InvoiceProvider().GetInvoicesByInvoiceIdSite(Convert.ToDecimal(Request.QueryString["VId"]), Request.QueryString["SId"]);
            }
            else
            {
                if (Session["mRoleID"].ToString() == "1")
                    lstInvoices = new InvoiceProvider().GetInvoicesByLoginIdandDate(loginid, Convert.ToDateTime(txtReceiptDate.Text), Session["SId"].ToString());//InvoiceProvider.GetInvoicesByLoginId(loginid, invoiceDate);
                else
                    lstInvoices = new InvoiceProvider().GetInvoicesByDate(Convert.ToDateTime(txtReceiptDate.Text), Session["SId"].ToString());//InvoiceProvider.GetInvoicesByLoginId(loginid, invoiceDate);
            }
            gvInvoice.DataSource = lstInvoices;
            gvInvoice.DataBind();

            if (lstInvoices.Count > 0)
            {
                Label lblInvAmtF = (Label)gvInvoice.FooterRow.FindControl("lblInvAmtF");
                Label lblInvGSTAmtF = (Label)gvInvoice.FooterRow.FindControl("lblInvGSTAmtF");
                Label lblInvPSTAmtF = (Label)gvInvoice.FooterRow.FindControl("lblInvPSTAmtF");
                Label lblTotalInvAmtF = (Label)gvInvoice.FooterRow.FindControl("lblTotalInvAmtF");
                lblInvAmtF.Text = "0.00"; lblInvGSTAmtF.Text = "0.00"; lblInvPSTAmtF.Text = "0.00"; lblTotalInvAmtF.Text = "0.00";
                foreach (GridViewRow rw in gvInvoice.Rows)
                {
                    Label lblInvAmt = (Label)rw.FindControl("lblInvAmt");
                    Label lblInvGSTAmt = (Label)rw.FindControl("lblInvGSTAmt");
                    Label lblInvPSTAmt = (Label)rw.FindControl("lblInvPSTAmt");
                    Label lblTotalInvAmt = (Label)rw.FindControl("lblTotalInvAmt");
                    if (lblInvAmt.Text.Trim() == "") lblInvAmt.Text = "0.00";
                    if (lblInvGSTAmt.Text.Trim() == "") lblInvGSTAmt.Text = "0.00";
                    if (lblInvPSTAmt.Text.Trim() == "") lblInvPSTAmt.Text = "0.00";
                    if (lblTotalInvAmt.Text.Trim() == "") lblTotalInvAmt.Text = "0.00";
                    lblInvAmtF.Text = (Convert.ToDouble(lblInvAmtF.Text) + Convert.ToDouble(lblInvAmt.Text)).ToString("0.00");
                    lblInvGSTAmtF.Text = (Convert.ToDouble(lblInvGSTAmtF.Text) + Convert.ToDouble(lblInvGSTAmt.Text)).ToString("0.00");
                    lblInvPSTAmtF.Text = (Convert.ToDouble(lblInvPSTAmtF.Text) + Convert.ToDouble(lblInvPSTAmt.Text)).ToString("0.00");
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
                if (mopId == (int)MOPEnum.Cash)
                {
                    pnlCashPaid.Enabled = true;
                }
                else
                {
                    pnlCashPaid.Enabled = false;
                    txtDrawerAmount.Text = txtSafeAmount.Text = string.Empty;
                }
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

            if (txtReceiptNo.Text.Trim() != "" && txtReceiptDate.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvDate.Text.Trim() != "" && Convert.ToInt32(ddlVendor.SelectedValue) > 0 && ddlCheckedBy.SelectedIndex > 0 && ddlVerifiedBy.SelectedIndex > 0 && ddlInvoices.SelectedIndex > 0)
            {
                //btnSubmit.Enabled = false;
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
                decimal drawerAmout, safeAmount, invoiceAmount, invoiceGSTAmount, invoicePSTAmount, totalInvoiceAmount = 0M;
                decimal.TryParse(txtDrawerAmount.Text.Trim(), out drawerAmout);
                decimal.TryParse(txtSafeAmount.Text.Trim(), out safeAmount);
                decimal.TryParse(txtInvAmt.Text.Trim(), out invoiceAmount);
                decimal.TryParse(txtInvGSTAmt.Text.Trim(), out invoiceGSTAmount);
                decimal.TryParse(txtInvPSTAmt.Text.Trim(), out invoicePSTAmount);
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
                model.GeneralComment = txtGcomment.Text;
                model.AmountPaidBySafe = safeAmount;
                model.AmountPaidByDrawer = drawerAmout;
                if (safeAmount > 0M || drawerAmout > 0M)
                    model.IsCashPaid = true;
                else
                    model.IsCashPaid = false;
                if (_RoleId == "1" || _RoleId == "8")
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
                decimal.TryParse(txtInvPSTAmt.Text, out invoicePSTAmount);
                decimal.TryParse(txtTotalInvAmount.Text, out totalInvoiceAmount);
                model.InvoiceAmount = invoiceAmount;
                model.InvoiceTotalAmount = totalInvoiceAmount;
                model.InvoiceGstAmount = invoiceGSTAmount;
                model.InvoicePstAmount = invoicePSTAmount;
                model.InitiateBy = _EmployeeId;
                model.EODFileID = ddlInvoices.SelectedValue;
                model.CreatedBy = Convert.ToInt32(Session["SNo"].ToString());
                if (Request.QueryString["VId"] != null)
                {
                    model.SessionEntryDate = sessionDateByQueryString;
                }
                else
                {
                    model.SessionEntryDate = sessionEntryDate;
                }
                if (Request.QueryString["date"] != null) { model.SessionEntryDate = Convert.ToDateTime(Request.QueryString["date"]); }
                //if (invoiceShortageDetailList.Count <= 0)
                //{
                foreach (var item in invoiceDetailList)
                {
                    decimal ItemID = item.Pk_ItemId;
                    var titem = invoiceShortageDetailList.Where(c => c.Pk_ItemId == ItemID && c.Rate == item.Rate);
                    if (titem == null || titem.Count() == 0)
                    {
                        invoiceDetailModel.Pk_ItemId = item.Pk_ItemId;
                        invoiceDetailModel.Quantity = item.Quantity;
                        invoiceDetailModel.Rate = item.Rate;
                        invoiceDetailModel.Amount = item.Amount;
                        invoiceDetailModel.GST = item.GST;
                        invoiceDetailModel.IsShortage = item.IsShortage;
                        invoiceDetailModel.TotalAmount = item.TotalAmount;
                        invoiceDetailModel.ClaimNo = ""; //txtClaimDate.Text;
                        invoiceDetailModel.OrderedQunatity = item.OrderedQunatity;
                        model.InvoiceModelList.Add(item);
                    }
                }
                //}
                foreach (var shortageitem in invoiceShortageDetailList)
                {
                    invoiceDetailModel.Pk_ItemId = shortageitem.Pk_ItemId;
                    invoiceDetailModel.IsShortage = shortageitem.IsShortage;
                    invoiceDetailModel.OrderedQunatity = shortageitem.OrderedQunatity;
                    invoiceDetailModel.Quantity = shortageitem.Quantity;
                    invoiceDetailModel.Rate = shortageitem.Rate;
                    invoiceDetailModel.RecievedQty = shortageitem.RecievedQty;
                    invoiceDetailModel.ClaimedAmount = shortageitem.ClaimedAmount;
                    invoiceDetailModel.ClaimedGST = shortageitem.ClaimedGST;
                    invoiceDetailModel.ClaimedTotalAmount = shortageitem.ClaimedTotalAmount;
                    model.InvoiceModelList.Add(shortageitem);
                }
                if (ddlCheckedBy.SelectedIndex > 0 && ddlVerifiedBy.SelectedIndex > 0)
                {
                    model.CheckedBy = ddlCheckedBy.SelectedValue;
                    model.VerifiedBy = ddlVerifiedBy.SelectedValue;

                    model.App1 = arr[0].ToString();
                    model.App2 = arr[1].ToString();
                    model.App3 = arr[2].ToString();
                    model.GeneralComment = txtGcomment.Text;
                    var msgCode = new InvoiceProvider().SaveUpdateInvoice(model);
                    UpdateStatus();
                    ResetItems();
                    invoiceDetailList = new List<InvoiceDetailModel>();
                    invoiceShortageDetailList = new List<InvoiceDetailModel>();
                    GVClaimedItems.DataSource = invoiceShortageDetailList;
                    GVClaimedItems.DataBind();
                    gvInventoryItems.DataSource = invoiceDetailList;
                    gvInventoryItems.DataBind();
                    BindInvoicesForCurrentDate();
                    btnUpdate.Style["display"] = "none";
                    btnSubmit.Style["display"] = "inline-block";

                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Successfully saved !');", true);
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "EOD/Invoice.aspx';", true);
                }
                else
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select checked by and verified by...!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter mandatory fields...!');", true);
            }
        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            if (ViewState["_InvoiceId"] != null)
                decimal.TryParse(ViewState["_InvoiceId"].ToString(), out InvoiceId);
            int msgCode = new InvoiceProvider().PostInvoiceTransaction(InvoiceId);
            Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
        }
        protected void btnReturn_Click(object sender, EventArgs e)
        {
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            decimal InvoiceID = 0M;
            decimal.TryParse(ViewState["_InvoiceId"].ToString(), out InvoiceID);
            if (InvoiceID > 0M)
            {
                bool val = false;
                val = Query.ShowResult.DMLanguage("EXEC usp_DeleteInvoice " + InvoiceID + "");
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
            if (txtInvAmt.Text.Trim() == "") txtInvAmt.Text = "0.00";
            if (txtInvGSTAmt.Text.Trim() == "") txtInvGSTAmt.Text = "0.00";
            if (txtInvPSTAmt.Text.Trim() == "") txtInvPSTAmt.Text = "0.00";
            txtTotalInvAmount.Text = (Convert.ToDouble(txtInvAmt.Text) + Convert.ToDouble(txtInvGSTAmt.Text) + Convert.ToDouble(txtInvPSTAmt.Text)).ToString("0.00");
        }
        protected void txtInvGSTAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtInvAmt.Text.Trim() == "") txtInvAmt.Text = "0.00";
            if (txtInvGSTAmt.Text.Trim() == "") txtInvGSTAmt.Text = "0.00";
            if (txtInvPSTAmt.Text.Trim() == "") txtInvPSTAmt.Text = "0.00";
            if (txtTotalInvAmount.Text.Trim() == "") txtTotalInvAmount.Text = "0.00";
            txtInvAmt.Text = (Convert.ToDouble(txtTotalInvAmount.Text) - Convert.ToDouble(txtInvGSTAmt.Text) - Convert.ToDouble(txtInvPSTAmt.Text)).ToString("0.00");
        }
        protected void txtInvPSTAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtInvAmt.Text.Trim() == "") txtInvAmt.Text = "0.00";
            if (txtInvGSTAmt.Text.Trim() == "") txtInvGSTAmt.Text = "0.00";
            if (txtInvPSTAmt.Text.Trim() == "") txtInvPSTAmt.Text = "0.00";
            if (txtTotalInvAmount.Text.Trim() == "") txtTotalInvAmount.Text = "0.00";
            txtInvAmt.Text = (Convert.ToDouble(txtTotalInvAmount.Text) - Convert.ToDouble(txtInvGSTAmt.Text) - Convert.ToDouble(txtInvPSTAmt.Text)).ToString("0.00");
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
                InvoiceModel model;
                if (Request.QueryString["SId"] != null)
                    model = new InvoiceProvider().GetInvoicesByInvoiceId(InvoiceId, Request.QueryString["SId"].ToString());
                else
                    model = new InvoiceProvider().GetInvoicesByInvoiceId(InvoiceId, Session["SId"].ToString());
                if (model != null)
                {
                    if (model.Status == 1)
                    {
                        if (Session["mRoleID"].ToString() == "8")
                            btnUpdate.Enabled = true;
                        else
                            btnUpdate.Enabled = false;
                    }
                    else if (model.Status == 0)
                    {
                        if (Session["mRoleID"].ToString() != "8")
                            btnUpdate.Enabled = true;
                    }
                    txtGcomment.Text = model.GeneralComment;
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
                    txtDrawerAmount.Text = model.AmountPaidByDrawer.ToString();
                    txtSafeAmount.Text = model.AmountPaidBySafe.ToString();
                    if (ddlCheckedBy.Items.FindByValue(model.CheckedBy.ToString()) != null)
                    {
                        ddlCheckedBy.SelectedValue = model.CheckedBy.ToString();
                    }

                    //ddlCheckedBy.SelectedValue = model.CheckedBy;
                    if (ddlVerifiedBy.Items.FindByValue(model.VerifiedBy.ToString()) != null)
                    {
                        ddlVerifiedBy.SelectedValue = model.VerifiedBy;
                    }
                    //invoiceDetailList = model.InvoiceModelList.Where(cc => !cc.IsShortage).ToList();
                    invoiceDetailList = model.InvoiceModelList.ToList();
                    gvInventoryItems.DataSource = invoiceDetailList;
                    gvInventoryItems.DataBind();
                    GridRowColor();
                    invoiceShortageDetailList = model.InvoiceModelList.Where(cc => cc.IsShortage).ToList();
                    foreach (var item in invoiceShortageDetailList)
                    {
                        //cbInvShort.Checked = item.IsShortage;
                        //cbInvShort_CheckedChanged(null, null);
                    }
                    GVClaimedItems.DataSource = invoiceShortageDetailList;
                    GVClaimedItems.DataBind();
                    btnUpdate.Style["display"] = "inline-block";
                    btnSubmit.Style["display"] = "none";
                    BindInvoiceSummary();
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
        private void BindShortageGrid()
        {
            DateTime claimDate = DateTime.Now;
            List<InvoiceDetailModel> lst = new List<InvoiceDetailModel>();
            decimal diffenceQuantity, claimedAmount, claimedGST = 0M, claimedTotalAmount = 0M;
            foreach (var item in invoiceDetailList)
            {
                if (item.OrderedQunatity != item.Quantity)
                {
                    diffenceQuantity = item.OrderedQunatity - item.Quantity;
                    claimedAmount = item.Rate * diffenceQuantity;
                    if (item.Quantity > 0)
                    {
                        claimedGST = (item.GST / item.Quantity) * diffenceQuantity;
                        claimedTotalAmount = claimedAmount + claimedGST;
                    }
                    else { claimedTotalAmount = claimedAmount; }
                    lst.Add(new InvoiceDetailModel
                    {
                        UOMId = item.UOMId,
                        EntryDate = item.EntryDate,
                        Pk_ItemId = item.Pk_ItemId,
                        ItemName = item.ItemName,
                        Quantity = item.Quantity,//item.RecievedQty,
                        OrderedQunatity = item.OrderedQunatity,
                        Rate = item.Rate,
                        Amount = item.OrderedQunatity * item.Rate,
                        GST = item.GST,
                        UOM = item.UOM,
                        UOMName = item.UOMName,
                        UOMValue = item.UOMValue,
                        UOMCompoundValue = item.UOMCompoundValue,
                        TotalAmount = Math.Round(((item.OrderedQunatity * item.Rate) + item.GST), 2),
                        RecievedQty = item.Quantity,
                        DifferenceQty = diffenceQuantity,
                        InvoiceDetailId = item.InvoiceDetailId,
                        //ClaimedGST = Math.Round(claimedGST, 2),
                        //ClaimedTotalAmount = Math.Round(claimedTotalAmount, 2),
                        IsShortage = true,
                        //ClaimNo = txtClaimNo.Text.Trim(),
                        //ClaimDate = claimDate,
                    });
                    dvItem.Visible = true;
                }
            }
            invoiceShortageDetailList = lst;
            BindGVClaimedGrid(lst);
        }
        private void BindGVClaimedGrid(List<InvoiceDetailModel> lstSource)
        {
            GVClaimedItems.DataSource = lstSource;
            GVClaimedItems.DataBind();
        }
        protected void ddlItemCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (ddlItemCat.SelectedIndex > 0)
            {
                itemCategoryId = Convert.ToInt32(ddlItemCat.SelectedValue);
                BindSubCategory();
                BindItemDropdown(itemCategoryId);
            }
            else
            {
                ddlItemCat.SelectedIndex = 0;
            }
        }
        protected void ddlSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int subCategoryId = Convert.ToInt32(ddlSubCategory.SelectedValue);
            BindItemDropdown(0, subCategoryId);
        }
        private void BindItemDropdown(int itemCategory, int subCategoryId = 0)
        {
            List<ItemModel> result = new ProductItemProvider().GetItemListWithInventoryManagedForDropdownInvoice(itemCategoryId, subCategoryId);
            //item item binding for Inventory Items
            result = result.OrderBy(item => item.Item).ToList();
            if (result.Count > 0)
            {
                ddInventoryItemList.DataSource = result;
                ddInventoryItemList.DataTextField = "Item";
                ddInventoryItemList.DataValueField = "Pk_ItemId";
                ddInventoryItemList.DataBind();
                ddInventoryItemList_SelectedIndexChanged(null, null);
            }
        }
        protected void txtInventoryIemQuantity_TextChanged(object sender, EventArgs e)
        {
            txtInventoryItemAmount.Text = (Convert.ToDouble(txtInventoryIemQuantity.Text.Trim() != "" ? txtInventoryIemQuantity.Text : "0.000") * Convert.ToDouble(txtInventoryItemRate.Text.Trim() != "" ? txtInventoryItemRate.Text : "0.000")).ToString("0.000");
        }
        protected void txtInventoryItemRate_TextChanged(object sender, EventArgs e)
        {
            decimal itemAmount, itemGstAmount = 0M;
            txtInventoryItemAmount.Text = (Convert.ToDouble(txtInventoryIemQuantity.Text.Trim() != "" ? txtInventoryIemQuantity.Text : "0.000") * Convert.ToDouble(txtInventoryItemRate.Text.Trim() != "" ? txtInventoryItemRate.Text : "0.000")).ToString("0.000");
            decimal.TryParse(txtInventoryItemAmount.Text, out itemAmount);
            decimal.TryParse(txtInventoryItemGST.Text, out itemGstAmount);
            txtInventoryTotalAmount.Text = (itemAmount + itemGstAmount).ToString("#.##");
        }
        protected void txtInventoryItemGST_TextChanged(object sender, EventArgs e)
        {
            if (txtInventoryItemGST.Text.Trim() == "") txtInventoryItemGST.Text = "0.00";
            txtInventoryTotalAmount.Text = (Convert.ToDouble(txtInventoryItemAmount.Text) + Convert.ToDouble(txtInventoryItemGST.Text)).ToString();
        }
        protected void ddInventoryItemList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddInventoryItemList.SelectedItem.Text != "")
            {
                decimal pkItemId = Convert.ToDecimal(ddInventoryItemList.SelectedValue);
                List<UOMModel> result = new ProductItemProvider().GetUOMByPKItemId(pkItemId);
                result.Insert(0, new UOMModel
                {
                    UOMId = 0,
                    UOMName = "<-Select->"
                });
                CommonFunctions.BindDropDownGeneric(result, "UOMId", "UOMName", ddlUOM);
                txtInventoryItemRate.Text = result[1].PurchasePricePerPack.ToString();
            }
        }
        protected void btnAddInventoryItem_Click(object sender, EventArgs e)
        {
            if (txtReceiptNo.Text.Trim() != "" && txtReceiptDate.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvDate.Text.Trim() != "" && Convert.ToInt32(ddlVendor.SelectedValue) > 0 && ddlCheckedBy.SelectedIndex > 0 && ddlVerifiedBy.SelectedIndex > 0 && ddlInvoices.SelectedIndex > 0 && ddlItemCat.SelectedIndex > 0 && txtOrderedQuantity.Text != "" && txtOrderedQuantity.Text != "0" && txtInventoryIemQuantity.Text != "")
            {
                try
                {

                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    List<InvoiceDetailModel> invList = new List<InvoiceDetailModel>();
                    decimal.TryParse(lblCompound.Text, out decimal itemCompoundValue);
                    invList = invoiceDetailList;
                    decimal itemQuantity, rate, amount, gst, totalAmount, orderedQunatity = 0M;
                    decimal.TryParse(txtInventoryIemQuantity.Text, out itemQuantity);
                    decimal.TryParse(txtOrderedQuantity.Text, out orderedQunatity);
                    decimal.TryParse(txtInventoryItemRate.Text, out rate);
                    decimal.TryParse(txtInventoryItemAmount.Text, out amount);
                    decimal.TryParse(txtInventoryItemGST.Text, out gst);
                    decimal.TryParse(txtInventoryTotalAmount.Text, out totalAmount);
                    int Row = 0;
                    if (gvInventoryItems.Rows.Count > 0) { Row = gvInventoryItems.Rows.Count + 1; }
                    else { Row = 1; }
                    var titem = invList.Where(c => c.Pk_ItemId == Convert.ToDecimal(ddInventoryItemList.SelectedValue) && c.Rate == rate);
                    if (titem.Any())
                    {
                    }
                    else
                    {
                        invList.Add(new InvoiceDetailModel
                        {
                            EntryDate = DateTime.Now,
                            Pk_ItemId = Convert.ToDecimal(ddInventoryItemList.SelectedValue),
                            ItemName = ddInventoryItemList.SelectedItem.Text,
                            UOMCompoundValue = itemCompoundValue,
                            OrderedQunatity = orderedQunatity,
                            Quantity = itemQuantity,
                            Rate = rate,
                            Amount = amount,
                            GST = gst,
                            TotalAmount = totalAmount,
                            IsShortage = false,
                            UOM = ddlUOM.SelectedItem.Text.Trim(),
                            UOMValue = txtInventoryUOM.Text.Trim(),
                            UOMId = Convert.ToInt32(ddlUOM.SelectedValue),
                            ItemCategoryName = ddlItemCat.SelectedItem.Text,
                            InvoiceDetailId = Row
                        });
                    }
                    invoiceDetailList = invList;
                    gvInventoryItems.DataSource = invoiceDetailList;
                    gvInventoryItems.DataBind();
                    //var groupedCustomerList = invoiceDetailList.GroupBy(u => u.GroupID).Select(grp => grp.ToList()).ToList();
                    GridRowColor();
                    ResetForAddingItems();
                    BindShortageGrid();
                    ddlUOM.SelectedIndex = 0;
                    ddInventoryItemList.SelectedIndex = 0;
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter mandatory fields...!');", true);
            }
        }
        void GridRowColor()
        {
            int i = 0;
            //gvShortageInvoice.DataSource = null;
            //gvShortageInvoice.DataBind();
            if (gvInventoryItems.Rows.Count > 0)
            {
                Label lblTotalOrderdQty = (Label)gvInventoryItems.FooterRow.FindControl("lblTotalOrderdQty");
                Label lblTotalRecievedQuantity = (Label)gvInventoryItems.FooterRow.FindControl("lblTotalRecievedQuantity");
                Label lblTotalRecievedAmount = (Label)gvInventoryItems.FooterRow.FindControl("lblTotalRecievedAmount");
                Label lblTotalRecievedGST = (Label)gvInventoryItems.FooterRow.FindControl("lblTotalRecievedGST");
                Label lblTotalReAmount = (Label)gvInventoryItems.FooterRow.FindControl("lblTotalRAmount");
                decimal TotalOrderdQty = 0, TotalRecievedQuantity = 0, TotalAmount = 0, GST = 0, Amount = 0;
                foreach (GridViewRow rw in gvInventoryItems.Rows)
                {
                    Label lblOrderdQty = (Label)rw.FindControl("lblOrderdQty");
                    Label lblRecievedQuantity = (Label)rw.FindControl("lblRecievedQuantity");
                    Label lblTotalAmount = (Label)rw.FindControl("lblTotalAmount");
                    Label lblTotalGST = (Label)rw.FindControl("lblTotalGST");
                    Label lblAmount = (Label)rw.FindControl("lblAmount");
                    if (lblOrderdQty.Text.Trim() != lblRecievedQuantity.Text.Trim())
                    {
                        this.gvInventoryItems.Rows[i].BackColor = ColorTranslator.FromHtml("#f8c291");
                    }
                    else
                    {
                        this.gvInventoryItems.Rows[i].BackColor = ColorTranslator.FromHtml("#FFFFFF");
                    }
                    TotalOrderdQty += Convert.ToDecimal(lblOrderdQty.Text);
                    TotalRecievedQuantity += Convert.ToDecimal(lblRecievedQuantity.Text);
                    TotalAmount += Convert.ToDecimal(lblTotalAmount.Text);
                    GST += Convert.ToDecimal(lblTotalGST.Text);
                    Amount += Convert.ToDecimal(lblAmount.Text);
                    i++;
                }
                lblTotalOrderdQty.Text = TotalOrderdQty.ToString("0.00");
                lblTotalRecievedQuantity.Text = TotalRecievedQuantity.ToString("0.00");
                lblTotalRecievedAmount.Text = TotalAmount.ToString("0.00");
                lblTotalRecievedGST.Text = GST.ToString("0.00");
                lblTotalReAmount.Text = Amount.ToString("0.00");
            }
        }
        protected void gvInventoryItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteRow"))
                {
                    GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                    int RowIndex = oItem.RowIndex;
                    int Id = Convert.ToInt32(gvInventoryItems.Rows[RowIndex].Cells[0].Text);
                    string itemName = gvInventoryItems.Rows[RowIndex].Cells[2].Text;
                    List<InvoiceDetailModel> itemList = invoiceDetailList.ToList();
                    foreach (var item in invoiceDetailList)
                    {
                        //invoiceShortageDetailList = invoiceShortageDetailList
                        //    .Where(cc => cc.InvoiceDetailId != item.InvoiceDetailId).ToList();
                        if (item.InvoiceDetailId == Id)
                        {
                            invoiceShortageDetailList.RemoveAll(item1 => item1.InvoiceDetailId == Id);
                            invoiceDetailList.Remove(item);
                            gvInventoryItems.DataSource = invoiceDetailList;
                            gvInventoryItems.DataBind();
                            GridRowColor();
                            BindGVClaimedGrid(invoiceShortageDetailList);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }
        protected void GVClaimedItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteItemRow"))
                {
                    GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                    int RowIndex = oItem.RowIndex;
                    string itemName = GVClaimedItems.Rows[RowIndex].Cells[0].Text;
                    foreach (var item in invoiceShortageDetailList)
                    {
                        if (item.ItemName == itemName)
                        {
                            invoiceShortageDetailList.Remove(item);
                            GVClaimedItems.DataSource = invoiceShortageDetailList;
                            GVClaimedItems.DataBind();
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }
        protected void ddlUOM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlUOM.SelectedIndex > 0)
            {
                string compoundValue = string.Empty;
                int uomId = 0;
                int.TryParse(ddlUOM.SelectedValue, out uomId);
                compoundValue = new InvoiceProvider().GetCompoundValueByUOMId(uomId);
                txtInventoryUOM.Text = "1" + "(" + ddlUOM.SelectedItem.Text + ")" + "=" + compoundValue;
                lblCompound.Text = new InvoiceProvider().GetCompoundValueForOpeningByUOMId(uomId).ToString();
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
            BindItemCategory();
            txtInventoryIemQuantity.Text = txtInventoryItemRate.Text = txtInventoryItemAmount.Text =
            txtInventoryItemGST.Text = txtInventoryTotalAmount.Text = txtInventoryUOM.Text =
            txtInvNo.Text = txtInvDate.Text = txtDlvDocNo.Text = txtDlvDate.Text = txtAddress.Text =
            txtDrawerAmount.Text = txtSafeAmount.Text = string.Empty;
            ddlVendor.SelectedIndex = 0;
            BindIVendors();
            string str = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
            txtReceiptNo.Text = new InvoiceProvider().GenerateRecieptNoBySiteId(str);
            txtInvAmt.Text = txtInvGSTAmt.Text = txtTotalInvAmount.Text = string.Empty;
            ddlCheckedBy.SelectedIndex = 0;
            ddlVerifiedBy.SelectedIndex = 0;


        }
        private void ResetForAddingItems()
        {
            txtInventoryIemQuantity.Text = txtInventoryItemRate.Text = txtInventoryItemAmount.Text = txtOrderedQuantity.Text =
                txtInventoryItemGST.Text = txtInventoryTotalAmount.Text = txtInventoryUOM.Text = string.Empty;
        }
        private void UpdateStatus()
        {
            try
            {
                if (Request.QueryString["initby"] != null)
                {
                    string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
                    contran = new SqlConnection(cmg);
                    contran.Open();
                    SqlTransaction tran = contran.BeginTransaction("mytran");
                    sql = "update tbl_invoice set IsReturn=0,InitiateComment='" + txtInit.Text + "', AuditStatus=4,GeneralComment='" + txtGcomment.Text + "' where  InvoiceID=" + InvoiceId;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(1, "AI", Session["EID"].ToString()); //Forward to Audit
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Invoice is forward back to auditor.');", true);
                }

            }
            catch (Exception ex)
            {

            }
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
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                sql = "SELECT ForwardedTo FROM Tbl_AuditFlow WHERE FlowType='" + FlowType + "' AND ForwardedBy='" + ForwardedBy + "' and AuditStatus=" + Status;
                DataTable dtFlow = Query.ShowResult.FetchDataTable(sql);
                if (dtFlow.Rows.Count > 0)
                {
                    string Remark = "";
                    Remark = txtInit.Text;
                    sql = "";
                    //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                    sql = "EXEC [dbo].[usp_InsertConversation] " + InvoiceId + ",'" + Session["EId"].ToString() + "','" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','AI'";
                    bool val = Query.ShowResult.DMLanguage(sql);

                }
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='AI' AND TransactionID=" + InvoiceId;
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
    }
}