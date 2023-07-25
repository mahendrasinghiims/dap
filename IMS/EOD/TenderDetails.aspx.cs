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
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class TenderDetails : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static ArrayList arr = new ArrayList();
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _SiteId = string.Empty;
        string salesDocDate = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] == null)
                    {
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString();
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        BindMerchandisandFuelSaleAmount();
                        BindEODfile();
                        string str = "T" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);
                        if (!string.IsNullOrEmpty(txtDate.Text))
                            ViewState["_tenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text, Session["SId"].ToString());
                        decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderId);

                        if (tenderId > 0M)
                            GetTenderDetails();
                        GetSalesData();
                        sql = "";
                        sql = "EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
                        DataSet dtCon = db.ExecuteDataSet(CommandType.Text, sql);

                        //DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");

                        if (dtCon.Tables[0].Rows[0][0].ToString() != "0")
                        {
                            btnSubmit.Visible = false;

                        }

                    }
                    else
                    {
                        //Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        //if (Pk_SalesDocId > 0M)
                        //{
                        //    BindSalesDocVoucherDetais();
                        //}
                    }
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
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
        void GetSalesData()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetSalesData] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {

                txtMilkSale.Text = ds.Tables[0].Rows[0]["Milk"].ToString();
                txtTobaccoSale.Text = ds.Tables[0].Rows[0]["Tobacco"].ToString();
                txtWWF.Text = ds.Tables[0].Rows[0]["WWF"].ToString();
                txtScratchandWin.Text = ds.Tables[0].Rows[0]["ScratchWinQty"].ToString();
                txtOnlineLottoSale.Text = ds.Tables[0].Rows[0]["TotalSold"].ToString();
                txtCigaretteSales.Text = ds.Tables[0].Rows[0]["ECigarette"].ToString();
                txtPhoneCardSale.Text = ds.Tables[0].Rows[0]["PhoneCard"].ToString();
                txtActivationFee.Text = ds.Tables[0].Rows[0]["ActivationFee"].ToString();
                //txtCarWash.Text= ds.Tables[0].Rows[0]["CarWash"].ToString();
            }
        }

        public void BindEODfile()
        {
            string saleType = "Sale";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        public void BindMerchandisandFuelSaleAmount()
        {
            salesDocDate = txtDate.Text.ToString();
            ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate, Session["SId"].ToString());
            if (model != null)
            {
                txtMerchandise.Text = model.MerchandiseAmount.ToString("0.00");
                txtFuel.Text = model.FuelSaleAmount.ToString("0.00");
                txtCStoreSale.Text = model.MerchandiseAmount.ToString("0.00");
                hdnTenderId.Value = model.ConsolidateFileId.ToString();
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

                int msgCode = 0;
                decimal cStoreSale = 0M, tobaccoSale = 0M, onlineLottoSale = 0M, scratchandwin = 0M, milkSale = 0M, wwfSale = 0M,
                    phoneCardSale = 0M, giftCardSale = 0M, activationFee = 0M, otherSale = 0M, totalofAllCategories = 0M, differenceOfCategories = 0M,
                    merchandiseSale = 0M, fuelSale = 0M, tax = 0M, containerDeposits = 0M, discounts = 0M, totalofSalesandTax = 0M, airmileCash = 0M,
                    airmileCollector = 0M, debit = 0M, credit = 0M, lotteryWinner = 0M, uberEats = 0M, cash = 0M, payouts = 0M, safeDrop = 0M, totalOfTender = 0M,
                    shortage = 0M, giftCardActivation = 0M, CigaretteSales = 0M,CarWash=0M;
                decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderDetailId);
                decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
                decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
                decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
                decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
                decimal.TryParse(txtMilkSale.Text, out milkSale);
                decimal.TryParse(txtWWF.Text, out wwfSale);
                decimal.TryParse(txtPhoneCardSale.Text, out phoneCardSale);
                decimal.TryParse(txtGiftCardSale.Text, out giftCardSale);
                decimal.TryParse(txtActivationFee.Text, out activationFee);
                decimal.TryParse(TextOtherSale.Text, out otherSale);
                decimal.TryParse(txtTotAllCat.Text, out totalofAllCategories);
                decimal.TryParse(txtDifference.Text, out differenceOfCategories);
                decimal.TryParse(txtMerchandise.Text, out merchandiseSale);
                decimal.TryParse(txtFuel.Text, out fuelSale);
                decimal.TryParse(txtTax.Text, out tax);
                decimal.TryParse(txtContainerDep.Text, out containerDeposits);
                decimal.TryParse(txtDiscount.Text, out discounts);
                decimal.TryParse(txtSalesTaxTotal.Text, out totalofSalesandTax);
                decimal.TryParse(txtAirmileCash.Text, out airmileCash);
                decimal.TryParse(txtAirMilesCollector.Text, out airmileCollector);
                decimal.TryParse(txtDebit.Text, out debit);
                decimal.TryParse(txtCredit.Text, out credit);
                decimal.TryParse(txtLottoWinner.Text, out lotteryWinner);
                decimal.TryParse(txtUberEats.Text, out uberEats);
                decimal.TryParse(txtCash.Text, out cash);
                decimal.TryParse(txtPayout.Text, out payouts);
                decimal.TryParse(txtSafeDrop.Text, out safeDrop);
                decimal.TryParse(txttotalTender.Text, out totalOfTender);
                decimal.TryParse(txtOverShort.Text, out shortage);
                decimal.TryParse(txtGiftCardActivation.Text, out giftCardActivation);
                decimal.TryParse(txtCigaretteSales.Text, out CigaretteSales);
                decimal.TryParse(txtCarWash.Text,out CarWash);
                if (totalofSalesandTax > 0M && totalOfTender > 0M)
                {
                    TenderDetailModel tenderDetailModel = new TenderDetailModel();
                    tenderDetailModel.TenderId = tenderDetailId;
                    tenderDetailModel.CStoreSale = cStoreSale;
                    tenderDetailModel.TobaccoSale = tobaccoSale;
                    tenderDetailModel.OnlineLottoSale = onlineLottoSale;
                    tenderDetailModel.ScratchandWin = scratchandwin;
                    tenderDetailModel.MilkSale = milkSale;
                    tenderDetailModel.WWFSale = wwfSale;
                    tenderDetailModel.PhoneCardSale = phoneCardSale;
                    tenderDetailModel.GiftCardSale = giftCardSale;
                    tenderDetailModel.ActivationFee = activationFee;
                    tenderDetailModel.OtherSale = otherSale;
                    tenderDetailModel.TotalOfCategoriesSale = totalofAllCategories;
                    tenderDetailModel.DifferenceOfCategory = differenceOfCategories;
                    tenderDetailModel.MerchandiseSale = merchandiseSale;
                    tenderDetailModel.FuelSale = fuelSale;
                    tenderDetailModel.Tax = tax;
                    tenderDetailModel.ContainerDeposit = containerDeposits;
                    tenderDetailModel.Discount = discounts;
                    tenderDetailModel.GiftCardActivationFee = giftCardActivation;
                    tenderDetailModel.TotalOfSaleandTax = totalofSalesandTax;
                    tenderDetailModel.AirmileCash = airmileCash;
                    tenderDetailModel.AirmileCollector = airmileCollector;
                    tenderDetailModel.Debit = debit;
                    tenderDetailModel.Credit = credit;
                    tenderDetailModel.LotteryWinner = lotteryWinner;
                    tenderDetailModel.UberEats = uberEats;
                    tenderDetailModel.Cash = cash;
                    tenderDetailModel.Payout = payouts;
                    tenderDetailModel.SafeDrop = safeDrop;
                    tenderDetailModel.Shortage = shortage;
                    tenderDetailModel.TotalOfTender = totalOfTender;
                    tenderDetailModel.DEOComment = txtInit.Text.Trim();
                    tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                    tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                    tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                    tenderDetailModel.InitiateBy = Session["EId"].ToString();
                    tenderDetailModel.SiteCode = Session["SId"].ToString();
                    tenderDetailModel.App1 = arr[0].ToString();
                    tenderDetailModel.App2 = arr[1].ToString();
                    tenderDetailModel.App3 = arr[2].ToString();
                    tenderDetailModel.Status = 0;
                    tenderDetailModel.CigaretteSales = CigaretteSales;
                    tenderDetailModel.CarWash = CarWash;
                    msgCode = new TenderProvider().SaveUpdateTenderDetail(tenderDetailModel);
                    string msg = ScreenMessage.GetScreenMessage(msgCode);
                    sql = "";
                    sql = "EXEC usp_UpdateConsolidate '" + txtMerchandise.Text + "','" + txtFuel.Text + "','" + hdnTenderId.Value + "'";
                    int row = db.ExecuteNonQuery(sql);
                    //Response.Write(msg);
                    //ScriptManager.RegisterStart=upScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                    //ClearScreen();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "/EOD/TenderDetails.aspx';", true);
                }
                else
                {
                    msgCode = (int)ScreenMessageEnum.FieldsCannotBeLeftBlank;
                    lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        void ClearScreen()
        {
            txtDocNo.Text = txtDate.Text = txtCStoreSale.Text = txtTobaccoSale.Text = txtOnlineLottoSale.Text =
                txtScratchandWin.Text = txtMilkSale.Text = txtWWF.Text = txtPhoneCardSale.Text = txtGiftCardSale.Text =
            txtActivationFee.Text = TextOtherSale.Text = txtTotAllCat.Text = txtDifference.Text = txtMerchandise.Text =
            txtFuel.Text = txtTax.Text = txtContainerDep.Text = txtDiscount.Text = txtSalesTaxTotal.Text = txtAirmileCash.Text =
            txtAirMilesCollector.Text = txtDebit.Text = txtCredit.Text = txtLottoWinner.Text = txtUberEats.Text =
            txtCash.Text = txtPayout.Text = txtSafeDrop.Text = txttotalTender.Text = txtOverShort.Text = txtCigaretteSales.Text =txtCarWash.Text= string.Empty;
        }
        void GetTenderDetails()
        {
            decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderDetailId);
            TenderDetailModel model = new TenderProvider().GetTenderDetailById(tenderDetailId, Session["SId"].ToString());
            txtDocNo.Text = model.TenderDocNo;
            txtDate.Text = model.StrSessionDate;
            txtCStoreSale.Text = model.MerchandiseSale.ToString();
            //txtCStoreSale.Text = model.CStoreSale.ToString();
            txtTobaccoSale.Text = model.TobaccoSale.ToString();
            txtOnlineLottoSale.Text = model.OnlineLottoSale.ToString();
            txtScratchandWin.Text = model.ScratchandWin.ToString();
            txtMilkSale.Text = model.MilkSale.ToString();
            txtWWF.Text = model.WWFSale.ToString();
            txtPhoneCardSale.Text = model.PhoneCardSale.ToString();
            txtGiftCardSale.Text = model.GiftCardSale.ToString();
            txtActivationFee.Text = "0.00";//model.ActivationFee.ToString();
            TextOtherSale.Text = (Convert.ToDecimal(model.MerchandiseSale) - (Convert.ToDecimal(model.TobaccoSale) + Convert.ToDecimal(model.OnlineLottoSale) + Convert.ToDecimal(model.ScratchandWin) + Convert.ToDecimal(model.MilkSale) + Convert.ToDecimal(model.WWFSale) + Convert.ToDecimal(model.PhoneCardSale) + Convert.ToDecimal(txtActivationFee.Text) + Convert.ToDecimal(model.CigaretteSales))).ToString();
            model.TotalOfCategoriesSale = model.TotalOfCategoriesSale + Convert.ToDecimal(TextOtherSale.Text);
            //lblAmount.Text = model.TotalOfCategoriesSale.ToString("0.00");
            //txtTotAllCat.Text = model.TotalOfCategoriesSale.ToString("0.00");
            txtDifference.Text = model.DifferenceOfCategory.ToString();
            txtMerchandise.Text = model.MerchandiseSale.ToString();
            txtFuel.Text = model.FuelSale.ToString();
            txtTax.Text = model.Tax.ToString();
            txtContainerDep.Text = model.ContainerDeposit.ToString();
            txtDiscount.Text = model.Discount.ToString();
            txtSalesTaxTotal.Text = model.TotalOfSaleandTax.ToString();
            txtAirmileCash.Text = model.AirmileCash.ToString();
            txtAirMilesCollector.Text = model.AirmileCollector.ToString();
            txtDebit.Text = model.Debit.ToString();
            txtCredit.Text = model.Credit.ToString();
            txtLottoWinner.Text = model.LotteryWinner.ToString();
            txtUberEats.Text = model.UberEats.ToString();
            txtCash.Text = model.Cash.ToString();
            txtPayout.Text = model.Payout.ToString();
            txtSafeDrop.Text = model.SafeDrop.ToString();
            txttotalTender.Text = model.TotalOfTender.ToString();
            txtOverShort.Text = model.Shortage.ToString();
            txtGiftCardActivation.Text = model.ActivationFee.ToString();
            txtInit.Text = model.DEOComment;
            txtCigaretteSales.Text = model.CigaretteSales.ToString();
            txtCarWash.Text = model.CarWash.ToString();
        }
    }
}