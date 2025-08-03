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

namespace IMS.Audit
{
    public partial class AuditTenderDetails : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static ArrayList arr = new ArrayList();
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _SiteId = string.Empty;
        string salesDocDate = "";
        decimal cStoreSale = 0M, cigarettes = 0M, btlDepositSkipDish = 0M, skipDishes = 0M, phoneCardSaleAndActFees = 0M, GiftCardSale = 0M, tobaccoSale = 0M, onlineLottoSale = 0M, scratchandwin = 0M, milkSale = 0M, wwfSale = 0M,
                     giftCardSale = 0M, otherSale = 0M, giftCardGiftCertificates = 0M, totalPOS = 0M, coupons = 0M, totalFuelSale = 0M, totalFuelVolume = 0M, totalFuelVolumePDI = 0M, totalNonCash = 0M,
                     giftCardPDI = 0M, rentableSalesGMRent = 0M, cigaretteGMRent = 0M, totalGST = 0M, fuelCommission = 0M, settlement = 0M, eFTNotification = 0M, otherCharges = 0M, otherCredits = 0M,
                     skpiCstoreGSTRefund = 0M, gSTFuelCommission = 0M, totalFuelSalePDI = 0M, diffPOS = 0M, totalDailyRent = 0M, totalDailyCharges = 0M, totalDailyCredits = 0M, totalSettlements = 0M, diffEFTNotification = 0M, diffSettlements = 0M, TotalCStoreSale = 0M;

        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] != null)
                    {

                        ViewState["_tenderDetailId"] = Request.QueryString["vid"];
                        txtDate.Text = Request.QueryString["Date"].ToString();                       
                        BindMerchandisandFuelSaleAmount();                        
                        string str = "T" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);                        
                    }                    
                    //GetSalesData();
                    GetTenderDetails();
                    filltenderFor();
                    FillConversation();
                    fillForwardTo();
                    BindEODfile();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        void GetSalesData()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetSalesData] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {

                txtCigarettes.Text = ds.Tables[0].Rows[0]["ECigarette"].ToString();
                txtTobaccoSale.Text = ds.Tables[0].Rows[0]["Tobacco"].ToString();
                txtOnlineLottoSale.Text = ds.Tables[0].Rows[0]["TotalSold"].ToString();
                txtScratchandWin.Text = ds.Tables[0].Rows[0]["ScratchWinQty"].ToString();
                txtPhoneCardSaleAndActFees.Text = ds.Tables[0].Rows[0]["PhoneCard"].ToString();
            }
        }
        public void BindMerchandisandFuelSaleAmount()
        {
            salesDocDate = txtDate.Text.ToString();
            ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate, Session["SId"].ToString());
            if (model != null)
            {
                txtCStoreSale.Text = model.MerchandiseAmount.ToString("0.00");
                //txtFuel.Text = model.FuelSaleAmount.ToString("0.00");
                //txtCStoreSale.Text = model.MerchandiseAmount.ToString("0.00");
                //hdnTenderId.Value = model.ConsolidateFileId.ToString();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Tender' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
                if (!string.IsNullOrEmpty(txtDate.Text))
                    ViewState["_parkTenderDetailId"] = new TenderProvider().GetTenderIdByDate(Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
                decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
                int msgCode = 0;
                decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
                decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
                decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
                decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
                decimal.TryParse(txtBtlDepositSkipDish.Text, out btlDepositSkipDish);
                decimal.TryParse(txtCigarettes.Text, out cigarettes);
                decimal.TryParse(txtSkipDishes.Text, out skipDishes);
                decimal.TryParse(txtPhoneCardSaleAndActFees.Text, out phoneCardSaleAndActFees);
                decimal.TryParse(txtGiftCard.Text, out GiftCardSale);
                decimal.TryParse(txtGSTCollected.Text, out giftCardSale);
                decimal.TryParse(txtActivationFee.Text, out TotalCStoreSale);
                decimal.TryParse(txtPSTCollected.Text, out otherSale);

                TenderDetailModel tenderDetailModel = new TenderDetailModel();
                tenderDetailModel.TenderId = tenderId;
                tenderDetailModel.CStoreSale = cStoreSale;
                tenderDetailModel.CigaretteSales = cigarettes;
                tenderDetailModel.TobaccoSale = tobaccoSale;
                tenderDetailModel.OnlineLottoSale = onlineLottoSale;
                tenderDetailModel.ScratchandWin = scratchandwin;
                tenderDetailModel.BottleDepositSkipSale = btlDepositSkipDish;
                tenderDetailModel.SkipDishesSale = skipDishes;
                tenderDetailModel.TotalOnlineSale = Convert.ToDecimal(txtTotalonlineSale.Text);
                tenderDetailModel.PhoneCardActivationFeesSale = phoneCardSaleAndActFees + GiftCardSale;
                tenderDetailModel.MiscChargesDep = Convert.ToDecimal(txtMiscChargesandDep.Text);
                tenderDetailModel.TotalCStoreSale = TotalCStoreSale;
                tenderDetailModel.DEOComment = txtInit.Text.Trim();
                tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                tenderDetailModel.InitiateBy = Session["EId"].ToString();
                tenderDetailModel.SiteCode = Session["SId"].ToString();
                tenderDetailModel.DEOComment = txtInit.Text;
                tenderDetailModel.InitiateBy = "";
                tenderDetailModel.InitiateDate = DateTime.Now;
                tenderDetailModel.ApprovedDate = DateTime.Now;
                tenderDetailModel.GSTCollected = Convert.ToDecimal(txtGSTCollected.Text);
                tenderDetailModel.PSTCollected = Convert.ToDecimal(txtPSTCollected.Text);
                tenderDetailModel.PDIvsCStoreSale = Convert.ToDecimal(txtDiffPDIvsCStoreSale.Text);
                tenderDetailModel.TotalNonCash = Convert.ToDecimal(txtTotalNonCash.Text);
                tenderDetailModel.MilkSale = Convert.ToDecimal(txtMilkSale.Text);
                tenderDetailModel.WWFSale = Convert.ToDecimal(txtWWFSale.Text);
                tenderDetailModel.OtherSale = Convert.ToDecimal(txtOthersale.Text);
                msgCode = new TenderProvider().SaveUpdateTenderDetail(tenderDetailModel);
                string msg = ScreenMessage.GetScreenMessage(msgCode);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Tender Details saved successfully.');", true);
                Response.Redirect("~/Audit/AuditTenderDetails.aspx?vid=" + Request.QueryString["vid"] + "&Date=" + txtDate.Text + "&Siteid=" + Request.QueryString["Siteid"] + "");

            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }

        void GetTenderDetails()
        {
            ViewState["_parkTenderDetailId"] = new TenderProvider().GetTenderIdByDate(Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailModel model = new TenderProvider().GetTenderDetailById(tenderId, Session["SId"].ToString());
            if (model != null)
            {
                txtDate.Text = model.StrSessionDate;
                txtCStoreSale.Text = model.CStoreSale.ToString();
                //txtCigarettes.Text = model.CigaretteSale.ToString();
                txtTobaccoSale.Text = model.TobaccoSale.ToString();
                txtOnlineLottoSale.Text = model.OnlineLottoSale.ToString();
                txtScratchandWin.Text = model.ScratchandWin.ToString();
                txtBtlDepositSkipDish.Text = model.BottleDepositSkipSale.ToString();
                txtSkipDishes.Text = model.SkipDishesSale.ToString();
                txtPhoneCardSaleAndActFees.Text = model.PhoneCardActivationFeesSale.ToString();
                txtGSTCollected.Text = model.GSTCollected.ToString();
                txtCigarettes.Text = model.CigaretteSales.ToString();
                txtPSTCollected.Text = model.PSTCollected.ToString();
                txtMiscChargesandDep.Text = model.MiscChargesDep.ToString();
                txtTotalonlineSale.Text = model.TotalOnlineSale.ToString();
                txtActivationFee.Text = model.TotalCStoreSale.ToString();
                txtTotalNonCash.Text = model.TotalNonCash.ToString();
                txtDiffPDIvsCStoreSale.Text = model.PDIvsCStoreSale.ToString();
                txtMilkSale.Text = model.MilkSale.ToString();
                txtWWFSale.Text = model.WWFSale.ToString();
                txtInit.Text = model.DEOComment;
                txtOthersale.Text = model.OtherSale.ToString();
                GetCurrentStatusOfTransaction(model.IsApproved);
            }
        }
        private void filltenderFor()
        {
            DataSet ds = new DataSet();
            var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.Lotto, Session["SId"].ToString());
            decimal Pk_SalesDocId = voucherRecord.SalesDocId;
            SalesDocVoucherModel model = new LottoryProvider().GetOnlineLottoDetails(Pk_SalesDocId);
            if (model != null)
            {
                decimal total = model.BackOfficeSold + model.BackOfficePayout + model.CancelledSold + model.CancelledPayout + model.OnlineLottoSold + model.OnlineLottoPayout + model.ShiftDiffSold + model.ShiftDiffPayout + model.TotalSold + model.TotalPayout + model.TotalLottoSold + model.ScratchWinQty + model.OnlineLottoSaleId;
                //decimal total1 = model.BackOfficeSold + model.BackOfficePayout + model.CancelledSold + model.CancelledPayout + model.OnlineLottoSold + model.OnlineLottoPayout + model.ShiftDiffSold + model.ShiftDiffPayout + model.TotalSold + model.TotalPayout + model.TotalLottoSold + model.ScratchWinQty + model.OnlineLottoSaleId;
                //txtTotalonlineSale.Text = total.ToString();
                txtScratchandWin.Text = model.ScratchWinQty.ToString();
                txtOnlineLottoSale.Text = model.TotalSold.ToString();
            }

            //    =-----------CstoreSale---------------
            sql = "";
            sql = "EXEC [dbo].[usp_GetCstoreSale] '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtCStoreSale.Text = ds.Tables[0].Rows[0]["Cstore"].ToString();
            }
            ds.Clear();
            //    =-----------CigrateSalefromTobacco---------------
            sql = "";
            sql = "EXEC [dbo].[usp_GetCigrateSalefromTobacco] '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtCigarettes.Text = ds.Tables[0].Rows[0]["SoldAmount"].ToString();
            }
            ds.Clear();
            //    =-----------usp_GetTobaccoSalefromTobacco---------------
            sql = "";
            sql = "EXEC [dbo].[usp_GetTobaccoSalefromTobacco] '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtTobaccoSale.Text = ds.Tables[0].Rows[0]["SoldAmount"].ToString();
            }
            ds.Clear();
            //    =-----------SkipUbarDoordashSale---------------
            sql = "";
            sql = "EXEC [dbo].[usp_GetSkipUbarDoordashSale] '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtSkipDishes.Text = ds.Tables[0].Rows[0]["total"].ToString();
            }
            ds.Clear();
            //    =-----------usp_GetPhoneCardGiftcardSale---------------
            sql = "";
            sql = "EXEC [dbo].[usp_GetPhoneCardGiftcardSale] '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtPhoneCardSaleAndActFees.Text = ds.Tables[0].Rows[0]["PhoneCard"].ToString();
                txtGiftCard.Text = ds.Tables[0].Rows[0]["GiftCard"].ToString();
            }
            //txtActivationFee.Text = (Convert.ToDecimal(txtCStoreSale.Text) - (Convert.ToDecimal(txtGiftCard.Text) - Convert.ToDecimal(txtMiscChargesandDep.Text))).ToString();
            ds.Clear();

            sql = "";
            sql = "EXEC [dbo].[usp_GetMilkSale] '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "',3";
            ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtMilkSale.Text = ds.Tables[0].Rows[0]["SoldAmount"].ToString();

            }
            ds.Clear();

            sql = "";
            sql = "EXEC [dbo].[usp_GetMilkSale] '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "',6";
            ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtWWFSale.Text = ds.Tables[0].Rows[0]["SoldAmount"].ToString();

            }
            ds.Clear();
            CalculateOtherSale();
        }

        public void BindEODfile()
        {
            string SurveyShift = "End Of Day Report";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(SurveyShift, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());


            string saleType = "Bulloach";
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> combinedResult = result1.Concat(result2).ToList();

            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        protected void txtTotalNonCash_TextChanged(object sender, EventArgs e)
        {
            txtDiffPDIvsCStoreSale.Text = (Convert.ToDecimal(txtActivationFee.Text) - Convert.ToDecimal(txtTotalNonCash.Text)).ToString();
            CalculateOtherSale();
        }

        protected void txtBtlDepositSkipDish_TextChanged(object sender, EventArgs e)
        {
            txtTotalonlineSale.Text = (Convert.ToDecimal(txtBtlDepositSkipDish.Text) + Convert.ToDecimal(txtSkipDishes.Text)).ToString();
            CalculateOtherSale();
        }

        protected void txtMiscChargesandDep_TextChanged(object sender, EventArgs e)
        {
            txtActivationFee.Text = (Convert.ToDecimal(txtCStoreSale.Text) - (Convert.ToDecimal(txtGiftCard.Text) + Convert.ToDecimal(txtMiscChargesandDep.Text))).ToString();
            CalculateOtherSale();
        }
        private void CalculateOtherSale()
        {
            txtOthersale.Text = (Convert.ToDecimal(txtCStoreSale.Text) - (Convert.ToDecimal(txtTobaccoSale.Text) + Convert.ToDecimal(txtCigarettes.Text) + Convert.ToDecimal(txtOnlineLottoSale.Text) + Convert.ToDecimal(txtScratchandWin.Text) + Convert.ToDecimal(txtTotalonlineSale.Text) + Convert.ToDecimal(txtPhoneCardSaleAndActFees.Text) + Convert.ToDecimal(txtGiftCard.Text) + Convert.ToDecimal(txtMiscChargesandDep.Text) + Convert.ToDecimal(txtGSTCollected.Text) + Convert.ToDecimal(txtPSTCollected.Text) + Convert.ToDecimal(txtMilkSale.Text) + Convert.ToDecimal(txtWWFSale.Text))).ToString();
        }
        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update TenderDetail set IsReturned=0,DEOComment='" + txtInit.Text + "', Status=4 where  TenderID=" + ViewState["_tenderDetailId"];
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ATD", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is forward  to next level.');", true);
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
                    sql = "update TenderDetail set IsReturned=0,App1Comments='" + txtInit.Text + "', Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderID=" + ViewState["_tenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetail set IsReturned=0,App2Comments='" + txtInit.Text + "', Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderID=" + ViewState["_tenderDetailId"];
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ATD", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is approved.');", true);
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
                    sql = "update TenderDetail set IsReturned=1,App1Comments='" + txtInit.Text.Trim() + "',Status=1 where  TenderID=" + ViewState["_tenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetail set IsReturned=1,App2Comments='" + txtInit.Text.Trim() + "',Status=1 where TenderID=" + ViewState["_tenderDetailId"];
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ATD", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is returned back to initiator.');", true);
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
        private void DisableControl()
        {
            txtDocNo.Enabled = false;
            txtDate.Enabled = false;
            txtCStoreSale.Enabled = false;
            txtTobaccoSale.Enabled = false;
            txtOnlineLottoSale.Enabled = false;
            txtScratchandWin.Enabled = false;           

        }       
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + ViewState["_tenderDetailId"] + ",'ATD'";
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
                if (IsApproved)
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
                    sql = "update TenderDetail set IsReturned=0,App1Comments='" + txtInit.Text + "', Status=2 where  TenderID=" + ViewState["_tenderDetailId"];
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ATD", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Details is forward to next level.');", true);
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
                sql = "EXEC [dbo].[usp_InsertConversation]  " + ViewState["_tenderDetailId"] + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ATD'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ATD' AND TransactionID=" + ViewState["_tenderDetailId"]; ;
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
    }
}