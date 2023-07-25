using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Data_Access;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using IMSCommon;
using IMSDataProvider;
using IMS.Helper;

namespace IMS.Master
{
    public partial class CashPayoutLedgerMapping : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlEmployeeAdvanceD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlEmployeeAdvanceD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlEmployeeAdvanceC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlEmployeeAdvanceC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlManagementAdvanceC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlManagementAdvanceC.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlManagementAdvanceD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlManagementAdvanceD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlPaymentForGiftC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlPaymentForGiftC.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlPaymentForGiftD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlPaymentForGiftD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlPaymentForLottoC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlPaymentForLottoC.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlPaymentForLottoD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlPaymentForLottoD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlCashSaleC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlCashSaleC.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlCashSaleD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlCashSaleD.Items.Insert(0, new ListItem("---Select---", "0"));
                FillLedgerDetial();
            }
        }
        private void FillLedgerDetial()
        {
            try
            {
                DataSet ds = Query.ShowResult.FetchDataSet("EXEC usp_GetLedgerMaping 'CashPayOut'");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        ddlEmployeeAdvanceC.SelectedValue = ds.Tables[0].Rows[0]["CreditLedgerID"].ToString();
                        ddlEmployeeAdvanceD.SelectedValue = ds.Tables[0].Rows[0]["DebitLedgerId"].ToString();
                    }
                    if (ds.Tables[0].Rows.Count > 1)
                    {
                        ddlManagementAdvanceC.SelectedValue = ds.Tables[0].Rows[1]["CreditLedgerID"].ToString();
                        ddlManagementAdvanceD.SelectedValue = ds.Tables[0].Rows[1]["DebitLedgerId"].ToString();
                    }
                    if (ds.Tables[0].Rows.Count > 2)
                    {
                        ddlPaymentForGiftC.SelectedValue = ds.Tables[0].Rows[2]["CreditLedgerID"].ToString();
                        ddlPaymentForGiftD.SelectedValue = ds.Tables[0].Rows[2]["DebitLedgerId"].ToString();
                    }
                    if (ds.Tables[0].Rows.Count > 3)
                    {
                        ddlPaymentForLottoC.SelectedValue = ds.Tables[0].Rows[3]["CreditLedgerID"].ToString();
                        ddlPaymentForLottoD.SelectedValue = ds.Tables[0].Rows[3]["DebitLedgerId"].ToString();
                    }
                    if (ds.Tables[0].Rows.Count > 4)
                    {
                        ddlCashSaleC.SelectedValue = ds.Tables[0].Rows[4]["CreditLedgerID"].ToString();
                        ddlCashSaleD.SelectedValue = ds.Tables[0].Rows[4]["DebitLedgerId"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblEmployeeAdvance.Text + "','" + ddlEmployeeAdvanceC.SelectedValue + "','" + ddlEmployeeAdvanceD.SelectedValue + "','CashPayOut'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblManagementAdvance.Text + "','" + ddlManagementAdvanceC.SelectedValue + "','" + ddlManagementAdvanceD.SelectedValue + "','CashPayOut'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblPaymentForGift.Text + "','" + ddlPaymentForGiftC.SelectedValue + "','" + ddlPaymentForGiftD.SelectedValue + "','CashPayOut'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblPaymentForLotto.Text + "','" + ddlPaymentForLottoC.SelectedValue + "','" + ddlPaymentForLottoD.SelectedValue + "','CashPayOut'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblCashSale.Text + "','" + ddlCashSaleC.SelectedValue + "','" + ddlCashSaleD.SelectedValue + "','CashPayOut'");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {

        }
    }
}