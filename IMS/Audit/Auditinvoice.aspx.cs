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
namespace IMS.Audit
{
    public partial class Auditinvoice : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        private SqlDatabase db; private SqlConnection contran; private SqlCommand cmd;
        private String sql, field; private DataSet ds; private IDataReader DataReader = null;//IDataReader
        private int itemCategoryId = 0;
        private string companyId, siteId = string.Empty;
        private static List<InvoiceDetailModel> finaDetailList = new List<InvoiceDetailModel>();
        static decimal InvoiceId = 0M;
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
            if (Session["AuditType"] != null)
            {
                if (Session["AuditType"].ToString() == "ssvr")
                {
                    link.HRef = "SSRVAudit.aspx";
                }
                else if (Session["AuditType"].ToString() == "deo")
                {
                    link.HRef = "DEOAudit.aspx";
                }
                else
                {
                    link.HRef = "SSVRAudit.aspx";
                }
            }
            else
            {
                link.HRef = "SSVRAudit.aspx";
            }
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    InvoiceId = Convert.ToDecimal(Request.QueryString["vid"]);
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
                        txtReceiptDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                    siteId = Request.QueryString["Siteid"].ToString();
                    txtReceiptDate.Text = Request.QueryString["Date"];
                    companyId = Session["VId"].ToString();
                    if (!string.IsNullOrWhiteSpace(txtReceiptDate.Text))
                    { BindEODfile(); }
                    BindIVendors();
                    BindInvoiceDropdown();
                    BindItemCategory();
                    fillForwardTo();
                    PayrollQuery.FillDDNon(ddlCheckedBy, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] WHERE  [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [EmpName]", "EmpName", "EmpId");
                    ddlCheckedBy.Items.Insert(0, new ListItem("---Select---", "0"));
                    PayrollQuery.FillDDNon(ddlVerifiedBy, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [EmpName]", "EmpName", "EmpId");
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
                        string EODFileID = Request.QueryString["EODFileID"].ToString();
                        txtReceiptDate.Text = date;
                        ddlInvoices.SelectedValue = EODFileID;
                        BindEODfile();
                        btnUpdate.Style["display"] = "none";
                    }
                    GetCurrentStatusOfTransaction();
                    FillConversation();
                }
                else { Response.Redirect("../default.aspx"); }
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
        public void BindEODfile()
        {

            if (InvoiceId != 0)
            {
                sql = "EXEC [dbo].[usp_GetInvoiceFileList] 'Purchase/invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MMM-dd") + "','" + InvoiceId + "','" + Session["SId"].ToString() + "'";
            }
            else
                sql = "EXEC [dbo].[usp_GetInvoiceFileList] 'Purchase/invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MMM-dd") + "',null,'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0 && dt != null)
            {
                dlImg.DataSource = dt;
                dlImg.DataBind();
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
        public void BindInvoiceDropdown()
        {

            ddlInvoices.Items.Clear();
            sql = "";
            if (InvoiceId != null)
            {
                sql = "EXEC [dbo].[usp_GetInvoiceList] 'Purchase/invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(InvoiceId) + "','" + Session["SId"].ToString() + "'";
            }
            else
                sql = "EXEC [dbo].[usp_GetInvoiceList] 'Purchase/invoice','" + Convert.ToDateTime(txtReceiptDate.Text).ToString("yyyy-MM-dd") + "',null,'" + Session["SId"].ToString() + "'";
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
        public void BindItemCategory()
        {
            List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdown();
            result.Insert(0, new ItemCategoryModel
            {
                ItemCategoryId = 0,
                ItemCategoryName = "<-Select->"
            });

            //item category binding for Inventory Items
            ddlItemCat.DataSource = result;
            ddlItemCat.DataTextField = "ItemCategoryName";
            ddlItemCat.DataValueField = "ItemCategoryId";
            ddlItemCat.SelectedIndex = 0;
            ddlItemCat.DataBind();
        }
        private void BindSubCategory()
        {
            int categoryId = 0;
            int.TryParse(ddlItemCat.SelectedValue, out categoryId);
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == categoryId).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCategory);
        }
        public void BindIVendors()
        {
            List<VendorModel> result = VendorProvider.VendorListForDropdown(siteId);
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
            InvoiceModel model = new InvoiceProvider().GetInvoicesByInvoiceId(InvoiceId, Session["Sid"].ToString());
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
                BindShortageGrid();

            }
        }
        private void BindInvoiceShortageDetails(int InvoiceId)
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetShortageListDetails] " + InvoiceId + "";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            GVClaimedItems.DataSource = ds.Tables[0];
            GVClaimedItems.DataBind();

        }
        protected void ddlVendor_SelectedIndexChanged(object sender, EventArgs e)
        {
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
        private DataTable GetApprovalFlow()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("EXEC usp_GetInsertFlow 'II'");// For App1 and App2... Insert and Update Flow
            return srch;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");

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
                model.CompanyId = Session["VId"].ToString();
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

                model.AmountPaidBySafe = safeAmount;
                model.AmountPaidByDrawer = drawerAmout;
                if (safeAmount > 0M || drawerAmout > 0M)
                    model.IsCashPaid = true;
                else
                    model.IsCashPaid = false;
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
                    var titem = invoiceShortageDetailList.Where(c => c.Pk_ItemId == ItemID);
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
                    var msgCode = new InvoiceProvider().SaveUpdateInvoice(model);                    
                    //invoiceDetailList = new List<InvoiceDetailModel>();
                    //invoiceShortageDetailList = new List<InvoiceDetailModel>();
                    //GVClaimedItems.DataSource = invoiceShortageDetailList;
                    //GVClaimedItems.DataBind();
                    //gvInventoryItems.DataSource = invoiceDetailList;
                    //gvInventoryItems.DataBind();
                    //btnUpdate.Style["display"] = "none";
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
                    sql = "update tbl_invoice set IsReturn=0,App1Comment='" + txtInit.Text + "', AuditStatus=3,Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  InvoiceID=" + InvoiceId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_invoice set IsReturn=0,App2Comment='" + txtInit.Text + "', AuditStatus=3,Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  InvoiceID=" + InvoiceId;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "AI", Session["EID"].ToString()); //Forward to management

                //sql = "";
                //sql = "EXEC [dbo].[usp_InsertInvoiceLedgerTransaction] " + txtInvAmt.Text + "," + txtInvGSTAmt.Text + "," + InvoiceId + "," + ddlVendor.SelectedValue + ",'" + txtReceiptNo.Text + "','" + txtInvDate.Text + "','"+Session["SNo"].ToString() +"','" + System.DateTime.Now.ToString("yyyy-MM-dd") + "'";
                //bool val = Query.ShowResult.DMLanguage(sql);

                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Invoice is approved.');", true);
                btnUpdate.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;

            }
            catch (Exception ex)
            {

                tran.Rollback();
                contran.Close();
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
                    sql = "update tbl_invoice set IsReturn=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',AuditStatus=1 where  InvoiceID='" + InvoiceId + "'";
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_invoice set IsReturn=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',AuditStatus=1 where  InvoiceID='" + InvoiceId + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "AI", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Invoice is returned back to initiator.');", true);
                btnUpdate.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;

            }
            catch
            {

                tran.Rollback();
                contran.Close();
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
        private void BindGridViewOfInvoices()
        {
            string loginid = Session["VId"].ToString();
            DateTime sessionDate = sessionEntryDate;
            List<InvoiceModel> lstInvoices = new InvoiceProvider().GetInvoicesByLoginId(loginid);//InvoiceProvider.GetInvoicesByLoginId(loginid, invoiceDate);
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
            btnUpdate.Style["display"] = "none";
            //btnSubmit.Style["display"] = "inline-block";
        }
        protected void gvInvoice_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //int Str1;
            if (e.CommandName == "Select")
            {
                //Str1 = Convert.ToInt32(gvInvoice.DataKeys[e.ro.ItemIndex]);
                Label lblInvNo = (Label)gvInvoice.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvNo");
                HiddenField hfIvoiceId = (HiddenField)gvInvoice.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfIvoiceId");
                //decimal.TryParse(ViewState["_InvoiceId"].ToString(), out InvoiceId);
                InvoiceId = Convert.ToDecimal(hfIvoiceId.Value);
                ViewState["_InvoiceId"] = InvoiceId;
                InvoiceModel model = new InvoiceProvider().GetInvoicesByInvoiceId(InvoiceId, Session["SId"].ToString());
                if (model != null)
                {
                    txtInvDate.Text = model.InvoiceDate.ToString("dd-MMM-yyyy");
                    txtInvNo.Text = model.InvoiceNo;
                    txtReceiptNo.Text = model.ReceiptNo;
                    txtReceiptDate.Text = model.ReceiptDate.ToString("dd-MMM-yyyy");
                    txtDlvDocNo.Text = model.DeliveryDocumentNo;
                    txtDlvDate.Text = model.DeliveryDocumentDate.ToString("dd-MMM-yyyy");
                    ddlVendor.SelectedValue = model.VendorId.ToString();
                    txtAddress.Text = model.Address;
                    ddlInvoices.SelectedValue = model.InvoiceFileName;
                    txtInvAmt.Text = model.InvoiceAmount.ToString();
                    txtInvGSTAmt.Text = model.InvoiceGstAmount.ToString();
                    txtInvPSTAmt.Text = model.InvoicePstAmount.ToString();
                    txtTotalInvAmount.Text = model.InvoiceTotalAmount.ToString();
                    txtDrawerAmount.Text = model.AmountPaidByDrawer.ToString();
                    txtSafeAmount.Text = model.AmountPaidBySafe.ToString();
                    ddlCheckedBy.SelectedValue = model.CheckedBy;
                    ddlVerifiedBy.SelectedValue = model.VerifiedBy;
                    invoiceDetailList = model.InvoiceModelList.Where(cc => !cc.IsShortage).ToList();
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
                    //btnSubmit.Style["display"] = "none";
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
                        //ClaimedAmount = Math.Round(claimedAmount, 2),
                        //ClaimedGST = Math.Round(claimedGST, 2),
                        //ClaimedTotalAmount = Math.Round(claimedTotalAmount, 2),
                        IsShortage = true,
                        //ClaimNo = txtClaimNo.Text.Trim(),
                        //ClaimDate = claimDate,
                    }); ;
                    invoiceShortageDetailList = lst;
                    BindGVClaimedGrid(lst);
                    dvItem.Visible = true;
                    //gvShortageInvoice.DataSource = lst;
                    //gvShortageInvoice.DataBind();

                }
            }
        }
        private void BindGVClaimedGrid(List<InvoiceDetailModel> lstSource)
        {
            GVClaimedItems.DataSource = lstSource;
            GVClaimedItems.DataBind();
        }

        protected void ddlItemCat_SelectedIndexChanged(object sender, EventArgs e)
        {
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
            }
        }

        protected void btnAddInventoryItem_Click(object sender, EventArgs e)
        {
            try
            {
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
                });

                invoiceDetailList = invList;
                gvInventoryItems.DataSource = invoiceDetailList;
                gvInventoryItems.DataBind();
                GridRowColor();
                ResetForAddingItems();
            }
            catch (Exception)
            {
                throw;
            }
        }

        void GridRowColor()
        {
            if (gvInventoryItems.Rows.Count > 0)
            {
                int i = 0;
                //gvShortageInvoice.DataSource = null;
                //gvShortageInvoice.DataBind();
                Label lblTotalOrderdQty = (Label)gvInventoryItems.FooterRow.FindControl("lblTotalOrderdQty");
                Label lblTotalRecievedQuantity = (Label)gvInventoryItems.FooterRow.FindControl("lblTotalRecievedQuantity");
                decimal TotalOrderdQty = 0, TotalRecievedQuantity = 0;
                foreach (GridViewRow rw in gvInventoryItems.Rows)
                {
                    Label lblOrderdQty = (Label)rw.FindControl("lblOrderdQty");
                    Label lblRecievedQuantity = (Label)rw.FindControl("lblRecievedQuantity");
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
                }
                lblTotalOrderdQty.Text = TotalOrderdQty.ToString("0.00");
                lblTotalRecievedQuantity.Text = TotalRecievedQuantity.ToString("0.00");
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
                    string itemName = gvInventoryItems.Rows[RowIndex].Cells[1].Text;
                    List<InvoiceDetailModel> itemList = invoiceDetailList.ToList();
                    foreach (var item in invoiceDetailList)
                    {
                        invoiceShortageDetailList = invoiceShortageDetailList
                            .Where(cc => cc.ItemName != item.ItemName).ToList();
                        if (item.ItemName == itemName)
                        {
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

        protected void cbInvShort_CheckedChanged(object sender, EventArgs e)
        {
            if (IsPostBack)
            {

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
            txtInvAmt.Text = txtInvGSTAmt.Text = txtInvPSTAmt.Text = txtTotalInvAmount.Text = string.Empty;
            ddlCheckedBy.SelectedIndex = 0;
            ddlVerifiedBy.SelectedIndex = 0;


        }
        private void ResetForAddingItems()
        {
            txtInventoryIemQuantity.Text = txtInventoryItemRate.Text = txtInventoryItemAmount.Text = txtOrderedQuantity.Text =
                txtInventoryItemGST.Text = txtInventoryTotalAmount.Text = txtInventoryUOM.Text = string.Empty;
        }
        protected void txtTotalInvAmount_TextChanged(object sender, EventArgs e)
        {
            try
            {

                if (txtTotalInvAmount.Text.Trim() == "") txtTotalInvAmount.Text = "0.00";
                if (txtInvGSTAmt.Text.Trim() == "") txtInvGSTAmt.Text = "0.00";
                if (txtInvPSTAmt.Text.Trim() == "") txtInvPSTAmt.Text = "0.00";
                txtInvAmt.Text = (Convert.ToDouble(txtTotalInvAmount.Text) - Convert.ToDouble(txtInvGSTAmt.Text) - Convert.ToDouble(txtInvPSTAmt.Text)).ToString("0.00");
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
                
                    sql = "EXEC [dbo].[usp_InsertConversation] " + InvoiceId + ",'" + Session["EId"].ToString() + "','" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','AI'";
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

                    sql = "update tbl_Invoice set IsReturn=0,App1Comment='" + txtInit.Text + "', AuditStatus=2 where  InvoiceID=" + InvoiceId;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "AI", Session["EID"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Invoice inventory is forward to next level.');", true);
                    btnUpdate.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;

                }
                catch (Exception ex)
                {

                    tran.Rollback();
                    contran.Close();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select forward to and enter remark');", true);
            }
        }
        private void DisableEnable()
        {

            foreach (GridViewRow item in gvInventoryItems.Rows)
            {
                ((Button)item.FindControl("btnDelete")).Visible = false;
            }
            txtReceiptNo.Enabled = false;
            txtReceiptDate.Enabled = false;
            txtInvNo.Enabled = false;
            txtInvDate.Enabled = false;
            txtDlvDocNo.Enabled = false;
            ddlVendor.Enabled = false;
            ddlInvoices.Enabled = false;
            txtAddress.Enabled = false;
            txtInvAmt.Enabled = false;
            txtInvGSTAmt.Enabled = false;
            txtInvPSTAmt.Enabled = false;
            txtTotalInvAmount.Enabled = false;
            pnlCashPaid.Enabled = false;
            ddlCheckedBy.Enabled = false;
            ddlVerifiedBy.Enabled = false;
            ddlItemCat.Enabled = false;
            ddlSubCategory.Enabled = false;
            Panel1.Enabled = false;
            txtDlvDate.Enabled = false;
            pCS.Enabled = false;
        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + InvoiceId + ",'AI'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true;
                            btnUpdate.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnUpdate.Visible = false; }
                    }
                    else
                    {
                        btnUpdate.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //DisableEnable();
                    btnUpdate.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    btnUpdate.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void UpdateStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                sql = "update tbl_invoice set IsReturn=0,InitiateComment='" + txtInit.Text + "', AuditStatus=4 where  InvoiceID=" + InvoiceId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "AI", Session["EID"].ToString()); //Forward to Audit
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Invoice is forward to next level.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            decimal InvoiceID = 0M;
            decimal.TryParse(ViewState["_InvoiceId"].ToString(), out InvoiceID);
            if (InvoiceID > 0M)
            {
                bool val = false;
                val = Query.ShowResult.DMLanguage("EXEC usp_DeleteInvoice " + InvoiceID + "");
                if (val == true)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Invoice Successfully Deleted !'); window.location='" + Request.ApplicationPath + "EOD/Invoice.aspx';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Oops Error Occurred , Please Contact Administrator !'); window.location='" + Request.ApplicationPath + "EOD/Invoice.aspx';", true);
                }
            }
        }
        
    }
}