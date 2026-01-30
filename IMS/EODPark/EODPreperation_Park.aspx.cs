using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD.Park
{
    public partial class EODPreperation_Park : System.Web.UI.Page
    {
        SqlDatabase db;
        static ArrayList arr = new ArrayList();
        protected void Page_Load(object sender, EventArgs e)
        
        {
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    txtDatePark.Text = Session["EODDt"].ToString(); //DateTime.Now.ToString("dd-MMM-yyyy");               
                    gvbind();
                    //DisableEnable();
                    rbclaim_SelectedIndexChanged(null, null);
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDatePark.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        private DataTable MakeNamesTable()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn SaleLink = new DataColumn();
            SaleLink.DataType = System.Type.GetType("System.String");
            SaleLink.ColumnName = "SaleLink";
            namesTable.Columns.Add(SaleLink);

            DataColumn PhysicalName = new DataColumn();
            PhysicalName.DataType = System.Type.GetType("System.String");
            PhysicalName.ColumnName = "PhysicalName";
            namesTable.Columns.Add(PhysicalName);

            DataColumn Description = new DataColumn();
            Description.DataType = System.Type.GetType("System.String");
            Description.ColumnName = "Description";
            namesTable.Columns.Add(Description);
            //namesTable.Columns["BudgetHeadid"].Unique = true;


            DataColumn SaleType = new DataColumn();
            SaleType.DataType = System.Type.GetType("System.String");
            SaleType.ColumnName = "SaleType";
            namesTable.Columns.Add(SaleType);

            DataColumn SurveyShift = new DataColumn();
            SurveyShift.DataType = System.Type.GetType("System.String");
            SurveyShift.ColumnName = "SurveyShift";
            namesTable.Columns.Add(SurveyShift);

            DataColumn FileGroup = new DataColumn();
            FileGroup.DataType = System.Type.GetType("System.String");
            FileGroup.ColumnName = "FileGroup";
            namesTable.Columns.Add(FileGroup);

            DataColumn EODFileID = new DataColumn();
            EODFileID.DataType = System.Type.GetType("System.Int32");
            EODFileID.ColumnName = "EODFileID";
            namesTable.Columns.Add(EODFileID);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);

            DataColumn InvoiceType = new DataColumn();
            InvoiceType.DataType = System.Type.GetType("System.String");
            InvoiceType.ColumnName = "InvoiceType";
            namesTable.Columns.Add(InvoiceType);

            //DataColumn Child = new DataColumn();
            //Child.DataType = System.Type.GetType("System.Int32");
            //Child.ColumnName = "Child";
            //namesTable.Columns.Add(Child);

            return namesTable;
        }
        protected async void btnSaleAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvSale.FooterRow.FindControl("fuSale");
            TextBox txtDesc = (TextBox)gvSale.FooterRow.FindControl("txtSaleDesc");
            DropDownList ddlSale = (DropDownList)gvSale.FooterRow.FindControl("ddlSale");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                ddlSale.SelectedValue,
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Sale", this, ddlSale.SelectedValue, txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Sale'");
                if (srch != null)
                {
                    gvSale.DataSource = srch;
                    gvSale.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvSale"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnAttachSurvey_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvFuelSurvey.FooterRow.FindControl("fuFuel");
            TextBox txtDesc = (TextBox)gvFuelSurvey.FooterRow.FindControl("txtSDesc");
            DropDownList ddlSurvey = (DropDownList)gvFuelSurvey.FooterRow.FindControl("ddlSurvey");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "Fuel Survey",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Fuel Survey", this, ddlSurvey.SelectedValue, txtDesc.Text.Trim());

                // Update record with GeneralComment, FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [GeneralComment]='" + txtGeneralComment.Text.Replace("'", "''") + "',[FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel Survey'");
                if (srch != null)
                {
                    gvFuelSurvey.DataSource = srch;
                    gvFuelSurvey.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvFuelSurvey"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvFuelSale.FooterRow.FindControl("fuFuel");
            TextBox txtDesc = (TextBox)gvFuelSale.FooterRow.FindControl("txtDesc");
            DropDownList ddlFSale = (DropDownList)gvFuelSale.FooterRow.FindControl("ddlFSale");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                ddlFSale.SelectedValue,
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Fuel", this, ddlFSale.SelectedValue, txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel'");
                if (srch != null)
                {
                    gvFuelSale.DataSource = srch;
                    gvFuelSale.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvFuelSale"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnTAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvTobacco.FooterRow.FindControl("fuTobacco");
            TextBox txtDesc = (TextBox)gvTobacco.FooterRow.FindControl("txtTDesc");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "Tobacco Sale",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Tobacco", this, "Tobacco Sale", txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Tobacco'");
                if (srch != null)
                {
                    gvTobacco.DataSource = srch;
                    gvTobacco.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvTobacco"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnLottoAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvLotto.FooterRow.FindControl("fuLotto");
            TextBox txtDesc = (TextBox)gvLotto.FooterRow.FindControl("txtLottoDesc");
            DropDownList ddlLSale = (DropDownList)gvLotto.FooterRow.FindControl("ddlLSale");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                ddlLSale.SelectedValue,
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Lotto", this, ddlLSale.SelectedValue, txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Lotto'");
                if (srch != null)
                {
                    gvLotto.DataSource = srch;
                    gvLotto.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvLotto"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnMilkAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvMilk.FooterRow.FindControl("fuMilk");
            TextBox txtDesc = (TextBox)gvMilk.FooterRow.FindControl("txtMilkDesc");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "Milk Sale",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Milk", this, "Milk Sale", txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Milk'");
                if (srch != null)
                {
                    gvMilk.DataSource = srch;
                    gvMilk.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvMilk"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnWWFAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvWWF.FooterRow.FindControl("fuWWF");
            TextBox txtDesc = (TextBox)gvWWF.FooterRow.FindControl("txtWWFDesc");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "WWF Sale",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "WWF", this, "WWF Sale", txtDesc.Text.Trim());

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='WWF'");
                if (srch != null)
                {
                    gvWWF.DataSource = srch;
                    gvWWF.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvWWF"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnGCAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvGiftCard.FooterRow.FindControl("fuGC");
            TextBox txtDesc = (TextBox)gvGiftCard.FooterRow.FindControl("txtGCDesc");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "Gift Card",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Gift Card", this, "Gift Card", txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Gift Card'");
                if (srch != null)
                {
                    gvGiftCard.DataSource = srch;
                    gvGiftCard.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvGiftCard"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnPCAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvPhoneCard.FooterRow.FindControl("fuPC");
            TextBox txtDesc = (TextBox)gvPhoneCard.FooterRow.FindControl("txtPCDesc");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "Phone Card",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Phone Card", this, "Phone Card", txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Phone Card'");
                if (srch != null)
                {
                    gvPhoneCard.DataSource = srch;
                    gvPhoneCard.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvPhoneCard"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnMiscAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvMisc.FooterRow.FindControl("fuMisc");
            TextBox txtDesc = (TextBox)gvMisc.FooterRow.FindControl("txtMiscDesc");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "Misc",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Misc", this, "Misc", txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Misc'");
                if (srch != null)
                {
                    gvMisc.DataSource = srch;
                    gvMisc.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvMisc"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnSkipSaleAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvSkipSale.FooterRow.FindControl("fuSkipSale");
            TextBox txtDesc = (TextBox)gvSkipSale.FooterRow.FindControl("txtSkipSaleDesc");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "Skip Sale Report",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "SkipSale", this, "Skip Sale Report", txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='SkipSale'");
                if (srch != null)
                {
                    gvSkipSale.DataSource = srch;
                    gvSkipSale.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvSkipSale"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnBullaochAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvBullaoch.FooterRow.FindControl("fuBullaoch");
            TextBox txtDesc = (TextBox)gvBullaoch.FooterRow.FindControl("txtBullaochDesc");
            DropDownList ddlBulloachSale = (DropDownList)gvBullaoch.FooterRow.FindControl("ddlBulloachSale");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                ddlBulloachSale.SelectedValue,
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Bulloach", this, ddlBulloachSale.SelectedValue, txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bulloach'");
                if (srch != null)
                {
                    gvBullaoch.DataSource = srch;
                    gvBullaoch.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvBullaoch"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnInvAttach_Click1(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvInv.FooterRow.FindControl("fuInv");
            TextBox txtDesc = (TextBox)gvInv.FooterRow.FindControl("txtInvDesc");
            TextBox txtFileGroup = (TextBox)gvInv.FooterRow.FindControl("txtFileGroup");
            DropDownList ddlInvoiceType = (DropDownList)gvInv.FooterRow.FindControl("ddlInvoiceType");

            if (fu == null || !fu.HasFile) return;

            // File Group logic
            if (Session["FileGroup"] != null)
            {
                if (!string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    if (Convert.ToInt32(Session["FileGroup"]) != Convert.ToInt32(txtFileGroup.Text))
                    {
                        Session["FileGroup"] = txtFileGroup.Text;
                        Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    Session["FileGroup"] = txtFileGroup.Text;
                    Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }
            }

            string originalName = Path.GetFileName(fu.PostedFile.FileName);

            string saleTypeForFileName =
                ddlInvoiceType.SelectedValue == "Purchase/Invoice" ? "Purchase_Invoice" :
                ddlInvoiceType.SelectedValue == "ReturnInvoice" ? "Return_Credit_Invoice" :
                ddlInvoiceType.SelectedValue == "OtherInvoice" ? "Other_Credit_Return_Non_Claim_Invoice" :
                ddlInvoiceType.SelectedValue;

            // Get running count
            string countSql = @"SELECT COUNT(*) FROM tbl_EODFile 
                        WHERE SaleType = '" + ddlInvoiceType.SelectedValue + @"'
                        AND InitDate = '" + txtDatePark.Text + @"'
                        AND SiteId = '" + Session["SId"] + @"'
                        AND VendorId = '" + Session["VId"] + @"'
                        AND InitBy = '" + Session["EId"] + "'";

            DataTable dtCount = Query.ShowResult.FetchDataTable(countSql);
            int fileCount = (dtCount != null && dtCount.Rows.Count > 0)
                            ? Convert.ToInt32(dtCount.Rows[0][0]) + 1
                            : 1;

            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString(),
                Session["EId"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                saleTypeForFileName,
                txtDatePark.Text.Trim()
            );

            // Add counter before extension
            string ext = Path.GetExtension(generatedName);
            string nameWithoutExt = Path.GetFileNameWithoutExtension(generatedName);
            generatedName = nameWithoutExt + "_" + fileCount + ext;

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(
                    fu, generatedName, originalName, ddlInvoiceType.SelectedValue,
                    this, ddlInvoiceType.SelectedItem.Text, txtDesc.Text.Trim());

                string saleLink = "FileUpload/" + generatedName;
                string updateSql = "";

                if (Session["FileGroupnumber"] != null && !string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    updateSql = "UPDATE [tbl_EODFile] SET [FileGroup]=" + txtFileGroup.Text +
                                ",[FileGroupNumber]='" + Session["FileGroupnumber"] +
                                "',[FuelSale]='" + txtfuelAmt.Text +
                                "',[CStore]='" + txtTotalSaleAmt.Text +
                                "' WHERE [SaleLink]='" + saleLink +
                                "' AND [InitBy]='" + Session["EId"] +
                                "' AND [VendorId]='" + Session["VId"] +
                                "' AND [SiteId]='" + Session["SId"] +
                                "' AND [InitDate]='" + txtDatePark.Text + "'";
                }
                else
                {
                    updateSql = "UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text +
                                "',[CStore]='" + txtTotalSaleAmt.Text +
                                "' WHERE [SaleLink]='" + saleLink +
                                "' AND [InitBy]='" + Session["EId"] +
                                "' AND [VendorId]='" + Session["VId"] +
                                "' AND [SiteId]='" + Session["SId"] +
                                "' AND [InitDate]='" + txtDatePark.Text + "'";
                }

                Query.ShowResult.DMLanguage(updateSql);

                DataTable srch = Query.ShowResult.FetchDataTable(
                    "SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"] +
                    "' And [VendorId]='" + Session["VId"] +
                    "' And [SiteId]='" + Session["SId"] +
                    "' And [InitDate]='" + txtDatePark.Text +
                    "' AND [SaleType] IN('Purchase/Invoice','ReturnInvoice','OtherInvoice')");

                if (srch != null)
                {
                    gvInv.DataSource = srch;
                    gvInv.DataBind();
                    if (srch.Rows.Count > 0)
                        ViewState["_gvInv"] = "1";
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }

        protected async void btnInvAttach_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvInv.FooterRow.FindControl("fuInv");
            TextBox txtDesc = (TextBox)gvInv.FooterRow.FindControl("txtInvDesc");
            TextBox txtFileGroup = (TextBox)gvInv.FooterRow.FindControl("txtFileGroup");
            DropDownList ddlInvoiceType = (DropDownList)gvInv.FooterRow.FindControl("ddlInvoiceType");

            // Handle FileGroup logic
            if (Session["FileGroup"] != null)
            {
                if (!string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    if (Convert.ToInt32(Session["FileGroup"]) != Convert.ToInt32(txtFileGroup.Text))
                    {
                        Session["FileGroup"] = txtFileGroup.Text;
                        Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    Session["FileGroup"] = txtFileGroup.Text;
                    Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }
            }

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string saleTypeForFileName = ddlInvoiceType.SelectedValue == "Purchase/Invoice" ? "Purchase/Invoice" :
                                         ddlInvoiceType.SelectedValue == "ReturnInvoice" ? "Return Credit Invoice" :
                                         ddlInvoiceType.SelectedValue == "OtherInvoice" ? "Other Credit/Return Non Claim Invoice" : ddlInvoiceType.SelectedValue;

            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                ddlInvoiceType.SelectedValue,
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, ddlInvoiceType.SelectedValue, this, ddlInvoiceType.SelectedItem.Text, txtDesc.Text.Trim());

                // Update record with FileGroup, FileGroupNumber, FuelSale, CStore
                string saleLink = "FileUpload/" + generatedName;
                string updateSql = "";
                if (Session["FileGroupnumber"] != null && !string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    updateSql = "UPDATE [tbl_EODFile] SET [FileGroup]=" + txtFileGroup.Text + ",[FileGroupNumber]='" + Session["FileGroupnumber"].ToString() + "',[FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'";
                }
                else
                {
                    updateSql = "UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'";
                }
                Query.ShowResult.DMLanguage(updateSql);

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('Purchase/Invoice','ReturnInvoice','OtherInvoice')");
                if (srch != null)
                {
                    gvInv.DataSource = srch;
                    gvInv.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvInv"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnCreditInvAttach_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvCreditInv.FooterRow.FindControl("fuCreInv");
            TextBox txtDesc = (TextBox)gvCreditInv.FooterRow.FindControl("txtInvDesc");
            TextBox txtFileGroup = (TextBox)gvCreditInv.FooterRow.FindControl("txtFileGroup");
            DropDownList ddlInvoiceType = (DropDownList)gvCreditInv.FooterRow.FindControl("ddlInvoiceType");

            // Handle FileGroup logic
            if (Session["FileGroup"] != null)
            {
                if (!string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    if (Convert.ToInt32(Session["FileGroup"]) != Convert.ToInt32(txtFileGroup.Text))
                    {
                        Session["FileGroup"] = txtFileGroup.Text;
                        Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    Session["FileGroup"] = txtFileGroup.Text;
                    Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }
            }

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                ddlInvoiceType.SelectedValue,
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, ddlInvoiceType.SelectedValue, this, ddlInvoiceType.SelectedItem.Text, txtDesc.Text.Trim());

                // Update record with FileGroup, FileGroupNumber, FuelSale, CStore
                string saleLink = "FileUpload/" + generatedName;
                string updateSql = "";
                if (Session["FileGroupnumber"] != null && !string.IsNullOrEmpty(txtFileGroup.Text))
                {
                    updateSql = "UPDATE [tbl_EODFile] SET [FileGroup]=" + txtFileGroup.Text + ",[FileGroupNumber]='" + Session["FileGroupnumber"].ToString() + "',[FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'";
                }
                else
                {
                    updateSql = "UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'";
                }
                Query.ShowResult.DMLanguage(updateSql);

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('CreditInvoice')");
                if (srch != null)
                {
                    gvCreditInv.DataSource = srch;
                    gvCreditInv.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvCreditInv"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnBDAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvBankDrops.FooterRow.FindControl("fuBD");
            TextBox txtDesc = (TextBox)gvBankDrops.FooterRow.FindControl("txtBDDesc");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                "Bank Drops",
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Bank Drops", this, "Bank Drops", txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bank Drops'");
                if (srch != null)
                {
                    gvBankDrops.DataSource = srch;
                    gvBankDrops.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvBankDrops"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            if (txtTotalSaleAmt.Text.Trim() == "" || txtfuelAmt.Text.Trim() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Merchandise Amount and Fuel Sale Amount...!');", true);
                return;
            }
            if (!cbRemarks.Checked)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Sorry : You did not declare that all relevant documents have been scanned and placed on cloud for Data Entry...!');", true);
                return;
            }
            string _cbRemark = "0", _cbStruck = "0";
            if (cbRemarks.Checked)
            {
                _cbRemark = "1";
            }
            if (cbStuck.Checked)
            {
                _cbStruck = "1";
            }
            //if (!cbStuck.Checked)
            //{
            if (!cbNoSaleEOD.Checked)
            {
                if (ViewState["_gvSale"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of EOD Reconciliation/Item level Sales/price Override Report');", true);
                    return;
                }
            }
            //if (!cbFSurvey.Checked)
            //{
            //    if (ViewState["_gvFuelSurvey"].ToString().Trim() == "0")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Fuel Survey');", true);
            //        return;
            //    }
            //}
            if (!cbFuel.Checked)
            {
                if (ViewState["_gvFuelSale"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Fuel Sale/Tank Variance/Delivery');", true);
                    return;
                }
            }
            if (!cbTSale.Checked)
            {
                if (ViewState["_gvTobacco"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Tobacco Sale');", true);
                    return;
                }
            }
            if (!cbLottoSale.Checked)
            {
                if (ViewState["_gvLotto"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Lotto Sale');", true);
                    return;
                }
            }
            if (!cbMilkSale.Checked)
            {
                if (ViewState["_gvMilk"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Milk Sale');", true);
                    return;
                }
            }
            if (!cbWWF.Checked)
            {
                if (ViewState["_gvWWF"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of WWF');", true);
                    return;
                }
            }
            if (!cbGCard.Checked)
            {
                if (ViewState["_gvGiftCard"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Gift Card');", true);
                    return;
                }
            }
            if (!cbPCard.Checked)
            {
                if (ViewState["_gvPhoneCard"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Phone Card');", true);
                    return;
                }
            }
            //if (!cbPurchInv.Checked)
            //{
            //    if (ViewState["_gvInv"].ToString().Trim() == "0")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of ');", true);
            //        return;
            //    }
            //}
            if (!cbBankDrop.Checked)
            {
                if (ViewState["_gvBankDrops"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Bank Drops');", true);
                    return;
                }
            }
            if (!cbMisc.Checked)
            {
                if (ViewState["_gvMisc"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Misc');", true);
                    return;
                }
            }
            //if (!cbSkipSale.Checked)
            //{
            //    if (ViewState["_gvSkipSale"].ToString().Trim() == "0")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Misc');", true);
            //        return;
            //    }
            //}
            //}
            if (Query.ShowResult.DMLanguage("EXEC usp_InsertUpdateEOD '" + txtfuelAmt.Text.Trim() + "','" + txtTotalSaleAmt.Text.Trim() + "','" + _cbRemark + "','" + _cbStruck + "','" + txtGeneralComment.Text + "','" + Convert.ToDateTime(txtDatePark.Text).ToString("yyyy-MM-dd") + "','" + Session["EId"].ToString() + "'"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Saved.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
            }
        }
        void gvbind()
        {
            DataTable srch = null;
            DataTable table;
            table = MakeNamesTable();
            DataRow row;
            row = table.NewRow();
            row["SaleLink"] = "";
            row["PhysicalName"] = "";
            row["Description"] = "";
            row["SaleType"] = "";
            row["FileGroup"] = "";
            row["SurveyShift"] = "";
            row["EODFileID"] = 0;
            table.Rows.Add(row);
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Sale'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvSale"] = "1";
                    gvSale.DataSource = srch;
                    gvSale.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                    txtGeneralComment.Text = srch.Rows[0]["GeneralComment"].ToString();
                }
                else
                {
                    ViewState["_gvSale"] = "0";
                    gvSale.DataSource = table;
                    gvSale.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }

            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel Survey'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvFuelSurvey"] = "1";
                    gvFuelSurvey.DataSource = srch;
                    gvFuelSurvey.DataBind();
                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvFuelSurvey"] = "0";
                    gvFuelSurvey.DataSource = table;
                    gvFuelSurvey.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }

            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvFuelSale"] = "1";
                    gvFuelSale.DataSource = srch;
                    gvFuelSale.DataBind();
                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvFuelSale"] = "0";
                    gvFuelSale.DataSource = table;
                    gvFuelSale.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Tobacco'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvTobacco"] = "1";
                    gvTobacco.DataSource = srch;
                    gvTobacco.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvTobacco"] = "0";
                    gvTobacco.DataSource = table;
                    gvTobacco.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Lotto'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvLotto"] = "1";
                    gvLotto.DataSource = srch;
                    gvLotto.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvLotto"] = "0";
                    gvLotto.DataSource = table;
                    gvLotto.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Milk'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvMilk"] = "1";
                    gvMilk.DataSource = srch;
                    gvMilk.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvMilk"] = "0";
                    gvMilk.DataSource = table;
                    gvMilk.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='WWF'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvWWF"] = "1";
                    gvWWF.DataSource = srch;
                    gvWWF.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvWWF"] = "0";
                    gvWWF.DataSource = table;
                    gvWWF.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }

            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Gift Card'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvGiftCard"] = "1";
                    gvGiftCard.DataSource = srch;
                    gvGiftCard.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvGiftCard"] = "0";
                    gvGiftCard.DataSource = table;
                    gvGiftCard.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Phone Card'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvPhoneCard"] = "1";
                    gvPhoneCard.DataSource = srch;
                    gvPhoneCard.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvPhoneCard"] = "0";
                    gvPhoneCard.DataSource = table;
                    gvPhoneCard.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Misc'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvMisc"] = "1";
                    gvMisc.DataSource = srch;
                    gvMisc.DataBind();
                }
                else
                {
                    ViewState["_gvMisc"] = "0";
                    gvMisc.DataSource = table;
                    gvMisc.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='EFT'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gveft"] = "1";
                    gvEFT.DataSource = srch;
                    gvEFT.DataBind();
                }
                else
                {
                    ViewState["_gveft"] = "0";
                    gvEFT.DataSource = table;
                    gvEFT.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='SkipSale'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvSkipSale"] = "1";
                    gvSkipSale.DataSource = srch;
                    gvSkipSale.DataBind();
                }
                else
                {
                    ViewState["_gvSkipSale"] = "0";
                    gvSkipSale.DataSource = table;
                    gvSkipSale.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bulloach'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvBullaoch"] = "1";
                    gvBullaoch.DataSource = srch;
                    gvBullaoch.DataBind();
                }
                else
                {
                    ViewState["_gvBullaoch"] = "0";
                    gvBullaoch.DataSource = table;
                    gvBullaoch.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('Purchase/Invoice','ReturnInvoice','OtherInvoice')");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvInv"] = "1";
                    gvInv.DataSource = srch;
                    gvInv.DataBind();
                }
                else
                {
                    ViewState["_gvInv"] = "0";
                    gvInv.DataSource = table;
                    gvInv.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('CreditInvoice')");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvCreditInv"] = "1";
                    gvCreditInv.DataSource = srch;
                    gvCreditInv.DataBind();
                }
                else
                {
                    ViewState["_gvCreditInv"] = "0";
                    gvCreditInv.DataSource = table;
                    gvCreditInv.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bank Drops'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvBankDrops"] = "1";
                    gvBankDrops.DataSource = srch;
                    gvBankDrops.DataBind();
                }
                else
                {
                    ViewState["_gvBankDrops"] = "0";
                    gvBankDrops.DataSource = table;
                    gvBankDrops.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Physical'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvPhysical"] = "1";
                    gvPhysical.DataSource = srch;
                    gvPhysical.DataBind();
                }
                else
                {
                    ViewState["_gvPhysical"] = "0";
                    gvPhysical.DataSource = table;
                    gvPhysical.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        protected void txtDatePark_TextChanged(object sender, EventArgs e)
        {
            gvbind();
        }
        protected void gvMisc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvMisc.FooterRow.FindControl("fuMisc");
            if (e.CommandName == "MSaleDelete")
            {
                Label lblMiscFName = (Label)gvMisc.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblMiscFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Misc' AND [SaleLink]='" + lblMiscFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvSkipSale_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvSkipSale.FooterRow.FindControl("fuSkipSale");
            if (e.CommandName == "MSaleDelete")
            {
                Label lblMiscFName = (Label)gvSkipSale.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSkipSaleFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='SkipSale' AND [SaleLink]='" + lblMiscFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvBullaoch_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvBullaoch.FooterRow.FindControl("fuBullaoch");
            if (e.CommandName == "MSaleDelete")
            {
                Label lblBullaochFName = (Label)gvBullaoch.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBullaochFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Bulloach' AND [SaleLink]='" + lblBullaochFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvBankDrops_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvBankDrops.FooterRow.FindControl("fuBD");
            if (e.CommandName == "BDSaleDelete")
            {
                Label lblBDFName = (Label)gvBankDrops.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBDFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Bank Drops' AND [SaleLink]='" + lblBDFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvInv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvInv.FooterRow.FindControl("fuInv");
            if (e.CommandName == "PISaleDelete")
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                Label lblInvFName = (Label)gvInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvFName");
                Label lblEodfile = (Label)gvInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEodfile");
                string sql = "";
                sql = "SELECT * FROM tbl_Invoice WHERE EODFileID='" + lblEodfile.Text + "' AND SiteId='" + Session["SId"].ToString() + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                /////////////----------------
                sql = "SELECT * FROM Tbl_ReturnInventory WHERE EODFileID='" + lblEodfile.Text + "' AND SiteCode='" + Session["SId"].ToString() + "'";
                DataTable dtReturnInvoice = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Invoice Submitted,Please delete invoice frist.');", true);
                    return;
                }
                else if (dtReturnInvoice.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Invoice Submitted,Please delete invoice frist.');", true);
                    return;
                }
                else
                {
                    sql = "DELETE FROM [tbl_EODFile] WHERE [EODFileID]=" + lblEodfile.Text;
                    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                        gvbind();
                        Session["FileGroupnumber"] = null;
                        Session["FileGroup"] = null;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                        return;
                    }
                }
            }
            else
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvCreditInv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvCreditInv.FooterRow.FindControl("fuCreInv");
            if (e.CommandName == "CPISaleDelete")
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                Label lblInvFName = (Label)gvCreditInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvFName");
                Label lblEodfile = (Label)gvCreditInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEodfile");
                string sql = "";
                sql = "SELECT * FROM tbl_Invoice WHERE EODFileID='" + lblEodfile.Text + "' AND SiteId='" + Session["SId"].ToString() + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);

                sql = "SELECT * FROM Tbl_InvoiceShortageSettlement WHERE EODFileID='" + lblEodfile.Text + "' AND SiteCode='" + Session["SId"].ToString() + "'";
                DataTable dtCreditInvoice = Query.ShowResult.FetchDataTable(sql);

                if (dt.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Invoice Submitted,Please delete invoice frist.');", true);
                    return;
                }
                else if (dtCreditInvoice.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Invoice Submitted,Please delete invoice frist.');", true);
                    return;
                }
                else
                {
                    sql = "DELETE FROM [tbl_EODFile] WHERE [EODFileID]=" + lblEodfile.Text;
                    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                        gvbind();
                        Session["FileGroupnumber"] = null;
                        Session["FileGroup"] = null;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                        return;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvPhoneCard_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvPhoneCard.FooterRow.FindControl("fuSale");
            if (e.CommandName == "PCSaleDelete")
            {
                Label lblPCFName = (Label)gvPhoneCard.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPCFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Phone Card' AND [SaleLink]='" + lblPCFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvGiftCard_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvGiftCard.FooterRow.FindControl("fuGC");
            if (e.CommandName == "GCSaleDelete")
            {
                Label lblGCFName = (Label)gvGiftCard.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblGCFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Gift Card' AND [SaleLink]='" + lblGCFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvWWF_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvWWF.FooterRow.FindControl("fuWWF");
            if (e.CommandName == "WWFSaleDelete")
            {
                Label lblWWFFName = (Label)gvWWF.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblWWFFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='WWF' AND [SaleLink]='" + lblWWFFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvMilk_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvMilk.FooterRow.FindControl("fuMilk");
            if (e.CommandName == "MSSaleDelete")
            {
                Label lblMilkFName = (Label)gvMilk.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblMilkFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Milk' AND [SaleLink]='" + lblMilkFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvLotto_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvLotto.FooterRow.FindControl("fuLotto");
            if (e.CommandName == "LSSaleDelete")
            {
                Label lblLotoFName = (Label)gvLotto.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLotoFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Lotto' AND [SaleLink]='" + lblLotoFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvTobacco_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvTobacco.FooterRow.FindControl("fuTobacco");
            if (e.CommandName == "TSSaleDelete")
            {
                Label lblTFName = (Label)gvTobacco.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblTFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Tobacco' AND [SaleLink]='" + lblTFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvFuelSale_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvFuelSale.FooterRow.FindControl("fuFuel");
            if (e.CommandName == "FTDSaleDelete")
            {
                Label lblFuelFName = (Label)gvFuelSale.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblFuelFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Fuel' AND [SaleLink]='" + lblFuelFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvFuelSurvey_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CMDAttachSurvey")
            {
                FileUpload fu = (FileUpload)gvFuelSurvey.FooterRow.FindControl("fuFuel");
                if (fu.FileName.ToString() != "")
                {

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file');", true);
                    return;
                }
            }
            if (e.CommandName == "CMDSurveyDelete")
            {
                Label lblFuelSFName = (Label)gvFuelSurvey.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblFuelSFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Fuel Survey' AND [SaleLink]='" + lblFuelSFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
        }
        protected void gvSale_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvSale.FooterRow.FindControl("fuSale");
            if (e.CommandName == "CMDSaleAttach")
            {
                if (fu.FileName.ToString() != "")
                {

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file');", true);
                    return;
                }
            }
            if (e.CommandName == "CMDSaleDelete")
            {
                Label lblSaleFName = (Label)gvSale.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSaleFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Sale' AND [SaleLink]='" + lblSaleFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
        }
        protected void rbclaim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbclaim.SelectedValue == "2")
            {
                invoice.Style["pointer-events"] = "none";
            }
            else
            { invoice.Style["pointer-events"] = "pointer"; }
        }
        protected void gvPhysical_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "PhyDelete")
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                Label lblEodfile = (Label)gvPhysical.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPhyEodfile");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [EODFileID]=" + lblEodfile.Text;
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected async void btnPhysiaclCounting_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatePark.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = (FileUpload)gvPhysical.FooterRow.FindControl("fuPhysical");
            TextBox txtDesc = (TextBox)gvPhysical.FooterRow.FindControl("txtPhysiaclDesc");
            DropDownList ddlShift = (DropDownList)gvPhysical.FooterRow.FindControl("ddlShift");

            if (fu == null || !fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(
                Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                Session["VId"]?.ToString(),
                originalName,
                ddlShift.SelectedValue,
                txtDatePark.Text.Trim()
            );

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Physical", this, ddlShift.SelectedValue, txtDesc.Text.Trim());

                // Update record with FuelSale and CStore
                string saleLink = "FileUpload/" + generatedName;
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txtDatePark.Text + "'");

                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('Physical')");
                if (srch != null)
                {
                    gvPhysical.DataSource = srch;
                    gvPhysical.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvPhysical"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }

        protected void gveft_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvEFT.FooterRow.FindControl("fueft");
            if (e.CommandName == "MeftDelete")
            {
                Label lbleftFName = (Label)gvEFT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbleftFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='EFT' AND [SaleLink]='" + lbleftFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) >=1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }

        protected async void btneftAttach_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(txteftDate.Text, out DateTime fromDate) ||
                !DateTime.TryParse(txtToDate.Text, out DateTime toDate))
            {
                OneDriveApiUploader.Alert(this, "Please enter valid dates!");
                return;
            }

            int dayDiff = (toDate - fromDate).Days;

            FileUpload fu = (FileUpload)gvEFT.FooterRow.FindControl("fueft");            
            TextBox txtDesc = (TextBox)gvEFT.FooterRow.FindControl("txteftDesc");

            if (fu == null || !fu.HasFile)
            {
                return;
            }           
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string saleLink = "";
            DateTime currentDate;
            for (int i = 0; i <= dayDiff; i++)
            {
                currentDate = fromDate.AddDays(i);
                string dateText = currentDate.ToString("yyyy-MM-dd");
                if (i == 0)
                {
                    string generatedName = OneDriveApiUploader.GenerateFileName(
                        Session["SId"]?.ToString() ?? Session["Sid"]?.ToString(),
                        Session["EId"]?.ToString() ?? Session["Eid"]?.ToString(),
                        Session["VId"]?.ToString(),
                        originalName,
                        "EFT",
                        txtDatePark.Text
                    );

                    try
                    {
                        var response = await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "EFT", this, "EFT", txtDesc.Text.Trim(), dateText);

                        // Update record with FuelSale and CStore
                        saleLink = "FileUpload/" + generatedName;
                        //Query.ShowResult.DMLanguage("UPDATE [tbl_EODFile] SET [FuelSale]='" + txtfuelAmt.Text + "',[CStore]='" + txtTotalSaleAmt.Text + "' WHERE [SaleLink]='" + saleLink + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitDate]='" + txteftDate.Text + "'");

                        
                    }
                    catch (Exception ex)
                    {
                        OneDriveApiUploader.Alert(this, ex.Message);
                    }
                }
                else
                {
                    InsertIntoDatabase("EFT", saleLink,originalName, txtDesc.Text.Trim(), Session["EId"].ToString(), Session["VId"].ToString(), Session["SId"].ToString(), txtDatePark.Text,"EFT", currentDate);
                }                
            }
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='EFT'");
            if (srch != null)
            {
                gvEFT.DataSource = srch;
                gvEFT.DataBind();
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gveft"] = "1";
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }

        private static void InsertIntoDatabase(
            string saleType, string saleLink, string physicalName, string description,
            string initBy, string vendorId, string siteId, string initDate, string surveyShift,DateTime EftDate)
        {
            // Use parameterized query via raw SQL string (safe because values are escaped)
            string sql = new StringBuilder()
                .Append("INSERT INTO [tbl_EODFile] ")
                .Append("([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect,EFTDate) ")
                .Append("VALUES ")
                .Append("(@SaleType, @SaleLink, @PhysicalName, @Description, @InitBy, @VendorId, @SiteId, @InitDate, @SurveyShift, 1,@EFTDate)")
                .ToString();

            // Build safe parameter list
            var parameters = new[]
            {
                new SqlParameter("@SaleType", saleType ?? (object)DBNull.Value),
                new SqlParameter("@SaleLink", saleLink ?? (object)DBNull.Value),
                new SqlParameter("@PhysicalName", physicalName ?? (object)DBNull.Value),
                new SqlParameter("@Description", description ?? (object)DBNull.Value),
                new SqlParameter("@InitBy", initBy ?? (object)DBNull.Value),
                new SqlParameter("@VendorId", vendorId ?? (object)DBNull.Value),
                new SqlParameter("@SiteId", siteId ?? (object)DBNull.Value),
                new SqlParameter("@InitDate", initDate ?? (object)DBNull.Value),
                new SqlParameter("@SurveyShift", surveyShift ?? (object)DBNull.Value),
                new SqlParameter("@EFTDate", EftDate)
            };

            // Your Query class doesn't support parameters → we build safe string
            string safeSql = sql
                .Replace("@SaleType", $"'{EscapeSql(saleType)}'")
                .Replace("@SaleLink", $"'{EscapeSql(saleLink)}'")
                .Replace("@PhysicalName", $"'{EscapeSql(physicalName)}'")
                .Replace("@Description", $"'{EscapeSql(description)}'")
                .Replace("@InitBy", $"'{EscapeSql(initBy)}'")
                .Replace("@VendorId", $"'{EscapeSql(vendorId)}'")
                .Replace("@SiteId", $"'{EscapeSql(siteId)}'")
                .Replace("@InitDate", $"'{EscapeSql(initDate)}'")
                .Replace("@SurveyShift", $"'{EscapeSql(surveyShift)}'")
                .Replace("@EFTDate", $"'{EftDate}'");

            bool success = Query.ShowResult.DMLanguage(safeSql);
            if (!success)
                throw new Exception("Failed to insert record into database.");
        }
        private static string EscapeSql(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            return input.Replace("'", "''"); // Basic SQL injection prevention
        }
    }
}