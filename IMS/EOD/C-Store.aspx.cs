using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using PayrollDataAccess;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
namespace IMS.EOD
{
    public partial class C_Store : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        DateTime saleDocDate = DateTime.Now;
        string salesDocDate = "";
        decimal cStoreId = 0M;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Session["DEODt"] != null)
                        txtDate.Text = Session["DEODt"].ToString();
                    else
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    txtApp1.ReadOnly = false;
                    string str = "CONSO" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                    txtDocNo.Text = new CSStoreProvider().GenerateDocumentNoBySiteId(str);
                    if (!string.IsNullOrWhiteSpace(txtDate.Text))
                        txtDate_TextChanged(null, null);
                    FillAttendanceStatus();
                    BindPendingInvoices();
                    BindMonthlyInvoices();
                    BindCreditInvoices();
                    BindReturnInvoices();
                    BindFuelInvoices();
                    BindOtherInvoices();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        void BindOtherInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOOtherInvoiceList] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvOtherinvoice.DataSource = dt;
                gvOtherinvoice.DataBind();

            }
        }

        void BindPendingInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOInvoiceListForCon] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grdPendingInvoices.DataSource = dt;
                grdPendingInvoices.DataBind();

            }
        }
        void BindCreditInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOCreditInvoiceList] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvCreditReturn.DataSource = dt;
                gvCreditReturn.DataBind();

            }
        }
        void BindReturnInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOCreditReturnInvoiceList] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvReturnInvoice.DataSource = dt;
                gvReturnInvoice.DataBind();

            }
        }
        void BindFuelInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetFuelInvoiceListForConsolidate] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvFuelInvoice.DataSource = dt;
                gvFuelInvoice.DataBind();

            }
        }
        void BindMonthlyInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOMonthlyInvoiceList] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvMonthly.DataSource = dt;
                gvMonthly.DataBind();

            }
        }
        public void FillAttendanceStatus()
        {
            try
            {
                sql = "EXEC usp_GetAttendanceStatus '" + Session["EId"].ToString() + "','" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
                DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvCS4.DataSource = dt;
                    gvCS4.DataBind();
                }
                foreach (GridViewRow rwgv in gvCS4.Rows)
                {
                    HtmlGenericControl dvattendance = (HtmlGenericControl)rwgv.FindControl("dvattendance");
                    HtmlGenericControl dvattendancew = (HtmlGenericControl)rwgv.FindControl("dvattendancew");
                    HiddenField hfEmpId = (HiddenField)rwgv.FindControl("hfEmpId");
                    if (!string.IsNullOrEmpty(hfEmpId.Value))
                    {
                        dvattendance.Style["display"] = "inline-block";
                    }
                    else
                    { dvattendancew.Style["display"] = "inline-block"; }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        void GetCStoreDetails()
        {
            saleDocDate = Convert.ToDateTime(txtDate.Text);
            CSStoreModel consolidateModel = new CSStoreProvider().GetCStoreDetails(cStoreId, Session["SId"].ToString());
            txtDocNo.Text = consolidateModel.SaleDocId;
            //txtTotalMerchSale.Text = decimal.Round(consolidateModel.TotalMerchantdiser, 2).ToString();
            //txtTotalFuelSale.Text = decimal.Round(consolidateModel.TotalFuelSale, 2).ToString();
            txtMilkSale.Text = decimal.Round(consolidateModel.MilkSale, 2).ToString();
            txtTobacco.Text = decimal.Round(consolidateModel.TobaccoSale, 2).ToString();
            txtLotto.Text = decimal.Round(consolidateModel.LottoSale, 2).ToString();
            txtWWF.Text = decimal.Round(consolidateModel.WWF, 2).ToString();
            txtOther.Text = decimal.Round(consolidateModel.OtherSale, 2).ToString();
            txtTotAllCat.Text = decimal.Round(consolidateModel.TotalAllCategory + consolidateModel.OtherSale, 2).ToString();
            txtCStore.Text = decimal.Round(consolidateModel.CStoreSale, 2).ToString();
            lblMerchandise.Text = decimal.Round(consolidateModel.MerchntdiseSale, 2).ToString();
            lblFuel.Text = decimal.Round(consolidateModel.FuelSale, 2).ToString();
            lblOverShort.Text = decimal.Round(consolidateModel.OverShort, 2).ToString();
            lblContainerDep.Text = decimal.Round(consolidateModel.ContainerDeposits, 2).ToString();
            lblTax.Text = decimal.Round(consolidateModel.Tax, 2).ToString();
            lblDiscount.Text = decimal.Round(consolidateModel.Discounts, 2).ToString();
            btnSubmit.Visible = false;
            lblAirMileCash.Text = decimal.Round(consolidateModel.AirMilesCash, 2).ToString();
            lblAirMileCollector.Text = decimal.Round(consolidateModel.AirMilesCollector, 2).ToString();
            lblDebit.Text = decimal.Round(consolidateModel.Debit, 2).ToString();
            lblCredit.Text = decimal.Round(consolidateModel.Credit, 2).ToString();
            lblCash.Text = decimal.Round(consolidateModel.Cash, 2).ToString();
            txtApp1.Text = consolidateModel.InitiateComment;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() != "")
            {
                bool invoiceStatus = false;
                foreach (GridViewRow row in grdPendingInvoices.Rows)
                {
                    string status = row.Cells[3].Text;
                    if (status.Contains("Pending"))
                    { invoiceStatus = true; }
                }
                foreach (GridViewRow row in gvMonthly.Rows)
                {
                    string status = row.Cells[4].Text;
                    if (status.Contains("Pending"))
                    { invoiceStatus = true; }
                }
                foreach (GridViewRow row in gvCreditReturn.Rows)
                {
                    string status = row.Cells[3].Text;
                    if (status.Contains("Pending"))
                    { invoiceStatus = true; }
                }
                foreach (GridViewRow row in gvReturnInvoice.Rows)
                {
                    string status = row.Cells[3].Text;
                    if (status.Contains("Pending"))
                    { invoiceStatus = true; }
                }
                foreach (GridViewRow row in gvFuelInvoice.Rows)
                {
                    string status = row.Cells[3].Text;
                    if (status.Contains("Pending"))
                    { invoiceStatus = true; }
                }
                if (invoiceStatus == false)
                {
                    sql = "";
                    sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='C-Store' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                    decimal totalMerchantdiser, totalFuelSale, milkSale, tobaccoSale, lottoSale, wWF, otherSale, totalAllCategory,
                        cStoreSale, merchntdiseSale, fuelSale, overShort, lotteryWinnerSDrop, debitSDrop, creditSDrop, cashSDrop,
                        airMilesCollectorSDrop, airMilesCashSDrop, lotteryWinnerPO, debitPO, creditPO, cashPO, airMilesCashPO, airMilesCollectorPO,
                        lotteryWinner, debit, credit, cash, airMilesCollector, airMilesCash, containerDeposits, tax, discounts = 0M;
                    CSStoreModel consolidateModel = new CSStoreModel();
                    consolidateModel.CompId = Session["VId"].ToString();
                    consolidateModel.SiteId = Session["SId"].ToString();
                    consolidateModel.SaleDocId = txtDocNo.Text;
                    consolidateModel.SaleDate = txtDate.Text;
                    consolidateModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                    decimal.TryParse(txtMilkSale.Text, out milkSale);
                    consolidateModel.MilkSale = milkSale;
                    decimal.TryParse(txtTobacco.Text, out tobaccoSale);
                    consolidateModel.TobaccoSale = tobaccoSale;
                    decimal.TryParse(txtLotto.Text, out lottoSale);
                    consolidateModel.LottoSale = lottoSale;
                    decimal.TryParse(txtWWF.Text, out wWF);
                    consolidateModel.WWF = wWF;
                    decimal.TryParse(txtOther.Text, out otherSale);
                    consolidateModel.OtherSale = otherSale;
                    decimal.TryParse(txtTotAllCat.Text, out totalAllCategory);
                    consolidateModel.TotalAllCategory = totalAllCategory;
                    decimal.TryParse(txtCStore.Text, out cStoreSale);
                    consolidateModel.CStoreSale = cStoreSale;
                    decimal.TryParse(lblMerchandise.Text, out merchntdiseSale);
                    consolidateModel.MerchntdiseSale = merchntdiseSale;
                    decimal.TryParse(lblFuel.Text, out fuelSale);
                    consolidateModel.FuelSale = fuelSale;
                    consolidateModel.InitiateBy = Session["EId"].ToString();
                    consolidateModel.InitiateDate = DateTime.Now;
                    consolidateModel.InitiateComment = txtApp1.Text;
                    decimal.TryParse(lblOverShort.Text, out overShort);
                    consolidateModel.OverShort = overShort;
                    decimal.TryParse(lblContainerDep.Text, out containerDeposits);
                    consolidateModel.ContainerDeposits = containerDeposits;
                    decimal.TryParse(lblTax.Text, out tax);
                    consolidateModel.Tax = tax;
                    decimal.TryParse(lblDiscount.Text, out discounts);
                    consolidateModel.Discounts = discounts;
                    consolidateModel.Status = 2;
                    consolidateModel.App1 = arr[0].ToString();
                    consolidateModel.App2 = arr[1].ToString();
                    consolidateModel.App3 = arr[2].ToString();
                    var msgCode = new CSStoreProvider().SaveUpdateConsolidateFileForDEO(consolidateModel);
                    CommonModel commonModel = new CommonModel();
                    commonModel.CompId = Session["VId"].ToString();
                    commonModel.SiteId = Session["SId"].ToString();
                    commonModel.InitBy = Session["EId"].ToString();
                    if (Session["EODDt"] != null)
                        commonModel.EntryDate = Convert.ToDateTime(Session["EODDt"].ToString());
                    if (Session["EODDt"] != null)
                        commonModel.LastUpdatedDate = Convert.ToDateTime(Session["EODDt"].ToString());
                    new CommonProvider().UpdateEntryDate(commonModel);
                    Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                    btnSubmit.Visible = false;
                    cStoreId = 0;
                    txtDate.Text = string.Empty;
                    Session["EODDt"] = null;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Invoice Details...!');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Invoice Details...!');", true);
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            //gvbind();
            if (!string.IsNullOrEmpty(txtDate.Text))
            {
                saleDocDate = Convert.ToDateTime(txtDate.Text);
                cStoreId = new CSStoreProvider().GetCStoreId(saleDocDate, Session["SId"].ToString());
                if (cStoreId > 0)
                {
                    GetCStoreDetails();
                    BindMerchandisandFuelSaleAmount();
                    BindSalesAmount();
                }
                else
                {
                    BindMerchandisandFuelSaleAmount();
                    // BindAllSalesAmount();
                    BindSalesAmount();
                    btnSubmit.Visible = true;
                }
            }
        }

        public void BindAllSalesAmount()
        {
            saleDocDate = Convert.ToDateTime(txtDate.Text);
            string sessionDate = txtDate.Text.Trim();
            TenderDetailModel result = new CSStoreProvider().GetTenderDetailByDate(sessionDate, Session["SId"].ToString());
            List<SalesDocVoucherDetailModel> res = new List<SalesDocVoucherDetailModel>();
            decimal fuelSaleAmount = 0M, tobaccoSale = 0M, milkSale = 0M, lottoSale = 0M,
                totalAllCategories = 0M, cStore = 0M, discount = 0M, tax = 0M, containerDeposite = 0M, merChandiseAmt = 0M, fuelAmt = 0M
                , totalAmount = 0M;
            fuelSaleAmount = result.FuelSale;
            tobaccoSale = result.TobaccoSale;
            milkSale = result.MilkSale;
            lottoSale = result.OnlineLottoSale;
            totalAllCategories = result.TotalOfCategoriesSale;
            discount = result.Discount;
            tax = result.Tax;
            containerDeposite = result.ContainerDeposit;
            cStore = result.CStoreSale;
            decimal.TryParse(lblFuel.Text, out fuelAmt);
            txtTobacco.Text = tobaccoSale.ToString();
            txtMilkSale.Text = decimal.Round(milkSale, 2).ToString();
            txtLotto.Text = decimal.Round(lottoSale, 2).ToString();
            txtTotAllCat.Text = decimal.Round(totalAllCategories, 2).ToString();
            txtCStore.Text = decimal.Round(cStore, 2).ToString();
            lblDiscount.Text = decimal.Round(discount, 2).ToString();
            lblTax.Text = decimal.Round(tax, 2).ToString();
            lblContainerDep.Text = decimal.Round(containerDeposite, 2).ToString();
            totalAmount = merChandiseAmt + fuelAmt + tax + containerDeposite + discount;
            decimal id = new CSStoreProvider().GetSaleDocId(saleDocDate);
            lblSalesTaxTotal.Text = decimal.Round(totalAmount, 2).ToString();
        }

        public void BindSalesAmount()
        {
            saleDocDate = Convert.ToDateTime(txtDate.Text);
            //TenderDetailModel result = new ConsolidateProvider().GetConsolidateAmountsForDEO(saleDocDate);
            string sessionDate = txtDate.Text.Trim();
            TenderDetailModel result = new CSStoreProvider().GetTenderDetailByDate(sessionDate, Session["SId"].ToString());
            List<SalesDocVoucherDetailModel> res = new List<SalesDocVoucherDetailModel>();
            decimal fuelSaleAmount, tobaccoSale, milkSale, lottoSale, totalAllCategories, cStore, discount, tax,
                containerDeposite, totalAmount = 0M;
            decimal airmilesCash = 0M, airmileCollector = 0M, debit = 0M, credit = 0M, lotteryWinner = 0M, cash = 0M, uberEats = 0M, payout = 0M,
                totalOfTender = 0M, safeDrop = 0M, shortage = 0M, scratchandWin = 0M, wwfSale = 0M, phoneCardSale = 0M, giftCardSale = 0M,
                activationFee = 0M, otherSale = 0M;
            if (result != null)
            {
                fuelSaleAmount = result.FuelSale;
                tobaccoSale = result.TobaccoSale;
                milkSale = result.MilkSale;
                lottoSale = result.OnlineLottoSale;
                totalAllCategories = result.TotalOfCategoriesSale;
                discount = result.Discount;
                tax = result.Tax;
                scratchandWin = result.ScratchandWin;
                wwfSale = result.WWFSale;
                phoneCardSale = result.PhoneCardSale;
                giftCardSale = result.GiftCardSale;
                activationFee = result.ActivationFee;
                otherSale = result.OtherSale;
                containerDeposite = result.ContainerDeposit;
                airmilesCash = result.AirmileCash;
                airmileCollector = result.AirmileCollector;
                debit = result.Debit;
                credit = result.Credit;
                lotteryWinner = result.LotteryWinner;
                cash = result.Cash;
                uberEats = result.UberEats;
                payout = result.Payout;
                totalOfTender = result.TotalOfTender;
                safeDrop = result.SafeDrop;
                shortage = result.Shortage;
                cStore = result.CStoreSale;
                // txtTotalFuelSale.Text = fuelSaleAmount.ToString();
                txtTobacco.Text = tobaccoSale.ToString();
                txtMilkSale.Text = decimal.Round(milkSale, 2).ToString();
                txtLotto.Text = decimal.Round(lottoSale, 2).ToString();
                txtScratchandWin.Text = decimal.Round(scratchandWin, 2).ToString();
                txtWWF.Text = decimal.Round(wwfSale, 2).ToString();
                txtPhoneCardSale.Text = decimal.Round(phoneCardSale, 2).ToString();
                txtGiftCardSale.Text = decimal.Round(giftCardSale, 2).ToString();
                txtActivationFee.Text = decimal.Round(activationFee, 2).ToString();
                txtOther.Text = decimal.Round(otherSale, 2).ToString();
                txtTotAllCat.Text = decimal.Round(totalAllCategories + otherSale, 2).ToString();
                txtCStore.Text = decimal.Round(cStore, 2).ToString();
                lblDiscount.Text = decimal.Round(discount, 2).ToString();
                lblTax.Text = decimal.Round(tax, 2).ToString();
                lblContainerDep.Text = decimal.Round(containerDeposite, 2).ToString();
                totalAmount = result.TotalOfSaleandTax;
                //decimal id = new CSStoreProvider().GetSaleDocId(saleDocDate);
                lblSalesTaxTotal.Text = decimal.Round(totalAmount, 2).ToString();
                lblAirMileCash.Text = decimal.Round(airmilesCash, 2).ToString();
                lblAirMileCollector.Text = decimal.Round(airmileCollector, 2).ToString();
                lblDebit.Text = decimal.Round(debit, 2).ToString();
                lblCredit.Text = decimal.Round(credit, 2).ToString();
                lblCash.Text = decimal.Round(cash, 2).ToString();
                lblLottoWinner.Text = decimal.Round(lotteryWinner, 2).ToString();
                lblUberEats.Text = decimal.Round(uberEats, 2).ToString();
                lblPayout.Text = decimal.Round(payout, 2).ToString();
                lblTotalTender.Text = decimal.Round(totalOfTender, 2).ToString();
                lblSafeDrop.Text = decimal.Round(safeDrop, 2).ToString();
                lblOverShort.Text = decimal.Round(shortage, 2).ToString();
            }
        }
        public void BindMerchandisandFuelSaleAmount()
        {
            salesDocDate = txtDate.Text.ToString();
            ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate, Session["SId"].ToString());
            if (model != null)
            {
                lblMerchandise.Text = model.MerchandiseAmount.ToString();
                lblFuel.Text = model.FuelSaleAmount.ToString();
            }
        }
        //protected void txtMerchandiseSale_TextChanged(object sender, EventArgs e)
        //{
        //    txtCatSale.Text = (Convert.ToDouble(txtMerchandiseSale.Text) - Convert.ToDouble(txtMerchandiseSale.Text)).ToString("0.000");
        //}

        //protected void txtFuelSale_TextChanged(object sender, EventArgs e)
        //{
        //    txtDiffFuelSale.Text = (Convert.ToDouble(txtFuelSale.Text) - Convert.ToDouble(txtTotalFuelSale.Text)).ToString("0.000");
        //}
        //protected void btnUpload_Click(object sender, EventArgs e)
        //{
        //    if (flUploadImage != null)
        //    {
        //        string filePath = null;
        //        string file = "";
        //        string fileName = null;
        //        if (flUploadImage.PostedFile != null)
        //        {
        //            if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
        //            {
        //                string imgType = flUploadImage.PostedFile.ContentType;
        //                string imgName = flUploadImage.PostedFile.FileName.ToString();
        //                if (imgName != "" && flUploadImage.PostedFile.FileName != null)
        //                {
        //                    if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
        //                    {
        //                        fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

        //                        file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
        //                        filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
        //                        if (File.Exists(filePath))
        //                            File.Delete(filePath);
        //                        flUploadImage.PostedFile.SaveAs(filePath);
        //                        Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','C-Store','" + file + "','" + imgName + "')");
        //                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
        //                        if (srch != null)
        //                        {
        //                            gvUpload.DataSource = srch;
        //                            gvUpload.DataBind();
        //                            srch.Dispose(); srch.Clear(); srch = null;
        //                        }
        //                        ScriptManager.RegisterStartupScript(this,this.GetType(),"alert","alert('File Attached.');",true);
        //                        Session["imagename"] = file;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Browse the File...!');", true);
        //    }
        //}
        //protected void DeleteCustomer(object sender, EventArgs e)
        //{
        //    LinkButton lnkRemove = (LinkButton)sender;
        //    Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

        //    DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + txtDocNo.Text + "'");
        //    if (srch != null)
        //    {
        //        gvUpload.DataSource = srch;
        //        gvUpload.DataBind();
        //        srch.Dispose(); srch.Clear(); srch = null;
        //    }

        //}
    }
}