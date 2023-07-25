using Data_Access;
using IMSDataProvider;
using System;
using System.Data;

namespace IMS.Report
{
    public partial class SalesReport : System.Web.UI.Page
    {
        public static string _SiteId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    //ddlYear.Items.Insert(0, new ListItem("---Select---", "0"));
                    //ddlYear.Items.Insert(1, new ListItem(DateTime.Now.Year.ToString(), DateTime.Now.Year.ToString()));
                    //ddlYear.Items.Insert(2, new ListItem(DateTime.Now.AddYears(-1).Year.ToString(), DateTime.Now.AddYears(-1).Year.ToString()));
                    //ddlYear.Items.Insert(3, new ListItem(DateTime.Now.AddYears(-2).Year.ToString(), DateTime.Now.AddYears(-2).Year.ToString()));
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
                    lblDate.Text = "Date : " + DateTime.Now.ToString("dd-MMM-yyyy");

                    DateTime date = DateTime.Now.Date;
                    var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
                    var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                    txtStartDate.Text = firstDayOfMonth.ToString("dd-MMM-yyyy");
                    txtEndDate.Text = lastDayOfMonth.ToString("dd-MMM-yyyy");

                    BindEODSummaryReport();
                    //gvbind();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void BindEODSummaryReport()
        {
            DateTime startDate = Convert.ToDateTime(txtStartDate.Text);
            DateTime endDate = Convert.ToDateTime(txtEndDate.Text);

            var lst = new ReportsProvider().GetEODSummaryReport(_SiteId, startDate, endDate);
            gvDetails.DataSource = lst;
            gvDetails.DataBind();
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            // gvbind();
            _SiteId = ddlSite.SelectedValue;
            lblSite.Text = ddlSite.SelectedItem.Text;
            BindEODSummaryReport();
        }
        private DataTable MakeNamesTable()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn Month = new DataColumn();
            Month.DataType = System.Type.GetType("System.String");
            Month.ColumnName = "Month";
            namesTable.Columns.Add(Month);

            DataColumn Date = new DataColumn();
            Date.DataType = System.Type.GetType("System.String");
            Date.ColumnName = "Date";
            namesTable.Columns.Add(Date);

            DataColumn CStoreSale = new DataColumn();
            CStoreSale.DataType = System.Type.GetType("System.String");
            CStoreSale.ColumnName = "CStoreSale";
            namesTable.Columns.Add(CStoreSale);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn Discounts = new DataColumn();
            Discounts.DataType = System.Type.GetType("System.String");
            Discounts.ColumnName = "Discounts";
            namesTable.Columns.Add(Discounts);

            DataColumn Fuel = new DataColumn();
            Fuel.DataType = System.Type.GetType("System.String");
            Fuel.ColumnName = "Fuel";
            namesTable.Columns.Add(Fuel);

            DataColumn Gst = new DataColumn();
            Gst.DataType = System.Type.GetType("System.String");
            Gst.ColumnName = "Gst";
            namesTable.Columns.Add(Gst);

            DataColumn DepositLevy = new DataColumn();
            DepositLevy.DataType = System.Type.GetType("System.String");
            DepositLevy.ColumnName = "DepositLevy";
            namesTable.Columns.Add(DepositLevy);

            DataColumn Total = new DataColumn();
            Total.DataType = System.Type.GetType("System.String");
            Total.ColumnName = "Total";
            namesTable.Columns.Add(Total);

            DataColumn AirMilesCash = new DataColumn();
            AirMilesCash.DataType = System.Type.GetType("System.String");
            AirMilesCash.ColumnName = "AirMilesCash";
            namesTable.Columns.Add(AirMilesCash);

            DataColumn CashforBankDeposit = new DataColumn();
            CashforBankDeposit.DataType = System.Type.GetType("System.String");
            CashforBankDeposit.ColumnName = "CashforBankDeposit";
            namesTable.Columns.Add(CashforBankDeposit);

