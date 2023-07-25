using Data_Access;
using IMS.Helper;
using IMS.Master;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace IMS.EOD
{
    public partial class Settlement : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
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
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] == null)
                    {
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString(); //DateTime.Now.ToString("dd-MMM-yyyy");
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        ddlSite.SelectedValue = Session["SId"].ToString();
                        string str = "SA" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new SettlementVoucherProvider().GenerateDocNoBySiteId(str);
                        BindAllSettlement();

                    }
                }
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
        private void Fillfile()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT FileUrl FROM Tbl_SettlementVoucher WHERE StrVoucherDate='" + txtDate.Text + "' AND SiteId='" + Session["SId"].ToString() + "'");
            if (srch != null)
            {
                dlImg.DataSource = srch;
                dlImg.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        private void BindAllSettlement()
        {
            sql = "EXEC usp_GetSettlementList '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grdSettlementCalculation.DataSource = dt;
                grdSettlementCalculation.DataBind();
                Fillfile();
                decimal finalsettlrmrnt = 0M;
                TextBox lblFSoldAmt = (TextBox)grdSettlementCalculation.FooterRow.FindControl("txtTotalfinal");
                foreach (GridViewRow item in grdSettlementCalculation.Rows)
                {
                    Label lbl = (Label)item.FindControl("lblFinalSettlement");
                    if (lbl.Text != "")
                    {
                        finalsettlrmrnt += Convert.ToDecimal(lbl.Text);
                    }
                    //finalsettlrmrnt += Convert.ToDecimal(((Label)item.FindControl("lblFinalSettlement")).Text);
                    lblFSoldAmt.Text = finalsettlrmrnt.ToString();
                }
            }



            //SettlementVoucherModel model = new SettlementVoucherProvider().GetAllSettlementRecord(Convert.ToDateTime(txtDate.Text));
            //if (model != null)
            //{
            //    _SettlementList = model.SettlementVoucherDetailModelList;
            //    grdSettlementCalculation.DataSource = _SettlementList;
            //    grdSettlementCalculation.DataBind();
            //}
        }
        void GetSettlementRecord(decimal id)
        {
            SettlementVoucherModel model = new SettlementVoucherProvider().GetSettlementRecord(id, Session["SId"].ToString());

            if (model != null)
            {
                bool isSubmitted = model.IsSubmitted;
                txtDocNo.Text = model.VoucherNo;
                txtApp1.Text = model.InitiatorComment;
                ddlSite.SelectedValue = model.SiteId;
                _SettlementList = model.SettlementVoucherDetailModelList;
                int i = 0;
                if (isSubmitted)
                {
                    btnSubmit.Visible = false;
                    btnSaveUpdate.Visible = false;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnSaveUpdate.Visible = true;
                }
                decimal FinalSettlement = 0M;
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
                        //item.RunningDiff = item.FinalSettlement - item.ActualSettlement;
                        if (txtSettlement1.Text != null && txtSettlement1.Text != "")
                            item.RunningDiff = (item.FinalSettlement - Convert.ToDecimal(txtSettlement1.Text));
                        else
                            item.RunningDiff = item.FinalSettlement;
                        grdSettlementCalculation.DataSource = _SettlementList;
                        grdSettlementCalculation.DataBind();
                        btnAddRow1.Enabled = false;
                        FinalSettlement = FinalSettlement + item.ActualSettlement;
                        hdn1SettlementVoucherDetailID.Value = item.SettlementVoucherDetailID.ToString();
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
                        //item.RunningDiff = item.FinalSettlement - item.ActualSettlement;
                        if (txtSettlement2.Text != null && txtSettlement2.Text != "")
                            item.RunningDiff = (item.FinalSettlement - Convert.ToDecimal(txtSettlement2.Text));
                        else
                            item.RunningDiff = item.FinalSettlement;

                        //item.RunningDiff = (item.FinalSettlement - Convert.ToDecimal(txtSettlement2.Text));
                        grdSettlementCalculation.DataSource = _SettlementList;
                        grdSettlementCalculation.DataBind();
                        btnAddRow2.Enabled = false;
                        FinalSettlement = FinalSettlement + item.ActualSettlement;
                        HiddenField2.Value = item.SettlementVoucherDetailID.ToString();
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
                        item.RunningDiff = item.FinalSettlement - item.ActualSettlement;
                        grdSettlementCalculation.DataSource = _SettlementList;
                        grdSettlementCalculation.DataBind();
                        btnAddRow3.Enabled = false;
                        FinalSettlement = FinalSettlement + item.ActualSettlement;
                        HiddenField3.Value = item.SettlementVoucherDetailID.ToString();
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
                        item.RunningDiff = item.FinalSettlement - item.ActualSettlement;
                        grdSettlementCalculation.DataSource = _SettlementList;
                        grdSettlementCalculation.DataBind();
                        btnAddRow4.Enabled = false;
                        FinalSettlement = FinalSettlement + item.ActualSettlement;
                        HiddenField4.Value = item.SettlementVoucherDetailID.ToString();
                        i++;
                    }

                }
                txtTotalSettlement.Text = FinalSettlement.ToString();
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
                    settlementInfo.RunningDiff = finalSettlement - actualSettlement;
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
                    decimal.TryParse(ViewState["FinalSettlement2"].ToString(), out finalSettlement);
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
                    settlementInfo.RunningDiff = finalSettlement - actualSettlement;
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
                    settlementInfo.RunningDiff = finalSettlement - actualSettlement;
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
                    settlementInfo.RunningDiff = finalSettlement - actualSettlement;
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
            ViewState["NetRent1"] = netRent.ToString("#.##");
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

                            if (item.ItemName == "Diesel")
                            {
                                commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("Regular Gasoline (Bronze)"))
                            {
                                commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("V-Power Diesel"))
                            {
                                commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("V-Power (Supreme Gasoline)"))
                            {
                                CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("Midgrade (Silver)"))
                            {
                                commOnMidgrade = (item.Quantity * item.CommissionRate) / 100;
                            }
                        }
                        decimal.TryParse(txtActualCommm1.Text, out actualComm);
                        fuelCommisionExGST = commOnDiesel + commOnRegGasoline + commOnMidgrade + commVDiesel + CommVGasoline;
                        gstRecOnFuelComm = (fuelCommisionExGST * 5) / 100;
                        totalFuelCommission = fuelCommisionExGST + gstRecOnFuelComm;
                        differenceComm = totalFuelCommission - actualComm;
                        ViewState["FuelCommisionExGST1"] = fuelCommisionExGST.ToString("#.##");
                        ViewState["GstRecOnFuelComm1"] = gstRecOnFuelComm.ToString("#.##");
                        ViewState["TotalFuelCommission1"] = totalFuelCommission.ToString("#.##");
                        ViewState["DifferenceComm1"] = differenceComm.ToString("#.##");
                    }
                }
            }
        }
        protected void txtreim1_TextChanged(object sender, EventArgs e)
        {
            decimal creditAmount = 0M, debitAmount = 0M, airMilesAmount = 0M, creditdebitAmount = 0M, totalSettlement = 0M, finalSettlement = 0M,
                differenceCrDr = 0M, cardReim = 0M, fairShare = 0M, foodOtherCr = 0M, TotalFuelSale = 0M, RantWithGST = 0M, OtherCharge = 0M, FuelCommisition = 0M;
            string date = DateTime.Now.ToString("dd-MM-yyyy");

            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M;

            if (!string.IsNullOrWhiteSpace(txtSADate1.Text))
                date = txtSADate1.Text.Trim();
            TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
            if (result != null)
            {
                SalesDocVoucherModel resultFuel = new SettlementVoucherProvider().GetFuelSaleDetails(Convert.ToDateTime(date), Session["SId"].ToString());
                List<SalesDocVoucherDetailModel> list = new List<SalesDocVoucherDetailModel>();
                if (resultFuel != null)
                {
                    list = resultFuel.SalesDocVoucherTenderDetailModelList.ToList();
                }
                foreach (var item in list)
                {
                    pkItemId = item.Pk_ItemId;
                    itemName = item.ItemName;
                    TotalFuelSale += item.NetAmount;

                    if (item.ItemName == "Diesel")
                    {
                        commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("Regular Gasoline (Bronze)"))
                    {
                        commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("V-Power Diesel"))
                    {
                        commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("V-Power (Supreme Gasoline)"))
                    {
                        CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("Midgrade (Silver)"))
                    {
                        commOnMidgrade = (item.Quantity * item.CommissionRate) / 100;
                    }
                }
                if (txtStoreRent1.Text != "")
                    RantWithGST = Convert.ToDecimal(txtStoreRent1.Text);
                if (txtOtherCharges1.Text != "")
                    OtherCharge = Convert.ToDecimal(txtOtherCharges1.Text);
                double fuel = Convert.ToDouble(CommVGasoline + commVDiesel);
                fuelCommisionExGST = (commOnDiesel + commOnRegGasoline + commOnMidgrade) + Convert.ToDecimal(fuel);

                decimal.TryParse(txtreim1.Text, out cardReim);
                decimal.TryParse(txtFairShare1.Text, out fairShare);
                decimal.TryParse(txtFoodOtherCredits1.Text, out foodOtherCr);
                decimal.TryParse(txtActualCommm1.Text, out FuelCommisition);
                creditAmount = result.Credit;
                debitAmount = result.Debit;
                creditdebitAmount = creditAmount + debitAmount;
                differenceCrDr = cardReim - creditdebitAmount;
                totalSettlement = creditdebitAmount + airMilesAmount;

                ////double a = Convert.ToDouble(TotalFuelSale + RantWithGST + OtherCharge); change on 8/11/2022
                //double a = Convert.ToDouble(TotalFuelSale + RantWithGST );
                ////double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST + foodOtherCr);
                //double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST);
                //double c = a - b;
                //double d = Convert.ToDouble(differenceCrDr + fairShare + foodOtherCr);





                ////finalSettlement = (totalSettlement - differenceCrDr) - (fairShare + foodOtherCr);
                //finalSettlement = Convert.ToDecimal(c - d); //(TotalFuelSale + RantWithGST + OtherCharge) - (creditAmount + debitAmount + fuelCommisionExGST + foodOtherCr);


                double a = Convert.ToDouble(TotalFuelSale + RantWithGST);
                //double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST);
                double b = Convert.ToDouble(creditAmount + debitAmount + FuelCommisition);
                double c = a - b;
                double d = Convert.ToDouble(differenceCrDr + fairShare + foodOtherCr);
                finalSettlement = Convert.ToDecimal(c - d);


                ViewState["Debit1"] = debitAmount.ToString("#.##");
                ViewState["Credit1"] = creditAmount.ToString("#.##");
                ViewState["TotSettlement1"] = totalSettlement.ToString("#.##");
                ViewState["CrDr1"] = creditdebitAmount.ToString("#.##");
                ViewState["DifferenceOfCrandDr1"] = (differenceCrDr).ToString("#.##");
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
            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M,
                TotalFuelSale = 0M, RantWithGST = 0M, OtherCharge = 0M, FuelCommisition = 0M;
            if (!string.IsNullOrWhiteSpace(txtSADate2.Text))
                date = txtSADate2.Text.Trim();
            TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
            if (result != null)
            {
                SalesDocVoucherModel resultFuel = new SettlementVoucherProvider().GetFuelSaleDetails(Convert.ToDateTime(date), Session["SId"].ToString());
                List<SalesDocVoucherDetailModel> list = new List<SalesDocVoucherDetailModel>();
                if (resultFuel != null)
                {
                    list = resultFuel.SalesDocVoucherTenderDetailModelList.ToList();
                }
                foreach (var item in list)
                {
                    pkItemId = item.Pk_ItemId;
                    itemName = item.ItemName;
                    TotalFuelSale += item.NetAmount;

                    if (item.ItemName == "Diesel")
                    {
                        commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("Regular Gasoline (Bronze)"))
                    {
                        commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("V-Power Diesel"))
                    {
                        commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("V-Power (Supreme Gasoline)"))
                    {
                        CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("Midgrade (Silver)"))
                    {
                        commOnMidgrade = (item.Quantity * item.CommissionRate) / 100;
                    }
                }
                if (txtStoreRent2.Text != "")
                    RantWithGST = Convert.ToDecimal(txtStoreRent2.Text);
                if (txtOtherCharges2.Text != "")
                    OtherCharge = Convert.ToDecimal(txtOtherCharges2.Text);
                double fuel = Convert.ToDouble(CommVGasoline + commVDiesel);
                fuelCommisionExGST = (commOnDiesel + commOnRegGasoline + commOnMidgrade) + Convert.ToDecimal(fuel);
                decimal.TryParse(txtreim2.Text, out cardReim);
                decimal.TryParse(txtFairShare2.Text, out fairShare);
                decimal.TryParse(txtFoodOtherCredits2.Text, out foodOtherCr);
                decimal.TryParse(txtActualCommm2.Text, out FuelCommisition);
                creditAmount = result.Credit;
                debitAmount = result.Debit;
                creditdebitAmount = creditAmount + debitAmount;
                differenceCrDr = cardReim - creditdebitAmount;
                totalSettlement = creditdebitAmount + airMilesAmount;

                //double a = Convert.ToDouble(TotalFuelSale + RantWithGST + OtherCharge);
                //double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST + foodOtherCr);
                //double c = a - b;
                //double d = Convert.ToDouble(cardReim - creditdebitAmount);
                //finalSettlement = Convert.ToDecimal(c - d);//(totalSettlement - differenceCrDr) - (fairShare + foodOtherCr);

                double a = Convert.ToDouble(TotalFuelSale + RantWithGST);
                //double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST);
                double b = Convert.ToDouble(creditAmount + debitAmount + FuelCommisition);
                double c = a - b;
                double d = Convert.ToDouble(differenceCrDr + fairShare + foodOtherCr);
                finalSettlement = Convert.ToDecimal(c - d);

                ViewState["Debit2"] = debitAmount.ToString("#.##");
                ViewState["Credit2"] = creditAmount.ToString("#.##");
                ViewState["TotSettlement2"] = totalSettlement.ToString("#.##");
                ViewState["CrDr2"] = creditdebitAmount.ToString("#.##");
                ViewState["DifferenceOfCrandDr2"] = (differenceCrDr).ToString("#.##");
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

                            if (item.ItemName == "Diesel")
                            {
                                commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("Regular Gasoline (Bronze)"))
                            {
                                commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("V-Power Diesel"))
                            {
                                commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("V-Power (Supreme Gasoline)"))
                            {
                                CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("Midgrade (Silver)"))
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

                            if (item.ItemName == "Diesel")
                            {
                                commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("Regular Gasoline (Bronze)"))
                            {
                                commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("V-Power Diesel"))
                            {
                                commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("V-Power (Supreme Gasoline)"))
                            {
                                CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("Midgrade (Silver)"))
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
            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M,
               TotalFuelSale = 0M, RantWithGST = 0M, OtherCharge = 0M, FuelCommisition = 0M;
            if (!string.IsNullOrWhiteSpace(txtSADate3.Text))
                date = txtSADate3.Text.Trim();
            TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
            if (result != null)
            {
                SalesDocVoucherModel resultFuel = new SettlementVoucherProvider().GetFuelSaleDetails(Convert.ToDateTime(date), Session["SId"].ToString());
                List<SalesDocVoucherDetailModel> list = new List<SalesDocVoucherDetailModel>();
                if (resultFuel != null)
                {
                    list = resultFuel.SalesDocVoucherTenderDetailModelList.ToList();
                }
                foreach (var item in list)
                {
                    pkItemId = item.Pk_ItemId;
                    itemName = item.ItemName;
                    TotalFuelSale += item.NetAmount;

                    if (item.ItemName == "Diesel")
                    {
                        commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("Regular Gasoline (Bronze)"))
                    {
                        commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("V-Power Diesel"))
                    {
                        commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("V-Power (Supreme Gasoline)"))
                    {
                        CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("Midgrade (Silver)"))
                    {
                        commOnMidgrade = (item.Quantity * item.CommissionRate) / 100;
                    }
                }
                if (txtStoreRent3.Text != "")
                    RantWithGST = Convert.ToDecimal(txtStoreRent3.Text);
                if (txtOtherCharges3.Text != "")
                    OtherCharge = Convert.ToDecimal(txtOtherCharges3.Text);
                double fuel = Convert.ToDouble(CommVGasoline + commVDiesel);
                fuelCommisionExGST = (commOnDiesel + commOnRegGasoline + commOnMidgrade) + Convert.ToDecimal(fuel);

                decimal.TryParse(txtreim3.Text, out cardReim);
                decimal.TryParse(txtFairShare3.Text, out fairShare);
                decimal.TryParse(txtFoodOtherCredits3.Text, out foodOtherCr);
                decimal.TryParse(txtActualCommm3.Text, out FuelCommisition);
                creditAmount = result.Credit;
                debitAmount = result.Debit;
                creditdebitAmount = creditAmount + debitAmount;
                differenceCrDr = cardReim - creditdebitAmount;
                totalSettlement = creditdebitAmount + airMilesAmount;

                //double a = Convert.ToDouble(TotalFuelSale + RantWithGST + OtherCharge);
                //double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST + foodOtherCr);
                //double c = a - b;
                //double d = Convert.ToDouble(cardReim - creditdebitAmount);
                //finalSettlement = Convert.ToDecimal(c - d); //(totalSettlement - differenceCrDr) - (fairShare + foodOtherCr);
                double a = Convert.ToDouble(TotalFuelSale + RantWithGST);
                //double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST);
                double b = Convert.ToDouble(creditAmount + debitAmount + FuelCommisition);
                double c = a - b;
                double d = Convert.ToDouble(differenceCrDr + fairShare + foodOtherCr);
                finalSettlement = Convert.ToDecimal(c - d);

                ViewState["Debit3"] = debitAmount.ToString("#.##");
                ViewState["Credit3"] = creditAmount.ToString("#.##");
                ViewState["TotSettlement3"] = totalSettlement.ToString("#.##");
                ViewState["CrDr3"] = creditdebitAmount.ToString("#.##");
                ViewState["DifferenceOfCrandDr3"] = (differenceCrDr).ToString("#.##");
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

                            if (item.ItemName == "Diesel")
                            {
                                commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("Regular Gasoline (Bronze)"))
                            {
                                commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("V-Power Diesel"))
                            {
                                commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("V-Power (Supreme Gasoline)"))
                            {
                                CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                            }
                            else if (item.ItemName.Contains("Midgrade (Silver)"))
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
            decimal pkItemId = 0M;
            string itemName = string.Empty;
            decimal fuelCommisionExGST = 0M, commOnDiesel = 0M, commOnRegGasoline = 0M, commOnMidgrade = 0M, commVDiesel = 0M, CommVGasoline = 0M,
                TotalFuelSale = 0M, RantWithGST = 0M, OtherCharge = 0M, FuelCommisition = 0M;

            if (!string.IsNullOrWhiteSpace(txtSADate4.Text))
                date = txtSADate4.Text.Trim();
            TenderDetailModel result = new SettlementVoucherProvider().GetTenderVoucherDetails(date, Session["SId"].ToString());
            if (result != null)
            {

                SalesDocVoucherModel resultFuel = new SettlementVoucherProvider().GetFuelSaleDetails(Convert.ToDateTime(date), Session["SId"].ToString());
                List<SalesDocVoucherDetailModel> list = new List<SalesDocVoucherDetailModel>();
                if (result != null)
                {
                    list = resultFuel.SalesDocVoucherTenderDetailModelList.ToList();
                }
                foreach (var item in list)
                {
                    pkItemId = item.Pk_ItemId;
                    itemName = item.ItemName;
                    TotalFuelSale += item.NetAmount;

                    if (item.ItemName == "Diesel")
                    {
                        commOnDiesel = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("Regular Gasoline (Bronze)"))
                    {
                        commOnRegGasoline = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("V-Power Diesel"))
                    {
                        commVDiesel = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("V-Power (Supreme Gasoline)"))
                    {
                        CommVGasoline = (item.Quantity * item.CommissionRate) / 100;
                    }
                    else if (item.ItemName.Contains("Midgrade (Silver)"))
                    {
                        commOnMidgrade = (item.Quantity * item.CommissionRate) / 100;
                    }
                }
                if (txtStoreRent3.Text != "")
                    RantWithGST = Convert.ToDecimal(txtStoreRent3.Text);
                if (txtOtherCharges3.Text != "")
                    OtherCharge = Convert.ToDecimal(txtOtherCharges3.Text);
                double fuel = Convert.ToDouble(CommVGasoline + commVDiesel);
                fuelCommisionExGST = (commOnDiesel + commOnRegGasoline + commOnMidgrade) + Convert.ToDecimal(fuel);

                decimal.TryParse(txtreim4.Text, out cardReim);
                decimal.TryParse(txtFairShare4.Text, out fairShare);
                decimal.TryParse(txtFoodOtherCredits4.Text, out foodOtherCr);
                decimal.TryParse(txtActualCommm4.Text, out FuelCommisition);
                creditAmount = result.Credit;
                debitAmount = result.Debit;
                creditdebitAmount = creditAmount + debitAmount;
                differenceCrDr = cardReim - creditdebitAmount;
                totalSettlement = creditdebitAmount + airMilesAmount;

                //double a = Convert.ToDouble(TotalFuelSale + RantWithGST + OtherCharge);
                //double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST + foodOtherCr);
                //double c = a - b;
                //double d = Convert.ToDouble(cardReim - creditdebitAmount);

                double a = Convert.ToDouble(TotalFuelSale + RantWithGST);
                //double b = Convert.ToDouble(creditAmount + debitAmount + fuelCommisionExGST);
                double b = Convert.ToDouble(creditAmount + debitAmount + FuelCommisition);
                double c = a - b;
                double d = Convert.ToDouble(differenceCrDr + fairShare + foodOtherCr);
                finalSettlement = Convert.ToDecimal(c - d);

                ViewState["Debit4"] = debitAmount.ToString("#.##");
                ViewState["Credit4"] = creditAmount.ToString("#.##");
                ViewState["TotSettlement4"] = totalSettlement.ToString("#.##");
                ViewState["CrDr4"] = creditdebitAmount.ToString("#.##");
                ViewState["DifferenceOfCrandDr4"] = (differenceCrDr).ToString("#.##");
                ViewState["FinalSettlement4"] = finalSettlement.ToString("#.##"); //finalSettlement.ToString("#.##");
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
                    BindAllSettlement();
                    btnSubmit.Visible = true;
                    DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetFileUrlInSettlement " + settlementId + "");
                    fileurl.HRef = dt.Rows[0]["Fileurl"].ToString();
                }
                else
                {
                    GetSettlementRecord(settlementId);
                    BindAllSettlement();
                    btnSubmit.Visible = false;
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
        protected void btnSaveUpdate_Click(object sender, EventArgs e)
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

            string filePath = "";
            string file = "";
            string fileName = null;
            if (flUploadImage != null)
            {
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

                                filePath = Path.Combine(Server.MapPath("/FileUpload/Settlement/".Trim()), imgName);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                            }
                        }
                    }
                }
            }



            //string fileName = Settlementfile.PostedFile.FileName.ToString().Substring(Settlementfile.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //string filePath = Path.Combine(Server.MapPath("/FileUpload/Settlement/".Trim()), fileName);
            //if (File.Exists(filePath))
            //    File.Delete(filePath);
            //if (fileName != null && fileName != "")
            //    Settlementfile.PostedFile.SaveAs(filePath);

            decimal id = 0M;
            if (ViewState["SettlementVoucherId"] != null)
                decimal.TryParse(ViewState["SettlementVoucherId"].ToString(), out id);
            model.SettlementVoucherId = id;
            model.SiteId = ddlSite.SelectedValue;
            model.VoucherNo = txtDocNo.Text;
            model.VoucherDate = Convert.ToDateTime(txtDate.Text);
            model.StrVoucherDate = txtDate.Text;
            model.CreatedBy = Session["EId"].ToString();
            model.InitiatorComment = txtApp1.Text.Trim();
            model.IsSubmitted = false;
            model.App1 = arr[0].ToString();
            model.App2 = arr[1].ToString();
            model.Status = 0;
            model.FileUrl = filePath;
            model.SettlementVoucherDetailModelList.AddRange(_SettlementList);
            int msgCode = new SettlementVoucherProvider().SaveUpdateSettlementAdvice(model);
            if (msgCode > 0)
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
            Query.ShowResult.FetchDataTable("EXEC usp_InsertFileInSettlement  '" + fileName + "','" + txtDate.Text + "'");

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
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SettlementVoucherModel model = new SettlementVoucherModel();
            decimal id = 0M;
            decimal.TryParse(ViewState["SettlementVoucherId"].ToString(), out id);
            model.SettlementVoucherId = id;
            model.SiteId = ddlSite.SelectedValue;
            model.VoucherNo = txtDocNo.Text;
            model.VoucherDate = Convert.ToDateTime(txtDate.Text);
            model.StrVoucherDate = txtDate.Text;
            model.CreatedBy = Session["EId"].ToString();
            model.InitiatorComment = txtApp1.Text.Trim();
            model.IsSubmitted = true;

            model.SettlementVoucherDetailModelList.AddRange(_SettlementList);
            int msgCode = new SettlementVoucherProvider().SaveUpdateSettlementAdvice(model);
            if (msgCode > 0)
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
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
        private void DeleteSettlementDetail(decimal SettlementVoucherDetailID)
        {
            try
            {
                sql = "EXEC usp_DeleteSettlementVoucherDetail " + SettlementVoucherDetailID + "";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                Reset();
                txtDate_TextChanged(null, null);
                Response.Write("<script>alert('Settlement Detail Deleted Successfully ')</script>");
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void btndelete1_Click(object sender, EventArgs e)
        {
            DeleteSettlementDetail(Convert.ToDecimal(hdn1SettlementVoucherDetailID.Value));
        }
        protected void btndelete2_Click(object sender, EventArgs e)
        {
            DeleteSettlementDetail(Convert.ToDecimal(HiddenField2.Value));
        }
        protected void btndelete3_Click(object sender, EventArgs e)
        {
            DeleteSettlementDetail(Convert.ToDecimal(HiddenField3.Value));
        }
        protected void btndelete4_Click(object sender, EventArgs e)
        {
            DeleteSettlementDetail(Convert.ToDecimal(HiddenField4.Value));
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
    }
}