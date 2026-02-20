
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

namespace IMS.EOD
{

    public partial class Lotto : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;
        short currentTabIndex = 0;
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
                        if (Request.QueryString["EODDt"] != null)
                        {
                            Session["DEODt"] = Request.QueryString["EODDt"].ToString();
                        }
                        _RoleId = Session["mRoleID"].ToString();
                        if (Request.QueryString["VId"] == null)
                        {
                            if (Session["mRoleID"] == null)
                                Response.Redirect("~/Default.aspx");
                            if (Session["mRoleID"].ToString().Trim() == "1" || Session["mRoleID"].ToString().Trim() == "8") txtApp1.ReadOnly = false;

                            BindSubCategory();
                            BindSubSubCategory();
                            //btnSubmit.Style["display"] = "inline-block";
                            btnApproved.Style["display"] = "none";
                            btnReturn.Style["display"] = "none";
                            lblMsg.Text = "";
                            if (Session["DEODt"] != null)
                                txtDate.Text = Session["DEODt"].ToString();
                            else
                                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                            BindLottoGrid(Convert.ToDateTime(txtDate.Text));
                            BindEODfile();
                            var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.Lotto, Session["SId"].ToString());
                            BindOnlineLotoSaleDetails();
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                            ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                            if (Session["SId"] != null)
                                ddlSite.SelectedValue = Session["SId"].ToString();
                            if(Request.QueryString["SId"]!=null)
                                ddlSite.SelectedValue = Request.QueryString["SId"].ToString();
                            bool _flag = false;
                            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
                            {
                                _flag = true;
                                txtDocNo.Text = voucherRecord.SaleDocNo;
                                btnSubmit.Style["display"] = "none";
                                btnUpdate.Style["display"] = "inline-block";
                            }
                            else
                            {
                                _flag = false;
                                btnSubmit.Style["display"] = "inline-block";
                                btnUpdate.Style["display"] = "none";
                            }


                            //End
                            if (!_flag)
                            {
                                gvbind();
                            }