            DataColumn CashDriveAway = new DataColumn();
            CashDriveAway.DataType = System.Type.GetType("System.String");
            CashDriveAway.ColumnName = "CashDriveAway";
            namesTable.Columns.Add(CashDriveAway);

            DataColumn DebitCredit = new DataColumn();
            DebitCredit.DataType = System.Type.GetType("System.String");
            DebitCredit.ColumnName = "DebitCredit";
            namesTable.Columns.Add(DebitCredit);

            DataColumn LottoWinnerGiftCard = new DataColumn();
            LottoWinnerGiftCard.DataType = System.Type.GetType("System.String");
            LottoWinnerGiftCard.ColumnName = "LottoWinnerGiftCard";
            namesTable.Columns.Add(LottoWinnerGiftCard);

            DataColumn Total2 = new DataColumn();
            Total2.DataType = System.Type.GetType("System.String");
            Total2.ColumnName = "Total2";
            namesTable.Columns.Add(Total2);

            DataColumn Diff = new DataColumn();
            Diff.DataType = System.Type.GetType("System.String");
            Diff.ColumnName = "Diff";
            namesTable.Columns.Add(Diff);

            DataColumn ActualShort = new DataColumn();
            ActualShort.DataType = System.Type.GetType("System.String");
            ActualShort.ColumnName = "ActualShort";
            namesTable.Columns.Add(ActualShort);

            DataColumn CashPayoutforStorePurchases = new DataColumn();
            CashPayoutforStorePurchases.DataType = System.Type.GetType("System.String");
            CashPayoutforStorePurchases.ColumnName = "CashPayoutforStorePurchases";
            namesTable.Columns.Add(CashPayoutforStorePurchases);

            DataColumn CashLottoPayout = new DataColumn();
            CashLottoPayout.DataType = System.Type.GetType("System.String");
            CashLottoPayout.ColumnName = "CashLottoPayout";
            namesTable.Columns.Add(CashLottoPayout);

            DataColumn CashPaidforStorePurchases = new DataColumn();
            CashPaidforStorePurchases.DataType = System.Type.GetType("System.String");
            CashPaidforStorePurchases.ColumnName = "CashPaidforStorePurchases";
            namesTable.Columns.Add(CashPaidforStorePurchases);

            DataColumn CashPaidtothirdpartiesemployee = new DataColumn();
            CashPaidtothirdpartiesemployee.DataType = System.Type.GetType("System.String");
            CashPaidtothirdpartiesemployee.ColumnName = "CashPaidtothirdpartiesemployee";
            namesTable.Columns.Add(CashPaidtothirdpartiesemployee);

            DataColumn CashPaidtoMgtDeepakRicky = new DataColumn();
            CashPaidtoMgtDeepakRicky.DataType = System.Type.GetType("System.String");
            CashPaidtoMgtDeepakRicky.ColumnName = "CashPaidtoMgtDeepakRicky";
            namesTable.Columns.Add(CashPaidtoMgtDeepakRicky);

            DataColumn CashShortaddedtoChange = new DataColumn();
            CashShortaddedtoChange.DataType = System.Type.GetType("System.String");
            CashShortaddedtoChange.ColumnName = "CashShortaddedtoChange";
            namesTable.Columns.Add(CashShortaddedtoChange);

            DataColumn GiftCertificateUSdollar = new DataColumn();
            GiftCertificateUSdollar.DataType = System.Type.GetType("System.String");
            GiftCertificateUSdollar.ColumnName = "GiftCertificateUSdollar";
            namesTable.Columns.Add(GiftCertificateUSdollar);

            DataColumn CashReceived = new DataColumn();
            CashReceived.DataType = System.Type.GetType("System.String");
            CashReceived.ColumnName = "CashReceived";
            namesTable.Columns.Add(CashReceived);

            DataColumn TotalLottopayout = new DataColumn();
            TotalLottopayout.DataType = System.Type.GetType("System.String");
            TotalLottopayout.ColumnName = "TotalLottopayout";
            namesTable.Columns.Add(TotalLottopayout);

