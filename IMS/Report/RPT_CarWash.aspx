<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="RPT_CarWash.aspx.cs" Inherits="IMS.Report.RPT_CarWash" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>
    <%-------------------  Export Reports-----------------%>
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.3.js" integrity="sha256-nQLuAZGRRcILA+6dMBOvcRh5Pe310sBpanc6+QBmyVM=" crossorigin="anonymous"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
    <%-------------------  Export Reports-----------------%>

    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
            $('#fm_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#to_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
    <style type="text/css">
          .toggle.ios, .toggle-on.ios, .toggle-off.ios {
            border-radius: 20px;
        }

            .toggle.ios .toggle-handle {
                border-radius: 20px;
            }
        .tb_Col{
            background-color:#F4D35E;
        }
        .tb_ColDiff{
            background-color:#f95738;
        }
        .tb_ColFoot{
            background-color:#a8dadc;
        }
        table>thead:first-child>tr:first-child>th{
            border-top: 2px solid #000000 !important;
            border-top:0px !important;
        }
        .div1 {
            height: 450px;
            overflow: auto
        }

        table th {
            position: -webkit-sticky;
            position: sticky;
            top: 0;
        }


        .thead1 {
            border-top: 2px solid #000000 !important;
            background-color: #3c8dbc !important;
            color: #fff !important;
        }

        .table-bordered1 thead tr th,
        .table-bordered1 tbody tr th,
        .table-bordered1 tfoot tr th,
        .table-bordered1 thead tr td,
        .table-bordered1 tbody tr td,
        .table-bordered1 tfoot tr td {
            border: 2px solid #000000 !important;
        }

        .tableAmount {
            text-align: right; /* Set the alignment to right */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">CarWash Detailed Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">CarWash Detailed Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Month Wise" data-off="Day Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                                <div class="col-sm-8" style="float: right">
                                    <i style="font-size: 24px; float: right; color: #1d6f42" class="fa" id="btnExport">&#xf1c3;</i>
                                    <span style="width: 5px; float: right">&nbsp; </span>
                                    <i style="font-size: 24px; float: right; color: red" class="fa" id="print" onclick="printContent()">&#xf1c1;</i>
                                </div>
                            </div>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Company" title="Company" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Company</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCompany">
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <div class="col-sm-10">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <div id="tbl_Month" class="tbl_Months">
                                    <table id="tblCarWashDetailedMonthlyReport" class="tableMonthly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Site Name</th>

                                                <th class="thead1">Sum Of Item Sale POS</th>
                                                <th class="thead1">Sum Of GST Collected</th>
                                                <th class="thead1">Sum Of Total Sales POS</th>
                                                                    
                                                <th class="thead1">Sum Of Automotive Products & Others</th>
                                                <th class="thead1">Sum Of GST On Automotive</th>
                                                <th class="thead1">Sum Of Tap & Wash</th>
                                                <th class="thead1">Sum Of 1 Min Car Wash(T&P)</th>
                                                <th class="thead1">Sum Of GST On 1 Min Car Wash</th>
                                                <th class="thead1">Sum Of Total</th>
                                                <th class="thead1">Sum Of Sales Difference</th>
                                                                    
                                                <th class="thead1">Sum Of Total POS</th>
                                                <th class="thead1">Sum Of Tap & Wash Payout</th>
                                                <th class="thead1">Sum Of Canadian Cash</th>
                                                <th class="thead1">Sum Of Difference</th>
                                                                    
                                                <th class="thead1">Sum Of Dummy Coin Sold</th>
                                                <th class="thead1">Sum Of Car Wash Money Coins</th>
                                                <th class="thead1">Sum Of Dummy Coins</th>
                                                <th class="thead1">Sum Of Total Coins</th>
                                                <th class="thead1">Sum Of Cash Difference(Actual Cash)</th>
                                                                   
                                                <th class="thead1">Sum Of Accupump Tap & Wash</th>
                                                <th class="thead1">Sum Of Accupump Cash Income Includes Dummy</th>
                                                <th class="thead1">Sum Of Difference</th>
                                                                    
                                                <th class="thead1">Sum Of CarWash Rent PDI</th>
                                                <th class="thead1">Sum Of Car Wash Rent Calculation</th>
                                                <th class="thead1">Sum Of Difference</th>
                                                 <th class="thead1">Sum Of Total Car Wash Sale</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MItemSalePos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MGSTCollected"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_MTotalSalePos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MAutomativeProdOther"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MGSTOnAutomative"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MTapWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MOneMinCarWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MGSTOnOneMinCarWash"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_MTotal"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_MSaleDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_MTotalPos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MTapWashPayment"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MCanadianCash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_MDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MDummyCoinSold"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MCarWashMoneyCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MDummyCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_MTotalCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_MCashDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MAccupumpTapWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MAccupumpCashIncomeIncludeDummy"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_MDiffCashAccuVSActual"></label>
                                                </td>

                                                 <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MCarwasRentPDI"></label>
                                                </td>
                                                 <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MCarwashRentCalculation"></label>
                                                </td>
                                                 <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_MCarwashDiffLast"></label>
                                                </td>
                                                 <td class="tableAmount tb_Col">
                                                    <label id="lbl_MTotalCarWashSale"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                   </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                    <table id="tblCarWashDetailedDailyReport" class="tableDaily table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Site Name</th>
                                                <th class="thead1">Date</th>

                                                <th class="thead1">Item Sale POS</th>
                                                <th class="thead1">GST Collected</th>
                                                <th class="thead1">Total Sales POS</th>

                                                <th class="thead1">Automotive Products & Others</th>
                                                <th class="thead1">GST On Automotive</th>
                                                <th class="thead1">Tap & Wash</th>
                                                <th class="thead1">1 Min Car Wash(T&P)</th>
                                                <th class="thead1">GST On 1 Min Car Wash</th>
                                                <th class="thead1">Total</th>
                                                <th class="thead1">Sales Difference</th>

                                                <th class="thead1">Total POS</th>
                                                <th class="thead1">Tap & Wash Payout</th>
                                                <th class="thead1">Canadian Cash</th>
                                                <th class="thead1">Difference</th>

                                                <th class="thead1">Dummy Coin Sold</th>
                                                <th class="thead1">Car Wash Money Coins</th>
                                                <th class="thead1">Dummy Coins</th>
                                                <th class="thead1">Total Coins</th>
                                                <th class="thead1">Cash Difference(Actual Cash)</th>

                                                <th class="thead1">Accupump Tap & Wash</th>
                                                <th class="thead1">Accupump Cash Income Includes Dummy</th>
                                                <th class="thead1">Difference</th>

                                                <th class="thead1">CarWash Rent PDI</th>
                                                <th class="thead1">Car Wash Rent Calculation</th>
                                                <th class="thead1">Difference</th>
                                                 <th class="thead1">Total Car Wash Sale</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_ItemSalePos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_GSTCollected"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_TotalSalePos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_AutomativeProdOther"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_GSTOnAutomative"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_TapWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_OneMinCarWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_GSTOnOneMinCarWash"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_Total"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_SaleDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_TotalPos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_TapWashPayment"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_CanadianCash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_Diff"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_DummyCoinSold"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_CarWashMoneyCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_DummyCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_TotalCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_CashDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_AccupumpTapWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_AccupumpCashIncomeIncludeDummy"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_DiffCashAccuVSActual"></label>
                                                </td>

                                                 <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_CarwasRentPDI"></label>
                                                </td>
                                                 <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_CarwashRentCalculation"></label>
                                                </td>
                                                 <td class="tableAmount tb_ColDiff report-diff">
                                                    <label id="lbl_CarwashDiffLast"></label>
                                                </td>
                                                 <td class="tableAmount tb_Col">
                                                    <label id="lbl_TotalCarWashSale"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>
                                </div>

                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    
    <script type="text/javascript">
        let count = 0;
        const tblCarWashDetailedMonthlyReportBody = $('#tblCarWashDetailedMonthlyReport tbody');
        const tblCarWashDetailedMonthlyReport = $("#tblCarWashDetailedMonthlyReport");

        const tblCarWashDetailedDailyReportBody = $('#tblCarWashDetailedDailyReport tbody');
        const tblCarWashDetailedDailyReport = $("#tblCarWashDetailedDailyReport");
        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {
            ItemSalePos: 0,
            GSTCollected: 0,
            TotalSalePos: 0,

            TotalPos: 0,
            TapWashPayment: 0,
            CanadianCash: 0,
            Diff: 0,

            AutomativeProdOther: 0,
            GSTOnAutomative: 0,
            TapWash: 0,
            OneMinCarWash: 0,
            GSTOnOneMinCarWash: 0,
            Total: 0,
            SaleDiff: 0,

            DummyCoinSold: 0,
            CarWashMoneyCoins: 0,
            DummyCoins: 0,
            TotalCoins: 0,
            CashDiff: 0,

            AccupumpTapWash: 0,
            AccupumpCashIncomeIncludeDummy: 0,
            DiffCashAccuVSActual: 0,

            CarwasRentPDI: 0,
            CarwashRentCalculation: 0,
            CarwashDiffLast: 0,
            TotalCarWashSale: 0,

            SumOfItemSalePos: 0,
            SumOfGSTCollected: 0,
            SumOfTotalSalePos: 0,
            SumOfTotalPos: 0,
            SumOfTapWashPayment: 0,
            SumOfCanadianCash: 0,
            SumOfDiff: 0,
            SumOfAutomativeProdOther: 0,
            SumOfGSTOnAutomative: 0,
            SumOfTapWash: 0,
            SumOfOneMinCarWash: 0,
            SumOfGSTOnOneMinCarWash: 0,
            SumOfTotal: 0,
            SumOfSaleDiff: 0,
            SumOfDummyCoinSold: 0,
            SumOfCarWashMoneyCoins: 0,
            SumOfDummyCoins: 0,
            SumOfTotalCoins: 0,
            SumOfCashDiff: 0,
            SumOfAccupumpTapWash: 0,
            SumOfAccupumpCashIncomeIncludeDummy:0,
            SumOfDiffCashAccuVSActual: 0,
            SumOfCarwasRentPDI: 0,
            SumOfCarwashRentCalculation: 0,
            SumOfCarwashDiffLast: 0,
            SumOfTotalCarWashSale: 0


        };
        $(document).ready(function () {
            reset();
            showHideTables();
            getCurrentMonthDateRange();
            getSiteList();
            bindMonths();
            getCompantList();
            $('#ddlCompany').change(function () {
                getSiteByCompany();
            });
            toggle_Report();
            $('#ddlMonth').change(function () {
                var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                var currentYear = (new Date()).getFullYear();
                var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                var lastDate = new Date(currentYear, selectedMonth, 0);
                var firstDateString = formatDate(firstDate);
                var lastDateString = formatDate(lastDate);
                $("#fm_Datepicker").val(firstDateString);
                $("#to_Datepicker").val(lastDateString);
                bindTable();
            });
            $("#btnExport").click(function () {
                if (confirm("Are you sure you want to download this report?")) {
                    let table = "";
                    let isChecked = $("#chkToggle").is(':checked');
                    if (isChecked)
                        table = document.getElementsByClassName("tableMonthly");
                    else
                        table = document.getElementsByClassName("tableDaily");
                    if (count > 0) {
                        TableToExcel.convert(table[0], {
                            name: isChecked ? `CarWashDetailedMonthlyReport.xlsx` : `CarWashDetailedDailyReport.xlsx`,
                            sheet: {
                                name: 'Car Wash Detailed Report'
                            }
                        });
                    }
                    else {
                        alert("NO RECORDS FOUND!")
                    }
                }
                else {
                    return false;
                }
            });
        });
        function printContent() {
            if (confirm("Are you sure you want to download this report?")) {
                let table = "";
                var customHeading = "";
                var siteName = "";
                if ($('#ddlSite option:selected').text() != "Select an option")
                    siteName = $('#ddlSite option:selected').text();
                let isChecked = $("#chkToggle").is(':checked');
                if (isChecked) {
                    table = document.getElementsByClassName("tbl_Months")[0];
                    customHeading = siteName + ' Car Wash Detailed Monthly Report';
                }
                else {
                    table = document.getElementsByClassName("tbl_Dailys")[0];
                    customHeading = siteName + ' Car Wash Detailed Daily Report';
                }
                if (count > 0) {
                    var style = "<style>";
                    style = style + "table {width: 100%;font: 17px Calibri;}";
                    style = style + "table, th, td {border: solid 1px #DDD; border-collapse: collapse;";
                    style = style + "padding: 2px 3px;text-align: center;}";
                    style = style + "table, th {color: black}";
                    style = style + "</style>";
                    var win = window.open('', '', 'height=700,width=700');
                    win.document.write(style); //  add the style.
                    win.document.write(table.innerHTML);
                    win.document.close();
                    win.document.title = customHeading;
                    win.print();
                    win.close();
                }
                else {
                    alert("NO RECORDS FOUND!");
                }
            }
            else {
                return false;
            }
        }

        function formatDate(date) {
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var day = String(date.getDate()).padStart(2, '0');
            return `${year}-${month}-${day}`;
        }
        function bindTable() {
            let isChecked = $("#chkToggle").is(':checked');
            reset();
            var siteId = $("#ddlSite").val() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                isMonthly: isChecked,
                siteCode: siteId,
                fromDate: fromDate,
                toDate: toDate
            };
            if (fromDate !== "" && toDate !== "") {
                if (isChecked) {
                    $.ajax({
                        type: 'POST',
                        url: 'RPT_CarWash.aspx/GetDetailedCarWashReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblCarWashDetailedMonthlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfItemSalePos = parseFloat(GlbReport.SumOfItemSalePos || 0) + parseFloat(item.SumOfItemSalePos);
                                        GlbReport.SumOfGSTCollected = parseFloat(GlbReport.SumOfGSTCollected || 0) + parseFloat(item.SumOfGSTCollected);
                                        GlbReport.SumOfTotalSalePos = parseFloat(GlbReport.SumOfTotalSalePos || 0) + parseFloat(item.SumOfTotalSalePos);

                                        GlbReport.SumOfTotalPos = parseFloat(GlbReport.SumOfTotalPos || 0) + parseFloat(item.SumOfTotalPos);
                                        GlbReport.SumOfTapWashPayment = parseFloat(GlbReport.SumOfTapWashPayment || 0) + parseFloat(item.SumOfTapWashPayment);
                                        GlbReport.SumOfCanadianCash = parseFloat(GlbReport.SumOfCanadianCash || 0) + parseFloat(item.SumOfCanadianCash);
                                        GlbReport.SumOfDiff = parseFloat(GlbReport.SumOfDiff || 0) + parseFloat(item.SumOfDiff);

                                        GlbReport.SumOfAutomativeProdOther = parseFloat(GlbReport.SumOfAutomativeProdOther || 0) + parseFloat(item.SumOfAutomativeProdOther);
                                        GlbReport.SumOfGSTOnAutomative = parseFloat(GlbReport.SumOfGSTOnAutomative || 0) + parseFloat(item.SumOfGSTOnAutomative);
                                        GlbReport.SumOfTapWash = parseFloat(GlbReport.SumOfTapWash || 0) + parseFloat(item.SumOfTapWash);
                                        GlbReport.SumOfOneMinCarWash = parseFloat(GlbReport.SumOfOneMinCarWash || 0) + parseFloat(item.SumOfOneMinCarWash);
                                        GlbReport.SumOfGSTOnOneMinCarWash = parseFloat(GlbReport.SumOfGSTOnOneMinCarWash || 0) + parseFloat(item.SumOfGSTOnOneMinCarWash);
                                        GlbReport.SumOfTotal = parseFloat(GlbReport.SumOfTotal || 0) + parseFloat(item.SumOfTotal);
                                        GlbReport.SumOfSaleDiff = parseFloat(GlbReport.SumOfSaleDiff || 0) + parseFloat(item.SumOfSaleDiff);

                                        GlbReport.SumOfDummyCoinSold = parseFloat(GlbReport.SumOfDummyCoinSold || 0) + parseFloat(item.SumOfDummyCoinSold);
                                        GlbReport.SumOfCarWashMoneyCoins = parseFloat(GlbReport.SumOfCarWashMoneyCoins || 0) + parseFloat(item.SumOfCarWashMoneyCoins);
                                        GlbReport.SumOfDummyCoins = parseFloat(GlbReport.SumOfDummyCoins || 0) + parseFloat(item.SumOfDummyCoins);
                                        GlbReport.SumOfTotalCoins = parseFloat(GlbReport.SumOfTotalCoins || 0) + parseFloat(item.SumOfTotalCoins);
                                        GlbReport.SumOfCashDiff = parseFloat(GlbReport.SumOfCashDiff || 0) + parseFloat(item.SumOfCashDiff);

                                        GlbReport.SumOfAccupumpTapWash = parseFloat(GlbReport.SumOfAccupumpTapWash || 0) + parseFloat(item.SumOfAccupumpTapWash);
                                        GlbReport.SumOfAccupumpCashIncomeIncludeDummy = parseFloat(GlbReport.SumOfAccupumpCashIncomeIncludeDummy || 0) + parseFloat(item.SumOfAccupumpCashIncomeIncludeDummy);
                                        GlbReport.SumOfDiffCashAccuVSActual = parseFloat(GlbReport.SumOfDiffCashAccuVSActual || 0) + parseFloat(item.SumOfDiffCashAccuVSActual);

                                        GlbReport.SumOfCarwasRentPDI = parseFloat(GlbReport.SumOfCarwasRentPDI || 0) + parseFloat(item.SumOfCarwasRentPDI);
                                        GlbReport.SumOfCarwashRentCalculation = parseFloat(GlbReport.SumOfCarwashRentCalculation || 0) + parseFloat(item.SumOfCarwashRentCalculation);
                                        GlbReport.SumOfCarwashDiffLast = parseFloat(GlbReport.SumOfCarwashDiffLast || 0) + parseFloat(item.SumOfCarwashDiffLast);
                                        GlbReport.SumOfTotalCarWashSale = parseFloat(GlbReport.SumOfTotalCarWashSale || 0) + parseFloat(item.SumOfTotalCarWashSale);

                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.SumOfItemSalePos).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfGSTCollected).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_Col">' + parseFloat(item.SumOfTotalSalePos).toFixed(2) + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.SumOfAutomativeProdOther).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfGSTOnAutomative).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTapWash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfOneMinCarWash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfGSTOnOneMinCarWash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_Col">' + parseFloat(item.SumOfTotal).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff report-diff">' + parseFloat(item.SumOfSaleDiff).toFixed(2) + '</td>' +

                                            '<td class="tableAmount tb_Col">' + parseFloat(item.SumOfTotalPos).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTapWashPayment).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfCanadianCash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff report-diff">' + item.SumOfDiff + '</td>' +

                                            '<td class="tableAmount">' + item.SumOfDummyCoinSold + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfCarWashMoneyCoins).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfDummyCoins).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_Col">' + parseFloat(item.SumOfTotalCoins).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff report-diff">' + parseFloat(item.SumOfCashDiff).toFixed(2) + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.SumOfAccupumpTapWash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfAccupumpCashIncomeIncludeDummy).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff report-diff">' + parseFloat(item.SumOfDiffCashAccuVSActual).toFixed(2) + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.SumOfCarwasRentPDI).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfCarwashRentCalculation).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff report-diff">' + parseFloat(item.SumOfCarwashDiffLast).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_Col">' + parseFloat(item.SumOfTotalCarWashSale).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblCarWashDetailedMonthlyReportBody.append(row);
                                    });
                                    $("#lbl_MItemSalePos").text(GlbReport.SumOfItemSalePos.toFixed(2));
                                    $("#lbl_MGSTCollected").text(GlbReport.SumOfGSTCollected.toFixed(2));
                                    $("#lbl_MTotalSalePos").text(GlbReport.SumOfTotalSalePos.toFixed(2));

                                    $("#lbl_MAutomativeProdOther").text(GlbReport.SumOfAutomativeProdOther.toFixed(2));
                                    $("#lbl_MGSTOnAutomative").text(GlbReport.SumOfGSTOnAutomative.toFixed(2));
                                    $("#lbl_MTapWash").text(GlbReport.SumOfTapWash.toFixed(2));
                                    $("#lbl_MOneMinCarWash").text(GlbReport.SumOfOneMinCarWash.toFixed(2));
                                    $("#lbl_MGSTOnOneMinCarWash").text(GlbReport.SumOfGSTOnOneMinCarWash.toFixed(2));
                                    $("#lbl_MTotal").text(GlbReport.SumOfTotal.toFixed(2));
                                    $("#lbl_MSaleDiff").text(GlbReport.SumOfSaleDiff.toFixed(2));

                                    $("#lbl_MTotalPos").text(GlbReport.SumOfTotalPos.toFixed(2));
                                    $("#lbl_MTapWashPayment").text(GlbReport.SumOfTapWashPayment.toFixed(2));
                                    $("#lbl_MCanadianCash").text(GlbReport.SumOfCanadianCash.toFixed(2));
                                    $("#lbl_MDiff").text(GlbReport.SumOfDiff.toFixed(2));

                                    $("#lbl_MDummyCoinSold").text(GlbReport.SumOfDummyCoinSold.toFixed(2));
                                    $("#lbl_MCarWashMoneyCoins").text(GlbReport.SumOfCarWashMoneyCoins.toFixed(2));
                                    $("#lbl_MDummyCoins").text(GlbReport.SumOfDummyCoins.toFixed(2));
                                    $("#lbl_MTotalCoins").text(GlbReport.SumOfTotalCoins.toFixed(2));
                                    $("#lbl_MCashDiff").text(GlbReport.SumOfCashDiff.toFixed(2));

                                    $("#lbl_MAccupumpTapWash").text(GlbReport.SumOfAccupumpTapWash.toFixed(2));
                                    $("#lbl_MAccupumpCashIncomeIncludeDummy").text(GlbReport.SumOfAccupumpCashIncomeIncludeDummy.toFixed(2));
                                    $("#lbl_MDiffCashAccuVSActual").text(GlbReport.SumOfDiffCashAccuVSActual.toFixed(2));

                                    $("#lbl_MCarwasRentPDI").text(GlbReport.SumOfCarwasRentPDI.toFixed(2));
                                    $("#lbl_MCarwashRentCalculation").text(GlbReport.SumOfCarwashRentCalculation.toFixed(2));
                                    $("#lbl_MCarwashDiffLast").text(GlbReport.SumOfCarwashDiffLast.toFixed(2));
                                    $("#lbl_MTotalCarWashSale").text(GlbReport.SumOfTotalCarWashSale.toFixed(2));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="29" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblCarWashDetailedMonthlyReportBody.append(row);
                                }
                            }
                        },
                        error: function (error) {
                            console.log('Error:', error);
                        }
                    });
                }
                else {
                    $.ajax({
                        type: 'POST',
                        url: 'RPT_CarWash.aspx/GetDetailedCarWashReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblCarWashDetailedDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.ItemSalePos = parseFloat(GlbReport.ItemSalePos || 0) + parseFloat(item.ItemSalePos);
                                        GlbReport.GSTCollected = parseFloat(GlbReport.GSTCollected || 0) + parseFloat(item.GSTCollected);
                                        GlbReport.TotalSalePos = parseFloat(GlbReport.TotalSalePos || 0) + parseFloat(item.TotalSalePos);

                                        GlbReport.TotalPos = parseFloat(GlbReport.TotalPos || 0) + parseFloat(item.TotalPos);
                                        GlbReport.TapWashPayment = parseFloat(GlbReport.TapWashPayment || 0) + parseFloat(item.TapWashPayment);
                                        GlbReport.CanadianCash = parseFloat(GlbReport.CanadianCash || 0) + parseFloat(item.CanadianCash);
                                        GlbReport.Diff = parseFloat(GlbReport.Diff || 0) + parseFloat(item.Diff);

                                        GlbReport.AutomativeProdOther = parseFloat(GlbReport.AutomativeProdOther || 0) + parseFloat(item.AutomativeProdOther);
                                        GlbReport.GSTOnAutomative = parseFloat(GlbReport.GSTOnAutomative || 0) + parseFloat(item.GSTOnAutomative);
                                        GlbReport.TapWash = parseFloat(GlbReport.TapWash || 0) + parseFloat(item.TapWash);
                                        GlbReport.OneMinCarWash = parseFloat(GlbReport.OneMinCarWash || 0) + parseFloat(item.OneMinCarWash);
                                        GlbReport.GSTOnOneMinCarWash = parseFloat(GlbReport.GSTOnOneMinCarWash || 0) + parseFloat(item.GSTOnOneMinCarWash);
                                        GlbReport.Total = parseFloat(GlbReport.Total || 0) + parseFloat(item.Total);
                                        GlbReport.SaleDiff = parseFloat(GlbReport.SaleDiff || 0) + parseFloat(item.SaleDiff);

                                        GlbReport.DummyCoinSold = parseFloat(GlbReport.DummyCoinSold || 0) + parseFloat(item.DummyCoinSold);
                                        GlbReport.CarWashMoneyCoins = parseFloat(GlbReport.CarWashMoneyCoins || 0) + parseFloat(item.CarWashMoneyCoins);
                                        GlbReport.DummyCoins = parseFloat(GlbReport.DummyCoins || 0) + parseFloat(item.DummyCoins);
                                        GlbReport.TotalCoins = parseFloat(GlbReport.TotalCoins || 0) + parseFloat(item.TotalCoins);
                                        GlbReport.CashDiff = parseFloat(GlbReport.CashDiff || 0) + parseFloat(item.CashDiff);

                                        GlbReport.AccupumpTapWash = parseFloat(GlbReport.AccupumpTapWash || 0) + parseFloat(item.AccupumpTapWash);
                                        GlbReport.AccupumpCashIncomeIncludeDummy = parseFloat(GlbReport.TotAccupumpCashIncomeIncludeDummyal || 0) + parseFloat(item.AccupumpCashIncomeIncludeDummy);
                                        GlbReport.DiffCashAccuVSActual = parseFloat(GlbReport.DiffCashAccuVSActual || 0) + parseFloat(item.DiffCashAccuVSActual);

                                        GlbReport.CarwasRentPDI = parseFloat(GlbReport.CarwasRentPDI || 0) + parseFloat(item.CarwasRentPDI);
                                        GlbReport.CarwashRentCalculation = parseFloat(GlbReport.CarwashRentCalculation || 0) + parseFloat(item.CarwashRentCalculation);
                                        GlbReport.CarwashDiffLast = parseFloat(GlbReport.CarwashDiffLast || 0) + parseFloat(item.CarwashDiffLast);
                                        GlbReport.TotalCarWashSale = parseFloat(GlbReport.TotalCarWashSale || 0) + parseFloat(item.TotalCarWashSale);

                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td><a id="aid" href="../EOD/Carwash.aspx?dt=' + item.StrDate + '&sid=' + item.SiteCode + '" target="_blank">' + item.StrDate + '</a></td>' +

                                            '<td class="tableAmount">' + parseFloat(item.ItemSalePos).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.GSTCollected).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_Col">' + parseFloat(item.TotalSalePos).toFixed(2) + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.AutomativeProdOther).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.GSTOnAutomative).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TapWash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.OneMinCarWash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.GSTOnOneMinCarWash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_Col">' + parseFloat(item.Total).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff">' + parseFloat(item.SaleDiff).toFixed(2) + '</td>' +

                                            '<td class="tableAmount tb_Col">' + parseFloat(item.TotalPos).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TapWashPayment).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.CanadianCash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff">' + item.Diff + '</td>' +

                                            '<td class="tableAmount">' + item.DummyCoinSold + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.CarWashMoneyCoins).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.DummyCoins).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_Col">' + parseFloat(item.TotalCoins).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff">' + parseFloat(item.CashDiff).toFixed(2) + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.AccupumpTapWash).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.AccupumpCashIncomeIncludeDummy).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff">' + parseFloat(item.DiffCashAccuVSActual).toFixed(2) + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.CarwasRentPDI).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.CarwashRentCalculation).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_ColDiff">' + parseFloat(item.CarwashDiffLast).toFixed(2) + '</td>' +
                                            '<td class="tableAmount tb_Col">' + parseFloat(item.TotalCarWashSale).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblCarWashDetailedDailyReportBody.append(row);
                                    });
                                    $("#lbl_ItemSalePos").text(GlbReport.ItemSalePos.toFixed(2));
                                    $("#lbl_GSTCollected").text(GlbReport.GSTCollected.toFixed(2));
                                    $("#lbl_TotalSalePos").text(GlbReport.TotalSalePos.toFixed(2));

                                    $("#lbl_AutomativeProdOther").text(GlbReport.AutomativeProdOther.toFixed(2));
                                    $("#lbl_GSTOnAutomative").text(GlbReport.GSTOnAutomative.toFixed(2));
                                    $("#lbl_TapWash").text(GlbReport.TapWash.toFixed(2));
                                    $("#lbl_OneMinCarWash").text(GlbReport.OneMinCarWash.toFixed(2));
                                    $("#lbl_GSTOnOneMinCarWash").text(GlbReport.GSTOnOneMinCarWash.toFixed(2));
                                    $("#lbl_Total").text(GlbReport.Total.toFixed(2));
                                    $("#lbl_SaleDiff").text(GlbReport.SaleDiff.toFixed(2));

                                    $("#lbl_TotalPos").text(GlbReport.TotalPos.toFixed(2));
                                    $("#lbl_TapWashPayment").text(GlbReport.TapWashPayment.toFixed(2));
                                    $("#lbl_CanadianCash").text(GlbReport.CanadianCash.toFixed(2));
                                    $("#lbl_Diff").text(GlbReport.Diff.toFixed(2));

                                    $("#lbl_DummyCoinSold").text(GlbReport.DummyCoinSold.toFixed(2));
                                    $("#lbl_CarWashMoneyCoins").text(GlbReport.CarWashMoneyCoins.toFixed(2));
                                    $("#lbl_DummyCoins").text(GlbReport.DummyCoins.toFixed(2));
                                    $("#lbl_TotalCoins").text(GlbReport.TotalCoins.toFixed(2));
                                    $("#lbl_CashDiff").text(GlbReport.CashDiff.toFixed(2));

                                    $("#lbl_AccupumpTapWash").text(GlbReport.AccupumpTapWash.toFixed(2));
                                    $("#lbl_AccupumpCashIncomeIncludeDummy").text(GlbReport.AccupumpCashIncomeIncludeDummy.toFixed(2));
                                    $("#lbl_DiffCashAccuVSActual").text(GlbReport.DiffCashAccuVSActual.toFixed(2));

                                    $("#lbl_CarwasRentPDI").text(GlbReport.CarwasRentPDI.toFixed(2));
                                    $("#lbl_CarwashRentCalculation").text(GlbReport.CarwashRentCalculation.toFixed(2));
                                    $("#lbl_CarwashDiffLast").text(GlbReport.CarwashDiffLast.toFixed(2));
                                    $("#lbl_TotalCarWashSale").text(GlbReport.TotalCarWashSale.toFixed(2));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="28" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblCarWashDetailedDailyReportBody.append(row);
                                }
                            }
                        },
                        error: function (error) {
                            console.log('Error:', error);
                        }
                    });
                }
            }
        }
        function bindMonths() {
            var monthDropdown = $('#ddlMonth');
            var months = [
                "Select Month", "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"
            ];
            var option = "";
            for (var i = 0; i < months.length; i++) {
                option = $('<option>', {
                    value: i,
                    text: months[i]
                });
                monthDropdown.append(option);
            }
        }
        function reset() {
            $("#lbl_ItemSalePos").text("");
            $("#lbl_GSTCollected").text("");
            $("#lbl_TotalSalePos").text("");

            $("#lbl_AutomativeProdOther").text("");
            $("#lbl_GSTOnAutomative").text("");
            $("#lbl_TapWash").text("");
            $("#lbl_OneMinCarWash").text("");
            $("#lbl_GSTOnOneMinCarWash").text("");
            $("#lbl_Total").text("");
            $("#lbl_SaleDiff").text("");

            $("#lbl_TotalPos").text("");
            $("#lbl_TapWashPayment").text("");
            $("#lbl_CanadianCash").text("");
            $("#lbl_Diff").text("");

            $("#lbl_DummyCoinSold").text("");
            $("#lbl_CarWashMoneyCoins").text("");
            $("#lbl_DummyCoins").text("");
            $("#lbl_TotalCoins").text("");
            $("#lbl_CashDiff").text("");

            $("#lbl_AccupumpTapWash").text("");
            $("#lbl_AccupumpCashIncomeIncludeDummy").text("");
            $("#lbl_DiffCashAccuVSActual").text("");

            $("#lbl_CarwasRentPDI").text("");
            $("#lbl_CarwashRentCalculation").text("");
            $("#lbl_CarwashDiffLast").text("");
            $("#lbl_TotalCarWashSale").text("");
            GlbReport = {
                ItemSalePos: 0,
                GSTCollected: 0,
                TotalSalePos: 0,

                TotalPos: 0,
                TapWashPayment: 0,
                CanadianCash: 0,
                Diff: 0,

                AutomativeProdOther: 0,
                GSTOnAutomative: 0,
                TapWash: 0,
                OneMinCarWash: 0,
                GSTOnOneMinCarWash: 0,
                Total: 0,
                SaleDiff: 0,

                DummyCoinSold: 0,
                CarWashMoneyCoins: 0,
                DummyCoins: 0,
                TotalCoins: 0,
                CashDiff: 0,

                AccupumpTapWash: 0,
                AccupumpCashIncomeIncludeDummy: 0,
                DiffCashAccuVSActual: 0,

                CarwasRentPDI: 0,
                CarwashRentCalculation: 0,
                CarwashDiffLast: 0,
                TotalCarWashSale: 0,

                SumOfItemSalePos: 0,
                SumOfGSTCollected: 0,
                SumOfTotalSalePos: 0,
                SumOfTotalPos: 0,
                SumOfTapWashPayment: 0,
                SumOfCanadianCash: 0,
                SumOfDiff: 0,
                SumOfAutomativeProdOther: 0,
                SumOfGSTOnAutomative: 0,
                SumOfTapWash: 0,
                SumOfOneMinCarWash: 0,
                SumOfGSTOnOneMinCarWash: 0,
                SumOfTotal: 0,
                SumOfSaleDiff: 0,
                SumOfDummyCoinSold: 0,
                SumOfCarWashMoneyCoins: 0,
                SumOfDummyCoins: 0,
                SumOfTotalCoins: 0,
                SumOfCashDiff: 0,
                SumOfAccupumpTapWash: 0,
                SumOfAccupumpCashIncomeIncludeDummy:0,
                SumOfDiffCashAccuVSActual: 0,
                SumOfCarwasRentPDI: 0,
                SumOfCarwashRentCalculation: 0,
                SumOfCarwashDiffLast: 0,
                SumOfTotalCarWashSale: 0

            };
            $("#lbl_MItemSalePos").text("");
            $("#lbl_MGSTCollected").text("");
            $("#lbl_MTotalSalePos").text("");
                    
            $("#lbl_MAutomativeProdOther").text("");
            $("#lbl_MGSTOnAutomative").text("");
            $("#lbl_MTapWash").text("");
            $("#lbl_MOneMinCarWash").text("");
            $("#lbl_MGSTOnOneMinCarWash").text("");
            $("#lbl_MTotal").text("");
            $("#lbl_MSaleDiff").text("");
                    
            $("#lbl_MTotalPos").text("");
            $("#lbl_MTapWashPayment").text("");
            $("#lbl_MCanadianCash").text("");
            $("#lbl_MDiff").text("");
                    
            $("#lbl_MDummyCoinSold").text("");
            $("#lbl_MCarWashMoneyCoins").text("");
            $("#lbl_MDummyCoins").text("");
            $("#lbl_MTotalCoins").text("");
            $("#lbl_MCashDiff").text("");
                    
            $("#lbl_MAccupumpTapWash").text("");
            $("#lbl_MAccupumpCashIncomeIncludeDummy").text("");
            $("#lbl_MDiffCashAccuVSActual").text("");
                    
            $("#lbl_MCarwasRentPDI").text("");
            $("#lbl_MCarwashRentCalculation").text("");
            $("#lbl_MCarwashDiffLast").text("");
            $("#lbl_MTotalCarWashSale").text("");

        }
        function getSiteList() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetSite',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            populateDropdown(data);
                        }
                        else {
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function populateDropdown(data) {
            const dropdown = $('#ddlSite');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select an option'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.SiteId,
                    text: item.SiteName
                }));
            });
        }
        function getCurrentMonthDateRange() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetCurrentMonthDateRange',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        $("#fm_Datepicker").val(data.FirstDate);
                        $("#to_Datepicker").val(data.LastDate);
                        bindTable();
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function toggle_Report() {
            tblCarWashDetailedMonthlyReportBody.empty();
            tblCarWashDetailedDailyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {

            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblCarWashDetailedDailyReport.hide();
                tblCarWashDetailedMonthlyReport.show();
            } else {
                tblCarWashDetailedMonthlyReport.hide();
                tblCarWashDetailedDailyReport.show();
            }
        }

        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'RPT_CarWash.aspx/GetCompanyForDropdown',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            populateCompanyDropdown(data);
                        }
                        else {
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function populateCompanyDropdown(data) {
            const dropdown = $('#ddlCompany');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select an option'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.PayrollCompanyId,
                    text: item.PayrollCompanyName
                }));
            });
        }

        function getSiteByCompany() {
            var dataToSend = {
                companyName: $('#ddlCompany option:selected').val() || 0
            };
            $.ajax({
                type: 'POST',
                url: 'RPT_CarWash.aspx/GetSiteByCompanyNameForDropdown',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            populateSiteDropdown(data);
                        }
                        else {
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function populateSiteDropdown(data) {
            const dropdown = $('#ddlSite');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select an option'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.SiteId,
                    text: item.SiteName
                }));
            });
        }
    </script>
</asp:Content>