                            BindUploadedEODfile();
                        }
                        else
                        {
                            Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                            if (Pk_SalesDocId > 0M)
                            {

                                BindSalesDocVoucherDetais();
                            }
                            sql = "";
                            sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODFuel] WHERE [SaleType]='Fuel' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                            if (DataReader != null) DataReader.Close();
                            DataReader = db.ExecuteReader(CommandType.Text, sql);
                            if (DataReader.Read())
                            {
                                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + DataReader["SiteId"].ToString().Trim() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                                if (DataReader["Status"].ToString().Trim() == "0" && DataReader["App1"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                                {
                                    txtApp1.ReadOnly = false;
                                    btnSubmit.Style["display"] = "none";
                                    btnApproved.Style["display"] = "inline-block";
                                    btnReturn.Style["display"] = "inline-block";
                                }
                                else if (DataReader["Status"].ToString().Trim() == "2" && DataReader["App2"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                                {
                                    txtApp2.ReadOnly = false;
                                    btnSubmit.Style["display"] = "none";
                                    btnApproved.Style["display"] = "inline-block";
                                    btnReturn.Style["display"] = "inline-block";
                                }
                                else if (DataReader["Status"].ToString().Trim() == "3" && DataReader["App3"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                                {
                                    txtApp3.ReadOnly = false;
                                    btnSubmit.Style["display"] = "none";
                                    btnApproved.Style["display"] = "inline-block";
                                    btnReturn.Style["display"] = "inline-block";
                                }
                                ViewState["_Status"] = DataReader["Status"].ToString().Trim();
                                txtDocNo.Text = Request.QueryString["VId"].ToString();
                                txtDate.Text = DataReader["DocDate"].ToString();
                                txtInit.Text = DataReader["InitiateComment"].ToString();
                                txtApp1.Text = DataReader["App1Comment"].ToString();
                                txtApp2.Text = DataReader["App2Comment"].ToString();
                                txtApp3.Text = DataReader["App3Comment"].ToString();
                                DataReader.Close();
                            }
                            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType]='Lotto' AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "' and SiteId='" + Session["SId"].ToString() + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                            if (srch != null)
                            {
                                gvUpload.DataSource = srch;
                                gvUpload.DataBind();
                                srch.Dispose(); srch.Clear(); srch = null;
                            }
                        }
                    }
                    else
                    {
                        Response.Redirect("../default.aspx");
                    }
                    txtLottoReport.TabIndex = ++currentTabIndex;
                    txtLottoReportPayout.TabIndex = ++currentTabIndex;
                    txtBackOffice.TabIndex = ++currentTabIndex;
                    txtBackOfficePayout.TabIndex = ++currentTabIndex;
                } // Is Post Back Ends.
                DisableEnable();
            }
            catch
            { Response.Redirect("../default.aspx"); }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        #endregion

        private void GetCashPayoutFromTill(DateTime dt)
        {
            decimal amount = new SalesDocProvider().GetLottoPayoutFromTill(dt, Session["SId"].ToString());

            //txtBackOfficePayout.Text = amount.ToString("0.00");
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
                string siteId = "";
                if (Session["SId"] != null)
                {
                    siteId = Session["SId"].ToString();
                }
                if (Request.QueryString["SId"] != null)// for view only
                {
                    siteId = Request.QueryString["SId"];
                    btnSubmit.Visible = false;
                    btnUpdate.Visible = false;
                }
                var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.Lotto, siteId);
                Pk_SalesDocId = voucherRecord.SalesDocId;
                _SiteId = voucherRecord.SiteId;
                ddlSite.SelectedValue = _SiteId;
                List<string> lstBrandName = voucherRecord.SalesDocVoucherItemList.Where(cc => !string.IsNullOrEmpty(cc.Brand)).Select(cc => cc.Brand).ToList();
                lstBrandName.Insert(0, "--Select--");
                BindBrandDropdown(lstBrandName);
                var data = voucherRecord.SalesDocVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                        && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).OrderByDescending(cc => cc.DisplayOrder).ToList();
                gvTLotto.DataSource = data;
                gvTLotto.DataBind();
                Pk_SalesDocId = voucherRecord.SalesDocId;
                TextBox txtFStockInhand = (TextBox)gvTLotto.FooterRow.FindControl("lblFStockInhand");
                TextBox txtFBalanceStock = (TextBox)gvTLotto.FooterRow.FindControl("lblFBalanceStock");
                txtFStockInhand.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.StockInHand).ToString();
                txtFBalanceStock.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                txtApp1.Text = voucherRecord.App1Comment;
                DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
                if (voucherRecord.SalesDocVoucherItemList.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvTLotto.FooterRow.FindControl("lblFValueSold");
                    TextBox lblFSoldAmt = (TextBox)gvTLotto.FooterRow.FindControl("lblFSoldAmt");
                    foreach (GridViewRow rw in gvTLotto.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                        lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                        if (Session["mRoleID"].ToString() != "8")
                        {
                            if (dtCon.Rows[0][0].ToString() != "0")
                            {
                                ((TextBox)rw.FindControl("txtStockInhand")).Enabled = false;
                                ((TextBox)rw.FindControl("txtValueSold")).Enabled = false;
                                txtLottoReport.Enabled = false;
                                txtLottoReportPayout.Enabled = false;
                                txtBackOffice.Enabled = false;
                                txtBackOfficePayout.Enabled = false;
                                txtCancelled.Enabled = false;
                                txtCancelledPayout.Enabled = false;
                            }
                        }
                    }

                }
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
                    //TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                    //txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                    lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                }
            }
            if (_RoleId == "1")
            {
                if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
                {
                    _flag = true;
                    txtDocNo.Text = voucherRecord.SaleDocNo;
                    btnSubmit.Style["display"] = "none";
                    btnUpdate.Style["display"] = "inline-block";
                }
                else
                {
                    _flag = false;
                    btnSubmit.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "none";
                }
            }

            else if (_RoleId == "3")
            {
                btnApproved.Style["display"] = "inline-block";
                btnSubmit.Style["display"] = "none";
                btnUpdate.Style["display"] = "none";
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
            btnSubmit.Enabled = false;
            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;
            if (txtApp1.Text.Trim() == "")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please Enter Comment...!');", true);
                return;
            }

            sql = "";
            sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Lotto Sale' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
            salesDocVoucherModel.App1Comment = txtApp1.Text.Trim();

            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                decimal onlineLottoSold = 0M, onlineLottoPayout = 0M, backOfficeSold = 0M,
                backOfficePayout = 0M, cancelledSold = 0M, cancelledPayout = 0M, totalSold = 0M, totalPayout = 0M,
                shiftDiffSold = 0M, shiftDiffPayout = 0M, OnlineLottoSaleID = 0M, TotalLottoSold = 0M, ScratchWinQty = 0M;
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
                decimal.TryParse(HfOnlineLottoSaleID.Value, out OnlineLottoSaleID);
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
                //sql = "";
                //sql = "INSERT INTO tbl_EODMilk([SaleDocId],[SaleDocDate],[SaleType],[InitiateBy],[InitiateDate],[InitiateComment],[App1],[App2],[App3],[App4],[App5],[App1Comment],[CompId],[SiteId]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text.Trim() + "','Milk','" + Session["EId"].ToString() + "','" + DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss") + "','','" + arr[0].ToString() + "','" + arr[1].ToString() + "','" + arr[2].ToString() + "','" + arr[3].ToString() + "','" + arr[4].ToString() + "','" + txtApp1.Text.Trim().Replace("'", "''") + "','" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "')";
                //cmd = new SqlCommand(sql, contran);
                //cmd.Transaction = tran;
                //cmd.ExecuteNonQuery();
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
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");


                    //TextBox txtRedn = (TextBox)rw.FindControl("txtRedn");
                    //TextBox txtRefunds = (TextBox)rw.FindControl("txtRefunds");
                    if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                    if (lblSoldAmt.Text.Trim() == "") lblSoldAmt.Text = "0";
                    if (lblNetSale.Text.Trim() == "") lblNetSale.Text = "0";
                    if (txtValueSold.Text.Trim() == "") txtValueSold.Text = "0";
                    //if (txtRedn.Text.Trim() == "") txtRedn.Text = "0";
                    //if (txtRefunds.Text.Trim() == "") txtRefunds.Text = "0";
                    //sql = "";
                    //sql = "INSERT INTO tbl_EODMilkdetail([SaleDocId],[SaleDocDate],[SaleType],[SaleItem],[AvgPrice],[PackSize],[SoldQty],[ItemRedn],[Refund],[NetSale],[CompId],[SiteId]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text.Trim() + "','Milk','" + lblItem.Text.Replace("'", "''") + "','" + lblSellPrice.Text + "','" + lblPackSize.Text + "','" + txtSoldQty.Text + "','" + txtRedn.Text.Trim() + "','" + txtRefunds.Text.Trim() + "','" + lblNetSale.Text + "','" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "')";
                    //cmd = new SqlCommand(sql, contran);
                    //cmd.Transaction = tran;
                    //cmd.ExecuteNonQuery();

                    decimal soldAmount = 0, soldQty = 0, salePrice = 0;
                    decimal.TryParse(lblSellPrice.Text, out salePrice);
                    decimal.TryParse(txtValueSold.Text, out soldQty);
                    soldAmount = soldQty * salePrice;
                    //if (soldQty > 0)
                    //{
                    //decimal unitPirce = soldAmount / soldQty;
                    salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new SalesDocVoucherDetailModel
                    {

                        Pk_ItemId = pk_ItemId,
                        //   UnitPrice = unitPirce,
                        Quantity = soldQty,
                        //  NetAmount = soldAmount
                    });
                    //}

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
                //if (_RoleId == "1")
                //    salesDocVoucherModel.Status = 1;
                salesDocVoucherModel.Status = 0;
                /**************************** Saving To New Sales Doc Table ****************************************/
                /*****************************************************************************************************/
                salesDocVoucherModel.StrSaleDocDate = txtDate.Text;
                salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
                if (!string.IsNullOrEmpty(txtInit.Text))
                    salesDocVoucherModel.InitiateComment = txtInit.Text.Trim();
                salesDocVoucherModel.App1 = arr[0].ToString();
                if (!string.IsNullOrEmpty(txtApp1.Text))
                    salesDocVoucherModel.App1Comment = txtApp1.Text.Trim();
                salesDocVoucherModel.App2 = arr[1].ToString();
                if (!string.IsNullOrEmpty(txtApp2.Text))
                    salesDocVoucherModel.App2Comment = txtApp2.Text.Trim();
                salesDocVoucherModel.App3 = arr[2].ToString();
                if (!string.IsNullOrEmpty(txtApp3.Text))
                    salesDocVoucherModel.App3Comment = txtApp3.Text.Trim();
                salesDocVoucherModel.OnlineLottoSaleId = OnlineLottoSaleID;
                salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount);
                int screenMsgCode = new SalesDocProvider().SaveDocVoucher(salesDocVoucherModel, ItemCategoryEnum.Lotto);
                //ClearScreen();

                BindEODfile();
                //var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Lotto);
                //gvTLotto.DataSource = voucherRecord.SalesDocVoucherItemList.ToList();
                //gvTLotto.DataBind();
                //BindSalesDocVoucherDetais();
                //lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
                tran.Commit(); contran.Close();
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record saved successfully');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "/EOD/Lotto.aspx';", true);
                return;
            }
            catch
            {
                tran.Rollback();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Oops, something went worng');", true);
                return;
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
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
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
                srch.Dispose(); srch.Clear(); srch = null;
            }

        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            try
            {
                //int screenMsgCode = new SalesDocProvider().PostSaleDocVoucher(Pk_SalesDocId, ItemCategoryEnum.Lotto);
                //lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
            }
            catch
            {
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        protected void btnReturn_Click(object sender, EventArgs e)
        {
            if (ViewState["_Status"].ToString() == "2")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODMilk] SET [Status]='12',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODMilk] SET [Status]='13',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "4")
            {
                // Query.ShowResult.DMLanguage("UPDATE [tbl_EOD] SET [Status]='5',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
            }
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDate.Text))
            {
                sql = "";
                //sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[AvgPrice] [SellPrice],[PackSize] [ServiceMehod],[SoldQty],[SoldAmt],[ItemRedn],[Refund],[NetSale] FROM [tbl_EODMilkdetail] WHERE [SaleType]='Milk' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                sql = "SELECT a.[SaleDocId],a.[SaleDocDate],a.[SaleType],b.[SaleItem] [Item],b.[AvgPrice],b.[PackSize],b.[SoldQty],b.[SoldAmt],b.[ItemRedn],b.[Refund],b.[NetSale] FROM [tbl_EODMilk] a INNER JOIN [tbl_EODMilkdetail] b ON a.[SaleDocId]=b.[SaleDocId] WHERE a.[SaleDocDate]='" + txtDate.Text + "' AND a.[InitiateBy]='" + Session["EId"].ToString() + "' AND a.SiteId='" + Session["SId"].ToString() + "' AND a.Status IS NULL";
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
                        btnSubmit.Style["display"] = "none";
                        btnUpdate.Style["display"] = "inline-block";
                    }
                    else
                    {
                        gvbind();
                        btnSubmit.Style["display"] = "inline-block";
                        btnUpdate.Style["display"] = "none";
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
        protected void txtTotalLotto_TextChanged(object sender, EventArgs e)
        {
            CalculationOnlineLotto();
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtDocNo.Text.Trim() != "" && txtDate.Text.Trim() != "")
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    foreach (GridViewRow rw in gvTLotto.Rows)
                    {
                        Label lblItem = (Label)rw.FindControl("lblItem");//item
                        //Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        //TextBox lblValueSold = (TextBox)rw.FindControl("txtValueSold");//totamt
                        //Label lblSoldAmt = (Label)rw.FindControl("lblSoldAmt");
                        //Label lblNetSale = (Label)rw.FindControl("lblNetSale");
                        TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");//qty
                        //TextBox txtRedn = (TextBox)rw.FindControl("txtRedn");
                        //TextBox txtRefunds = (TextBox)rw.FindControl("txtRefunds");
                        //if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        //if (lblValueSold.Text.Trim() == "") lblValueSold.Text = "0";
                        if (txtSoldQty.Text.Trim() == "") txtSoldQty.Text = "0";

                        //if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";

                        sql = "";
                        sql = "UPDATE [tbl_EODMilkdetail] SET [SoldQty]='" + txtSoldQty.Text + "' WHERE [SaleDocId]='" + txtDocNo.Text + "' AND [SaleItem]='" + lblItem.Text + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' ";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    tran.Commit();
                    contran.Close();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Successfully Updated');", true);
                    return;
                }
                catch
                {
                    tran.Rollback();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Error In Updating...!');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please Enter Date and Sales Doc No...!');", true);
                return;
            }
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
    }
}