            DataColumn BalanceleftforBankDeposit = new DataColumn();
            BalanceleftforBankDeposit.DataType = System.Type.GetType("System.String");
            BalanceleftforBankDeposit.ColumnName = "BalanceleftforBankDeposit";
            namesTable.Columns.Add(BalanceleftforBankDeposit);

            DataColumn ActualBankDeposit = new DataColumn();
            ActualBankDeposit.DataType = System.Type.GetType("System.String");
            ActualBankDeposit.ColumnName = "ActualBankDeposit";
            namesTable.Columns.Add(ActualBankDeposit);

            //DataColumn Difference = new DataColumn();
            //Difference.DataType = System.Type.GetType("System.String");
            //Difference.ColumnName = "Difference";
            //namesTable.Columns.Add(Difference);

            //DataColumn Remarks = new DataColumn();
            //Remarks.DataType = System.Type.GetType("System.String");
            //Remarks.ColumnName = "Remarks";
            //namesTable.Columns.Add(Remarks);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);

            return namesTable;
        }
        //void gvbind()
        //{
        //    lblMonth.Text = "Month : "; lblSite.Text = "Site : ";
        //    DataTable srch = null;
        //    DataTable table;
        //    table = MakeNamesTable();
        //    DataRow row;
        //    row = table.NewRow();
        //    row["Month"] = "";
        //    row["Date"] = "";
        //    row["CStoreSale"] = "";
        //    row["Discounts"] = "";
        //    row["Fuel"] = "";
        //    row["Gst"] = "";
        //    row["DepositLevy"] = "";
        //    row["Total"] = "";
        //    row["AirMilesCash"] = "";
        //    row["CashforBankDeposit"] = "";
        //    row["CashDriveAway"] = "";
        //    row["DebitCredit"] = "";
        //    row["LottoWinnerGiftCard"] = "";
        //    row["Total2"] = "";
        //    row["Diff"] = "";
        //    row["ActualShort"] = "";
        //    row["CashPayoutforStorePurchases"] = "";
        //    row["CashLottoPayout"] = "";
        //    row["CashPaidforStorePurchases"] = "";
        //    row["CashPaidtothirdpartiesemployee"] = "";
        //    row["CashPaidtoMgtDeepakRicky"] = "";
        //    row["CashShortaddedtoChange"] = "";
        //    row["GiftCertificateUSdollar"] = "";
        //    row["CashReceived"] = "";
        //    row["TotalLottopayout"] = "";
        //    row["BalanceleftforBankDeposit"] = "";
        //    row["ActualBankDeposit"] = "";
        //    row["Difference"] = "";
        //    row["Remarks"] = "";
        //    table.Rows.Add(row);
        //    srch = Query.ShowResult.FetchDataTable("SELECT DATENAME(MM,a.SaleDate) AS [Month],CONVERT(varchar,a.SaleDate,106) AS [Date], a.[CStoreSale],b.[Discount] [Discounts],a.[TotalFuelSale] [Fuel],'' [Gst],b.[Tax]+b.[ContainerDeposite] [DepositLevy],'' [Total],c.[VendorPayout]+c.[LotteryPayout]+c.[SafeDrop] [AirMilesCash],bd.[CashCAD]+bd.[CashUSD] [CashforBankDeposit],'' [CashDriveAway],sa.[TotalCrDr] [DebitCredit],od.SoldAmt [LottoWinnerGiftCard],'' [Total2],'' [Diff],'' [ActualShort],co.CashPayOutFromTill [CashPayoutforStorePurchases],co.CashLottoPayOutFromTill [CashLottoPayout],co.CashPaidToStorePurch [CashPaidforStorePurchases],co.CashPaidToEmp [CashPaidtothirdpartiesemployee],co.CashPaidToMgt [CashPaidtoMgtDeepakRicky],co.[CashShortAddedChange] [CashShortaddedtoChange],co.[GiftCertiUSDollar] [GiftCertificateUSdollar],cf.[CashReceipt] [CashReceived],'' [TotalLottopayout],'' [BalanceleftforBankDeposit],cf.[ActualBankDrop] [ActualBankDeposit],'' [Difference],'' [Remarks] FROM [tbl_CStore] a LEFT OUTER JOIN [tbl_EODDeposite] b on a.SaleDate=b.SaleDocDate LEFT OUTER JOIN [tbl_EODTenderDetail] c on a.SaleDate=c.SaleDocDate AND c.[SaleItem]='Air Miles Cash' LEFT OUTER JOIN [tbl_EODBankDropDetailB] bd ON a.SaleDate=bd.SaleDocDate LEFT OUTER JOIN [tbl_SettlementAdvice] sa ON a.SaleDate=sa.[SettlementDate] LEFT OUTER JOIN [tbl_EODOtherDetail] od ON a.SaleDate=od.SaleDocDate AND od.[SaleItem]='Gift Card' LEFT OUTER JOIN [tbl_EODCashOut] co ON a.SaleDate=co.SaleDocDate LEFT OUTER JOIN [tbl_ConsolidateFile] cf ON a.SaleDate=cf.SaleDate WHERE YEAR(a.SaleDate)='" + ddlYear.SelectedValue + "' AND MONTH(a.SaleDate)='" + ddlMonth.SelectedValue + "'");
        //    if (srch != null)
        //    {
        //        lblMonth.Text = "Month : " + ddlMonth.SelectedItem.Text + " - " + ddlYear.SelectedValue;
        //        lblSite.Text = "Site : " + ddlSite.SelectedItem.Text;
        //        if (srch.Rows.Count > 0)
        //        {
        //            gvDetails.DataSource = srch;
        //            gvDetails.DataBind();
        //            double b2 = 0.000, b3 = 0.000, b4 = 0.000, b5 = 0.000, b6 = 0.000, b7 = 0.000, b8 = 0.000, b9 = 0.000, b10 = 0.000, b11 = 0.000, b12 = 0.000, b13 = 0.000, b14 = 0.000, b15 = 0.000, b16 = 0.000, b17 = 0.000, b18 = 0.000, b19 = 0.000, b20 = 0.000, b21 = 0.000, b22 = 0.000, b23 = 0.000, b24 = 0.000, b25 = 0.000, b26 = 0.000, b27 = 0.000;
        //            foreach (GridViewRow rw in gvDetails.Rows)
        //            {
        //                b2 = b2 + Convert.ToDouble(rw.Cells[2].Text.Trim() != "&nbsp;" ? rw.Cells[2].Text : "0");
        //                b3 = b3 + Convert.ToDouble(rw.Cells[3].Text.Trim() != "&nbsp;" ? rw.Cells[3].Text : "0");
        //                b4 = b4 + Convert.ToDouble(rw.Cells[4].Text.Trim() != "&nbsp;" ? rw.Cells[4].Text : "0");
        //                b5 = b5 + Convert.ToDouble(rw.Cells[5].Text.Trim() != "&nbsp;" ? rw.Cells[5].Text : "0");
        //                b6 = b6 + Convert.ToDouble(rw.Cells[6].Text.Trim() != "&nbsp;" ? rw.Cells[6].Text : "0");
        //                b7 = b7 + Convert.ToDouble(rw.Cells[7].Text.Trim() != "&nbsp;" ? rw.Cells[7].Text : "0");
        //                b8 = b8 + Convert.ToDouble(rw.Cells[8].Text.Trim() != "&nbsp;" ? rw.Cells[8].Text : "0");
        //                b9 = b9 + Convert.ToDouble(rw.Cells[9].Text.Trim() != "&nbsp;" ? rw.Cells[9].Text : "0");
        //                b10 = b10 + Convert.ToDouble(rw.Cells[10].Text.Trim() != "&nbsp;" ? rw.Cells[10].Text : "0");
        //                b11 = b11 + Convert.ToDouble(rw.Cells[11].Text.Trim() != "&nbsp;" ? rw.Cells[11].Text : "0");
        //                b12 = b12 + Convert.ToDouble(rw.Cells[12].Text.Trim() != "&nbsp;" ? rw.Cells[12].Text : "0");
        //                b13 = b13 + Convert.ToDouble(rw.Cells[13].Text.Trim() != "&nbsp;" ? rw.Cells[13].Text : "0");
        //                b14 = b14 + Convert.ToDouble(rw.Cells[14].Text.Trim() != "&nbsp;" ? rw.Cells[14].Text : "0");
        //                b15 = b15 + Convert.ToDouble(rw.Cells[15].Text.Trim() != "&nbsp;" ? rw.Cells[15].Text : "0");
        //                b16 = b16 + Convert.ToDouble(rw.Cells[16].Text.Trim() != "&nbsp;" ? rw.Cells[16].Text : "0");
        //                b17 = b17 + Convert.ToDouble(rw.Cells[17].Text.Trim() != "&nbsp;" ? rw.Cells[17].Text : "0");
        //                b18 = b18 + Convert.ToDouble(rw.Cells[18].Text.Trim() != "&nbsp;" ? rw.Cells[18].Text : "0");
        //                b19 = b19 + Convert.ToDouble(rw.Cells[19].Text.Trim() != "&nbsp;" ? rw.Cells[19].Text : "0");
        //                b20 = b20 + Convert.ToDouble(rw.Cells[20].Text.Trim() != "&nbsp;" ? rw.Cells[20].Text : "0");
        //                b21 = b21 + Convert.ToDouble(rw.Cells[21].Text.Trim() != "&nbsp;" ? rw.Cells[21].Text : "0");
        //                b22 = b22 + Convert.ToDouble(rw.Cells[22].Text.Trim() != "&nbsp;" ? rw.Cells[22].Text : "0");
        //                b23 = b23 + Convert.ToDouble(rw.Cells[23].Text.Trim() != "&nbsp;" ? rw.Cells[23].Text : "0");
        //                b24 = b24 + Convert.ToDouble(rw.Cells[24].Text.Trim() != "&nbsp;" ? rw.Cells[24].Text : "0");
        //                b25 = b25 + Convert.ToDouble(rw.Cells[25].Text.Trim() != "&nbsp;" ? rw.Cells[25].Text : "0");
        //                b26 = b26 + Convert.ToDouble(rw.Cells[26].Text.Trim() != "&nbsp;" ? rw.Cells[26].Text : "0");
        //                b27 = b27 + Convert.ToDouble(rw.Cells[27].Text.Trim() != "&nbsp;" ? rw.Cells[27].Text : "0");

