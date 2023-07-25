using Data_Access;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class EODReport : System.Web.UI.Page
    {
        static DateTime _StartDate, _EndDate;
        static string _SiteId = string.Empty;
        static int _ItemCategoryId = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                txtReceiptDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.SelectedValue = Session["SId"].ToString();
                gvbind();
                gvLotto.Style["display"] = "inline-block";
                gvEOD.Style["display"] = "none";
                lblDate.Text = "Date : " + DateTime.Now.ToString("dd-MMM-yyyy");
                BindEodGrid();
            }
        }
        void BindEodGrid()
        {
            string date = txtReceiptDate.Text;
            _StartDate = DateTime.Parse(date);
            // DateTime.TryParse(date, out _StartDate);
            //_StartDate = _StartDate.Date;
            _EndDate = Convert.ToDateTime(txtReceiptDate.Text);
            _SiteId = ddlSite.SelectedValue.ToString();
            if (rbFuel.Checked)
                _ItemCategoryId = 1;
            if (rbMilk.Checked)
                _ItemCategoryId = 3;
            List<PhysicalInventoryModel> result = new PhysicalInventoryProvider().GetEODReport(_StartDate, _EndDate, _ItemCategoryId, _SiteId);
            gvDetails.DataSource = result;
            gvDetails.DataBind();
        }
        void gvbind()
        {
            DataTable srch = null;
            DataTable table;
            table = MakeNamesTable();
            DataRow row;
            row = table.NewRow();
            row["#"] = "";
            row["Open"] = "";
            row["Actual Open"] = "";
            row["Opening Diff"] = "";
            row["Addition -Qty"] = "";
            row["Subtotal"] = "";
            row["Actual Close"] = "";
            row["Sold"] = "";
            row["EOD Sold"] = "";
            row["EOD Sold $"] = "";
            row["Diff"] = "";
            table.Rows.Add(row);

            //gvLotto.DataSource = table;
            //gvLotto.DataBind();
            srch = Query.ShowResult.FetchDataTable("SELECT [SaleItem] AS [#],'' [Open],'' [Actual Open],'' [Opening Diff],'' [Addition -Qty],'' [Subtotal],'' [Actual Close],[SoldQty] [Sold],[SoldQty] [EOD Sold],'' [EOD Sold $],'' [Diff] FROM [tbl_EODLottodetail] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [SaleDocDate]='" + txtReceiptDate.Text + "'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    gvLotto.DataSource = srch;
                    gvLotto.DataBind();
                    double b1 = 0.000, b2 = 0.000, b3 = 0.000, b4 = 0.000, b5 = 0.000, b6 = 0.000, b7 = 0.000, b8 = 0.000, b9 = 0.000, b10 = 0.000;
                    foreach (GridViewRow rw in gvEOD.Rows)
                    {
                        b1 = b1 + Convert.ToDouble(rw.Cells[1].Text.Trim() != "&nbsp;" ? rw.Cells[1].Text : "0");
                        b2 = b2 + Convert.ToDouble(rw.Cells[2].Text.Trim() != "&nbsp;" ? rw.Cells[2].Text : "0");
                        b3 = b3 + Convert.ToDouble(rw.Cells[3].Text.Trim() != "&nbsp;" ? rw.Cells[3].Text : "0");
                        b4 = b4 + Convert.ToDouble(rw.Cells[4].Text.Trim() != "&nbsp;" ? rw.Cells[4].Text : "0");
                        b5 = b5 + Convert.ToDouble(rw.Cells[5].Text.Trim() != "&nbsp;" ? rw.Cells[5].Text : "0");
                        b6 = b6 + Convert.ToDouble(rw.Cells[6].Text.Trim() != "&nbsp;" ? rw.Cells[6].Text : "0");
                        b7 = b7 + Convert.ToDouble(rw.Cells[7].Text.Trim() != "&nbsp;" ? rw.Cells[7].Text : "0");
                        b8 = b8 + Convert.ToDouble(rw.Cells[8].Text.Trim() != "&nbsp;" ? rw.Cells[8].Text : "0");
                        b9 = b9 + Convert.ToDouble(rw.Cells[9].Text.Trim() != "&nbsp;" ? rw.Cells[9].Text : "0");
                        b10 = b10 + Convert.ToDouble(rw.Cells[10].Text.Trim() != "&nbsp;" ? rw.Cells[10].Text : "0");
                    }
                    gvLotto.FooterRow.Cells[0].Text = "Total";
                    gvLotto.FooterRow.Cells[1].Text = b1.ToString("0.000");
                    gvLotto.FooterRow.Cells[2].Text = b2.ToString("0.000");
                    gvLotto.FooterRow.Cells[3].Text = b3.ToString("0.000");
                    gvLotto.FooterRow.Cells[4].Text = b4.ToString("0.000");
                    gvLotto.FooterRow.Cells[5].Text = b5.ToString("0.000");
                    gvLotto.FooterRow.Cells[6].Text = b6.ToString("0.000");
                    gvLotto.FooterRow.Cells[7].Text = b7.ToString("0.000");
                    gvLotto.FooterRow.Cells[8].Text = b8.ToString("0.000");
                    gvLotto.FooterRow.Cells[9].Text = b9.ToString("0.000");
                    gvLotto.FooterRow.Cells[10].Text = b10.ToString("0.000");
                }
                else
                {
                    gvLotto.DataSource = table;
                    gvLotto.DataBind();
                }
            }

        }
        void gvbind2()
        {

            DataTable srch2 = null;
            DataTable table2;
            table2 = MakeNamesTable2();
            DataRow row2;
            row2 = table2.NewRow();
            row2["#"] = "";
            row2["Open"] = "";
            row2["Actual Open"] = "";
            row2["Addition"] = "";
            row2["Subtotal"] = "";
            row2["Close"] = "";
            row2["Count Sold"] = "";
            row2["EOD Sold"] = "";
            row2["Diff"] = "";
            table2.Rows.Add(row2);

            //gvEOD.DataSource = table2;
            //gvEOD.DataBind();
            DataTable srch = null;
            if (rbTobacco.Checked)
            {
                srch = Query.ShowResult.FetchDataTable("SELECT [SaleItem] AS [#],'' [Open],'' [Actual Open],'' [Addition],'' [Subtotal],'' [Close],[SoldQty] [Count Sold],[SoldQty] [EOD Sold],'' [Diff] FROM [tbl_EODTobaccoDetail] WHERE [SaleDocDate]='" + txtReceiptDate.Text + "' ORDER BY [SaleItem]");
            }
            else if (rbFuel.Checked)
            {
                srch = Query.ShowResult.FetchDataTable("SELECT [SaleItem] AS [#],'' [Open],'' [Actual Open],'' [Addition],'' [Subtotal],'' [Close],[SoldQty] [Count Sold],[SoldQty] [EOD Sold],'' [Diff] FROM [tbl_EODFueldetail] WHERE [SaleDocDate]='" + txtReceiptDate.Text + "' ORDER BY [SaleItem]");
            }
            else if (rbMilk.Checked)
            {
                //srch = Query.ShowResult.FetchDataTable("SELECT [SaleItem] AS [#],'' [Open],'' [Actual Open],'' [Addition],'' [Subtotal],'' [Close],[SoldQty] [Count Sold],[SoldQty] [EOD Sold],'' [Diff] FROM [tbl_EODMilkdetail] WHERE [SaleDocDate]='" + txtReceiptDate.Text + "' ORDER BY [SaleItem]");
            }
            else if (rbOther.Checked)
            {
                srch = Query.ShowResult.FetchDataTable("SELECT [SaleItem] AS [#],'' [Open],'' [Actual Open],'' [Addition],'' [Subtotal],'' [Close],[SoldQty] [Count Sold],[SoldQty] [EOD Sold],'' [Diff] FROM [tbl_EODOtherDetail] WHERE [SaleDocDate]='" + txtReceiptDate.Text + "' ORDER BY [SaleItem]");
            }
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    gvEOD.DataSource = srch;
                    gvEOD.DataBind();
                    double b1 = 0.000, b2 = 0.000, b3 = 0.000, b4 = 0.000, b5 = 0.000, b6 = 0.000, b7 = 0.000, b8 = 0.000;
                    foreach (GridViewRow rw in gvEOD.Rows)
                    {
                        b1 = b1 + Convert.ToDouble(rw.Cells[1].Text.Trim() != "&nbsp;" ? rw.Cells[1].Text : "0");
                        b2 = b2 + Convert.ToDouble(rw.Cells[2].Text.Trim() != "&nbsp;" ? rw.Cells[2].Text : "0");
                        b3 = b3 + Convert.ToDouble(rw.Cells[3].Text.Trim() != "&nbsp;" ? rw.Cells[3].Text : "0");
                        b4 = b4 + Convert.ToDouble(rw.Cells[4].Text.Trim() != "&nbsp;" ? rw.Cells[4].Text : "0");
                        b5 = b5 + Convert.ToDouble(rw.Cells[5].Text.Trim() != "&nbsp;" ? rw.Cells[5].Text : "0");
                        b6 = b6 + Convert.ToDouble(rw.Cells[6].Text.Trim() != "&nbsp;" ? rw.Cells[6].Text : "0");
                        b7 = b7 + Convert.ToDouble(rw.Cells[7].Text.Trim() != "&nbsp;" ? rw.Cells[7].Text : "0");
                        b8 = b8 + Convert.ToDouble(rw.Cells[8].Text.Trim() != "&nbsp;" ? rw.Cells[8].Text : "0");
                    }
                    gvEOD.FooterRow.Cells[0].Text = "Total";
                    gvEOD.FooterRow.Cells[1].Text = b1.ToString("0.000");
                    gvEOD.FooterRow.Cells[2].Text = b2.ToString("0.000");
                    gvEOD.FooterRow.Cells[3].Text = b3.ToString("0.000");
                    gvEOD.FooterRow.Cells[4].Text = b4.ToString("0.000");
                    gvEOD.FooterRow.Cells[5].Text = b5.ToString("0.000");
                    gvEOD.FooterRow.Cells[6].Text = b6.ToString("0.000");
                    gvEOD.FooterRow.Cells[7].Text = b7.ToString("0.000");
                    gvEOD.FooterRow.Cells[8].Text = b8.ToString("0.000");

                }
                else
                {
                    gvEOD.DataSource = table2;
                    gvEOD.DataBind();
                }
            }
        }
        private DataTable MakeNamesTable()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn item = new DataColumn();
            item.DataType = System.Type.GetType("System.String");
            item.ColumnName = "#";
            namesTable.Columns.Add(item);

            DataColumn Open = new DataColumn();
            Open.DataType = System.Type.GetType("System.String");
            Open.ColumnName = "Open";
            namesTable.Columns.Add(Open);

            DataColumn ActualOpen = new DataColumn();
            ActualOpen.DataType = System.Type.GetType("System.String");
            ActualOpen.ColumnName = "Actual Open";
            namesTable.Columns.Add(ActualOpen);

            DataColumn OpeningDiff = new DataColumn();
            OpeningDiff.DataType = System.Type.GetType("System.String");
            OpeningDiff.ColumnName = "Opening Diff";
            namesTable.Columns.Add(OpeningDiff);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn AdditionQty = new DataColumn();
            AdditionQty.DataType = System.Type.GetType("System.String");
            AdditionQty.ColumnName = "Addition -Qty";
            namesTable.Columns.Add(AdditionQty);

            DataColumn Subtotal = new DataColumn();
            Subtotal.DataType = System.Type.GetType("System.String");
            Subtotal.ColumnName = "Subtotal";
            namesTable.Columns.Add(Subtotal);

            DataColumn ActualClose = new DataColumn();
            ActualClose.DataType = System.Type.GetType("System.String");
            ActualClose.ColumnName = "Actual Close";
            namesTable.Columns.Add(ActualClose);

            DataColumn Sold = new DataColumn();
            Sold.DataType = System.Type.GetType("System.String");
            Sold.ColumnName = "Sold";
            namesTable.Columns.Add(Sold);

            DataColumn EODSold = new DataColumn();
            EODSold.DataType = System.Type.GetType("System.String");
            EODSold.ColumnName = "EOD Sold";
            namesTable.Columns.Add(EODSold);

            DataColumn EODSoldD = new DataColumn();
            EODSoldD.DataType = System.Type.GetType("System.String");
            EODSoldD.ColumnName = "EOD Sold $";
            namesTable.Columns.Add(EODSoldD);

            DataColumn Diff = new DataColumn();
            Diff.DataType = System.Type.GetType("System.String");
            Diff.ColumnName = "Diff";
            namesTable.Columns.Add(Diff);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);

            return namesTable;
        }

        private DataTable MakeNamesTable2()
        {
            DataTable namesTable2 = new DataTable("Names2");

            DataColumn item = new DataColumn();
            item.DataType = System.Type.GetType("System.String");
            item.ColumnName = "#";
            namesTable2.Columns.Add(item);

            DataColumn Open = new DataColumn();
            Open.DataType = System.Type.GetType("System.String");
            Open.ColumnName = "Open";
            namesTable2.Columns.Add(Open);

            DataColumn ActualOpen = new DataColumn();
            ActualOpen.DataType = System.Type.GetType("System.String");
            ActualOpen.ColumnName = "Actual Open";
            namesTable2.Columns.Add(ActualOpen);

            //DataColumn OpeningDiff = new DataColumn();
            //OpeningDiff.DataType = System.Type.GetType("System.String");
            //OpeningDiff.ColumnName = "Opening Diff";
            //namesTable2.Columns.Add(OpeningDiff);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn Addition = new DataColumn();
            Addition.DataType = System.Type.GetType("System.String");
            Addition.ColumnName = "Addition";
            namesTable2.Columns.Add(Addition);

            DataColumn Subtotal = new DataColumn();
            Subtotal.DataType = System.Type.GetType("System.String");
            Subtotal.ColumnName = "Subtotal";
            namesTable2.Columns.Add(Subtotal);

            DataColumn Close = new DataColumn();
            Close.DataType = System.Type.GetType("System.String");
            Close.ColumnName = "Close";
            namesTable2.Columns.Add(Close);

            DataColumn CountSold = new DataColumn();
            CountSold.DataType = System.Type.GetType("System.String");
            CountSold.ColumnName = "Count Sold";
            namesTable2.Columns.Add(CountSold);

            DataColumn EODSold = new DataColumn();
            EODSold.DataType = System.Type.GetType("System.String");
            EODSold.ColumnName = "EOD Sold";
            namesTable2.Columns.Add(EODSold);

            //DataColumn EODSoldD = new DataColumn();
            //EODSoldD.DataType = System.Type.GetType("System.String");
            //EODSoldD.ColumnName = "EOD Sold $";
            //namesTable2.Columns.Add(EODSoldD);

            DataColumn Diff = new DataColumn();
            Diff.DataType = System.Type.GetType("System.String");
            Diff.ColumnName = "Diff";
            namesTable2.Columns.Add(Diff);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable2.Columns.Add(srno);

            return namesTable2;
        }

        //protected void txtDate_TextChanged(object sender, EventArgs e)
        //{
        //    if (rbLotto.Checked)
        //    {
        //        gvLotto.Style["display"] = "inline-block";
        //        gvEOD.Style["display"] = "none";
        //        gvbind();
        //    }
        //    else if (rbTobacco.Checked)
        //    {
        //        gvLotto.Style["display"] = "none";
        //        gvEOD.Style["display"] = "inline-block";
        //        gvbind2();
        //    }
        //    else if (rbFuel.Checked)
        //    {
        //        gvLotto.Style["display"] = "none";
        //        gvEOD.Style["display"] = "inline-block";
        //        gvbind2();
        //    }
        //    else if (rbMilk.Checked)
        //    {
        //        gvLotto.Style["display"] = "none";
        //        gvEOD.Style["display"] = "inline-block";
        //        gvbind2();
        //    }
        //    else if (rbOther.Checked)
        //    {
        //        gvLotto.Style["display"] = "none";
        //        gvEOD.Style["display"] = "inline-block";
        //        gvbind2();
        //    }
        //}

        protected void rbLotto_CheckedChanged(object sender, EventArgs e)
        {
            gvLotto.Style["display"] = "inline-block";
            gvEOD.Style["display"] = "none";
            gvbind();
        }

        protected void rbTobacco_CheckedChanged(object sender, EventArgs e)
        {
            gvLotto.Style["display"] = "none";
            gvEOD.Style["display"] = "inline-block";
            gvbind2();
        }

        protected void rbFuel_CheckedChanged(object sender, EventArgs e)
        {
            gvLotto.Style["display"] = "none";
            gvEOD.Style["display"] = "inline-block";
            gvbind2();
            BindEodGrid();
        }

        protected void rbMilk_CheckedChanged(object sender, EventArgs e)
        {
            gvLotto.Style["display"] = "none";
            gvEOD.Style["display"] = "inline-block";
            gvbind2();
        }

        protected void rbOther_CheckedChanged(object sender, EventArgs e)
        {
            gvLotto.Style["display"] = "none";
            gvEOD.Style["display"] = "inline-block";
            gvbind2();
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            BindEodGrid();
            lblMonth.Text = "EOD Date : "; lblSite.Text = "Site : "; lblCategory.Text = "Category : ";
            if (txtReceiptDate.Text.Trim() != "")
            {
                string strCat = "";
                if (rbFuel.Checked) strCat = "Fuel"; if (rbMilk.Checked) strCat = "Milk"; if (rbLotto.Checked) strCat = "Lotto"; if (rbTobacco.Checked) strCat = "Tobacco"; if (rbOther.Checked) strCat = "Other";
                lblMonth.Text = "EOD Date : " + txtReceiptDate.Text;
                lblSite.Text = "Site : " + ddlSite.SelectedItem.Text;
                lblCategory.Text = "Category : " + strCat;
                if (rbLotto.Checked)
                {
                    gvLotto.Style["display"] = "inline-block";
                    gvEOD.Style["display"] = "none";
                    gvbind();
                }
                else if (rbTobacco.Checked)
                {
                    gvLotto.Style["display"] = "none";
                    gvEOD.Style["display"] = "inline-block";
                    gvbind2();
                }
                else if (rbFuel.Checked)
                {
                    gvLotto.Style["display"] = "none";
                    gvEOD.Style["display"] = "inline-block";
                    gvbind2();
                }
                else if (rbMilk.Checked)
                {
                    gvLotto.Style["display"] = "none";
                    gvEOD.Style["display"] = "inline-block";
                    gvbind2();
                }
                else if (rbOther.Checked)
                {
                    gvLotto.Style["display"] = "none";
                    gvEOD.Style["display"] = "inline-block";
                    gvbind2();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Date...!')", true);
            }
        }
    }
}