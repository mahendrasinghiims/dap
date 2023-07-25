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
    public partial class SettlementLedgerMapping : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlStoreRentD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlStoreRentD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlStoreRentC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlStoreRentC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlActCommD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlActCommD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlActCommC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlActCommC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlReimbursementD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlReimbursementD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlReimbursementC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlReimbursementC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlSettlementD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlSettlementD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlSettlementC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlSettlementC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlFairShareD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlFairShareD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlFairShareC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlFairShareC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlOtherChargesD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlOtherChargesD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlOtherChargesC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlOtherChargesC.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlFoodOtherCreditsD, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlFoodOtherCreditsD.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlFoodOtherCreditsC, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                ddlFoodOtherCreditsC.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }
        private void FillLedgerDetial()
        {
            try
            {
                DataSet ds = Query.ShowResult.FetchDataSet("EXEC usp_GetLedgerMaping 'Tender'");
                if (ds.Tables[0].Rows.Count>0)
                {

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
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblStoreRent.Text + "','" + ddlStoreRentC.SelectedValue + "','" + ddlStoreRentD.SelectedValue + "','Settlement'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblActComm.Text + "','" + ddlActCommC.SelectedValue + "','" + ddlActCommD.SelectedValue + "','Settlement'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblReimbursement.Text + "','" + ddlReimbursementC.SelectedValue + "','" + ddlReimbursementD.SelectedValue + "','Settlement'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblSettlement.Text + "','" + ddlSettlementC.SelectedValue + "','" + ddlSettlementD.SelectedValue + "','Settlement'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblFairShare.Text + "','" + ddlFairShareC.SelectedValue + "','" + ddlFairShareD.SelectedValue + "','Settlement'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblOtherCharges.Text + "','" + ddlOtherChargesC.SelectedValue + "','" + ddlOtherChargesD.SelectedValue + "','Settlement'");
                Query.ShowResult.FetchDataSet("EXEC usp_InserttSettlementLedgerMaping'" + lblFoodOtherCredits.Text + "','" + ddlFoodOtherCreditsC.SelectedValue + "','" + ddlFoodOtherCreditsD.SelectedValue + "','Settlement'");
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