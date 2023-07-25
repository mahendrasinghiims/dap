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

namespace IMS.EOD
{
    public partial class SettlementAdvice : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        decimal SettlementPk_Id = 0M;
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
                        btnSubmit.Style["display"] = "inline-block";
                        dvAppInit.Style["display"] = "inline-block";
                        txtInit.ReadOnly = false;
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        GetTenderDetails();
                        string str = "SA" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new SettlementVoucherProvider().GenerateDocNoBySiteId(str);
                        SettlementId();
                        GetFuelSaleDetails();
                    }
                    else
                    {
                        dvAppInit.Style["display"] = "inline-block";
                        dvApp1.Style["display"] = "inline-block";
                        dvApp2.Style["display"] = "inline-block";
                        dvApp3.Style["display"] = "inline-block";
                        sql = "";
                        sql = "SELECT * FROM [tbl_SettlementAdvice] WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "' AND SiteID='"+Session["SId"].ToString()+"'";
                        if (DataReader != null) DataReader.Close();
                        DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (DataReader.Read())
                        {
                            txtDocNo.Text = DataReader["SettlementId"].ToString();
                            txtDate.Text = Convert.ToDateTime(DataReader["SettlementDate"].ToString()).ToString("dd-MMM-yyyy");
                            txtSA1.Text = Convert.ToDouble(DataReader["DailyStoreRentIncludingGst"].ToString()).ToString("0.000");
                            txtSA2.Text = Convert.ToDouble(DataReader["ActualCommission"].ToString()).ToString("0.000");
                            txtSA3.Text = Convert.ToDouble(DataReader["CardsReimbursements"].ToString()).ToString("0.000");
                            txtSA4.Text = Convert.ToDouble(DataReader["ActualSettlement"].ToString()).ToString("0.000");
                            txtSA5.Text = Convert.ToDouble(DataReader["FairShare"].ToString()).ToString("0.000");
                            txtInit.Text = DataReader["InitiateComment"].ToString();
                            txtApp1.Text = DataReader["App1Comment"].ToString();
                            txtApp2.Text = DataReader["App2Comment"].ToString();
                            txtApp3.Text = DataReader["App3Comment"].ToString();
                            ViewState["_Status"] = DataReader["Status"].ToString().Trim();
                            ViewState["_SCount"] = null;
                            if (DataReader["App1"].ToString().Trim() != "" && DataReader["App1"].ToString().Trim() != "0")
                            {
                                ViewState["_SCount"] = "1";
                            }
                            if (DataReader["App2"].ToString().Trim() != "" && DataReader["App2"].ToString().Trim() != "0")
                            {
                                ViewState["_SCount"] = "2";
                            }
                            if (DataReader["App3"].ToString().Trim() != "" && DataReader["App3"].ToString().Trim() != "0")
                            {
                                ViewState["_SCount"] = "3";
                            }
                            if (DataReader["App4"].ToString().Trim() != "" && DataReader["App4"].ToString().Trim() != "0")
                            {
                                ViewState["_SCount"] = "4";
                            }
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
                            else if ((DataReader["Status"].ToString().Trim() == "12" || DataReader["Status"].ToString().Trim() == "13" || DataReader["Status"].ToString().Trim() == "14") && DataReader["InitiateBy"].ToString().Trim() == Session["EId"].ToString().Trim())
                            {
                                txtInit.ReadOnly = false;
                                btnSubmit.Style["display"] = "none";
                                btnApproved.Style["display"] = "none";
                                btnReturn.Style["display"] = "none";
                                btnReSubmit.Style["display"] = "inline-block";
                            }
                            DataReader.Close();
                        }
                        //if (DataReader != null) DataReader.Close();
                        //sql = "";
                        //sql = "SELECT * FROM [tbl_SettlementAdviceDetail] WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'";
                        //DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        //if (dt != null)
                        //{
                        //    gvDetail.DataSource = dt;
                        //    gvDetail.DataBind();
                        //    dt.Dispose(); dt.Clear(); dt = null;
                        //}
                    }
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            if (txtDate.Text.Trim() != "" && ViewState["SettlementPk_Id"].ToString() == "")
            {
                SaveUpdateSettlementAdvice(btnSubmit, e);
            }
            else
            {
                // DateTime date = Convert.ToDateTime(txtDate.Text);
                string month = Convert.ToDateTime(txtDate.Text).ToString("MMMM");
                Response.Write("<script>alert('" + "Already submitted record for " + month + "')</script>");
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && txtDate.Text.Trim() != "")
            {
                SaveUpdateSettlementAdvice(btnAdd, e);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Site And Date');", true);
            }
        }
        public void SaveUpdateSettlementAdvice(object sender, EventArgs e)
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
            SettlementAdviceModel settlementAdviceModel = new SettlementAdviceModel();
            Button clickedButton = sender as Button;

            if (clickedButton == null) // just to be on the safe side
                return;

            if (clickedButton.ID == "btnAdd")
            {
                settlementAdviceModel.Status = 0;
            }
            else if (clickedButton.ID == "btnSubmit")
            {
                settlementAdviceModel.Status = 1;
            }
            decimal dailyStoreRentIncludingGst = 0M, actualCommission = 0M, cardsReimbursements = 0M, actualSettlement = 0M,
                    fairShare = 0M, totalCrDr = 0M, debit = 0M, credit = 0M, airMiles = 0M, totalSettlement = 0M;
            decimal.TryParse(txtSA1.Text, out dailyStoreRentIncludingGst);
            decimal.TryParse(txtSA2.Text, out actualCommission);
            decimal.TryParse(txtSA3.Text, out cardsReimbursements);
            decimal.TryParse(txtSA4.Text, out actualSettlement);
            decimal.TryParse(txtSA5.Text, out fairShare);
            decimal.TryParse(txtCrDr.Text, out totalCrDr);
            decimal.TryParse(txtDebit.Text, out debit);
            decimal.TryParse(txtCredit.Text, out credit);
            decimal.TryParse(txtAirMiles.Text, out airMiles);
            decimal.TryParse(txtTotSettlement.Text, out totalSettlement);

            settlementAdviceModel.SettlementId = txtDocNo.Text.Trim();
            settlementAdviceModel.SettlementDate = Convert.ToDateTime(txtDate.Text);
            settlementAdviceModel.DailyStoreRentIncludingGst = dailyStoreRentIncludingGst;
            settlementAdviceModel.ActualCommission = actualCommission;
            settlementAdviceModel.CardsReimbursements = cardsReimbursements;
            settlementAdviceModel.ActualSettlement = actualSettlement;
            settlementAdviceModel.FairShare = fairShare;
            if (Session["EId"].ToString() != "")
                settlementAdviceModel.InitiateBy = Session["EId"].ToString();
            settlementAdviceModel.InitiateComment = txtInit.Text.Trim();
            settlementAdviceModel.App1 =arr[0].ToString();
            settlementAdviceModel.App1Comment = "";
            settlementAdviceModel.App2 = arr[1].ToString();
            settlementAdviceModel.App2Comment = "";
            settlementAdviceModel.App3 = "0";
            settlementAdviceModel.App3Comment = "";
            settlementAdviceModel.App4 = "0";
            settlementAdviceModel.App4Comment = "";
            settlementAdviceModel.App5 = "0";
            settlementAdviceModel.App5Comment = "";
            settlementAdviceModel.PrintComment = "";

            settlementAdviceModel.Site = ddlSite.SelectedItem.Text;
            settlementAdviceModel.Debit = debit;
            settlementAdviceModel.Credit = credit;
            settlementAdviceModel.AirMiles = airMiles;
            settlementAdviceModel.TotalCrDr = totalCrDr;
            settlementAdviceModel.TotalSettlement = totalSettlement;
            if (Session["VId"].ToString() != "")
                settlementAdviceModel.CompId = Session["VId"].ToString();
            settlementAdviceModel.SiteId = ddlSite.SelectedValue;
            var msgCode = new SettlementAdviceProvider().SaveUpdateSettlementAdvice(settlementAdviceModel);
            Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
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
                txtDiffinSettlement.Text = difference.ToString("#.##");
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
                txtAirMiles.Text = airMilesAmount.ToString("#.##");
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
                var list = result.SalesDocVoucherTenderDetailModelList;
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
        }
        public decimal SettlementId()
        {
            if (!string.IsNullOrEmpty(txtDate.Text))
            {
                DateTime datetime = Convert.ToDateTime(txtDate.Text);
                var firstDayOfMonth = new DateTime(datetime.Year, datetime.Month, 1);
                var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                SettlementPk_Id = new SettlementAdviceProvider().GetSettlementAdviceId(firstDayOfMonth, lastDayOfMonth, ddlSite.SelectedValue);
            }
            ViewState["SettlementPk_Id"] = SettlementPk_Id;
            GetSettlementDetails();
            return SettlementPk_Id;
        }
        public void GetSettlementDetails()
        {
            if (ViewState["SettlementPk_Id"].ToString() != "")
            {
                SettlementPk_Id = Convert.ToDecimal(ViewState["SettlementPk_Id"]);
                SettlementAdviceModel result = new SettlementAdviceProvider().GetSettlementAdviceDetailById(SettlementPk_Id);
                if (result != null)
                {
                    txtDocNo.Text = result.SettlementId;
                    txtSA1.Text = result.DailyStoreRentIncludingGst.ToString("#.##");
                    txtSA2.Text = result.ActualCommission.ToString("#.##");
                    txtSA3.Text = result.CardsReimbursements.ToString("#.##");
                    txtSA4.Text = result.ActualSettlement.ToString("#.##");
                    txtSA5.Text = result.FairShare.ToString("#.##");
                    txtCredit.Text = result.Credit.ToString("#.##");
                    txtDebit.Text = result.Debit.ToString("#.##");
                    txtCrDr.Text = result.TotalCrDr.ToString("#.##");
                    txtTotSettlement.Text = result.TotalSettlement.ToString("#.##");
                    txtAirMiles.Text = result.AirMiles.ToString("#.##");
                    ddlSite.SelectedValue = result.SiteId;
                    txtInit.Text = result.InitiateComment;
                }
            }
        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            if (ViewState["_Status"].ToString() == "0")
            {
                if (ViewState["_SCount"].ToString() != "1")
                {
                    Query.ShowResult.DMLanguage("UPDATE [tbl_SettlementAdvice] SET [Status]='2',App1Comment='" + txtApp1.Text.Trim().Replace("'", "''") + "',App1Date='" + DateTime.Now + "' WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Successfully forwarded to next level.');", true);
                    lblMsg.Text = "Successfully forwarded to next level.";
                }
                else
                {
                    Query.ShowResult.DMLanguage("UPDATE [tbl_SettlementAdvice] SET [Status]='7',App1Comment='" + txtApp1.Text.Trim().Replace("'", "''") + "',App1Date='" + DateTime.Now + "',[PrintComment]='" + txtApp1.Text.Trim().Replace("'", "''") + "',[PrintDate]='" + DateTime.Now + "' WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Successfully Approved.');", true);
                    lblMsg.Text = "Successfully Approved.";
                }
            }
            else if (ViewState["_Status"].ToString() == "2")
            {
                if (ViewState["_SCount"].ToString() != "2")
                {
                    Query.ShowResult.DMLanguage("UPDATE [tbl_SettlementAdvice] SET [Status]='3',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Successfully forwarded to next level.');", true);
                    lblMsg.Text = "Successfully forwarded to next level.";
                }
                else
                {
                    Query.ShowResult.DMLanguage("UPDATE [tbl_SettlementAdvice] SET [Status]='7',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "',[PrintComment]='" + txtApp2.Text.Trim().Replace("'", "''") + "',[PrintDate]='" + DateTime.Now + "' WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Successfully Approved.');", true);
                    lblMsg.Text = "Successfully Approved.";
                }
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                if (ViewState["_SCount"].ToString() != "3")
                {
                    Query.ShowResult.DMLanguage("UPDATE [tbl_SettlementAdvice] SET [Status]='4',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Successfully forwarded to next level.');", true);
                    lblMsg.Text = "Successfully forwarded to next level.";
                }
                else
                {
                    Query.ShowResult.DMLanguage("UPDATE [tbl_SettlementAdvice] SET [Status]='7',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "',[PrintComment]='" + txtApp3.Text.Trim().Replace("'", "''") + "',[PrintDate]='" + DateTime.Now + "' WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Successfully Approved.');", true);
                    lblMsg.Text = "Successfully Approved.";
                }
            }
            else if (ViewState["_Status"].ToString() == "4")
            {
                //if (ViewState["_SCount"].ToString() != "4")
                //{
                //    Query.ShowResult.DMLanguage("UPDATE [tbl_SettlementAdvice] SET [Status]='5',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "' WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'");
                //}
                //else
                //{
                //    Query.ShowResult.DMLanguage("UPDATE [tbl_SettlementAdvice] SET [Status]='7',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "',[PrintComment]='" + txtApp4.Text.Trim().Replace("'", "''") + "',[PrintDate]='" + DateTime.Now + "' WHERE [SettlementId]='" + Request.QueryString["VId"].ToString() + "'");
                //}
            }
        }
        protected void btnReturn_Click(object sender, EventArgs e)
        {

        }
        protected void btnReSubmit_Click(object sender, EventArgs e)
        {
        }
        protected void txtCrDr_TextChanged(object sender, EventArgs e)
        {
            //txtCredit.Text = (Convert.ToDouble(txtCrDr.Text.Trim() != "" ? txtCrDr.Text : "0.000") - Convert.ToDouble(txtDebit.Text.Trim() != "" ? txtDebit.Text : "0.000")).ToString("0.000");
            //txtTotSettlement.Text = (Convert.ToDouble(txtCrDr.Text.Trim() != "" ? txtCrDr.Text : "0.000") + Convert.ToDouble(txtAirMiles.Text.Trim() != "" ? txtAirMiles.Text : "0.000")).ToString("0.000");
        }
        protected void txtDebit_TextChanged(object sender, EventArgs e)
        {
            //txtCredit.Text = (Convert.ToDouble(txtCrDr.Text.Trim() != "" ? txtCrDr.Text : "0.000") - Convert.ToDouble(txtDebit.Text.Trim() != "" ? txtDebit.Text : "0.000")).ToString("0.000");
            //txtTotSettlement.Text = (Convert.ToDouble(txtCrDr.Text.Trim() != "" ? txtCrDr.Text : "0.000") + Convert.ToDouble(txtAirMiles.Text.Trim() != "" ? txtAirMiles.Text : "0.000")).ToString("0.000");
        }
        protected void txtAirMiles_TextChanged(object sender, EventArgs e)
        {
            //txtCredit.Text = (Convert.ToDouble(txtCrDr.Text.Trim() != "" ? txtCrDr.Text : "0.000") - Convert.ToDouble(txtDebit.Text.Trim() != "" ? txtDebit.Text : "0.000")).ToString("0.000");
            //txtTotSettlement.Text = (Convert.ToDouble(txtCrDr.Text.Trim() != "" ? txtCrDr.Text : "0.000") + Convert.ToDouble(txtAirMiles.Text.Trim() != "" ? txtAirMiles.Text : "0.000")).ToString("0.000");
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            GetTenderDetails();
            if (!string.IsNullOrEmpty(txtDate.Text))
            {
                SettlementId();
            }
        }
        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            SettlementId();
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
        protected void txtSA5_TextChanged(object sender, EventArgs e)
        {
            TotalSettlement();
        }
        protected void txtOtherCharges_TextChanged(object sender, EventArgs e)
        {
            TotalSettlement();
        }
        protected void txtFoodorOtherCredits_TextChanged(object sender, EventArgs e)
        {
            TotalSettlement();
        }
    }
}