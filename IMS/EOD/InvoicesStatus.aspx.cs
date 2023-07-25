using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{

    public partial class InvoicesStatus : System.Web.UI.Page
    {
        string siteId = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    BindInvoicesGrid(); 
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void BindInvoicesGrid()
        {
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            siteId = Session["SId"].ToString();
            List<InvoiceModel> invoiceResult = new InvoiceProvider().GetInvoicesForAuditor(firstDayOfMonth, lastDayOfMonth, siteId);
            gvStatus.DataSource = invoiceResult;
            gvStatus.DataBind();
        }

        public void BindInvoicesForDEO()
        {
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            List<InvoiceModel> lstInvoice = new InvoiceProvider().GetInvoicesByStatus(firstDayOfMonth, lastDayOfMonth, 0);
            gvStatus.DataSource = lstInvoice;
            gvStatus.DataBind();
        }
        public void BindInvoicesForAuditor()
        {
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            List<InvoiceModel> lstInvoice = new InvoiceProvider().GetInvoicesByStatus(firstDayOfMonth, lastDayOfMonth, 1);
            gvStatus.DataSource = lstInvoice;
            gvStatus.DataBind();
        }
    }
}