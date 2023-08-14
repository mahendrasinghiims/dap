using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class AuditSettlement : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;
        static decimal SettlementVoucherId = 0m;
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
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] != null)
                    {
                        txtDate.Text = Request.QueryString["Date"].ToString(); //DateTime.Now.ToString("dd-MMM-yyyy");
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        string str = "SA" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new SettlementVoucherProvider().GenerateDocNoBySiteId(str);
                        SettlementVoucherId = Convert.ToDecimal(Request.QueryString["vid"]);
                        GetSettlementRecord(SettlementVoucherId);
                    }
                    else
                    {
                        ViewState["SettlementVoucherId"] = Request.QueryString["vid"].ToString();
                    }
                    GetCurrentStatusOfTransaction();
                    FillConversation();
                    fillForwardTo();
                }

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
        void GetSettlementRecord(decimal id)
        {
            SettlementVoucherModel model = new SettlementVoucherProvider().GetSettlementRecord(id, Session["SId"].ToString());

            if (model != null)
            {
                bool isSubmitted = model.IsSubmitted;
                txtDocNo.Text = model.VoucherNo;
                txtInit.Text = model.InitiatorComment;
                ddlSite.SelectedValue = model.SiteId;
                _SettlementList = model.SettlementVoucherDetailModelList;
                int i = 0;
                foreach (var item in _SettlementList)
                {

                    if (i == 0)
                    {
                        txtSADate1.Text = item.StrDate;
                        txtStoreRent1.Text = item.DailyStoreRentIncludingGST.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtStoreRent1.Text))
                            txtStoreRent1_TextChanged(null, null);
                        txtActualCommm1.Text = item.ActualCommision.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtActualCommm1.Text))
                            txtActualCommm1_TextChanged(null, null);
                        txtreim1.Text = item.CardsReimbursement.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtreim1.Text))
                            txtreim1_TextChanged(null, null);
                        txtSettlement1.Text = item.ActualSettlement.ToString("#.##");
                        txtFairShare1.Text = item.FairShare.ToString("#.##");
                        txtOtherCharges1.Text = item.OtherCharges.ToString("#.##");
                        txtFoodOtherCredits1.Text = item.FoodOtherCredits.ToString("#.##");
                        grdSettlementCalculation.DataSource = _SettlementList;
                        grdSettlementCalculation.DataBind();
                        btnAddRow1.Enabled = false;
                        i++;
                    }
                    else if (i == 1)
                    {
                        txtSADate2.Text = item.StrDate;
                        txtStoreRent2.Text = item.DailyStoreRentIncludingGST.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtStoreRent2.Text))
                            txtStoreRent2_TextChanged(null, null);
                        txtActualCommm2.Text = item.ActualCommision.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtActualCommm2.Text))
                            txtActualCommm2_TextChanged(null, null);
                        txtreim2.Text = item.CardsReimbursement.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtreim2.Text))
                            txtreim2_TextChanged(null, null);
                        txtSettlement2.Text = item.ActualSettlement.ToString("#.##");
                        txtFairShare2.Text = item.FairShare.ToString("#.##");
                        txtOtherCharges2.Text = item.OtherCharges.ToString("#.##");
                        txtFoodOtherCredits2.Text = item.FoodOtherCredits.ToString("#.##");
                        grdSettlementCalculation.DataSource = _SettlementList;
                        grdSettlementCalculation.DataBind();
                        btnAddRow2.Enabled = false;
                        i++;
                    }
                    else if (i == 2)
                    {
                        txtSADate3.Text = item.StrDate;
                        txtStoreRent3.Text = item.DailyStoreRentIncludingGST.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtStoreRent3.Text))
                            txtStoreRent3_TextChanged(null, null);
                        txtActualCommm3.Text = item.ActualCommision.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtActualCommm3.Text))
                            txtActualCommm3_TextChanged(null, null);
                        txtreim3.Text = item.CardsReimbursement.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtreim3.Text))
                            txtreim3_TextChanged(null, null);
                        txtSettlement3.Text = item.ActualSettlement.ToString("#.##");
                        txtFairShare3.Text = item.FairShare.ToString("#.##");
                        txtOtherCharges3.Text = item.OtherCharges.ToString("#.##");
                        txtFoodOtherCredits3.Text = item.FoodOtherCredits.ToString("#.##");
                        grdSettlementCalculation.DataSource = _SettlementList;
                        grdSettlementCalculation.DataBind();
                        btnAddRow3.Enabled = false;
                        i++;
                    }
                    else if (i == 3)
                    {
                        txtSADate4.Text = item.StrDate;
                        txtStoreRent4.Text = item.DailyStoreRentIncludingGST.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtStoreRent4.Text))
                            txtStoreRent4_TextChanged(null, null);
                        txtActualCommm4.Text = item.ActualCommision.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtActualCommm4.Text))
                            txtActualCommm4_TextChanged(null, null);
                        txtreim4.Text = item.CardsReimbursement.ToString("#.##");
                        if (!string.IsNullOrEmpty(txtreim4.Text))
                            txtreim4_TextChanged(null, null);
                        txtSettlement4.Text = item.ActualSettlement.ToString("#.##");
                        txtFairShare4.Text = item.FairShare.ToString("#.##");
                        txtOtherCharges4.Text = item.OtherCharges.ToString("#.##");
                        txtFoodOtherCredits4.Text = item.FoodOtherCredits.ToString("#.##");
                        grdSettlementCalculation.DataSource = _SettlementList;
                        grdSettlementCalculation.DataBind();
                        btnAddRow4.Enabled = false;
                        i++;
                    }

                }
            }
            else
            {
                Reset();
            }
        }
        protected void btnAddRow1_Click(object sender, EventArgs e)
        {
            try
            {
                SaveUpdateRow1(0, true);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        void SaveUpdateRow1(int indexing, bool isNewEntry)
        {
            try
            {
                SettlementVoucherDetailModel settlementInfo = new SettlementVoucherDetailModel();
                List<SettlementVoucherDetailModel> lstSettlement = new List<SettlementVoucherDetailModel>();
                string siteName = string.Empty, strDate = string.Empty;
                DateTime voucherDate = DateTime.Now;
                decimal dailyStoreRentIncludingGST = 0M, actualCommision = 0M, cardsReimbursement = 0M, actualSettlement = 0M,
                    fairShare = 0M, otherCharges = 0M, foodOtherCredits = 0M;
                decimal gstPaidOnRent = 0M, netRent = 0M, fuelCommissionExGST = 0M, gstRecOnFuel = 0M, totalFuelCommission = 0M,
                    diffInFuelComm = 0M, debit = 0M, credit = 0M, totalOfDrCr = 0M, diffInDrCr = 0M, totalSettlement = 0M, finalSettlement = 0M;
                decimal.TryParse(txtStoreRent1.Text, out dailyStoreRentIncludingGST);
                decimal.TryParse(txtActualCommm1.Text, out actualCommision);
                decimal.TryParse(txtreim1.Text, out cardsReimbursement);
                decimal.TryParse(txtSettlement1.Text, out actualSettlement);
                decimal.TryParse(txtFairShare1.Text, out fairShare);
                decimal.TryParse(txtOtherCharges1.Text, out otherCharges);
                if (ViewState["GstOnRent1"] != null)
                    decimal.TryParse(ViewState["GstOnRent1"].ToString(), out gstPaidOnRent);
                if (ViewState["NetRent1"] != null)
                    decimal.TryParse(ViewState["NetRent1"].ToString(), out netRent);
                if (ViewState["FuelCommisionExGST1"] != null)
                    decimal.TryParse(ViewState["FuelCommisionExGST1"].ToString(), out fuelCommissionExGST);
                if (ViewState["GstRecOnFuelComm1"] != null)
                    decimal.TryParse(ViewState["GstRecOnFuelComm1"].ToString(), out gstRecOnFuel);
                if (ViewState["TotalFuelCommission1"] != null)
                    decimal.TryParse(ViewState["TotalFuelCommission1"].ToString(), out totalFuelCommission);
                if (ViewState["DifferenceComm1"] != null)
                    decimal.TryParse(ViewState["DifferenceComm1"].ToString(), out diffInFuelComm);
                if (ViewState["Debit1"] != null)
                    decimal.TryParse(ViewState["Debit1"].ToString(), out debit);
                if (ViewState["Credit1"] != null)
                    decimal.TryParse(ViewState["Credit1"].ToString(), out credit);
                if (ViewState["TotSettlement1"] != null)
                    decimal.TryParse(ViewState["TotSettlement1"].ToString(), out totalSettlement);
                if (ViewState["FinalSettlement1"] != null)
                    decimal.TryParse(ViewState["FinalSettlement1"].ToString(), out finalSettlement);
                if (ViewState["CrDr1"] != null)
                    decimal.TryParse(ViewState["CrDr1"].ToString(), out totalOfDrCr);
                if (ViewState["DifferenceOfCrandDr1"] != null)
                    decimal.TryParse(ViewState["DifferenceOfCrandDr1"].ToString(), out diffInDrCr);
                decimal.TryParse(txtFoodOtherCredits1.Text, out foodOtherCredits);
                siteName = ddlSite.SelectedItem.Text;
                strDate = txtSADate1.Text.Trim();
                voucherDate = Convert.ToDateTime(txtDate.Text);
                if (ddlSite.SelectedIndex > 0)
                {
                    settlementInfo.SiteName = siteName;
                    settlementInfo.Indexing = indexing;
                    settlementInfo.StrDate = strDate;
                    settlementInfo.VoucherDate = voucherDate;
                    settlementInfo.DailyStoreRentIncludingGST = dailyStoreRentIncludingGST;
                    settlementInfo.ActualCommision = actualCommision;
                    settlementInfo.CardsReimbursement = cardsReimbursement;
                    settlementInfo.ActualSettlement = actualSettlement;
                    settlementInfo.FairShare = fairShare;
                    settlementInfo.OtherCharges = otherCharges;
                    settlementInfo.FoodOtherCredits = foodOtherCredits;
                    settlementInfo.GSTPaidOnRent = gstPaidOnRent;
                    settlementInfo.NetRent = netRent;
                    settlementInfo.FuelComExcludingGST = fuelCommissionExGST;
                    settlementInfo.RecGSTOnFuel = gstRecOnFuel;
                    settlementInfo.TotalFuelCommission = totalFuelCommission;
                    settlementInfo.CommisionDiff = diffInFuelComm;
                    settlementInfo.Debit = debit;
                    settlementInfo.Credit = credit;
                    settlementInfo.TotalCrDr = totalOfDrCr;
                    settlementInfo.DiffCrDr = diffInDrCr;
                    settlementInfo.TotalSettlement = totalSettlement;
                    settlementInfo.FinalSettlement = finalSettlement;
                }

                if (isNewEntry) // Adding New Row
                {
                    if (_SettlementList.Count == 0 || _SettlementList.Any(cc => cc.Indexing != indexing))
                    {
                        lstSettlement = _SettlementList;
                        lstSettlement.Add(settlementInfo);
                        _SettlementList = lstSettlement;
                    }
                }
                else // For Updating
                {
                    _SettlementList.RemoveAt(indexing);
                    _SettlementList.Insert(indexing, settlementInfo);
                }
                grdSettlementCalculation.DataSource = _SettlementList;
                grdSettlementCalculation.DataBind();

            }
            catch (Exception ex)
            {
                throw ex;
                //  string errorMesg = "Something went wrong";
            }

        }
        void SaveUpdateRow2(int indexing, bool isNewEntry)
        {
            try
            {
                SettlementVoucherDetailModel settlementInfo = new SettlementVoucherDetailModel();
                string siteName = string.Empty, strDate = string.Empty;
                DateTime voucherDate = DateTime.Now;
                decimal dailyStoreRentIncludingGST = 0M, actualCommision = 0M, cardsReimbursement = 0M, actualSettlement = 0M,
                    fairShare = 0M, otherCharges = 0M, foodOtherCredits = 0M;
                decimal gstPaidOnRent = 0M, netRent = 0M, fuelCommissionExGST = 0M, gstRecOnFuel = 0M, totalFuelCommission = 0M,
                    diffInFuelComm = 0M, debit = 0M, credit = 0M, totalOfDrCr = 0M, diffInDrCr = 0M, totalSettlement = 0M, finalSettlement = 0M;
                decimal.TryParse(txtStoreRent2.Text, out dailyStoreRentIncludingGST);
                decimal.TryParse(txtActualCommm2.Text, out actualCommision);
                decimal.TryParse(txtreim2.Text, out cardsReimbursement);
                decimal.TryParse(txtSettlement2.Text, out actualSettlement);
                decimal.TryParse(txtFairShare2.Text, out fairShare);
                decimal.TryParse(txtOtherCharges2.Text, out otherCharges);
                if (ViewState["GstOnRent2"] != null)
                    decimal.TryParse(ViewState["GstOnRent2"].ToString(), out gstPaidOnRent);
                if (ViewState["NetRent2"] != null)
                    decimal.TryParse(ViewState["NetRent2"].ToString(), out netRent);
                if (ViewState["FuelCommisionExGST2"] != null)
                    decimal.TryParse(ViewState["FuelCommisionExGST2"].ToString(), out fuelCommissionExGST);
                if (ViewState["GstRecOnFuelComm2"] != null)
                    decimal.TryParse(ViewState["GstRecOnFuelComm2"].ToString(), out gstRecOnFuel);
                if (ViewState["TotalFuelCommission2"] != null)
                    decimal.TryParse(ViewState["TotalFuelCommission2"].ToString(), out totalFuelCommission);
                if (ViewState["DifferenceComm2"] != null)
                    decimal.TryParse(ViewState["DifferenceComm2"].ToString(), out diffInFuelComm);
                if (ViewState["Debit2"] != null)
                    decimal.TryParse(ViewState["Debit2"].ToString(), out debit);
                if (ViewState["Credit2"] != null)
                    decimal.TryParse(ViewState["Credit2"].ToString(), out credit);
                if (ViewState["TotSettlement2"] != null)
                    decimal.TryParse(ViewState["TotSettlement2"].ToString(), out totalSettlement);
                if (ViewState["FinalSettlement2"] != null)
                    decimal.TryParse(ViewState["FinalSettlement4"].ToString(), out finalSettlement);
                if (ViewState["CrDr2"] != null)
                    decimal.TryParse(ViewState["CrDr2"].ToString(), out totalOfDrCr);
                if (ViewState["DifferenceOfCrandDr2"] != null)
                    decimal.TryParse(ViewState["DifferenceOfCrandDr2"].ToString(), out diffInDrCr);
                decimal.TryParse(txtFoodOtherCredits2.Text, out foodOtherCredits);
                siteName = ddlSite.SelectedItem.Text;
                strDate = txtSADate2.Text.Trim();
                voucherDate = Convert.ToDateTime(txtDate.Text);
                if (ddlSite.SelectedIndex > 0)
                {
                    settlementInfo.SiteName = siteName;
                    settlementInfo.Indexing = indexing;
                    settlementInfo.StrDate = strDate;
                    settlementInfo.VoucherDate = voucherDate;
                    settlementInfo.DailyStoreRentIncludingGST = dailyStoreRentIncludingGST;
                    settlementInfo.ActualCommision = actualCommision;
                    settlementInfo.CardsReimbursement = cardsReimbursement;
                    settlementInfo.ActualSettlement = actualSettlement;
                    settlementInfo.FairShare = fairShare;
                    settlementInfo.OtherCharges = otherCharges;
                    settlementInfo.FoodOtherCredits = foodOtherCredits;
                    settlementInfo.GSTPaidOnRent = gstPaidOnRent;
                    settlementInfo.NetRent = netRent;
                    settlementInfo.FuelComExcludingGST = fuelCommissionExGST;
                    settlementInfo.RecGSTOnFuel = gstRecOnFuel;
                    settlementInfo.TotalFuelCommission = totalFuelCommission;
                    settlementInfo.CommisionDiff = diffInFuelComm;
                    settlementInfo.Debit = debit;
                    settlementInfo.Credit = credit;
                    settlementInfo.TotalCrDr = totalOfDrCr;
                    settlementInfo.DiffCrDr = diffInDrCr;
                    settlementInfo.TotalSettlement = totalSettlement;
                    settlementInfo.FinalSettlement = finalSettlement;
                    settlementInfo.FinalSettlement = finalSettlement;
                }

                if (isNewEntry) // Adding New Row
                {
                    if (_SettlementList.Count < 2 || !_SettlementList.Any(cc => cc.Indexing == indexing))
                        _SettlementList.Add(settlementInfo);
                }
                else // For Updating
                {
                    _SettlementList.RemoveAt(indexing);
                    _SettlementList.Insert(indexing, settlementInfo);
                }
                grdSettlementCalculation.DataSource = _SettlementList;
                grdSettlementCalculation.DataBind();

            }
            catch
            {
                string errorMesg = "Something went wrong";
            }

        }
        void SaveUpdateRow3(int indexing, bool isNewEntry)
        {
            try
            {
                SettlementVoucherDetailModel settlementInfo = new SettlementVoucherDetailModel();
                string siteName = string.Empty, strDate = string.Empty;
                DateTime voucherDate = DateTime.Now;
                decimal dailyStoreRentIncludingGST = 0M, actualCommision = 0M, cardsReimbursement = 0M, actualSettlement = 0M,
                    fairShare = 0M, otherCharges = 0M, foodOtherCredits = 0M;
                decimal gstPaidOnRent = 0M, netRent = 0M, fuelCommissionExGST = 0M, gstRecOnFuel = 0M, totalFuelCommission = 0M,
                    diffInFuelComm = 0M, debit = 0M, credit = 0M, totalOfDrCr = 0M, diffInDrCr = 0M, totalSettlement = 0M, finalSettlement = 0M;
                decimal.TryParse(txtStoreRent3.Text, out dailyStoreRentIncludingGST);
                decimal.TryParse(txtActualCommm3.Text, out actualCommision);
                decimal.TryParse(txtreim3.Text, out cardsReimbursement);
                decimal.TryParse(txtSettlement3.Text, out actualSettlement);
                decimal.TryParse(txtFairShare3.Text, out fairShare);
                decimal.TryParse(txtOtherCharges3.Text, out otherCharges);
                if (ViewState["GstOnRent3"] != null)
                    decimal.TryParse(ViewState["GstOnRent3"].ToString(), out gstPaidOnRent);
                if (ViewState["NetRent3"] != null)
                    decimal.TryParse(ViewState["NetRent3"].ToString(), out netRent);
                if (ViewState["FuelCommisionExGST3"] != null)
                    decimal.TryParse(ViewState["FuelCommisionExGST3"].ToString(), out fuelCommissionExGST);
                if (ViewState["GstRecOnFuelComm3"] != null)
                    decimal.TryParse(ViewState["GstRecOnFuelComm3"].ToString(), out gstRecOnFuel);
                if (ViewState["TotalFuelCommission3"] != null)
                    decimal.TryParse(ViewState["TotalFuelCommission3"].ToString(), out totalFuelCommission);
                if (ViewState["DifferenceComm3"] != null)
                    decimal.TryParse(ViewState["DifferenceComm3"].ToString(), out diffInFuelComm);
                if (ViewState["Debit3"] != null)
                    decimal.TryParse(ViewState["Debit3"].ToString(), out debit);
                if (ViewState["Credit3"] != null)
                    decimal.TryParse(ViewState["Credit3"].ToString(), out credit);
                if (ViewState["TotSettlement3"] != null)
                    decimal.TryParse(ViewState["TotSettlement3"].ToString(), out totalSettlement);
                if (ViewState["FinalSettlement3"] != null)
                    decimal.TryParse(ViewState["FinalSettlement3"].ToString(), out finalSettlement);
                if (ViewState["CrDr3"] != null)
                    decimal.TryParse(ViewState["CrDr3"].ToString(), out totalOfDrCr);
                if (ViewState["DifferenceOfCrandDr3"] != null)
                    decimal.TryParse(ViewState["DifferenceOfCrandDr3"].ToString(), out diffInDrCr);
                decimal.TryParse(txtFoodOtherCredits3.Text, out foodOtherCredits);
                siteName = ddlSite.SelectedItem.Text;
                strDate = txtSADate3.Text.Trim();
                voucherDate = Convert.ToDateTime(txtDate.Text);
                if (ddlSite.SelectedIndex > 0)
                {
                    settlementInfo.SiteName = siteName;
                    settlementInfo.Indexing = indexing;
                    settlementInfo.StrDate = strDate;
                    settlementInfo.VoucherDate = voucherDate;
                    settlementInfo.DailyStoreRentIncludingGST = dailyStoreRentIncludingGST;
                    settlementInfo.ActualCommision = actualCommision;
                    settlementInfo.CardsReimbursement = cardsReimbursement;
                    settlementInfo.ActualSettlement = actualSettlement;
                    settlementInfo.FairShare = fairShare;
                    settlementInfo.OtherCharges = otherCharges;
                    settlementInfo.FoodOtherCredits = foodOtherCredits;
                    settlementInfo.GSTPaidOnRent = gstPaidOnRent;
                    settlementInfo.NetRent = netRent;
                    settlementInfo.FuelComExcludingGST = fuelCommissionExGST;
                    settlementInfo.RecGSTOnFuel = gstRecOnFuel;
                    settlementInfo.TotalFuelCommission = totalFuelCommission;
                    settlementInfo.CommisionDiff = diffInFuelComm;
                    settlementInfo.Debit = debit;
                    settlementInfo.Credit = credit;
                    settlementInfo.TotalCrDr = totalOfDrCr;
                    settlementInfo.DiffCrDr = diffInDrCr;
                    settlementInfo.TotalSettlement = totalSettlement;
                    settlementInfo.FinalSettlement = finalSettlement;
                    settlementInfo.FinalSettlement = finalSettlement;
                }

                if (isNewEntry) // Adding New Row
                {
                    if (_SettlementList.Count < 3 || !_SettlementList.Any(cc => cc.Indexing == indexing))
                        _SettlementList.Add(settlementInfo);
                }
                else // For Updating
                {
                    _SettlementList.RemoveAt(indexing);
                    _SettlementList.Insert(indexing, settlementInfo);
                }
                grdSettlementCalculation.DataSource = _SettlementList;
                grdSettlementCalculation.DataBind();

            }
            catch
            {
                string errorMesg = "Something went wrong";
            }

        }
        void SaveUpdateRow4(int indexing, bool isNewEntry)
        {
            try
            {
                SettlementVoucherDetailModel settlementInfo = new SettlementVoucherDetailModel();
                string siteName = string.Empty, strDate = string.Empty;
                DateTime voucherDate = DateTime.Now;
                decimal dailyStoreRentIncludingGST = 0M, actualCommision = 0M, cardsReimbursement = 0M, actualSettlement = 0M,
                    fairShare = 0M, otherCharges = 0M, foodOtherCredits = 0M;
                decimal gstPaidOnRent = 0M, netRent = 0M, fuelCommissionExGST = 0M, gstRecOnFuel = 0M, totalFuelCommission = 0M,
                    diffInFuelComm = 0M, debit = 0M, credit = 0M, totalOfDrCr = 0M, diffInDrCr = 0M, totalSettlement = 0M, finalSettlement = 0M;
                decimal.TryParse(txtStoreRent4.Text, out dailyStoreRentIncludingGST);
                decimal.TryParse(txtActualCommm4.Text, out actualCommision);
                decimal.TryParse(txtreim4.Text, out cardsReimbursement);
                decimal.TryParse(txtSettlement4.Text, out actualSettlement);
                decimal.TryParse(txtFairShare4.Text, out fairShare);
                decimal.TryParse(txtOtherCharges4.Text, out otherCharges);
                if (ViewState["GstOnRent4"] != null)
                    decimal.TryParse(ViewState["GstOnRent4"].ToString(), out gstPaidOnRent);
                if (ViewState["NetRent4"] != null)
                    decimal.TryParse(ViewState["NetRent4"].ToString(), out netRent);
                if (ViewState["FuelCommisionExGST4"] != null)
                    decimal.TryParse(ViewState["FuelCommisionExGST4"].ToString(), out fuelCommissionExGST);
                if (ViewState["GstRecOnFuelComm4"] != null)
                    decimal.TryParse(ViewState["GstRecOnFuelComm4"].ToString(), out gstRecOnFuel);
                if (ViewState["TotalFuelCommission4"] != null)
                    decimal.TryParse(ViewState["TotalFuelCommission4"].ToString(), out totalFuelCommission);
                if (ViewState["DifferenceComm4"] != null)
                    decimal.TryParse(ViewState["DifferenceComm4"].ToString(), out diffInFuelComm);
                if (ViewState["Debit4"] != null)
                    decimal.TryParse(ViewState["Debit4"].ToString(), out debit);
                if (ViewState["Credit4"] != null)
                    decimal.TryParse(ViewState["Credit4"].ToString(), out credit);
                if (ViewState["TotSettlement4"] != null)
                    decimal.TryParse(ViewState["TotSettlement4"].ToString(), out totalSettlement);
                if (ViewState["FinalSettlement4"] != null)
                    decimal.TryParse(ViewState["FinalSettlement4"].ToString(), out finalSettlement);
                if (ViewState["CrDr4"] != null)
                    decimal.TryParse(ViewState["CrDr4"].ToString(), out totalOfDrCr);
                if (ViewState["DifferenceOfCrandDr4"] != null)
                    decimal.TryParse(ViewState["DifferenceOfCrandDr4"].ToString(), out diffInDrCr);
                decimal.TryParse(txtFoodOtherCredits4.Text, out foodOtherCredits);
                siteName = ddlSite.SelectedItem.Text;
                strDate = txtSADate4.Text.Trim();
                voucherDate = Convert.ToDateTime(txtDate.Text);
                if (ddlSite.SelectedIndex > 0)
                {
                    settlementInfo.SiteName = siteName;
                    settlementInfo.Indexing = indexing;
                    settlementInfo.StrDate = strDate;
                    settlementInfo.VoucherDate = voucherDate;
                    settlementInfo.DailyStoreRentIncludingGST = dailyStoreRentIncludingGST;
                    settlementInfo.ActualCommision = actualCommision;
                    settlementInfo.CardsReimbursement = cardsReimbursement;
                    settlementInfo.ActualSettlement = actualSettlement;
                    settlementInfo.FairShare = fairShare;
                    settlementInfo.OtherCharges = otherCharges;
                    settlementInfo.FoodOtherCredits = foodOtherCredits;
                    settlementInfo.GSTPaidOnRent = gstPaidOnRent;
                    settlementInfo.NetRent = netRent;
                    settlementInfo.FuelComExcludingGST = fuelCommissionExGST;
                    settlementInfo.RecGSTOnFuel = gstRecOnFuel;
                    settlementInfo.TotalFuelCommission = totalFuelCommission;
                    settlementInfo.CommisionDiff = diffInFuelComm;
                    settlementInfo.Debit = debit;
                    settlementInfo.Credit = credit;
                    settlementInfo.TotalCrDr = totalOfDrCr;
                    settlementInfo.DiffCrDr = diffInDrCr;
                    settlementInfo.TotalSettlement = totalSettlement;
                    settlementInfo.FinalSettlement = finalSettlement;
                    settlementInfo.FinalSettlement = finalSettlement;
                }

                if (isNewEntry) // Adding New Row
                {
                    if (_SettlementList.Count < 2 || !_SettlementList.Any(cc => cc.Indexing == indexing))
                        _SettlementList.Add(settlementInfo);
                }
                else // For Updating
                {
                    _SettlementList.RemoveAt(indexing);
                    _SettlementList.Insert(indexing, settlementInfo);
                }
                grdSettlementCalculation.DataSource = _SettlementList;
                grdSettlementCalculation.DataBind();

            }
            catch
            {
                string errorMesg = "Something went wrong";
            }

        }
        protected void txtStoreRent1_TextChanged(object sender, EventArgs e)
        {
            decimal gstOnRent = 0M, dailyStoreRentIncludingGST = 0M, netRent = 0M;
            ViewState["StoreRentIncludingGST1"] = txtStoreRent1.Text;
            decimal.TryParse(txtStoreRent1.Text, out dailyStoreRentIncludingGST);
            decimal gstRate = 1.05M;
            gstOnRent = dailyStoreRentIncludingGST - dailyStoreRentIncludingGST / gstRate;
            netRent = dailyStoreRentIncludingGST - gstOnRent;
            ViewState["GstOnRent1"] = gstOnRent.ToString("#.##");
            ViewState["NetRent1"] = netRent.ToString("#.##"); ;
        }
        protected void txtActualCommm1_TextChanged(object sender, EventArgs e)
        {
            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, gstRecOnFuelComm = 0M, totalFuelCommission = 0M, differenceComm = 0M, actualComm = 0M,
                commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M;
            //  DateTime date = DateTime.Now.Date;
            DateTime datetime = DateTime.MinValue;
            string date = string.Empty;
            if (!string.IsNullOrEmpty(txtSADate1.Text))
            {
                date = txtSADate1.Text;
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
                        decimal.TryParse(txtActualCommm1.Text, out actualComm);
                        fuelCommisionExGST = commOnDiesel + commOnRegGasoline + commOnMidgrade + commVDiesel + CommVGasoline;
                        gstRecOnFuelComm = (fuelCommisionExGST * 5) / 100;
                        totalFuelCommission = fuelCommisionExGST + gstRecOnFuelComm;
                        differenceComm = totalFuelCommission - actualComm;
                        ViewState["FuelCommisionExGST1"] = fuelCommisionExGST.ToString("#.##"); ;
                        ViewState["GstRecOnFuelComm1"] = gstRecOnFuelComm.ToString("#.##"); ;
                        ViewState["TotalFuelCommission1"] = totalFuelCommission.ToString("#.##"); ;
                        ViewState["DifferenceComm1"] = differenceComm.ToString("#.##"); ;
                    }
                }
            }
        }
        protected void txtreim1_TextChanged(object sender, EventArgs e)
        {
            decimal creditAmount = 0M, debitAmount = 0M, airMilesAmount = 0M, creditdebitAmount = 0M, totalSettlement = 0M, finalSettlement = 0M,
                differenceCrDr = 0M, cardReim = 0M, fairShare = 0M, foodOtherCr = 0M;
            string date = DateTime.Now.ToString("dd-MM-yyyy");

            if (!string.IsNullOrWhiteSpace(txtSADate1.Text))
                date = txtSADate1.Text.Trim();
            TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
            if (result != null)
            {
                decimal.TryParse(txtreim1.Text, out cardReim);
                decimal.TryParse(txtFairShare1.Text, out fairShare);
                decimal.TryParse(txtFoodOtherCredits1.Text, out foodOtherCr);
                creditAmount = result.Credit;
                debitAmount = result.Debit;
                creditdebitAmount = creditAmount + debitAmount;
                differenceCrDr = cardReim - creditdebitAmount;
                totalSettlement = creditdebitAmount + airMilesAmount;
                finalSettlement = (totalSettlement - differenceCrDr) - (fairShare + foodOtherCr);
                ViewState["Debit1"] = debitAmount.ToString("#.##");
                ViewState["Credit1"] = creditAmount.ToString("#.##");
                ViewState["TotSettlement1"] = totalSettlement.ToString("#.##");
                ViewState["CrDr1"] = creditdebitAmount.ToString("#.##");
                ViewState["DifferenceOfCrandDr1"] = Math.Abs(differenceCrDr).ToString("#.##");
                ViewState["FinalSettlement1"] = finalSettlement.ToString("#.##");
            }
        }
        protected void btnAddRow2_Click(object sender, EventArgs e)
        {
            SaveUpdateRow2(1, true);
        }
        protected void txtStoreRent2_TextChanged(object sender, EventArgs e)
        {
            decimal gstOnRent = 0M, dailyStoreRentIncludingGST = 0M, netRent = 0M;
            ViewState["StoreRentIncludingGST2"] = txtStoreRent2.Text;
            decimal.TryParse(txtStoreRent2.Text, out dailyStoreRentIncludingGST);
            decimal gstRate = 1.05M;
            gstOnRent = dailyStoreRentIncludingGST - dailyStoreRentIncludingGST / gstRate;
            netRent = dailyStoreRentIncludingGST - gstOnRent;
            ViewState["GstOnRent2"] = gstOnRent.ToString("#.##");
            ViewState["NetRent2"] = netRent.ToString("#.##"); ;
        }
        protected void txtreim2_TextChanged(object sender, EventArgs e)
        {
            decimal creditAmount = 0M, debitAmount = 0M, airMilesAmount = 0M, creditdebitAmount = 0M, totalSettlement = 0M, finalSettlement = 0M,
                differenceCrDr = 0M, cardReim = 0M, fairShare = 0M, foodOtherCr = 0M;
            string date = DateTime.Now.ToString("dd-MM-yyyy");

            if (!string.IsNullOrWhiteSpace(txtSADate2.Text))
                date = txtSADate2.Text.Trim();
            TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
            if (result != null)
            {
                decimal.TryParse(txtreim2.Text, out cardReim);
                decimal.TryParse(txtFairShare2.Text, out fairShare);
                decimal.TryParse(txtFoodOtherCredits2.Text, out foodOtherCr);
                creditAmount = result.Credit;
                debitAmount = result.Debit;
                creditdebitAmount = creditAmount + debitAmount;
                differenceCrDr = cardReim - creditdebitAmount;
                totalSettlement = creditdebitAmount + airMilesAmount;
                finalSettlement = (totalSettlement - differenceCrDr) - (fairShare + foodOtherCr);
                ViewState["Debit2"] = debitAmount.ToString("#.##");
                ViewState["Credit2"] = creditAmount.ToString("#.##");
                ViewState["TotSettlement2"] = totalSettlement.ToString("#.##");
                ViewState["CrDr2"] = creditdebitAmount.ToString("#.##");
                ViewState["DifferenceOfCrandDr2"] = Math.Abs(differenceCrDr).ToString("#.##");
                ViewState["FinalSettlement2"] = finalSettlement.ToString("#.##");
            }
        }
        protected void txtActualCommm2_TextChanged(object sender, EventArgs e)
        {
            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, gstRecOnFuelComm = 0M, totalFuelCommission = 0M, differenceComm = 0M, actualComm = 0M,
                commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M;
            //  DateTime date = DateTime.Now.Date;
            DateTime datetime = DateTime.MinValue;
            string date = string.Empty;
            if (!string.IsNullOrEmpty(txtSADate2.Text))
            {
                date = txtSADate2.Text;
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
                        decimal.TryParse(txtActualCommm2.Text, out actualComm);
                        fuelCommisionExGST = commOnDiesel + commOnRegGasoline + commOnMidgrade + commVDiesel + CommVGasoline;
                        gstRecOnFuelComm = (fuelCommisionExGST * 5) / 100;
                        totalFuelCommission = fuelCommisionExGST + gstRecOnFuelComm;
                        differenceComm = totalFuelCommission - actualComm;
                        ViewState["FuelCommisionExGST2"] = fuelCommisionExGST.ToString("#.##"); ;
                        ViewState["GstRecOnFuelComm2"] = gstRecOnFuelComm.ToString("#.##"); ;
                        ViewState["TotalFuelCommission2"] = totalFuelCommission.ToString("#.##"); ;
                        ViewState["DifferenceComm2"] = differenceComm.ToString("#.##"); ;
                    }
                }
            }
        }
        protected void txtStoreRent3_TextChanged(object sender, EventArgs e)
        {
            decimal gstOnRent = 0M, dailyStoreRentIncludingGST = 0M, netRent = 0M;
            ViewState["StoreRentIncludingGST3"] = txtStoreRent3.Text;
            decimal.TryParse(txtStoreRent3.Text, out dailyStoreRentIncludingGST);
            decimal gstRate = 1.05M;
            gstOnRent = dailyStoreRentIncludingGST - dailyStoreRentIncludingGST / gstRate;
            netRent = dailyStoreRentIncludingGST - gstOnRent;
            ViewState["GstOnRent3"] = gstOnRent.ToString("#.##");
            ViewState["NetRent3"] = netRent.ToString("#.##"); ;
        }
        protected void txtActualCommm3_TextChanged(object sender, EventArgs e)
        {
            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, gstRecOnFuelComm = 0M, totalFuelCommission = 0M, differenceComm = 0M, actualComm = 0M,
                commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M;
            //  DateTime date = DateTime.Now.Date;
            DateTime datetime = DateTime.MinValue;
            string date = string.Empty;
            if (!string.IsNullOrEmpty(txtSADate3.Text))
            {
                date = txtSADate3.Text;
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
                        decimal.TryParse(txtActualCommm3.Text, out actualComm);
                        fuelCommisionExGST = commOnDiesel + commOnRegGasoline + commOnMidgrade + commVDiesel + CommVGasoline;
                        gstRecOnFuelComm = (fuelCommisionExGST * 5) / 100;
                        totalFuelCommission = fuelCommisionExGST + gstRecOnFuelComm;
                        differenceComm = totalFuelCommission - actualComm;
                        ViewState["FuelCommisionExGST3"] = fuelCommisionExGST.ToString("#.##"); ;
                        ViewState["GstRecOnFuelComm3"] = gstRecOnFuelComm.ToString("#.##"); ;
                        ViewState["TotalFuelCommission3"] = totalFuelCommission.ToString("#.##"); ;
                        ViewState["DifferenceComm3"] = differenceComm.ToString("#.##"); ;
                    }
                }
            }
        }
        protected void txtreim3_TextChanged(object sender, EventArgs e)
        {
            decimal creditAmount = 0M, debitAmount = 0M, airMilesAmount = 0M, creditdebitAmount = 0M, totalSettlement = 0M, finalSettlement = 0M,
                differenceCrDr = 0M, cardReim = 0M, fairShare = 0M, foodOtherCr = 0M;
            string date = DateTime.Now.ToString("dd-MM-yyyy");

            if (!string.IsNullOrWhiteSpace(txtSADate3.Text))
                date = txtSADate3.Text.Trim();
            TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
            if (result != null)
            {
                decimal.TryParse(txtreim3.Text, out cardReim);
                decimal.TryParse(txtFairShare3.Text, out fairShare);
                decimal.TryParse(txtFoodOtherCredits3.Text, out foodOtherCr);
                creditAmount = result.Credit;
                debitAmount = result.Debit;
                creditdebitAmount = creditAmount + debitAmount;
                differenceCrDr = cardReim - creditdebitAmount;
                totalSettlement = creditdebitAmount + airMilesAmount;
                finalSettlement = (totalSettlement - differenceCrDr) - (fairShare + foodOtherCr);
                ViewState["Debit3"] = debitAmount.ToString("#.##");
                ViewState["Credit3"] = creditAmount.ToString("#.##");
                ViewState["TotSettlement3"] = totalSettlement.ToString("#.##");
                ViewState["CrDr3"] = creditdebitAmount.ToString("#.##");
                ViewState["DifferenceOfCrandDr3"] = Math.Abs(differenceCrDr).ToString("#.##");
                ViewState["FinalSettlement3"] = finalSettlement.ToString("#.##");
            }
        }
        protected void btnAddRow3_Click(object sender, EventArgs e)
        {
            SaveUpdateRow3(2, true);
        }
        protected void txtActualCommm4_TextChanged(object sender, EventArgs e)
        {
            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, gstRecOnFuelComm = 0M, totalFuelCommission = 0M, differenceComm = 0M, actualComm = 0M,
                commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M;
            //  DateTime date = DateTime.Now.Date;
            DateTime datetime = DateTime.MinValue;
            string date = string.Empty;
            if (!string.IsNullOrEmpty(txtSADate4.Text))
            {
                date = txtSADate4.Text;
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
                        decimal.TryParse(txtActualCommm4.Text, out actualComm);
                        fuelCommisionExGST = commOnDiesel + commOnRegGasoline + commOnMidgrade + commVDiesel + CommVGasoline;
                        gstRecOnFuelComm = (fuelCommisionExGST * 5) / 100;
                        totalFuelCommission = fuelCommisionExGST + gstRecOnFuelComm;
                        differenceComm = totalFuelCommission - actualComm;
                        ViewState["FuelCommisionExGST4"] = fuelCommisionExGST.ToString("#.##"); ;
                        ViewState["GstRecOnFuelComm4"] = gstRecOnFuelComm.ToString("#.##"); ;
                        ViewState["TotalFuelCommission4"] = totalFuelCommission.ToString("#.##"); ;
                        ViewState["DifferenceComm4"] = differenceComm.ToString("#.##"); ;
                    }
                }
            }
        }
        protected void txtreim4_TextChanged(object sender, EventArgs e)
        {
            decimal creditAmount = 0M, debitAmount = 0M, airMilesAmount = 0M, creditdebitAmount = 0M, totalSettlement = 0M, finalSettlement = 0M,
                differenceCrDr = 0M, cardReim = 0M, fairShare = 0M, foodOtherCr = 0M;
            string date = DateTime.Now.ToString("dd-MM-yyyy");

            if (!string.IsNullOrWhiteSpace(txtSADate4.Text))
                date = txtSADate4.Text.Trim();
            TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
            if (result != null)
            {
                decimal.TryParse(txtreim4.Text, out cardReim);
                decimal.TryParse(txtFairShare4.Text, out fairShare);
                decimal.TryParse(txtFoodOtherCredits4.Text, out foodOtherCr);
                creditAmount = result.Credit;
                debitAmount = result.Debit;
                creditdebitAmount = creditAmount + debitAmount;
                differenceCrDr = cardReim - creditdebitAmount;
                totalSettlement = creditdebitAmount + airMilesAmount;
                ViewState["Debit4"] = debitAmount.ToString("#.##");
                ViewState["Credit4"] = creditAmount.ToString("#.##");
                ViewState["TotSettlement4"] = totalSettlement.ToString("#.##");
                ViewState["CrDr4"] = creditdebitAmount.ToString("#.##");
                ViewState["DifferenceOfCrandDr4"] = Math.Abs(differenceCrDr).ToString("#.##");
                ViewState["FinalSettlement4"] = finalSettlement.ToString("#.##");
            }
        }
        protected void btnAddRow4_Click(object sender, EventArgs e)
        {
            SaveUpdateRow4(3, true);
        }
        protected void txtStoreRent4_TextChanged(object sender, EventArgs e)
        {
            decimal gstOnRent = 0M, dailyStoreRentIncludingGST = 0M, netRent = 0M;
            ViewState["StoreRentIncludingGST4"] = txtStoreRent4.Text;
            decimal.TryParse(txtStoreRent4.Text, out dailyStoreRentIncludingGST);
            decimal gstRate = 1.05M;
            gstOnRent = dailyStoreRentIncludingGST - dailyStoreRentIncludingGST / gstRate;
            netRent = dailyStoreRentIncludingGST - gstOnRent;
            ViewState["GstOnRent4"] = gstOnRent.ToString("#.##");
            ViewState["NetRent4"] = netRent.ToString("#.##"); ;
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && !string.IsNullOrWhiteSpace(txtDate.Text))
            {
                decimal settlementId = new SettlementVoucherProvider().GetSettlementVoucherId(ddlSite.SelectedValue, txtDate.Text);
                if (settlementId > 0M)
                {
                    ViewState["SettlementVoucherId"] = settlementId;
                    GetSettlementRecord(settlementId);


                }
                else
                {
                    GetSettlementRecord(settlementId);
                }
            }
        }
        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && !string.IsNullOrWhiteSpace(txtDate.Text))
            {
                decimal settlementId = new SettlementVoucherProvider().GetSettlementVoucherId(ddlSite.SelectedValue, txtDate.Text);
                if (settlementId > 0M)
                {
                    ViewState["SettlementVoucherId"] = settlementId;
                    GetSettlementRecord(settlementId);
                }
                else
                {
                    GetSettlementRecord(settlementId);
                }
            }
        }
        protected void btnUpdate1_Click(object sender, EventArgs e)
        {
            SaveUpdateRow1(0, false);
        }
        protected void btnUpdate2_Click(object sender, EventArgs e)
        {
            SaveUpdateRow2(1, false);
        }
        protected void btnUpdate3_Click(object sender, EventArgs e)
        {
            SaveUpdateRow3(2, false);
        }
        protected void btnUpdate4_Click(object sender, EventArgs e)
        {
            SaveUpdateRow4(3, false);
        }
        private void InsertUpdateSettlement()
        {
            sql = "";
            sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Settlement Advice' and [FromAmount]>='0' and [TOAmount] >='500000' and [RequestedID]='1'";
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
            SettlementVoucherModel model = new SettlementVoucherModel();



            decimal id = 0M;
            if (ViewState["SettlementVoucherId"] != null)
                decimal.TryParse(ViewState["SettlementVoucherId"].ToString(), out id);
            model.SettlementVoucherId = id;
            model.SiteId = ddlSite.SelectedValue;
            model.VoucherNo = txtDocNo.Text;
            model.VoucherDate = Convert.ToDateTime(txtDate.Text);
            model.StrVoucherDate = txtDate.Text;
            model.CreatedBy = Session["EId"].ToString();
            model.InitiatorComment = txtInit.Text.Trim();
            model.IsSubmitted = false;
            model.App1 = arr[0].ToString();
            model.App2 = arr[1].ToString();
            model.Status = 0;
            //model.FileUrl = filePath;
            model.SettlementVoucherDetailModelList.AddRange(_SettlementList);

            String strConnString = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            SqlConnection con = new SqlConnection(strConnString);
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "usp_InsertFileInSettlement";
            cmd.Parameters.Add("@VoucherNo", SqlDbType.VarChar).Value = model.VoucherNo;
            cmd.Parameters.Add("@SiteID", SqlDbType.VarChar).Value = model.SiteId.Trim();
            cmd.Parameters.Add("@VoucherDate", SqlDbType.DateTime).Value = model.VoucherDate;
            cmd.Parameters.Add("@StrVoucherDate", SqlDbType.VarChar).Value = model.StrVoucherDate.Trim();
            cmd.Parameters.Add("@CreatedBy", SqlDbType.VarChar).Value = model.CreatedBy;
            cmd.Parameters.Add("@InitiatorComment", SqlDbType.VarChar).Value = model.InitiatorComment.Trim();
            cmd.Parameters.Add("@IsSubmitted", SqlDbType.VarChar).Value = model.IsSubmitted;
            cmd.Parameters.Add("@App1", SqlDbType.VarChar).Value = model.App1;
            cmd.Parameters.Add("@App2", SqlDbType.VarChar).Value = model.App2;
            cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = model.Status;
            cmd.Parameters.Add("@FileUrl", SqlDbType.VarChar).Value = model.FileUrl;
            cmd.Parameters.Add("@id", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Connection = con;
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                int voucherid = Convert.ToInt32(cmd.Parameters["@id"].Value);

                foreach (var item in model.SettlementVoucherDetailModelList)
                {
                    if (ViewState["SettlementVoucherId"] != null)
                        int.TryParse(ViewState["SettlementVoucherId"].ToString(), out voucherid);

                    sql = "EXEC usp_InsertUpdateSettlementVoucherDetail " + voucherid + ",'" + item.StrDate + "'," + item.DailyStoreRentIncludingGST + "," + item.GSTPaidOnRent + "," + item.NetRent + "," + item.ActualCommision + "," + item.FuelComExcludingGST + "," + item.RecGSTOnFuel + "," + item.TotalFuelCommission + "," + item.CommisionDiff + "," + item.CardsReimbursement + "," + item.Debit + "," + item.Credit + "," + item.TotalCrDr + "," + item.DiffCrDr + "," + item.ActualSettlement + "," + item.TotalSettlement + "," + item.FinalSettlement + "," + item.DiffSettlements + "," + item.FairShare + "," + item.OtherCharges + "," + item.FoodOtherCredits + ",0";
                    Query.ShowResult.DMLanguage(sql);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }

        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //SettlementVoucherModel model = new SettlementVoucherModel();
            //decimal id = 0M;
            //decimal.TryParse(ViewState["SettlementVoucherId"].ToString(), out id);
            //model.SettlementVoucherId = id;
            //model.SiteId = ddlSite.SelectedValue;
            //model.VoucherNo = txtDocNo.Text;
            //model.VoucherDate = Convert.ToDateTime(txtDate.Text);
            //model.StrVoucherDate = txtDate.Text;
            //model.CreatedBy = Session["EId"].ToString();
            //model.InitiatorComment = txtApp1.Text.Trim();
            //model.IsSubmitted = true;
            //model.SettlementVoucherDetailModelList.AddRange(_SettlementList);
            //int msgCode = new SettlementVoucherProvider().SaveUpdateSettlementAdvice(model);
            //if (msgCode > 0)
            //    Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
            InsertUpdateSettlement();
            Response.Write("<script>alert('Record Save Successfully !')</script>");
        }
        protected void txtFairShare1_TextChanged(object sender, EventArgs e)
        {
            txtreim1_TextChanged(null, null);
        }
        protected void txtFoodOtherCredits2_TextChanged(object sender, EventArgs e)
        {
            txtreim2_TextChanged(null, null);
        }
        protected void txtFairShare2_TextChanged(object sender, EventArgs e)
        {
            txtreim2_TextChanged(null, null);
        }
        protected void txtFoodOtherCredits3_TextChanged(object sender, EventArgs e)
        {
            txtreim3_TextChanged(null, null);
        }
        protected void txtFairShare3_TextChanged(object sender, EventArgs e)
        {
            txtreim3_TextChanged(null, null);
        }

        protected void txtFoodOtherCredits4_TextChanged(object sender, EventArgs e)
        {
            txtreim4_TextChanged(null, null);
        }

        protected void txtFairShare4_TextChanged(object sender, EventArgs e)
        {
            txtreim4_TextChanged(null, null);
        }

        protected void btnReSubmit_Click(object sender, EventArgs e)
        {
            UpdateSalesStatus();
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
                    sql = "update Tbl_SettlementVoucher set IsReturned=0, Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SettlementVoucherID=" + SettlementVoucherId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_SettlementVoucher set IsReturned=0, Status=3,IsApproved=1,ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SettlementVoucherID=" + SettlementVoucherId;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ASA", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Settlement is approved.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;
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
                    sql = "update Tbl_SettlementVoucher set IsReturned=1,Status=1 where  SettlementVoucherID=" + SettlementVoucherId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_SettlementVoucher set IsReturned=1,Status=1 where  SettlementVoucherID=" + SettlementVoucherId;
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ASA", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Settlement is returned back to initiator.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }

        void Reset()
        {
            string str = "SA" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
            txtDocNo.Text = new SettlementVoucherProvider().GenerateDocNoBySiteId(str);
            txtSADate1.Text = txtStoreRent1.Text = txtActualCommm1.Text = txtreim1.Text = txtSettlement1.Text =
                txtFairShare1.Text = txtOtherCharges1.Text = txtFoodOtherCredits1.Text = string.Empty;
            txtSADate2.Text = txtStoreRent2.Text = txtActualCommm2.Text = txtreim2.Text = txtSettlement2.Text =
                txtFairShare2.Text = txtOtherCharges2.Text = txtFoodOtherCredits2.Text = string.Empty;
            txtSADate3.Text = txtStoreRent3.Text = txtActualCommm3.Text = txtreim3.Text = txtSettlement3.Text =
                txtFairShare3.Text = txtOtherCharges3.Text = txtFoodOtherCredits3.Text = string.Empty;
            txtSADate4.Text = txtStoreRent4.Text = txtActualCommm4.Text = txtreim4.Text = txtSettlement4.Text =
                txtFairShare4.Text = txtOtherCharges4.Text = txtFoodOtherCredits4.Text = string.Empty;
            btnAddRow1.Enabled = btnAddRow2.Enabled = btnAddRow3.Enabled = btnAddRow4.Enabled = true;
            _SettlementList = new List<SettlementVoucherDetailModel>();
            grdSettlementCalculation.DataSource = null;
            grdSettlementCalculation.DataBind();
        }
        private void DisableEnable()
        {
            btnUpdate1.Enabled = false;
            btnUpdate2.Enabled = false;
            btnUpdate3.Enabled = false;
            btnUpdate4.Enabled = false;
        }

        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update Tbl_SettlementVoucher set IsReturned=0 ,Status=4 where  SettlementVoucherID=" + SettlementVoucherId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ASA", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Settelement is forward  to next level.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + SettlementVoucherId + ",'ASA'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true; btnReSubmit.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnReSubmit.Visible = false; }
                    }
                    //DisableEnable();
                    btnReSubmit.Visible = true;
                }
                else
                {
                    btnReSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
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

                    sql = "update Tbl_SettlementVoucher set IsReturned=0,Status=2 where  SettlementVoucherID=" + SettlementVoucherId;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ASA", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Settelement is forward to next level.');", true);
                    btnApproved.Visible = false;
                    //btnReturn.Visible = false;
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
                sql = "EXEC [dbo].[usp_InsertConversation]  '1'," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ASA'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ASA' AND TransactionID=" + 1;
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