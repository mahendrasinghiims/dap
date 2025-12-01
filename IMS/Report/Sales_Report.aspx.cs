using Data_Access;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class Sales_Report : System.Web.UI.Page
    {
        public static string _SiteId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                if (Session["SId"] != null)
                {
                    //ddlSite.SelectedValue = Session["SId"].ToString();
                    //_SiteId = Session["SId"].ToString();
                    //lblSite.Text = ddlSite.SelectedItem.Text;
                }
                else
                {
                    Response.Redirect("~/Default.aspx");
                }

            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && ddlSaleCat.SelectedIndex > 0 && txtStartDate.Text.Trim() != "" && txtEndDate.Text.Trim() != "")
            {
                lblSale.Text = "(" + ddlSaleCat.SelectedItem.Text + " Sale)";
                lblSite.Text = "Site : " + ddlSite.SelectedItem.Text;
                lblDate.Text = "Date : " + txtStartDate.Text + " To " + txtEndDate.Text;
                switch (Convert.ToInt32(ddlSaleCat.SelectedValue))
                {
                    case 1:
                        {
                            getfuel();
                            break;
                        }
                    case 2:
                        {
                            getlotto();
                            break;
                        }
                    case 3:
                        {
                            getmilk();
                            break;
                        }
                    case 4:
                        {
                            gettobacco();
                            break;
                        }
                    case 5:
                        {
                            getTender();
                            break;
                        }
                    case 6:
                        {
                            getOther();
                            break;
                        }
                    case 7:
                        {
                            getECigaratte();
                            break;
                        }
                    default:
                        {
                            string a = "";
                            break;
                        }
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
        public void getfuel()
        {
            string strECigar = string.Empty; bool fg = false;
            string strt1 = string.Empty;
            DataTable dtECigar = Query.ShowResult.FetchDataTable("SELECT DISTINCT [dbo].[udf_Items]([Pk_ItemId]) AS [Pk_ItemId] FROM [Tbl_SalesDocVoucher] a INNER JOIN [Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID]=b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=1 AND a.SiteId='" + ddlSite.SelectedValue + "' ORDER BY Pk_ItemId");
            foreach (DataRow rw in dtECigar.Rows)
            {
                if (fg)
                {
                    strECigar = strECigar + ",[" + rw["Pk_ItemId"].ToString() + "]";
                    strt1 = strt1 + ",t1.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Sold Volume],t2.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Value Sold]";
                }
                else
                {
                    strECigar = "[" + rw["Pk_ItemId"].ToString() + "]";
                    strt1 = "t1.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Sold Volume],t2.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Value Sold]";
                    fg = true;
                }
            }
            dtECigar = Query.ShowResult.FetchDataTable("SELECT t1.[SalesDocID],Convert(Varchar(15),t1.[SaleDocDate],105)[SaleDocDate]," + strt1 + " FROM(SELECT * FROM(SELECT a.[SalesDocID], a.[SaleDocDate], a.[SiteId], [dbo].[udf_Items](b.[Pk_ItemId]) AS ItemName, b.[Quantity] FROM[Tbl_SalesDocVoucher] a INNER JOIN[Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID] = b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=1)t  PIVOT(SUM(t.[Quantity]) FOR t.ItemName IN(" + strECigar + "))p)t1   INNER JOIN  (SELECT * FROM(SELECT a.[SalesDocID], a.[SaleDocDate], a.[SiteId], [dbo].[udf_Items](b.[Pk_ItemId]) AS ItemName, b.[NetAmount] FROM[Tbl_SalesDocVoucher] a INNER JOIN[Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID] = b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=1 AND a.SiteId='" + ddlSite.SelectedValue + "')t   PIVOT(SUM(t.[NetAmount]) FOR t.ItemName IN(" + strECigar + "))p)t2  ON t1.[SalesDocID] = t2.[SalesDocID] AND t1.SaleDocDate = t2.SaleDocDate AND t1.SiteId = t2.SiteId Order By t1.SaleDocDate DESC");
            if (dtECigar.Rows.Count > 0)
            {
                gvDetails.DataSource = dtECigar;
                gvDetails.DataBind();
            }
            else
            {
                dtECigar.Dispose(); dtECigar.Clear(); dtECigar = null;
                gvDetails.DataSource = dtECigar;
                gvDetails.DataBind();
            }

        }
        public void getlotto()
        {
            string strECigar = string.Empty; bool fg = false;
            string strt1 = string.Empty;
            DataTable dtECigar = Query.ShowResult.FetchDataTable("SELECT DISTINCT [dbo].[udf_Items]([Pk_ItemId]) AS [Pk_ItemId] FROM [Tbl_SalesDocVoucher] a INNER JOIN [Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID]=b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=2 AND  a.SiteId='" + ddlSite.SelectedValue + "' ORDER BY Pk_ItemId");
            foreach (DataRow rw in dtECigar.Rows)
            {
                if (fg)
                {
                    strECigar = strECigar + ",[" + rw["Pk_ItemId"].ToString() + "]";
                    strt1 = strt1 + ",t1.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Qty],t2.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Amount]";
                }
                else
                {
                    strECigar = "[" + rw["Pk_ItemId"].ToString() + "]";
                    strt1 = "t1.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Qty],t2.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Amount]";
                    fg = true;
                }
            }
            dtECigar = Query.ShowResult.FetchDataTable("SELECT t1.[SalesDocID],Convert(Varchar(15),t1.[SaleDocDate],105)[SaleDocDate]," + strt1 + " FROM(SELECT * FROM(SELECT a.[SalesDocID], a.[SaleDocDate], a.[SiteId], [dbo].[udf_Items](b.[Pk_ItemId]) AS ItemName, b.[Quantity] FROM[Tbl_SalesDocVoucher] a INNER JOIN[Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID] = b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=2 AND a.SiteId='" + ddlSite.SelectedValue + "')t  PIVOT(SUM(t.[Quantity]) FOR t.ItemName IN(" + strECigar + "))p)t1   INNER JOIN  (SELECT * FROM(SELECT a.[SalesDocID], a.[SaleDocDate], a.[SiteId], [dbo].[udf_Items](b.[Pk_ItemId]) AS ItemName, b.[NetAmount] FROM[Tbl_SalesDocVoucher] a INNER JOIN[Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID] = b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=2 AND a.SiteId='" + ddlSite.SelectedValue + "')t   PIVOT(SUM(t.[NetAmount]) FOR t.ItemName IN(" + strECigar + "))p)t2  ON t1.[SalesDocID] = t2.[SalesDocID] AND t1.SaleDocDate = t2.SaleDocDate AND t1.SiteId = t2.SiteId Order By t1.SaleDocDate DESC");

            if (dtECigar.Rows.Count > 0)
            {
                gvDetails.DataSource = dtECigar;
                gvDetails.DataBind();
            }
            else
            {
                dtECigar.Dispose(); dtECigar.Clear(); dtECigar = null;
                gvDetails.DataSource = dtECigar;
                gvDetails.DataBind();
            }

        }
        public void getmilk()
        {
            string strECigar = string.Empty; bool fg = false;
            string strt1 = string.Empty;
            DataTable dtECigar = Query.ShowResult.FetchDataTable("SELECT DISTINCT [dbo].[udf_Items]([Pk_ItemId]) AS [Pk_ItemId] FROM [Tbl_SalesDocVoucher] a INNER JOIN [Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID]=b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=3 AND a.SiteId='" + ddlSite.SelectedValue + "' ORDER BY Pk_ItemId");
            foreach (DataRow rw in dtECigar.Rows)
            {
                if (fg)
                {
                    strECigar = strECigar + ",[" + rw["Pk_ItemId"].ToString() + "]";
                    strt1 = strt1 + ",t1.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Qty],t2.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Amount]";
                }
                else
                {
                    strECigar = "[" + rw["Pk_ItemId"].ToString() + "]";
                    strt1 = "t1.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Qty],t2.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Amount]";
                    fg = true;
                }
            }
            dtECigar = Query.ShowResult.FetchDataTable("SELECT t1.[SalesDocID],Convert(Varchar(15),t1.[SaleDocDate],105)[SaleDocDate]," + strt1 + " FROM(SELECT * FROM(SELECT a.[SalesDocID], a.[SaleDocDate], a.[SiteId], [dbo].[udf_Items](b.[Pk_ItemId]) AS ItemName, b.[Quantity] FROM[Tbl_SalesDocVoucher] a INNER JOIN[Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID] = b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=3 AND a.SiteId='" + ddlSite.SelectedValue + "')t  PIVOT(SUM(t.[Quantity]) FOR t.ItemName IN(" + strECigar + "))p)t1   INNER JOIN  (SELECT * FROM(SELECT a.[SalesDocID], a.[SaleDocDate], a.[SiteId], [dbo].[udf_Items](b.[Pk_ItemId]) AS ItemName, b.[NetAmount] FROM[Tbl_SalesDocVoucher] a INNER JOIN[Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID] = b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=3 AND a.SiteId='" + ddlSite.SelectedValue + "')t   PIVOT(SUM(t.[NetAmount]) FOR t.ItemName IN(" + strECigar + "))p)t2  ON t1.[SalesDocID] = t2.[SalesDocID] AND t1.SaleDocDate = t2.SaleDocDate AND t1.SiteId = t2.SiteId Order By t1.SaleDocDate DESC");
            if (dtECigar.Rows.Count > 0)
            {
                gvDetails.DataSource = dtECigar;
                gvDetails.DataBind();
            }
            else
            {
                dtECigar.Dispose(); dtECigar.Clear(); dtECigar = null;
                gvDetails.DataSource = dtECigar;
                gvDetails.DataBind();
            }
        }
        public void gettobacco()
        {
            string strTobacco = string.Empty; bool fg = false;
            string strt1 = string.Empty;
            DataTable dtTobacco = Query.ShowResult.FetchDataTable("SELECT DISTINCT [dbo].[udf_SubCategory](b.[ItemSubCategoryID]) AS ItemSubCategoryID FROM [DEOSaleDocVoucher] a INNER JOIN [SaleDocDetail] b ON a.SaleDocID=b.SaleDocID WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.SiteId='" + ddlSite.SelectedValue + "' ORDER BY ItemSubCategoryID");
            foreach (DataRow rw in dtTobacco.Rows)
            {
                if (fg)
                {
                    strTobacco = strTobacco + ",[" + rw["ItemSubCategoryID"].ToString() + "]";
                    strt1 = strt1 + ",t1.[" + rw["ItemSubCategoryID"].ToString() + "] AS [" + rw["ItemSubCategoryID"].ToString() + " Qty],t2.[" + rw["ItemSubCategoryID"].ToString() + "] AS [" + rw["ItemSubCategoryID"].ToString() + " Amount]";
                }
                else
                {
                    strTobacco = "[" + rw["ItemSubCategoryID"].ToString() + "]";
                    strt1 = "t1.[" + rw["ItemSubCategoryID"].ToString() + "] AS [" + rw["ItemSubCategoryID"].ToString() + " Qty],t2.[" + rw["ItemSubCategoryID"].ToString() + "] AS [" + rw["ItemSubCategoryID"].ToString() + " Amount]";
                    fg = true;
                }
            }

            dtTobacco = Query.ShowResult.FetchDataTable("SELECT t1.[SaleDocNo],Convert(Varchar(15),t1.[SaleDocDate],105)[SaleDocDate]," + strt1 + " FROM (SELECT * FROM (SELECT a.[SaleDocNo],a.[SaleDocDate],a.[SiteId],[dbo].[udf_SubCategory](b.[ItemSubCategoryID]) AS ItemName,b.[Quantity] FROM [DEOSaleDocVoucher] a INNER JOIN [SaleDocDetail] b ON a.[SaleDocId]=b.[SaleDocID] AND a.[SaleDocDate]=b.[SaleDocDate] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.SiteId='" + ddlSite.SelectedValue + "')t PIVOT(SUM(t.Quantity) FOR t.ItemName IN(" + strTobacco + "))p)t1  INNER JOIN    (SELECT * FROM(SELECT a.[SaleDocNo], a.[SaleDocDate], a.[SiteId],[dbo].[udf_SubCategory](b.[ItemSubCategoryID]) AS ItemName, b.[SoldAmount] FROM[DEOSaleDocVoucher] a INNER JOIN[SaleDocDetail] b ON a.[SaleDocId] = b.[SaleDocID] AND a.[SaleDocDate] = b.[SaleDocDate] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.SiteId='" + ddlSite.SelectedValue + "')t  PIVOT(SUM(t.[SoldAmount]) FOR t.ItemName IN(" + strTobacco + "))p)t2  ON t1.[SaleDocNo] = t2.[SaleDocNo] AND t1.SaleDocDate = t2.SaleDocDate AND t1.SiteId = t2.SiteId Order By t1.SaleDocDate DESC");
            //gvDetails.DataSource = dtTobacco;
            //gvDetails.DataBind();
            if (dtTobacco.Rows.Count > 0)
            {
                gvDetails.DataSource = dtTobacco;
                gvDetails.DataBind();
            }
            else
            {
                dtTobacco.Dispose(); dtTobacco.Clear(); dtTobacco = null;
                gvDetails.DataSource = dtTobacco;
                gvDetails.DataBind();
            }
        }
        public void getTender()
        {
        }

        public void getOther()
        {
        }

        public void getECigaratte()
        {
            string strECigar = string.Empty; bool fg = false;
            string strt1 = string.Empty;
            DataTable dtECigar = Query.ShowResult.FetchDataTable("SELECT DISTINCT [dbo].[udf_Items]([Pk_ItemId]) AS [Pk_ItemId] FROM [Tbl_SalesDocVoucher] a INNER JOIN [Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID]=b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=7 ORDER BY Pk_ItemId");
            foreach (DataRow rw in dtECigar.Rows)
            {
                if (fg)
                {
                    strECigar = strECigar + ",[" + rw["Pk_ItemId"].ToString() + "]";
                    strt1 = strt1 + ",t1.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Qty],t2.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Amount]";
                }
                else
                {
                    strECigar = "[" + rw["Pk_ItemId"].ToString() + "]";
                    strt1 = "t1.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Qty],t2.[" + rw["Pk_ItemId"].ToString() + "] AS [" + rw["Pk_ItemId"].ToString() + " Amount]";
                    fg = true;
                }
            }
            dtECigar = Query.ShowResult.FetchDataTable("SELECT t1.[SalesDocID],Convert(Varchar(15),t1.[SaleDocDate],105)[SaleDocDate]," + strt1 + " FROM(SELECT * FROM(SELECT a.[SalesDocID], a.[SaleDocDate], a.[SiteId], [dbo].[udf_Items](b.[Pk_ItemId]) AS ItemName, b.[Quantity] FROM[Tbl_SalesDocVoucher] a INNER JOIN[Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID] = b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=7)t  PIVOT(SUM(t.[Quantity]) FOR t.ItemName IN(" + strECigar + "))p)t1   INNER JOIN  (SELECT * FROM(SELECT a.[SalesDocID], a.[SaleDocDate], a.[SiteId], [dbo].[udf_Items](b.[Pk_ItemId]) AS ItemName, b.[NetAmount] FROM[Tbl_SalesDocVoucher] a INNER JOIN[Tbl_SalesDocVoucherDetail] b ON a.[SalesDocID] = b.[SalesDocID] WHERE a.[SaleDocDate] BETWEEN '" + txtStartDate.Text + "' AND '" + txtEndDate.Text + "' AND a.[ItemCategoryID]=7)t   PIVOT(SUM(t.[NetAmount]) FOR t.ItemName IN(" + strECigar + "))p)t2  ON t1.[SalesDocID] = t2.[SalesDocID] AND t1.SaleDocDate = t2.SaleDocDate AND t1.SiteId = t2.SiteId Order By t1.SaleDocDate DESC");
            //gvDetails.DataSource = dtECigar;
            //gvDetails.DataBind();

            if (dtECigar.Rows.Count > 0)
            {
                gvDetails.DataSource = dtECigar;
                gvDetails.DataBind();
            }
            else
            {
                dtECigar.Dispose(); dtECigar.Clear(); dtECigar = null;
                gvDetails.DataSource = dtECigar;
                gvDetails.DataBind();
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