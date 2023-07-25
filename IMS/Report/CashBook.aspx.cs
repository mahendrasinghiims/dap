
#region [ Namespaces ]

using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;

#endregion

namespace IMS.Report
{
    public partial class CashBook : System.Web.UI.Page
    {
        #region [Page Load Event]
        /// <summary>
        /// Page Load Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtStartDate.Text = (new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)).ToString("dd/MM/yyyy");
                txtEndtDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }
        #endregion

        private void BindCashBookGrid(DateTime startDate, DateTime endDate)
        {
            var result = new ReportsProvider().GetCashBankBookReport(startDate, endDate, (int)AccountGroupEnum.CashInhand,Session["SId"].ToString());
            CommonFunctions.BindGridViewGeneric(result, gvDetails);
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            DateTime startDate = new DateTime();
            DateTime endDate = new DateTime();
            DateTime.TryParse(txtStartDate.Text, out startDate);
            DateTime.TryParse(txtEndtDate.Text, out endDate);
            BindCashBookGrid(startDate, endDate);
        }
    }
}