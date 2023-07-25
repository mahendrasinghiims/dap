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
    public partial class TenderLedgerMapping : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlLedgerStoreC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlLedgerStoreC.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlLedgerD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlLedgerD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlLedgerOtherD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlLedgerOtherD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlLedgerOtherC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlLedgerOtherC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlAirmileCashD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlAirmileCashD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlAirmileCashC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlAirmileCashC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlAirMileD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlAirMileD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlAirMileC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlAirMileC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlDebitD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlDebitD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlDebitC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlDebitC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlCreditD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlCreditD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlCreditC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlCreditC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlLottryD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlLottryD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlLottryC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlLottryC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlUberD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlUberD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlUberC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlUberC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlContainerdepositsD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlContainerdepositsD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ContainerdepositsC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ContainerdepositsC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlDiscountsD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlDiscountsD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlDiscountsC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlDiscountsC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlTaxD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlTaxD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlTaxC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlTaxC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlCashD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlCashD.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlCashC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlCashC.Items.Insert(0, new ListItem("---Select---", "0"));

            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblCstore.Text + "','" + ddlLedgerStoreC.SelectedValue + "','" + ddlLedgerD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblOtherSale.Text + "','" + ddlLedgerOtherC.SelectedValue + "','" + ddlLedgerOtherD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblAirmileCash.Text + "','" + ddlAirmileCashC.SelectedValue + "','" + ddlAirmileCashD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblAirMile.Text + "','" + ddlAirMileC.SelectedValue + "','" + ddlAirMileD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblDebit.Text + "','" + ddlDebitC.SelectedValue + "','" + ddlDebitD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblCredit.Text + "','" + ddlCreditC.SelectedValue + "','" + ddlCreditD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblLottry.Text + "','" + ddlLottryC.SelectedValue + "','" + ddlLottryD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblUber.Text + "','" + ddlUberC.SelectedValue + "','" + ddlUberD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblContainerdeposits.Text + "','" + ContainerdepositsC.SelectedValue + "','" + ddlContainerdepositsD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblDiscounts.Text + "','" + ddlDiscountsC.SelectedValue + "','" + ddlDiscountsD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblTax.Text + "','" + ddlTaxC.SelectedValue + "','" + ddlTaxD.SelectedValue + "','Tender'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblCash.Text + "','" + ddlCashC.SelectedValue + "','" + ddlCashD.SelectedValue + "','Tender'");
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