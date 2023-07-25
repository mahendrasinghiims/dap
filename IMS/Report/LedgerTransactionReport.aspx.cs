
#region [ Namespaces ]

using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

#endregion

namespace IMS.Report
{
    public partial class LedgerTransactionReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        { if (!IsPostBack) BindBankLedgers(); }

        #region [Bind Bank Ledgers]
        /// <summary>
        /// Bind Bank Ledgers
        /// </summary>
        private void BindBankLedgers()
        {
            List<LedgerModel> lstBankLedgers = new LedgerProvider().GetAllLedgers().Where(cc => cc.AccountGroupId != (int)AccountGroupEnum.BankAccounts
                       && cc.AccountGroupId != (int)AccountGroupEnum.CashInhand).ToList();
            lstBankLedgers.Insert(0, new LedgerModel
            { LedgerId = 0, LedgerAccountName = "-Select-" });
            CommonFunctions.BindDropDownGeneric(lstBankLedgers, "LedgerId", "LedgerAccountName", ddlBank);
        }
        #endregion

        #region [Bind Cash Book Grid]
        /// <summary>
        /// Bind Cash Book Grid
        /// </summary>
        /// <param name="bankLedgerId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        private void BindCashBookGrid(int bankLedgerId, DateTime startDate, DateTime endDate)
        {
            var result = new ReportsProvider().GetLedgerWiseReport(startDate, endDate, bankLedgerId, Session["SId"].ToString());
            CommonFunctions.BindGridViewGeneric(result, gvDetails);
        }
        #endregion

        #region [View Report Button Click Event]
        /// <summary>
        /// View Report Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnView_Click(object sender, EventArgs e)
        {
            DateTime startDate = new DateTime();
            DateTime endDate = new DateTime();
            DateTime.TryParse(txtStartDate.Text, out startDate);
            DateTime.TryParse(txtEndtDate.Text, out endDate);
            int.TryParse(ddlBank.SelectedValue, out int bankLedgerId);
            BindCashBookGrid(bankLedgerId, startDate, endDate);
        }
        #endregion
    }
}