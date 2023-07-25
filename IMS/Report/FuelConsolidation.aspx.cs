using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Data_Access;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.Report
{
    public partial class FuelConsolidation : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                ddlYear.Items.Clear();
                ddlYear.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlYear.Items.Insert(1, new ListItem(DateTime.Now.Year.ToString(), DateTime.Now.Year.ToString()));
                ddlYear.Items.Insert(2, new ListItem(DateTime.Now.AddYears(-1).Year.ToString(), DateTime.Now.AddYears(-1).Year.ToString()));
                ddlYear.Items.Insert(3, new ListItem(DateTime.Now.AddYears(-2).Year.ToString(), DateTime.Now.AddYears(-2).Year.ToString()));
                Query.FillDDNon(ddlSite, "SELECT [SiteId],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteId");
                if(Session["SId"]!=null)
                ddlSite.SelectedValue = Session["SId"].ToString();
                lblDate.Text ="Date : "+ DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            lblMonth.Text = "Month : "; lblSite.Text = "Site : ";
            if (ddlYear.SelectedIndex > 0 && ddlMonth.SelectedIndex > 0)
            {
                lblMonth.Text = "Month : "+ddlMonth.SelectedItem.Text + " - " + ddlYear.SelectedValue;
                lblSite.Text = "Site : " + ddlSite.SelectedItem.Text;
                DataTable dtSearch = Query.ShowResult.FetchDataTable("SELECT MONTH(a.[SaleDocDate]) AS [Month],Convert(varchar,a.[SaleDocDate],106) AS [Date],a.[Bronze],a.[Diesel],a.[Silver B],a.[V-Power],a.[V-Power (Gas)],a.[V-Power (Diesel)],a.[Diesel/Bronze/Silver (litre)],a.[Vpower Diesel + V power Gas (Litre)],a.[Fuel Commission excluding Gst],a.[Gst received on Fuel Commission],b.[ActualCommission] AS [Actual Commission (2)],'' [Diff Fuel Commission],'' [Total Fuel Sale],'' [Debit/Credit],b.[CardsReimbursements] AS [Cards Reimbursements (3)],'' [Diff in Debit/Credit],'' [Air Miles Cash],b.[DailyStoreRentIncludingGst] AS [Daily Store Rent Including Gst (1)],'' [Gst paid on Rent],'' [Total Settlement],b.[FairShare] AS [Fair Share (5)],'' [Final Settlement],b.[ActualSettlement] AS [Actual Settlement (4)],'' [Shell AB],'' [Shell CP],'' [Diff],'' [Remarks] FROM [vConsoFuel] a LEFT OUTER JOIN [tbl_SettlementAdvice] b ON a.[SaleDocDate]=b.[SettlementDate] WHERE YEAR(a.[SaleDocDate])='" + ddlYear.SelectedValue + "' and MONTH(a.[SaleDocDate])='" + ddlMonth.SelectedValue + "'");
                if (dtSearch != null)
                {
                    gvConsolidate.DataSource = dtSearch;
                    gvConsolidate.DataBind();
                    double b2 = 0.000, b3 = 0.000, b4 = 0.000, b5 = 0.000, b6 = 0.000, b7 = 0.000, b8 = 0.000, b9 = 0.000, b10 = 0.000, b11 = 0.000, b12 = 0.000, b13 = 0.000, b14 = 0.000, b15 = 0.000, b16 = 0.000, b17 = 0.000, b18 = 0.000, b19 = 0.000, b20 = 0.000, b21 = 0.000, b22 = 0.000, b23 = 0.000, b24 = 0.000, b25 = 0.000, b26 = 0.000, b27 = 0.000;
                    foreach (GridViewRow rw in gvConsolidate.Rows)
                    {
                        b2 = b2 + Convert.ToDouble(rw.Cells[2].Text.Trim() != "&nbsp;" ? rw.Cells[2].Text : "0");
                        b3 = b3 + Convert.ToDouble(rw.Cells[3].Text.Trim() != "&nbsp;" ? rw.Cells[3].Text : "0");
                        b4 = b4 + Convert.ToDouble(rw.Cells[4].Text.Trim() != "&nbsp;" ? rw.Cells[4].Text : "0");
                        b5 = b5 + Convert.ToDouble(rw.Cells[5].Text.Trim() != "&nbsp;" ? rw.Cells[5].Text : "0");
                        b6 = b6 + Convert.ToDouble(rw.Cells[6].Text.Trim() != "&nbsp;" ? rw.Cells[6].Text : "0");
                        b7 = b7 + Convert.ToDouble(rw.Cells[7].Text.Trim() != "&nbsp;" ? rw.Cells[7].Text : "0");
                        b8 = b8 + Convert.ToDouble(rw.Cells[8].Text.Trim() != "&nbsp;" ? rw.Cells[8].Text : "0");
                        b9 = b9 + Convert.ToDouble(rw.Cells[9].Text.Trim() != "&nbsp;" ? rw.Cells[9].Text : "0");
                        b10 = b10 + Convert.ToDouble(rw.Cells[10].Text.Trim() != "&nbsp;" ? rw.Cells[10].Text : "0");
                        b11 = b11 + Convert.ToDouble(rw.Cells[11].Text.Trim() != "&nbsp;" ? rw.Cells[11].Text : "0");
                        b12 = b12 + Convert.ToDouble(rw.Cells[12].Text.Trim() != "&nbsp;" ? rw.Cells[12].Text : "0");
                        b13 = b13 + Convert.ToDouble(rw.Cells[13].Text.Trim() != "&nbsp;" ? rw.Cells[13].Text : "0");
                        b14 = b14 + Convert.ToDouble(rw.Cells[14].Text.Trim() != "&nbsp;" ? rw.Cells[14].Text : "0");
                        b15 = b15 + Convert.ToDouble(rw.Cells[15].Text.Trim() != "&nbsp;" ? rw.Cells[15].Text : "0");
                        b16 = b16 + Convert.ToDouble(rw.Cells[16].Text.Trim() != "&nbsp;" ? rw.Cells[16].Text : "0");
                        b17 = b17 + Convert.ToDouble(rw.Cells[17].Text.Trim() != "&nbsp;" ? rw.Cells[17].Text : "0");
                        b18 = b18 + Convert.ToDouble(rw.Cells[18].Text.Trim() != "&nbsp;" ? rw.Cells[18].Text : "0");
                        b19 = b19 + Convert.ToDouble(rw.Cells[19].Text.Trim() != "&nbsp;" ? rw.Cells[19].Text : "0");
                        b20 = b20 + Convert.ToDouble(rw.Cells[20].Text.Trim() != "&nbsp;" ? rw.Cells[20].Text : "0");
                        b21 = b21 + Convert.ToDouble(rw.Cells[21].Text.Trim() != "&nbsp;" ? rw.Cells[21].Text : "0");
                        b22 = b22 + Convert.ToDouble(rw.Cells[22].Text.Trim() != "&nbsp;" ? rw.Cells[22].Text : "0");
                        b23 = b23 + Convert.ToDouble(rw.Cells[23].Text.Trim() != "&nbsp;" ? rw.Cells[23].Text : "0");
                        b24 = b24 + Convert.ToDouble(rw.Cells[24].Text.Trim() != "&nbsp;" ? rw.Cells[24].Text : "0");
                        b25 = b25 + Convert.ToDouble(rw.Cells[25].Text.Trim() != "&nbsp;" ? rw.Cells[25].Text : "0");
                        b26 = b26 + Convert.ToDouble(rw.Cells[26].Text.Trim() != "&nbsp;" ? rw.Cells[26].Text : "0");
                        b27 = b27 + Convert.ToDouble(rw.Cells[27].Text.Trim() != "&nbsp;" ? rw.Cells[27].Text : "0");

                        rw.Cells[13].Text = ((Convert.ToDouble(rw.Cells[10].Text.Trim() != "&nbsp;" ? rw.Cells[10].Text : "0") + Convert.ToDouble(rw.Cells[11].Text.Trim() != "&nbsp;" ? rw.Cells[11].Text : "0")) - Convert.ToDouble(rw.Cells[12].Text.Trim() != "&nbsp;" ? rw.Cells[12].Text : "0")).ToString("0.000");
                        sql = "";
                        sql = "SELECT TOP 1 [FuelSale] FROM [tbl_EODFile] WHERE [SaleDocDate]='" + rw.Cells[1].Text + "'";
                        if (DataReader != null) DataReader.Close();
                        DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (DataReader.Read())
                        {
                            rw.Cells[14].Text = Convert.ToDouble(DataReader["FuelSale"].ToString()).ToString("0.000");//TotalFuelSale
                        }
                        if (DataReader != null) DataReader.Close();
                        sql = "";
                        sql = "SELECT SUM([SafeDrop]) AS [DrCr] FROM [tbl_EODTenderDetail] WHERE [SaleItem] IN('Credit','Debit') AND [SaleDocDate]='" + rw.Cells[1].Text + "'";
                        if (DataReader != null) DataReader.Close();
                        DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (DataReader.Read())
                        {
                            rw.Cells[15].Text = Convert.ToDouble(DataReader["DrCr"].ToString()).ToString("0.000");//Dr/Cr
                        }
                        if (DataReader != null) DataReader.Close();
                        sql = "";
                        sql = "SELECT SUM([SafeDrop]) AS [AMile] FROM [tbl_EODTenderDetail] WHERE [SaleItem] ='Air Miles Cash' AND [SaleDocDate]='" + rw.Cells[1].Text + "'";
                        if (DataReader != null) DataReader.Close();
                        DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (DataReader.Read())
                        {
                            rw.Cells[18].Text = Convert.ToDouble(DataReader["AMile"].ToString()).ToString("0.000");//AirMiles
                        }
                        if (DataReader != null) DataReader.Close();
                        rw.Cells[17].Text = (Convert.ToDouble(rw.Cells[16].Text.Trim() != "&nbsp;" ? rw.Cells[16].Text : "0") - Convert.ToDouble(rw.Cells[15].Text.Trim() != "&nbsp;"? rw.Cells[15].Text : "0")).ToString("0.000");
                        rw.Cells[20].Text = (Convert.ToDouble(rw.Cells[19].Text.Trim() != "&nbsp;"? rw.Cells[19].Text : "0") - (Convert.ToDouble(rw.Cells[19].Text.Trim() != "&nbsp;"? rw.Cells[19].Text : "0") / 1.05)).ToString("0.000");
                        rw.Cells[21].Text = ((Convert.ToDouble(rw.Cells[14].Text.Trim() != "&nbsp;"? rw.Cells[14].Text : "0") + Convert.ToDouble(rw.Cells[19].Text.Trim() != "&nbsp;"? rw.Cells[19].Text : "0")) - (Convert.ToDouble(rw.Cells[15].Text.Trim() != "&nbsp;"? rw.Cells[15].Text : "0") + Convert.ToDouble(rw.Cells[12].Text.Trim() != "&nbsp;"? rw.Cells[12].Text : "0"))).ToString("0.000");
                        rw.Cells[23].Text = ((Convert.ToDouble(rw.Cells[21].Text.Trim() != "&nbsp;"? rw.Cells[21].Text : "0") - Convert.ToDouble(rw.Cells[17].Text.Trim() != "&nbsp;"? rw.Cells[17].Text : "0")) - Convert.ToDouble(rw.Cells[22].Text.Trim() != "&nbsp;"? rw.Cells[22].Text : "0")).ToString("0.000");
                        rw.Cells[27].Text = (Convert.ToDouble(rw.Cells[23].Text.Trim() != "&nbsp;"? rw.Cells[23].Text : "0") - Convert.ToDouble(rw.Cells[24].Text.Trim() != "&nbsp;"? rw.Cells[24].Text : "0")).ToString("0.000");
                    }
                    if (gvConsolidate.Rows.Count > 0)
                    {
                        gvConsolidate.FooterRow.Cells[0].Text = "Total";
                        gvConsolidate.FooterRow.Cells[2].Text = b2.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[3].Text = b3.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[4].Text = b4.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[5].Text = b5.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[6].Text = b6.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[7].Text = b7.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[8].Text = b8.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[9].Text = b9.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[10].Text = b10.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[11].Text = b11.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[12].Text = b12.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[13].Text = b13.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[14].Text = b14.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[15].Text = b15.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[16].Text = b16.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[17].Text = b17.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[18].Text = b18.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[19].Text = b19.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[20].Text = b20.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[21].Text = b21.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[22].Text = b22.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[23].Text = b23.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[24].Text = b24.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[25].Text = b25.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[26].Text = b26.ToString("0.000");
                        gvConsolidate.FooterRow.Cells[27].Text = b27.ToString("0.000");
                    }
                }
                else
                {
                    dtSearch.Dispose(); dtSearch.Clear(); dtSearch = null;
                    gvConsolidate.DataSource = dtSearch;
                    gvConsolidate.DataBind();
                }
            }
            else
            {

            }
        }
    }
}