using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class CompositeSale : System.Web.UI.Page
    {
        public static string _SiteId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                if (Session["SId"] != null)
                {
                    ddlSite.SelectedValue = Session["SId"].ToString();
                    _SiteId = Session["SId"].ToString();
                    lblSite.Text = ddlSite.SelectedItem.Text;
                }
                else
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && txtStartDate.Text.Trim() != "" && txtEndDate.Text.Trim() != "")
            {
                lblSale.Text = "(Composite Sales)";
                lblSite.Text = "Site : " + ddlSite.SelectedItem.Text;
                lblDate.Text = "Date : " + txtStartDate.Text + " To " + txtEndDate.Text;

                string strSale = string.Empty; bool fg = false;
                string strt1 = string.Empty;
                DataTable dtTender = Query.ShowResult.FetchDataTable("SELECT [TenderDocNo] AS [Document No],[StrSessionDate] AS [Document Date],[CStoreSale] AS [C-Store],[TobaccoSale] AS [Tobacco],[OnlineLottoSale] AS [Online Lotto],[ScratchandWin] AS [Scratch & Win],[MilkSale] AS [Milk],[WWFSale] AS [WWF],[PhoneCardSale] AS [PhoneCard],[GiftCardSale] AS [Gift Card],[ActivationFee] AS [Activation Fee],[OtherSale] AS [Other],[CigaretteSales] AS [e-Cigarette],[TotalOfCategoriesSale] AS [Total All Categories] FROM [TenderDetail] WHERE [SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND SiteCode='"+ddlSite.SelectedValue+"'  ORDER BY SaleDocDate");
                if (dtTender != null)
                {
                    gvDetails.DataSource = dtTender;
                    gvDetails.DataBind();
                    dtTender.Dispose();dtTender.Clear();dtTender = null;
                }
                else
                {
                    dtTender.Dispose(); dtTender.Clear(); dtTender = null;
                    gvDetails.DataSource = dtTender;
                    gvDetails.DataBind();
                    
                }
                
            }
            else
            {
                lblSale.Text = "";
                lblSite.Text = "";
                lblDate.Text = "";
                //
            }
        }
        protected void gvDetails_DataBound(object sender, EventArgs e)
        {
            if (gvDetails.Rows.Count > 0)
            {
                int TotalRows = gvDetails.Rows.Count;
                int TotalCol = gvDetails.Rows[0].Cells.Count;
                int FixedCol = 2;
                int ComputedCol = TotalCol - FixedCol;

                gvDetails.FooterRow.Cells[FixedCol - 1].Text = "Total : ";

                for (int i = FixedCol; i < TotalCol; i++)
                {
                    double sum = 0.00;

                    for (int j = 0; j < TotalRows; j++)
                    {
                        sum += gvDetails.Rows[j].Cells[i].Text != "&nbsp;" ? double.Parse(gvDetails.Rows[j].Cells[i].Text) : 0.00;
                    }

                    gvDetails.FooterRow.Cells[i].Text = sum.ToString("#.00");
                }
            }
        }
    }
}