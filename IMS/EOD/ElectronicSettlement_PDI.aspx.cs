using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using Data_Access;

namespace IMS.EOD
{
    public partial class ElectronicSettlement_PDI : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db;
        String sql;
        IDataReader DataReader = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Request.QueryString["dt"] != null && Request.QueryString["sid"] != null)
                {
                    txtDate.Text = Request.QueryString["dt"];
                    Session["SId"] = Request.QueryString["sid"];
                    LoadExistingRecord();
                    btnSubmit.Visible = false;
                    BindEODfile();
                    FillFueldata();
                }
                else if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] == null)
                    {
                        string str = "T" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);
                        txtDate.Text = Session["DEODt"] != null ? Session["DEODt"].ToString() : DateTime.Now.ToString("dd-MMM-yyyy");
                    }
                    LoadExistingRecord();
                    if (Request.QueryString["tid"] != null)
                        GetTenderDetails(Convert.ToDecimal(Request.QueryString["tid"]));
                    BindEODfile();
                    FillFueldata();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }
        }

        private void LoadExistingRecord()
        {
            if (string.IsNullOrEmpty(txtDate.Text) || Session["SId"] == null)
                return;

            ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
            if (decimal.TryParse(ViewState["_parkTenderDetailId"]?.ToString(), out decimal tenderId) && tenderId > 0M)
                GetTenderDetails();
        }

        private void FillFueldata()
        {
            if (Session["SId"] == null || string.IsNullOrEmpty(txtDate.Text))
                return;

            sql = "EXEC [dbo].[usp_GetFuelSaleData] '" + Session["SId"].ToString() + "',1,'" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MMM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                txtFuelSale.Text = dt.Rows[0]["TotalAmt"].ToString();
                txtFuelVolumeLiters.Text = dt.Rows[0]["TotalQty"].ToString();
            }
        }

        public void BindEODfile()
        {
            if (Session["SId"] == null || string.IsNullOrEmpty(txtDate.Text))
                return;

            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate("Sale", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDate("Bulloach", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> resulteft = new SalesDocProvider().GetNFTEodFileLinksByDate("EFT", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result.Concat(result1).Concat(resulteft);
            dlImg.DataBind();
        }

        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal totalDailyCharges = SumChargeFields();
            decimal totalDailyCredits = SumCreditFields();

            txtTotalDailyRent.Text = ParseDecimal(txtFixedRent.Text).ToString("0.000");
            txtTotalDailyCharges.Text = totalDailyCharges.ToString("0.000");
            txtTotalDailyCredits.Text = totalDailyCredits.ToString("0.000");

            decimal diffPos = ParseDecimal(txtNonCashTenders.Text) - ParseDecimal(txtTotalPos.Text) - ParseDecimal(txtGiftCardSales.Text);
            txtDiffPOS.Text = diffPos.ToString("0.000");

            decimal settlements = totalDailyCharges - totalDailyCredits;
            txtSettlements.Text = settlements.ToString("0.000");
            txtDiffSettlements.Text = (settlements - ParseDecimal(txtTotalSettlement.Text)).ToString("0.000");
            txtDiffEFTNotification.Text = (ParseDecimal(txtEFTNotification.Text) - ParseDecimal(txtTotalSettlement.Text)).ToString("0.000");
        }

        private decimal SumChargeFields()
        {
            return ParseDecimal(txtPosFuelSale.Text)
                + ParseDecimal(txtFixedRent.Text)
                + ParseDecimal(txtGiftCardSales.Text)
                + ParseDecimal(txtSkipUberDoordashAdjustments.Text)
                + ParseDecimal(txtAdjustmentCharges.Text)
                + ParseDecimal(txtOtherCharges.Text)
                + ParseDecimal(txtTotalGstPaid.Text);
        }

        private decimal SumCreditFields()
        {
            return ParseDecimal(txtNonCashTenders.Text)
                + ParseDecimal(txtDailyFuelCommission.Text)
                + ParseDecimal(txtCplFuelCommission.Text)
                + ParseDecimal(txtPromoDrivenDiscounts.Text)
                + ParseDecimal(txtSkipCstoreSaleandGstRefund.Text)
                + ParseDecimal(txtUberCstoreSaleandGstRefund.Text)
                + ParseDecimal(txtDoordashCstoreSaleandGstRefund.Text)
                + ParseDecimal(txtAeroplanMerchReimbursement.Text)
                + ParseDecimal(txtAeroplanFuelReimbursement.Text)
                + ParseDecimal(txtJournieFuelReimbursement.Text)
                + ParseDecimal(txtJournieMerchReimbursement.Text)
                + ParseDecimal(txtAdjustmentCredits.Text)
                + ParseDecimal(txtOtherCredits.Text)
                + ParseDecimal(txtTotalGstCollected.Text);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                btnCalculate_Click(sender, e);

                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Tender' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                if (DataReader.Read())
                {
                    arr.Clear();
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
                    ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
                decimal.TryParse(ViewState["_parkTenderDetailId"]?.ToString(), out decimal tenderId);

                TenderDetailParkModel tenderDetailModel = BuildTenderDetailModel(tenderId);
                new TenderProvider().SaveUpdateParkTenderDetailNew(tenderDetailModel);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Electronic Settlement saved successfully.');", true);
            }
            catch (Exception ex)
            {
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }

        private TenderDetailParkModel BuildTenderDetailModel(decimal tenderId)
        {
            return new TenderDetailParkModel
            {
                ParkTenderID = tenderId,
                TenderDocNo = txtDocNo.Text.Trim(),
                StrSessionDate = txtDate.Text.Trim(),
                SaleDocDate = Convert.ToDateTime(txtDate.Text),
                SiteCode = Session["SId"].ToString(),
                Remark = txtInit.Text.Trim(),
                InitiateBy = Session["EId"]?.ToString() ?? string.Empty,
                IsApproved = false,
                IsReturned = false,

                FuelSale = ParseDecimal(txtFuelSale.Text),
                TotalPos = ParseDecimal(txtTotalPos.Text),
                FuelVolumeLiters = ParseDecimal(txtFuelVolumeLiters.Text),
                JournieFuelMerchReimbursement = ParseDecimal(txtJournieFuelMerchEod.Text),

                DifferencePOS = ParseDecimal(txtDiffPOS.Text),
                FixedRent = ParseDecimal(txtFixedRent.Text),
                TotalDailyRent = ParseDecimal(txtTotalDailyRent.Text),
                TotalDailyCharges = ParseDecimal(txtTotalDailyCharges.Text),
                TotalDailyCredits = ParseDecimal(txtTotalDailyCredits.Text),
                Settlements = ParseDecimal(txtSettlements.Text),
                DifferenceSettlements = ParseDecimal(txtDiffSettlements.Text),
                DiffEFTNotification = ParseDecimal(txtDiffEFTNotification.Text),
                EFTNotification = ParseDecimal(txtEFTNotification.Text),

                TotalFuelSalePDI = ParseDecimal(txtPosFuelSale.Text),
                GiftCardPDI = ParseDecimal(txtGiftCardSales.Text),
                SkipUberDoordashAdjustments = ParseDecimal(txtSkipUberDoordashAdjustments.Text),
                AdjustmentCharges = ParseDecimal(txtAdjustmentCharges.Text),
                OtherCharges = ParseDecimal(txtOtherCharges.Text),
                GrandTotalGSTPaid = ParseDecimal(txtTotalGstPaid.Text),

                TotalNonCash = ParseDecimal(txtNonCashTenders.Text),
                FuelCommission = ParseDecimal(txtDailyFuelCommission.Text),
                GstReceivedOnFuelCommission = ParseDecimal(txtCplFuelCommission.Text),
                PromoDrivenDiscounts = ParseDecimal(txtPromoDrivenDiscounts.Text),
                SkipCstoreSaleandGstRefund = ParseDecimal(txtSkipCstoreSaleandGstRefund.Text),
                UberCstoreSaleandGstRefund = ParseDecimal(txtUberCstoreSaleandGstRefund.Text),
                DoordashCstoreSaleandGstRefund = ParseDecimal(txtDoordashCstoreSaleandGstRefund.Text),
                AeroplanMerchReimbursement = ParseDecimal(txtAeroplanMerchReimbursement.Text),
                AeroplanFuelReimbursement = ParseDecimal(txtAeroplanFuelReimbursement.Text),
                JournieFuelReimbursement = ParseDecimal(txtJournieFuelReimbursement.Text),
                JournieMerchReimbursement = ParseDecimal(txtJournieMerchReimbursement.Text),
                AdjustmentCredits = ParseDecimal(txtAdjustmentCredits.Text),
                OtherCredits = ParseDecimal(txtOtherCredits.Text),
                TotalGstpaidonRentable = ParseDecimal(txtTotalGstCollected.Text),
                TotalSettlementfromPDI = ParseDecimal(txtTotalSettlement.Text)
            };
        }

        private void GetTenderDetails()
        {
            if (!decimal.TryParse(ViewState["_parkTenderDetailId"]?.ToString(), out decimal tenderId) || tenderId <= 0M)
                return;
            GetTenderDetails(tenderId);
        }

        private void GetTenderDetails(decimal tenderId)
        {
            TenderDetailParkModel model = new TenderProvider().GetParkTenderDetailByIdNew(tenderId);
            if (model == null)
                return;

            txtDate.Text = model.StrSessionDate;
            txtDocNo.Text = model.TenderDocNo;
            txtInit.Text = model.Remark;

            txtFuelSale.Text = model.FuelSale.ToString("0.000");
            txtTotalPos.Text = model.TotalPOS.ToString("0.000");
            txtFuelVolumeLiters.Text = model.TotalFuelVolumeLiters.ToString("0.000");
            txtJournieFuelMerchEod.Text = model.JournieFuelMerchReimbursement.ToString("0.000");

            txtDiffPOS.Text = model.DifferencePOS.ToString("0.000");
            txtTotalDailyRent.Text = model.TotalDailyRent.ToString("0.000");
            txtTotalDailyCharges.Text = model.TotalDailyCharges.ToString("0.000");
            txtTotalDailyCredits.Text = model.TotalDailyCredits.ToString("0.000");
            txtSettlements.Text = model.Settlements.ToString("0.000");
            txtDiffSettlements.Text = model.DifferenceSettlements.ToString("0.000");
            txtDiffEFTNotification.Text = model.DiffEFTNotification.ToString("0.000");
            txtEFTNotification.Text = model.EFTNotification.ToString("0.000");

            txtPosFuelSale.Text = model.TotalFuelSale.ToString("0.000");
            txtFixedRent.Text = model.FixedRent.ToString("0.000");
            txtGiftCardSales.Text = model.GiftCardSale.ToString("0.000");
            txtSkipUberDoordashAdjustments.Text = model.SkipUberDoordashAdjustments.ToString("0.000");
            txtAdjustmentCharges.Text = model.AdjustmentCharges.ToString("0.000");
            txtOtherCharges.Text = model.OtherCharges.ToString("0.000");
            txtTotalGstPaid.Text = model.GrandTotalGSTPaid.ToString("0.000");

            txtNonCashTenders.Text = model.TotalNonCashTransaction.ToString("0.000");
            txtDailyFuelCommission.Text = model.FuelCommission.ToString("0.000");
            txtCplFuelCommission.Text = model.GstReceivedOnFuelCommission.ToString("0.000");
            txtPromoDrivenDiscounts.Text = model.PromoDrivenDiscounts.ToString("0.000");
            txtSkipCstoreSaleandGstRefund.Text = model.SkipCstoreSaleandGstRefund.ToString("0.000");
            txtUberCstoreSaleandGstRefund.Text = model.UberCstoreSaleandGstRefund.ToString("0.000");
            txtDoordashCstoreSaleandGstRefund.Text = model.DoordashCstoreSaleandGstRefund.ToString("0.000");
            txtAeroplanMerchReimbursement.Text = model.AeroplanMerchReimbursement.ToString("0.000");
            txtAeroplanFuelReimbursement.Text = model.AeroplanFuelReimbursement.ToString("0.000");
            txtJournieFuelReimbursement.Text = model.JournieFuelReimbursement.ToString("0.000");
            txtJournieMerchReimbursement.Text = model.JournieMerchReimbursement.ToString("0.000");
            txtAdjustmentCredits.Text = model.AdjustmentCredits.ToString("0.000");
            txtOtherCredits.Text = model.OtherCredits.ToString("0.000");
            txtTotalGstCollected.Text = model.TotalGstPaidOnRentableSales.ToString("0.000");
            txtTotalSettlement.Text = model.TotalSettlementfromPDI.ToString("0.000");
        }

        private static decimal ParseDecimal(string value)
        {
            decimal.TryParse(value, out decimal result);
            return result;
        }
    }
}
