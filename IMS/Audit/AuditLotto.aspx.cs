#region [ Namespaces ]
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
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

#endregion

namespace IMS.Audit
{
    public partial class AuditLotto : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;
        #region [Sales Document Voucher Primary Key]
        /// <summary>
        /// Sales Document Voucher Primary Key
        /// </summary>
        public decimal Pk_SalesDocId
        {
            get
            {
                decimal id = 0;
                decimal.TryParse(pk_SalesDocId.Value, out id);
                return id;
            }
            set
            {
                pk_SalesDocId.Value = value.ToString();
            }
        }
        #endregion

        #region [Page Load Event New]
        /// <summary>
        /// Page Load Event New
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (!IsPostBack)
                {
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    if (Session["EId"] != null)
                    {
                        _RoleId = Session["mRoleID"].ToString();
                        //if (Request.QueryString["VId"] == null)
                        //{
                        if (Session["mRoleID"] == null)
                            Response.Redirect("~/Default.aspx");
                        if (Session["mRoleID"].ToString().Trim() == "1") 

                       
                        //btnSubmit.Style["display"] = "inline-block";                            
                        lblMsg.Text = "";
                        if (Request.QueryString["Date"] != null)
                        {
                            txtDate.Text = Request.QueryString["Date"].ToString();
                            Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        }
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        //GetCashPayoutFromTill(Convert.ToDateTime(txtDate.Text));
                        var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(DateTime.Now.Date.ToString(), ItemCategoryEnum.Lotto, Session["SId"].ToString());
                        BindLottoGrid(Convert.ToDateTime(txtDate.Text));
                        BindEODfile();
                        BindOnlineLotoSaleDetails();


                        if (Session["mDesig"].ToString().Trim() == "1")
                        {
                            //Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [DEO]='" + Session["EId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                            ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                            ddlSite.SelectedValue = Session["SId"].ToString();
                        }
                        else
                        {
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + Session["SId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                        }
                        bool _flag = false;
                        if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
                        {
                            _flag = true;
                            txtDocNo.Text = voucherRecord.SaleDocNo;
                        }
                        //End
                        if (!_flag)
                        {
                            gvbind();
                        }
                        BindSubCategory();
                        BindSubSubCategory();
                        BindUploadedEODfile();                
                      
                        FillConversation();
                        fillForwardTo();
                    }
                    else
                    {
                        Response.Redirect("../default.aspx");
                    }
                } // Is Post Back Ends.

            }
            catch
            { Response.Redirect("../default.aspx"); }
        }
        #endregion

