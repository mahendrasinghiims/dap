using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class SettlementVoucher : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        public List<SettlementVoucherDetailModel> _SettlementList
        {
            get
            {
                if (ViewState["MyViewStateINV"] == null)
                {
                    return new List<SettlementVoucherDetailModel>();
                }
                return ViewState["MyViewStateINV"] as List<SettlementVoucherDetailModel>;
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
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] == null)
                    {
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString(); //DateTime.Now.ToString("dd-MMM-yyyy");
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        btnSubmit.Style["display"] = "inline-block";
                        dvAppInit.Style["display"] = "inline-block";
                        txtInit.ReadOnly = false;
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        string str = "SA" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new SettlementVoucherProvider().GenerateDocNoBySiteId(str);
                        GetTenderDetails();
                        GetFuelSaleDetails();
                    }
                }
            }
        }
        public void TotalSettlement()
        {
            decimal dailyStoreRentIncGst = 0M, otherCharges = 0M, totalCrDr = 0M, actualCommission = 0M, totalSettlement = 0M,
                finalSettlement = 0M, diffCrDr = 0M, fairShare = 0M, foodOtherCr = 0M, actualSettlement = 0M, difference = 0M;
            //  DateTime date = DateTime.Now.Date;
            DateTime datetime = DateTime.MinValue;
            string date = string.Empty;
            if (!string.IsNullOrEmpty(txtDate.Text))
                date = txtDate.Text;
            datetime = Convert.ToDateTime(txtDate.Text);
            var firstDayOfMonth = new DateTime(datetime.Year, datetime.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            //List<SalesDocVoucherModel> result = new SettlementVoucherProvider().GetTenderVoucherDetails(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString());
            if (!string.IsNullOrEmpty(date))
            {
                decimal fuelSaleAmount = new SettlementVoucherProvider().FuelSaleAmount(datetime, Session["SId"].ToString());
                decimal.TryParse(txtSA1.Text, out dailyStoreRentIncGst);
                decimal.TryParse(txtOtherCharges.Text, out otherCharges);
                decimal.TryParse(txtCrDr.Text, out totalCrDr);
                decimal.TryParse(txtSA2.Text, out actualCommission);
                decimal.TryParse(txtDifferenceOfCrandDr.Text, out diffCrDr);
                decimal.TryParse(txtSA5.Text, out fairShare);
                decimal.TryParse(txtFoodorOtherCredits.Text, out foodOtherCr);
                decimal.TryParse(txtSA4.Text, out actualSettlement);
                totalSettlement = (fuelSaleAmount + dailyStoreRentIncGst + otherCharges) - (totalCrDr + actualCommission);
                finalSettlement = (totalSettlement - diffCrDr) - (fairShare + foodOtherCr);
                difference = finalSettlement - actualSettlement;
                txtTotSettlement.Text = totalSettlement.ToString("#.##");
                txtFinalSettlement.Text = finalSettlement.ToString("#.##");
                // txtDiffinSettlement.Text = difference.ToString("#.##");
            }
        }
        public void GetTenderDetails()
        {
            decimal creditAmount = 0M, debitAmount = 0M, airMilesAmount = 0M, creditdebitAmount = 0M, totalSettlement = 0M,
                differenceCrDr = 0M, cardReim = 0M;
            //  DateTime date = DateTime.Now.Date;
            DateTime datetime = DateTime.MinValue;
            string date = string.Empty;
            if (!string.IsNullOrEmpty(txtDate.Text))
                date = txtDate.Text;
            var firstDayOfMonth = new DateTime(datetime.Year, datetime.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            //List<SalesDocVoucherModel> result = new SettlementVoucherProvider().GetTenderVoucherDetails(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString());
            if (!string.IsNullOrEmpty(date))
            {
                TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
                if (result != null)
                {
                    decimal.TryParse(txtSA3.Text, out cardReim);
                    creditAmount = result.Credit;
                    debitAmount = result.Debit;
                    creditdebitAmount = creditAmount + debitAmount;
                    differenceCrDr = cardReim - creditdebitAmount;
                    totalSettlement = creditdebitAmount + airMilesAmount;
                    txtDebit.Text = debitAmount.ToString("#.##");
                    txtCredit.Text = creditAmount.ToString("#.##");
                    txtTotSettlement.Text = totalSettlement.ToString("#.##");
                    txtCrDr.Text = creditdebitAmount.ToString("#.##");
                    txtDifferenceOfCrandDr.Text = Math.Abs(differenceCrDr).ToString("#.##");
                }
            }
        }
        public void GetFuelSaleDetails()
        {
            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, gstRecOnFuelComm = 0M, totalFuelCommission = 0M, differenceComm = 0M, actualComm = 0M,
                commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M;
            //  DateTime date = DateTime.Now.Date;
            DateTime datetime = DateTime.MinValue;
            string date = string.Empty;
            if (!string.IsNullOrEmpty(txtDate.Text))
                date = txtDate.Text;
            datetime = Convert.ToDateTime(date);
            var firstDayOfMonth = new DateTime(datetime.Year, datetime.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            //List<SalesDocVoucherModel> result = new SettlementVoucherProvider().GetTenderVoucherDetails(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString());
            if (!string.IsNullOrEmpty(date))
            {
                SalesDocVoucherModel result = new SettlementVoucherProvider().GetFuelSaleDetails(datetime, Session["SId"].ToString());
                List<SalesDocVoucherDetailModel> list = new List<SalesDocVoucherDetailModel>();
                if (result != null)
                {
                    list = result.SalesDocVoucherTenderDetailModelList.ToList();
                }
                    
                if (list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        pkItemId = item.Pk_ItemId;
                        itemName = item.ItemName;

                        if (item.ItemName.Contains("Diesel"))
                        {
                            commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                        }
                        else if (item.ItemName.Contains("Regular Gasoline"))
                        {
                            commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                        }
                        else if (item.ItemName.Contains("V-Power Diesel"))
                        {
                            commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                        }
                        else if (item.ItemName.Contains("V-Power Gasoline"))
                        {
                            CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                        }
                        else if (item.ItemName.Contains("Mid Grade Gasoline"))
                        {
                            commOnMidgrade = (item.Quantity * item.CommissionRate) / 100;
                        }
                    }
                    decimal.TryParse(txtSA2.Text, out actualComm);
                    fuelCommisionExGST = commOnDiesel + commOnRegGasoline + commOnMidgrade + commVDiesel + CommVGasoline;
                    gstRecOnFuelComm = (fuelCommisionExGST * 5) / 100;
                    totalFuelCommission = fuelCommisionExGST + gstRecOnFuelComm;
                    differenceComm = totalFuelCommission - actualComm;
                    txtFuelCommision.Text = fuelCommisionExGST.ToString("#.##");
                    txtGSTRecOnFuel.Text = gstRecOnFuelComm.ToString("#.##");
                    txtTotalFuelCommission.Text = totalFuelCommission.ToString("#.##");
                    txtDiffFuelComm.Text = Math.Abs(differenceComm).ToString("#.##");
                }
                else
                {
                    txtFuelCommision.Text = "0.00";
                    txtGSTRecOnFuel.Text = "0.00";
                    txtTotalFuelCommission.Text = "0.00";
                    txtDiffFuelComm.Text = "0.00";
                }
            }
        }
        protected void txtSA1_TextChanged(object sender, EventArgs e)
        {
            decimal dailyRentIncludingGst = 0M, gstOnRent = 0M, netRent = 0M;
            decimal.TryParse(txtSA1.Text, out dailyRentIncludingGst);
            decimal gstRate = 1.05M;
            gstOnRent = dailyRentIncludingGst - dailyRentIncludingGst / gstRate;
            netRent = dailyRentIncludingGst - gstOnRent;
            txtGSTPaidonRent.Text = gstOnRent.ToString("#.##");
            txtNetRent.Text = netRent.ToString("#.##");
            TotalSettlement();
        }

        protected void txtSA2_TextChanged(object sender, EventArgs e)
        {
            GetFuelSaleDetails();
            TotalSettlement();
        }

        protected void txtSA3_TextChanged(object sender, EventArgs e)
        {
            GetTenderDetails();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            List<SettlementVoucherDetailModel> settlementList = new List<SettlementVoucherDetailModel>();
            settlementList = _SettlementList;
            string siteName = string.Empty, strDate = string.Empty;
            DateTime voucherDate = DateTime.Now;
            decimal dailyStoreRentIncludingGST = 0M, actualCommision = 0M, cardsReimbursement = 0M, actualSettlement = 0M,
                fairShare = 0M, otherCharges = 0M, foodOtherCredits = 0M;
            decimal gstPaidOnRent = 0M, netRent = 0M, fuelCommissionExGST = 0M, gstRecOnFuel = 0M, totalFuelCommission = 0M,
                diffInFuelComm = 0M, debit = 0M, credit = 0M, totalOfDrCr = 0M, diffInDrCr = 0M, totalSettlement = 0M, finalSettlement = 0M;
            decimal.TryParse(txtSA1.Text, out dailyStoreRentIncludingGST);
            decimal.TryParse(txtSA2.Text, out actualCommision);
            decimal.TryParse(txtSA3.Text, out cardsReimbursement);
            decimal.TryParse(txtSA4.Text, out actualSettlement);
            decimal.TryParse(txtSA5.Text, out fairShare);
            decimal.TryParse(txtOtherCharges.Text, out otherCharges);
            decimal.TryParse(txtFoodorOtherCredits.Text, out foodOtherCredits);
            decimal.TryParse(txtGSTPaidonRent.Text, out gstPaidOnRent);
            decimal.TryParse(txtNetRent.Text, out netRent);
            decimal.TryParse(txtFuelCommision.Text, out fuelCommissionExGST);
            decimal.TryParse(txtGSTRecOnFuel.Text, out gstRecOnFuel);
            decimal.TryParse(txtTotalFuelCommission.Text, out totalFuelCommission);
            decimal.TryParse(txtDiffFuelComm.Text, out diffInFuelComm);
            decimal.TryParse(txtDebit.Text, out debit);
            decimal.TryParse(txtCredit.Text, out credit);
            decimal.TryParse(txtCrDr.Text, out totalOfDrCr);
            decimal.TryParse(txtDifferenceOfCrandDr.Text, out diffInDrCr);
            decimal.TryParse(txtTotSettlement.Text, out totalSettlement);
            decimal.TryParse(txtFinalSettlement.Text, out finalSettlement);
            siteName = ddlSite.SelectedItem.Text;
            strDate = txtDate.Text.Trim();
            voucherDate = Convert.ToDateTime(txtDate.Text);
            if (ddlSite.SelectedIndex > 0)
            {
                settlementList.Add(new SettlementVoucherDetailModel
                {
                    SiteName = siteName,
                    StrDate = strDate,
                    VoucherDate = voucherDate,
                    DailyStoreRentIncludingGST = dailyStoreRentIncludingGST,
                    ActualCommision = actualCommision,
                    CardsReimbursement = cardsReimbursement,
                    ActualSettlement = actualSettlement,
                    FairShare = fairShare,
                    OtherCharges = otherCharges,
                    FoodOtherCredits = foodOtherCredits,
                    GSTPaidOnRent = gstPaidOnRent,
                    NetRent = netRent,
                    FuelComExcludingGST = fuelCommissionExGST,
                    RecGSTOnFuel = gstRecOnFuel,
                    TotalFuelCommission = totalFuelCommission,
                    CommisionDiff = diffInFuelComm,
                    Debit = debit,
                    Credit = credit,
                    TotalCrDr = totalOfDrCr,
                    DiffCrDr = diffInDrCr,
                    TotalSettlement = totalSettlement,
                    FinalSettlement = finalSettlement,
                });
            }
            _SettlementList = settlementList;
            grdSettlementDetail.DataSource = _SettlementList;
            grdSettlementDetail.DataBind();
            Reset();
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            GetTenderDetails();
            GetFuelSaleDetails();
        }

        void Reset()
        {
            txtSA1.Text = txtSA2.Text = txtSA3.Text = txtSA4.Text = txtSA5.Text = txtOtherCharges.Text = txtFoodorOtherCredits.Text =
                txtGSTPaidonRent.Text = txtNetRent.Text = txtFuelCommision.Text = txtGSTRecOnFuel.Text =
                txtTotalFuelCommission.Text = txtDiffFuelComm.Text = txtDebit.Text = txtCredit.Text = txtCrDr.Text =
                txtDifferenceOfCrandDr.Text = txtTotSettlement.Text = txtFinalSettlement.Text = string.Empty;
        }
    }
}