        //                Label lblCSoreSale = (Label)rw.FindControl("lblCSoreSale");
        //                Label lblDiscounts = (Label)rw.FindControl("lblDiscounts");
        //                Label lblFuel = (Label)rw.FindControl("lblFuel");
        //                Label lblGst = (Label)rw.FindControl("lblGst");
        //                Label lblDepositLevy = (Label)rw.FindControl("lblDepositLevy");
        //                Label lblTotal = (Label)rw.FindControl("lblTotal");
        //                Label lblAirMilesCash = (Label)rw.FindControl("lblAirMilesCash");
        //                Label lblCashforBankDeposit = (Label)rw.FindControl("lblCashforBankDeposit");//
        //                Label lblCashDriveAway = (Label)rw.FindControl("lblCashDriveAway");
        //                Label lblDebitCredit = (Label)rw.FindControl("lblDebitCredit");
        //                Label lblLottoWinnerGiftCard = (Label)rw.FindControl("lblLottoWinnerGiftCard");
        //                Label lblTotal2 = (Label)rw.FindControl("lblTotal2");
        //                Label lblDiff = (Label)rw.FindControl("lblDiff");
        //                Label lblActualShort = (Label)rw.FindControl("lblActualShort");
        //                Label lblCashLottoPayout = (Label)rw.FindControl("lblCashLottoPayout");//
        //                Label lblTotalLottopayout = (Label)rw.FindControl("lblTotalLottopayout");