        private void fillForwardTo()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_getforwardto '" + Session["EId"].ToString() + "','"+ Session["SId"].ToString()+"'");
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
        private void GetCashPayoutFromTill(DateTime dt)
        {
            decimal amount = new SalesDocProvider().GetLottoPayoutFromTill(dt, Session["SId"].ToString());

            txtBackOfficePayout.Text = amount.ToString("0.00");
            //decimal totalAmount = Convert.ToDecimal(txtLottoReportPayout.Text) + Convert.ToDecimal(txtBackOfficePayout.Text);
            //txtLottoReportPayout.Text = totalAmount.ToString("0.00");// Convert.ToDecimal(txtLottoReportPayout.Text) + Convert.ToDecimal(txtBackOfficePayout.Text).ToString();

            ViewState["_tenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text, Session["SId"].ToString());
            decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderId);

            if (tenderId > 0M)
                GetTenderDetails();
            void GetTenderDetails()
            {
                decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderDetailId);
                TenderDetailModel model = new TenderProvider().GetTenderDetailById(tenderDetailId, Session["SId"].ToString());
                txtBackOfficePayout.Text = (Convert.ToDecimal(txtBackOfficePayout.Text) + Convert.ToDecimal(model.LotteryWinner.ToString())).ToString("0.00");

            }

        }
        protected void txtTotalLotto_TextChanged(object sender, EventArgs e)
        {
            CalculationOnlineLotto();
        }
        #region [Bind Lotto Grid]
        /// <summary>
        /// Bind Lotto Grid
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="subCategoryId"></param>
        /// <param name="subSubCategoryId"></param>
        private void BindLottoGrid(DateTime dt, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.Lotto, Session["SId"].ToString());
                Pk_SalesDocId = voucherRecord.SalesDocId;
                _SiteId = voucherRecord.SiteId;
                ddlSite.SelectedValue = _SiteId;
                List<string> lstBrandName = voucherRecord.SalesDocVoucherItemList.Where(cc => !string.IsNullOrEmpty(cc.Brand)).Select(cc => cc.Brand).ToList();
                lstBrandName.Insert(0, "--Select--");
                BindBrandDropdown(lstBrandName);
                gvTLotto.DataSource = voucherRecord.SalesDocVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                      && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList();
                gvTLotto.DataBind();
                GetCurrentStatusOfTransaction(voucherRecord.IsApproved);
                Pk_SalesDocId = voucherRecord.SalesDocId;
                TextBox txtFStockInhand = (TextBox)gvTLotto.FooterRow.FindControl("lblFStockInhand");
                TextBox txtFBalanceStock = (TextBox)gvTLotto.FooterRow.FindControl("lblFBalanceStock");
                txtFStockInhand.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.StockInHand).ToString();
                txtFBalanceStock.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                
                if (voucherRecord.SalesDocVoucherItemList.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvTLotto.FooterRow.FindControl("txtFSoldQty");
                    TextBox lblFSoldAmt = (TextBox)gvTLotto.FooterRow.FindControl("lblFSoldAmt");
                    foreach (GridViewRow rw in gvTLotto.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                        lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                    }
                }
                txtInit.Text = voucherRecord.InitiateComment;
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        #endregion
        void BindOnlineLotoSaleDetails()
        {
            SalesDocVoucherModel model = new LottoryProvider().GetOnlineLottoDetails(Pk_SalesDocId);
            if (model != null)
            {
                txtBackOffice.Text = model.BackOfficeSold.ToString("0.00");
                txtBackOfficePayout.Text = model.BackOfficePayout.ToString("0.00");
                txtCancelled.Text = model.CancelledSold.ToString("0.00");
                txtCancelledPayout.Text = model.CancelledPayout.ToString("0.00");
                txtLottoReport.Text = model.OnlineLottoSold.ToString("0.00");
                txtLottoReportPayout.Text = model.OnlineLottoPayout.ToString("0.00");
                txtShiftDiff.Text = model.ShiftDiffSold.ToString("0.00");
                txtShiftPayout.Text = model.ShiftDiffPayout.ToString("0.00");
                txtTotalSold.Text = model.TotalSold.ToString("0.00");
                txtTotalPayout.Text = model.TotalPayout.ToString("0.00");
                txtTotalLotto.Text = model.TotalLottoSold.ToString("0.00");
                txtScratchWin.Text = model.ScratchWinQty.ToString("0.00");
                HfOnlineLottoSaleID.Value = model.OnlineLottoSaleId.ToString();
                CalculationOnlineLotto();
            }
            else
            { GetCashPayoutFromTill(Convert.ToDateTime(txtDate.Text)); }
        }
        void BindSalesDocVoucherDetais()
        {
            var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Lotto, Session["SId"].ToString());
            txtDate.Text = voucherRecord.SaleDocDate.ToString("dd-MMM-yyyy");
            ddlSite.SelectedValue = voucherRecord.SiteId;
            gvTLotto.DataSource = voucherRecord.SalesDocVoucherDetailModelList;
            gvTLotto.DataBind();

            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                TextBox txtFSoldQty = (TextBox)gvTLotto.FooterRow.FindControl("txtFSoldQty");
                TextBox lblFSoldAmt = (TextBox)gvTLotto.FooterRow.FindControl("lblFSoldAmt");
                foreach (GridViewRow rw in gvTLotto.Rows)
                {
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                    txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                    lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                }
            }
            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                _flag = true;
                txtDocNo.Text = voucherRecord.SaleDocNo;

            }
            else
            {
                _flag = false;

            }
        }
        private void BindBrandDropdown(List<string> lstBrandNames)
        {
            ddlBrand.DataSource = lstBrandNames;
            ddlBrand.DataBind();
        }

        private void BindSubCategory()
        {
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.Lotto).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCat);
        }

        private void BindSubSubCategory()
        {
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        }
        private void gvbind()
        {
            txtDocNo.Text = new SalesDocProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Lotto);
        }

        public void BindEODfile()
        {
            string saleType = "Lotto";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift("Merchandise Sales", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift("End Of Day Report", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            var newList = result.Concat(result1).Concat(result2);
            dlImg.DataSource = newList;
            dlImg.DataBind();
        }
        public void BindUploadedEODfile()
        {
            string saleType = "Lotto";
            List<EODFileModel> result = new SalesDocProvider().GetEodDEOUploadedFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), txtDocNo.Text);
            gvUpload.DataSource = result;
            gvUpload.DataBind();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;
            sql = "";
            sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Lotto Sale' and [FromAmount]>='0' and [TOAmount] >='500000'";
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

            salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
            

            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                decimal onlineLottoSold = 0M, onlineLottoPayout = 0M, backOfficeSold = 0M,
                backOfficePayout = 0M, cancelledSold = 0M, cancelledPayout = 0M, totalSold = 0M, totalPayout = 0M,
                shiftDiffSold = 0M, shiftDiffPayout = 0M, TotalLottoSold = 0M, ScratchWinQty = 0M;
                string txtFValueSold = ((TextBox)gvTLotto.FooterRow.FindControl("lblFSoldAmt")).Text;
                decimal totalValue = 0;
                decimal.TryParse(txtFValueSold, out totalValue);
                DateTime salesDocDate = new DateTime();
                DateTime.TryParse(txtDate.Text, out salesDocDate);
                salesDocVoucherModel.SaleDocNo = txtDocNo.Text.Trim();
                salesDocVoucherModel.SaleDocDate = salesDocDate;
                salesDocVoucherModel.TotalAmount = totalValue;
                salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                salesDocVoucherModel.SiteId = ddlSite.SelectedValue;
                //salesDocVoucherModel.OnlineLottoSaleId = onlineLottoSold;
                decimal.TryParse(txtLottoReport.Text, out onlineLottoSold);
                decimal.TryParse(txtLottoReportPayout.Text, out onlineLottoPayout);
                decimal.TryParse(txtBackOffice.Text, out backOfficeSold);
                decimal.TryParse(txtBackOfficePayout.Text, out backOfficePayout);
                decimal.TryParse(txtCancelled.Text, out cancelledSold);
                decimal.TryParse(txtCancelledPayout.Text, out cancelledPayout);
                decimal.TryParse(txtTotalSold.Text, out totalSold);
                decimal.TryParse(txtTotalPayout.Text, out totalPayout);
                decimal.TryParse(txtShiftDiff.Text, out shiftDiffSold);
                decimal.TryParse(txtShiftPayout.Text, out shiftDiffPayout);
                decimal.TryParse(txtTotalLotto.Text, out TotalLottoSold);
                decimal.TryParse(txtScratchWin.Text, out ScratchWinQty);
                salesDocVoucherModel.OnlineLottoSold = onlineLottoSold;
                salesDocVoucherModel.OnlineLottoPayout = onlineLottoPayout;
                salesDocVoucherModel.BackOfficeSold = backOfficeSold;
                salesDocVoucherModel.BackOfficePayout = backOfficePayout;
                salesDocVoucherModel.CancelledSold = cancelledSold;
                salesDocVoucherModel.CancelledPayout = cancelledPayout;
                salesDocVoucherModel.TotalSold = totalSold;
                salesDocVoucherModel.TotalPayout = totalPayout;
                salesDocVoucherModel.ShiftDiffSold = shiftDiffSold;
                salesDocVoucherModel.ShiftDiffPayout = shiftDiffPayout;
                salesDocVoucherModel.TotalLottoSold = TotalLottoSold;
                salesDocVoucherModel.ScratchWinQty = ScratchWinQty;
                foreach (GridViewRow rw in gvTLotto.Rows)
                {
                    decimal pk_ItemId = 0;
                    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                    decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);

                    Label lblItem = (Label)rw.FindControl("lblItem");
                    Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                    Label lblPackSize = (Label)rw.FindControl("lblPackSize");
                    TextBox lblSoldAmt = (TextBox)rw.FindControl("lblSoldAmt");
                    Label lblNetSale = (Label)rw.FindControl("lblNetSale");
                    TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");


                    //TextBox txtRedn = (TextBox)rw.FindControl("txtRedn");
                    //TextBox txtRefunds = (TextBox)rw.FindControl("txtRefunds");
                    if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                    if (lblSoldAmt.Text.Trim() == "") lblSoldAmt.Text = "0";
                    if (lblNetSale.Text.Trim() == "") lblNetSale.Text = "0";
                    if (txtSoldQty.Text.Trim() == "") txtSoldQty.Text = "0";
                    
                    decimal soldAmount = 0, soldQty = 0, salePrice = 0;
                    decimal.TryParse(lblSellPrice.Text, out salePrice);
                    decimal.TryParse(txtSoldQty.Text, out soldQty);
                    soldAmount = soldQty * salePrice;
                    if (soldQty > 0)
                    {
                        //decimal unitPirce = soldAmount / soldQty;
                        salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new SalesDocVoucherDetailModel
                        {

                            Pk_ItemId = pk_ItemId,
                            //   UnitPrice = unitPirce,
                            Quantity = soldQty,
                            //  NetAmount = soldAmount
                        });
                    }

                }
                foreach (GridViewRow rw2 in gvUpload.Rows)
                {
                    HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                    sql = "";
                    sql = "UPDATE [tbl_EODFile] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + txtDate.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='Lotto'";
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                }
                
                /**************************** Saving To New Sales Doc Table ****************************************/
                /*****************************************************************************************************/
                salesDocVoucherModel.StrSaleDocDate = txtDate.Text;
                salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
                if (!string.IsNullOrEmpty(txtInit.Text))
                    salesDocVoucherModel.InitiateComment = txtInit.Text.Trim();
                salesDocVoucherModel.App1 = arr[0].ToString();                
                salesDocVoucherModel.App3 = arr[2].ToString();
                salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount);
                int screenMsgCode = new SalesDocProvider().SaveDocVoucher(salesDocVoucherModel, ItemCategoryEnum.Lotto);
                //ClearScreen();

                BindEODfile();
                var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Lotto, Session["SId"].ToString());
                gvTLotto.DataSource = voucherRecord.SalesDocVoucherItemList.ToList();
                gvTLotto.DataBind();
                BindSalesDocVoucherDetais();
                BindLottoGrid(Convert.ToDateTime(txtDate.Text));
                //UpdateSalesStatus();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !');", true);
                tran.Commit(); contran.Close();
            }
            catch
            {
                tran.Rollback();
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        private void ClearScreen()
        {
            BindSubCategory();
            BindSubSubCategory();
            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            BindLottoGrid(DateTime.Now);
            BindEODfile();
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (flUploadImage != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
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

                                file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','Lotto','" + file + "','" + imgName + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
                                if (srch != null)
                                {
                                    gvUpload.DataSource = srch;
                                    gvUpload.DataBind();
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                lblMsg.Text = "File Attached!!";
                                Session["imagename"] = file;
                            }
                        }
                    }
                }
            }
            else
            {
                lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void DeleteCustomer(object sender, EventArgs e)
        {
            LinkButton lnkRemove = (LinkButton)sender;
            Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + txtDocNo.Text + "'");
            if (srch != null)
            {
                gvUpload.DataSource = srch;
                gvUpload.DataBind();
                srch.Dispose(); srch.Clear();
                srch = null;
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
                    sql = "update Tbl_SalesDocVoucher set IsReturned=0,App1Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SalesDocID=" + Pk_SalesDocId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_SalesDocVoucher set IsReturned=0,App2Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SalesDocID=" + Pk_SalesDocId;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ALS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Lotto sales is approved.');", true);
                btnSubmit.Visible = false;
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
                    sql = "update Tbl_SalesDocVoucher set IsReturned=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  SalesDocID=" + Pk_SalesDocId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_SalesDocVoucher set IsReturned=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  SalesDocID=" + Pk_SalesDocId;
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ALS", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Lotto sales is returned back to initiator.');", true);
                btnSubmit.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;


            }
            catch
            {

                tran.Rollback();
                contran.Close();
            }
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDate.Text))
            {
                sql = "";
                //sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[AvgPrice] [SellPrice],[PackSize] [ServiceMehod],[SoldQty],[SoldAmt],[ItemRedn],[Refund],[NetSale] FROM [tbl_EODMilkdetail] WHERE [SaleType]='Milk' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                sql = "SELECT a.[SaleDocId],a.[SaleDocDate],a.[SaleType],b.[SaleItem] [Item],b.[AvgPrice],b.[PackSize],b.[SoldQty],b.[SoldAmt],b.[ItemRedn],b.[Refund],b.[NetSale] FROM [tbl_EODMilk] a INNER JOIN [tbl_EODMilkdetail] b ON a.[SaleDocId]=b.[SaleDocId] WHERE a.[SaleDocDate]='" + txtDate.Text + "' AND a.[InitiateBy]='" + Session["EId"].ToString() + "' AND a.Status IS NULL";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    gvTLotto.DataSource = dt;
                    gvTLotto.DataBind();
                    if (dt.Rows.Count > 0)
                    {
                        TextBox txtFSoldQty = (TextBox)gvTLotto.FooterRow.FindControl("txtFSoldQty");
                        TextBox lblFSoldAmt = (TextBox)gvTLotto.FooterRow.FindControl("lblFSoldAmt");
                        foreach (GridViewRow rw in gvTLotto.Rows)
                        {
                            TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");
                            TextBox lblSoldAmt = (TextBox)rw.FindControl("lblSoldAmt");
                            txtFSoldQty.Text = (Convert.ToDouble(txtFSoldQty.Text) + Convert.ToDouble(txtSoldQty.Text.Trim() != "" ? txtSoldQty.Text : "0.00")).ToString("0.000");
                            lblFSoldAmt.Text = (Convert.ToDouble(lblFSoldAmt.Text) + Convert.ToDouble(lblSoldAmt.Text.Trim() != "" ? lblSoldAmt.Text : "0.00")).ToString("0.000");
                        }
                        txtDocNo.Text = dt.Rows[0]["SaleDocId"].ToString();

                    }
                    else
                    {
                        gvbind();

                    }
                    dt.Dispose(); dt.Clear(); dt = null;
                }
                BindEODfile();
                BindUploadedEODfile();
            }
        }
        protected void ddlSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            BindLottoGrid(dt, subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        }
        protected void ddlSubSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subSubCategoryId = 0;
            int.TryParse(ddlSubSubCat.SelectedValue, out subSubCategoryId);
            BindLottoGrid(dt, 0, subSubCategoryId);
        }

        protected void txtLottoReport_TextChanged(object sender, EventArgs e)
        {
            CalculationOnlineLotto();
        }

        protected void txtLottoReportPayout_TextChanged(object sender, EventArgs e)
        {
            CalculationOnlineLotto();
        }

        protected void txtBackOffice_TextChanged(object sender, EventArgs e)
        {
            CalculationOnlineLotto();
        }

        protected void txtBackOfficePayout_TextChanged(object sender, EventArgs e)
        {
            CalculationOnlineLotto();
        }

        protected void txtCancelled_TextChanged(object sender, EventArgs e)
        {
            CalculationOnlineLotto();
        }

        protected void txtCancelledPayout_TextChanged(object sender, EventArgs e)
        {
            CalculationOnlineLotto();
        }


        private void CalculationOnlineLotto()
        {
            decimal totalSold = 0M, totalPayOut = 0M, shiftDiff = 0M, shiftdiffPayout = 0M, lottoReportSale = 0M,
                lottoReportPayout = 0M, cancelledSold = 0, cancelledPayout = 0M, backOfficeSold = 0M, backOfficePayout = 0M, ScratchWinQty = 0M, TotalSoldQty = 0M;
            decimal.TryParse(txtLottoReport.Text, out lottoReportSale);
            decimal.TryParse(txtLottoReportPayout.Text, out lottoReportPayout);
            decimal.TryParse(txtBackOffice.Text, out backOfficeSold);
            decimal.TryParse(txtBackOfficePayout.Text, out backOfficePayout);
            decimal.TryParse(txtCancelled.Text, out cancelledSold);
            decimal.TryParse(txtCancelledPayout.Text, out cancelledPayout);
            decimal.TryParse(txtTotalLotto.Text, out TotalSoldQty);
            totalSold = lottoReportSale - cancelledSold;
            totalPayOut = lottoReportPayout - cancelledPayout;
            shiftDiff = backOfficeSold - lottoReportSale;
            shiftdiffPayout = backOfficePayout - lottoReportPayout;
            //shiftdiffPayout = lottoReportPayout- backOfficePayout;
            ScratchWinQty = TotalSoldQty - backOfficeSold;
            txtTotalSold.Text = totalSold.ToString("0.00");
            txtTotalPayout.Text = totalPayOut.ToString("0.00");
            txtShiftDiff.Text = shiftDiff.ToString("0.00");
            txtShiftPayout.Text = shiftdiffPayout.ToString("0.00");
            txtScratchWin.Text = ScratchWinQty.ToString("0.00");


        }
        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update tbl_SalesDocVoucher set IsReturned=0,InitiateComment='" + txtInit.Text + "', Status=4 where  SalesDocID=" + Pk_SalesDocId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ALS", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Lotto sales is forward  to next level.');", true);
                btnSubmit.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;


            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();

            }
        }
        private void DisableControl()
        {
            foreach (GridViewRow item in gvUpload.Rows)
            {
                ((LinkButton)item.FindControl("lnkRemove")).Visible = false;
            }
            flUploadImage.Visible = false;
            btnUpload.Visible = false;
            foreach (GridViewRow item in gvTLotto.Rows)
            {
                ((TextBox)item.FindControl("txtStockInhand")).Enabled = false;
                ((TextBox)item.FindControl("txtSoldQty")).Enabled = false;
            }
            txtLottoReport.Enabled = false;
            txtLottoReportPayout.Enabled = false;
            txtBackOffice.Enabled = false;
            txtBackOfficePayout.Enabled = false;
            txtCancelled.Enabled = false;
            txtCancelledPayout.Enabled = false;
            txtTotalSold.Enabled = false;
            txtTotalPayout.Enabled = false;
            txtShiftDiff.Enabled = false;
            txtShiftPayout.Enabled = false;


        }       
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + Pk_SalesDocId + ",'ALS'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true;
                            btnSubmit.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnSubmit.Visible = false; }
                    }
                    else
                    {
                        btnSubmit.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //EnableDisable();
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if(IsApproved)
                {
                    btnSubmit.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                }

            }
            catch (Exception ex)
            {

                throw ex;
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

                    sql = "update tbl_SalesDocVoucher set IsReturned=0,App1Comment='" + txtInit.Text + "', Status=2 where  SalesDocID=" + Pk_SalesDocId;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ALS", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Lotto sales is forward to next lavel.');", true);
                    btnSubmit.Visible = false;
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

        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {

                sql = "";
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Pk_SalesDocId + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ALS'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ALS' AND TransactionID=" + Pk_SalesDocId + " ORDER BY Datetime DESC";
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