        //                Label lblCashPayoutforStorePurchases = (Label)rw.FindControl("lblCashPayoutforStorePurchases");
        //                //Label lblCashLottoPayout = (Label)rw.FindControl("lblCashLottoPayout");
        //                Label lblCashPaidforStorePurchases = (Label)rw.FindControl("lblCashPaidforStorePurchases");
        //                Label lblCashPaidtothirdpartiesemployee = (Label)rw.FindControl("lblCashPaidtothirdpartiesemployee");
        //                Label lblCashPaidtoMgtDeepakRicky = (Label)rw.FindControl("lblCashPaidtoMgtDeepakRicky");
        //                Label lblCashShortaddedtoChange = (Label)rw.FindControl("lblCashShortaddedtoChange");
        //                Label lblCashReceived = (Label)rw.FindControl("lblCashReceived");
        //                //Label lblCashforBankDeposit = (Label)rw.FindControl("lblCashforBankDeposit");
        //                Label lblBalanceleftforBankDeposit = (Label)rw.FindControl("lblBalanceleftforBankDeposit");

        //                Label lblActualBankDeposit = (Label)rw.FindControl("lblActualBankDeposit");
        //                Label lblDifference = (Label)rw.FindControl("lblDifference");

        //                lblTotal.Text = (Convert.ToDouble(lblCSoreSale.Text.Trim() != "" ? lblCSoreSale.Text : "0.00") + Convert.ToDouble(lblDiscounts.Text.Trim() != "" ? lblDiscounts.Text : "0.00") + Convert.ToDouble(lblFuel.Text.Trim() != "" ? lblFuel.Text : "0.00") + Convert.ToDouble(lblGst.Text.Trim() != "" ? lblGst.Text : "0.00") + Convert.ToDouble(lblDepositLevy.Text.Trim() != "" ? lblDepositLevy.Text : "0.00")).ToString("0.000");
        //                lblTotal2.Text = (Convert.ToDouble(lblAirMilesCash.Text.Trim() != "" ? lblAirMilesCash.Text : "0.00") + Convert.ToDouble(lblCashforBankDeposit.Text.Trim() != "" ? lblCashforBankDeposit.Text : "0.00") + Convert.ToDouble(lblCashDriveAway.Text.Trim() != "" ? lblCashDriveAway.Text : "0.00") + Convert.ToDouble(lblDebitCredit.Text.Trim() != "" ? lblDebitCredit.Text : "0.00") + Convert.ToDouble(lblLottoWinnerGiftCard.Text.Trim() != "" ? lblLottoWinnerGiftCard.Text : "0.00")).ToString("0.000");
        //                lblDiff.Text = (Convert.ToDouble(lblTotal2.Text.Trim() != "" ? lblTotal2.Text : "0.00") - Convert.ToDouble(lblTotal.Text.Trim() != "" ? lblTotal.Text : "0.00")).ToString("0.000");
        //                lblActualShort.Text = (Convert.ToDouble(lblDiff.Text.Trim() != "" ? lblDiff.Text : "0.00") - Convert.ToDouble(lblDiscounts.Text.Trim() != "" ? lblDiscounts.Text : "0.00")).ToString("0.000");
        //                lblTotalLottopayout.Text = (Convert.ToDouble(lblCashLottoPayout.Text.Trim() != "" ? lblCashLottoPayout.Text : "0.00") + Convert.ToDouble(lblLottoWinnerGiftCard.Text.Trim() != "" ? lblLottoWinnerGiftCard.Text : "0.00")).ToString("0.000");
        //                lblBalanceleftforBankDeposit.Text = ((Convert.ToDouble(lblCashforBankDeposit.Text.Trim() != "" ? lblCashforBankDeposit.Text : "0.00") + Convert.ToDouble(lblCashReceived.Text.Trim() != "" ? lblCashReceived.Text : "0.00")) - (Convert.ToDouble(lblCashPayoutforStorePurchases.Text.Trim() != "" ? lblCashPayoutforStorePurchases.Text : "0.00") + Convert.ToDouble(lblCashLottoPayout.Text.Trim() != "" ? lblCashLottoPayout.Text : "0.00") + Convert.ToDouble(lblCashPaidforStorePurchases.Text.Trim() != "" ? lblCashPaidforStorePurchases.Text : "0.00") + Convert.ToDouble(lblCashPaidtothirdpartiesemployee.Text.Trim() != "" ? lblCashPaidtothirdpartiesemployee.Text : "0.00") + Convert.ToDouble(lblCashPaidtoMgtDeepakRicky.Text.Trim() != "" ? lblCashPaidtoMgtDeepakRicky.Text : "0.00") + Convert.ToDouble(lblCashShortaddedtoChange.Text.Trim() != "" ? lblCashShortaddedtoChange.Text : "0.00"))).ToString("0.000");
        //                lblDifference.Text = (Convert.ToDouble(lblActualBankDeposit.Text.Trim() != "" ? lblActualBankDeposit.Text : "0.00") - Convert.ToDouble(lblBalanceleftforBankDeposit.Text.Trim() != "" ? lblBalanceleftforBankDeposit.Text : "0.00")).ToString("0.000");
        //            }
        //            gvDetails.FooterRow.Cells[0].Text = "Total";
        //            gvDetails.FooterRow.Cells[2].Text = b2.ToString("0.000");
        //            gvDetails.FooterRow.Cells[3].Text = b3.ToString("0.000");
        //            gvDetails.FooterRow.Cells[4].Text = b4.ToString("0.000");
        //            gvDetails.FooterRow.Cells[5].Text = b5.ToString("0.000");
        //            gvDetails.FooterRow.Cells[6].Text = b6.ToString("0.000");
        //            gvDetails.FooterRow.Cells[7].Text = b7.ToString("0.000");
        //            gvDetails.FooterRow.Cells[8].Text = b8.ToString("0.000");
        //            gvDetails.FooterRow.Cells[9].Text = b9.ToString("0.000");
        //            gvDetails.FooterRow.Cells[10].Text = b10.ToString("0.000");
        //            gvDetails.FooterRow.Cells[11].Text = b11.ToString("0.000");
        //            gvDetails.FooterRow.Cells[12].Text = b12.ToString("0.000");
        //            gvDetails.FooterRow.Cells[13].Text = b13.ToString("0.000");
        //            gvDetails.FooterRow.Cells[14].Text = b14.ToString("0.000");
        //            gvDetails.FooterRow.Cells[15].Text = b15.ToString("0.000");
        //            gvDetails.FooterRow.Cells[16].Text = b16.ToString("0.000");
        //            gvDetails.FooterRow.Cells[17].Text = b17.ToString("0.000");
        //            gvDetails.FooterRow.Cells[18].Text = b18.ToString("0.000");
        //            gvDetails.FooterRow.Cells[19].Text = b19.ToString("0.000");
        //            gvDetails.FooterRow.Cells[20].Text = b20.ToString("0.000");
        //            gvDetails.FooterRow.Cells[21].Text = b21.ToString("0.000");
        //            gvDetails.FooterRow.Cells[22].Text = b22.ToString("0.000");
        //            gvDetails.FooterRow.Cells[23].Text = b23.ToString("0.000");
        //            gvDetails.FooterRow.Cells[24].Text = b24.ToString("0.000");
        //            gvDetails.FooterRow.Cells[25].Text = b25.ToString("0.000");
        //            gvDetails.FooterRow.Cells[26].Text = b26.ToString("0.000");
        //            gvDetails.FooterRow.Cells[27].Text = b27.ToString("0.000");
        //        }
        //        else
        //        {
        //            gvDetails.DataSource = table;
        //            gvDetails.DataBind();
        //        }
        //        srch.Dispose(); srch.Clear(); srch = null;
        //    }
        //}
    }
}