<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CashSettlement.aspx.cs" Inherits="IMS.Report.CashSettlement" %>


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

        table > thead:first-child > tr:first-child > th {
            border-top: 2px solid #000000 !important;
            border-top: 0px !important;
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

        /* CashSettlement: any negative numeric value should be red */
        .neg-value,
        .neg-value * {
            color: red !important;
            font-weight: 700;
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
                <li class="active">Cash Settlement Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Cash Settlement Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Month Wise" data-off="Day Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                                <div class="col-sm-8" style="float: right">
                                    <i style="font-size: 24px; float: right ;color:#1d6f42" class="fa" id="btnExport">&#xf1c3;</i>
                                    <span style="width: 5px; float: right">&nbsp; </span>
                                    <i style="font-size: 24px; float: right;color:red" class="fa" id="print" onclick="printContent()">&#xf1c1;</i>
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
                                        <table id="tblCashSettlementMonthlyReport" class="tableMonthly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Month</th>
                                                    <th class="thead1">Site</th>
                                                   <%-- <th class="thead1">Payment By</th>--%>
                                                    <th class="thead1">Sum Of Cash Recieved</th>
                                                    <th class="thead1">Sum Of Available Cash To Deposit In Bank</th>
                                                    <th class="thead1">Sum Of Actual Bank Deposit</th>
                                                   <th class="thead1">Sum Of Safe Drop</th>
                                                    <th class="thead1">Sum Of Cash In Hand</th>
                                                    <th class="thead1">Sum Of Difference</th>
                                                     <th class="thead1">Sum Of Cash Payout From Till</th>
                                                    <th class="thead1">Sum Of Cash Payout From Drawer</th>
                                                    <th class="thead1">Sum Of Cash Lotto Payout From Till</th>
                                                    <th class="thead1">Sum Of Total Payout</th>
                                                    <th class="thead1">Sum Of Cash Paid To Store Purchase</th>
                                                    <th class="thead1">Sum Of Cash Paid To Employee</th>
                                                    <th class="thead1">Sum Of Cash Paid To Management</th>
                                                    <th class="thead1">Sum Of Cash Short Added Change</th>
                                                    <th class="thead1">Sum Of Total Cash Internal Paid</th>
                                                   <%-- <th class="thead1">Sum Of Cash Paid To Employee Name</th>
                                                    <th class="thead1">Sum Of Cash Paid To Management Name</th>--%>
                                                    <th class="thead1">Sum Of Gift Certificate($)</th>
                                                    <th class="thead1">Sum Of Grand Total Cash Paid</th>
                                                    <th class="thead1">Sum Of Cash On Hand</th>
                                                    <th class="thead1">Sum Of Other</th>
                                                    <th class="thead1">Sum Of Car Wash</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashRecieved"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MAvailableCashToDepositInBank"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MActualBankDeposit"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MToSafeDrop"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashInHand"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_MDifference"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashPayOutFromTill"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashPayoutFromDrawer"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashLottoPayOutFromTill"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MTotalPayout"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashPaidToStorePurchase"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashPaidToEmployee"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashPaidToManagement"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashShortAddedChange"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MTotalInternalCashPaid"></label>
                                                    </td>
                                                    <%--<td class="tableAmount">
                                                        <label id="lbl_MCashPaidToEmmployeeName"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashPaidToManagementName"></label>
                                                    </td>--%>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MGiftCertificateUSDollar"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MGrandTotalCashPaid"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashOnHand"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCashReceivedRentOther"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCarWash"></label>
                                                    </td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                        <table id="tblCashSettlementDailyReport" class="tableDaily table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Date</th>
                                                    <th class="thead1">Site</th>
                                                    <th class="thead1">Payment By</th>
                                                    <th class="thead1">Cash Recieved</th>
                                                    <th class="thead1">Available Cash To Deposit In Bank</th>
                                                    <th class="thead1">Actual Bank Deposit</th>
                                                    <th class="thead1">Safe Drop</th>
                                                    <th class="thead1">Cash In Hand</th>
                                                    <th class="thead1">Difference</th>
                                                    <th class="thead1">Cash Payout From Till</th>
                                                    <th class="thead1">Cash Payout From Drawer</th>
                                                    <th class="thead1">Cash Lotto Payout From Till</th>
                                                    <th class="thead1">Total Payout</th>
                                                    <th class="thead1">Cash Paid To Store Purchase</th>
                                                    <th class="thead1">Cash Paid To Employee</th>
                                                    <th class="thead1">Cash Paid To Management</th>
                                                    <th class="thead1">Cash Short Added Change</th>
                                                    <th class="thead1">Total Cash Internal Paid</th>
                                                    <th class="thead1">Cash Paid To Employee Name</th>
                                                    <th class="thead1">Cash Paid To Management Name</th>
                                                    <th class="thead1">Gift Certificate($)</th>
                                                    <th class="thead1">Grand Total Cash Paid</th>
                                                    <th class="thead1">Cash On Hand</th>
                                                    <th class="thead1">Other</th>
                                                    <th class="thead1">Car Wash</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                    <td class="tableAmount">
                                                        <label id="lbl_CashRecieved"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_AvailableCashToDepositInBank"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_ActualBankDeposit"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_ToSafeDrop"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashInHand"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_Difference"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashPayOutFromTill"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashPayoutFromDrawer"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashLottoPayOutFromTill"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalPayout"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashPaidToStorePurchase"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashPaidToEmployee"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashPaidToManagement"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashShortAddedChange"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalInternalCashPaid"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashPaidToEmmployeeName"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashPaidToManagementName"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_GiftCertificateUSDollar"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_GrandTotalCashPaid"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashOnHand"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CashReceivedRentOther"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CarWash"></label>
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
        var count = 0;
        const tblCashSettlementMonthlyReportBody = $('#tblCashSettlementMonthlyReport tbody');
        const tblCashSettlementMonthlyReport = $("#tblCashSettlementMonthlyReport");

        const tblCashSettlementDailyReportBody = $('#tblCashSettlementDailyReport tbody');
        const tblCashSettlementDailyReport = $("#tblCashSettlementDailyReport");
        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {
            CashRecieved: 0,
            AvailableCashToDepositInBank: 0,
            ActualBankDeposit: 0,
            CashPayOutFromTill: 0,
            CashPayoutFromDrawer: 0,
            CashLottoPayOutFromTill: 0,
            TotalPayout: 0,
            CashPaidToStorePurchase: 0,
            CashPaidToEmployee: 0,
            CashPaidToManagement: 0,
            CashShortAddedChange: 0,
            TotalInternalCashPaid: 0,
            GiftCertificateUSDollar: 0,
            GrandTotalCashPaid: 0,
            ToSafeDrop: 0,
            CashInHand: 0,
            Difference: 0,
            CashOnHand: 0,
            CashReceivedRentOther: 0,
            CarWash: 0,


            SumOfCashRecieved: 0,
            SumOfAvailableCashToDepositInBank: 0,
            SumOfActualBankDeposit: 0,
            SumOfCashPayOutFromTill: 0,
            SumOfCashPayoutFromDrawer: 0,
            SumOfCashLottoPayOutFromTill: 0,
            SumOfTotalPayout: 0,
            SumOfCashPaidToStorePurchase: 0,
            SumOfCashPaidToEmployee: 0,
            SumOfCashPaidToManagement: 0,
            SumOfCashShortAddedChange: 0,
            SumOfTotalInternalCashPaid: 0,
            SumOfGiftCertificateUSDollar: 0,
            SumOfGrandTotalCashPaid: 0,
            SumOfToSafeDrop: 0,
            SumOfCashInHand: 0,
            SumOfDifference: 0,
            SumOfCashOnHand: 0,
            SumOfCashReceivedRentOther: 0,
            SumOfCarWash: 0,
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
                            name: isChecked ? `CashSettlementMonthlyReport.xlsx` : `CashSettlementDailyReport.xlsx`,
                            sheet: {
                                name: 'Cash Settlement Report'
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
                    customHeading = siteName + ' Cash Settlement Monthly Report';
                }
                else {
                    table = document.getElementsByClassName("tbl_Dailys")[0];
                    customHeading =  siteName + ' Cash Settlement Daily Report';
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
                        url: 'CashSettlement.aspx/GetCashSettlementReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblCashSettlementMonthlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfCashRecieved = parseFloat(GlbReport.SumOfCashRecieved) + parseFloat(item.SumOfCashRecieved);
                                        GlbReport.SumOfAvailableCashToDepositInBank = parseFloat(GlbReport.SumOfAvailableCashToDepositInBank) + parseFloat(item.SumOfAvailableCashToDepositInBank);
                                        GlbReport.SumOfActualBankDeposit = parseFloat(GlbReport.SumOfActualBankDeposit) + parseFloat(item.SumOfActualBankDeposit);
                                        GlbReport.SumOfCashPayOutFromTill = parseFloat(GlbReport.SumOfCashPayOutFromTill) + parseFloat(item.SumOfCashPayOutFromTill);
                                        GlbReport.SumOfCashPayoutFromDrawer = parseFloat(GlbReport.SumOfCashPayoutFromDrawer) + parseFloat(item.SumOfCashPayoutFromDrawer);
                                        GlbReport.SumOfCashLottoPayOutFromTill = parseFloat(GlbReport.SumOfCashLottoPayOutFromTill) + parseFloat(item.SumOfCashLottoPayOutFromTill);
                                        GlbReport.SumOfTotalPayout = parseFloat(GlbReport.SumOfTotalPayout) + parseFloat(item.SumOfTotalPayout);
                                        GlbReport.SumOfCashPaidToStorePurchase = parseFloat(GlbReport.SumOfCashPaidToStorePurchase) + parseFloat(item.SumOfCashPaidToStorePurchase);
                                        GlbReport.SumOfCashPaidToEmployee = parseFloat(GlbReport.SumOfCashPaidToEmployee) + parseFloat(item.SumOfCashPaidToEmployee);
                                        GlbReport.SumOfCashPaidToManagement = parseFloat(GlbReport.SumOfCashPaidToManagement) + parseFloat(item.SumOfCashPaidToManagement);
                                        GlbReport.SumOfCashShortAddedChange = parseFloat(GlbReport.SumOfCashShortAddedChange) + parseFloat(item.SumOfCashShortAddedChange);
                                        GlbReport.SumOfTotalInternalCashPaid = parseFloat(GlbReport.SumOfTotalInternalCashPaid) + parseFloat(item.SumOfTotalInternalCashPaid);
                                        GlbReport.SumOfGiftCertificateUSDollar = parseFloat(GlbReport.SumOfGiftCertificateUSDollar) + parseFloat(item.SumOfGiftCertificateUSDollar);
                                        GlbReport.SumOfGrandTotalCashPaid = parseFloat(GlbReport.SumOfGrandTotalCashPaid) + parseFloat(item.SumOfGrandTotalCashPaid);
                                        GlbReport.SumOfToSafeDrop = parseFloat(GlbReport.SumOfToSafeDrop) + parseFloat(item.SumOfToSafeDrop);
                                        GlbReport.SumOfCashInHand = parseFloat(GlbReport.SumOfCashInHand) + parseFloat(item.SumOfCashInHand);
                                        GlbReport.SumOfDifference = parseFloat(GlbReport.SumOfDifference) + parseFloat(item.SumOfDifference);
                                        GlbReport.SumOfCashOnHand = parseFloat(GlbReport.SumOfCashOnHand) + parseFloat(item.SumOfCashOnHand);
                                        GlbReport.SumOfCashReceivedRentOther = parseFloat(GlbReport.SumOfCashReceivedRentOther) + parseFloat(item.SumOfCashReceivedRentOther);
                                        GlbReport.SumOfCarWash = parseFloat(GlbReport.SumOfCarWash) + parseFloat(item.SumOfCarWash);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            /*'<td class="TotalVolume PaymentBy">' + item.PaymentBy + '</td>' +*/
                                            '<td class="tableAmount CashRecieved">' + parseFloat(item.SumOfCashRecieved).toFixed(2) + '</td>' +
                                            '<td class="tableAmount AvailableCashToDepositInBank">' + parseFloat(item.SumOfAvailableCashToDepositInBank).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ActualBankDeposit">' + parseFloat(item.SumOfActualBankDeposit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ToSafeDrop">' + parseFloat(item.SumOfToSafeDrop).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashInHand">' + parseFloat(item.SumOfCashInHand).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff Difference">' + parseFloat(item.SumOfDifference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPayOutFromTill">' + parseFloat(item.SumOfCashPayOutFromTill).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPayoutFromDrawer">' + parseFloat(item.SumOfCashPayoutFromDrawer).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashLottoPayOutFromTill">' + parseFloat(item.SumOfCashLottoPayOutFromTill).toFixed(2) + '</td>' +
                                            '<td class="tableAmount TotalPayout">' + parseFloat(item.SumOfTotalPayout).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToStorePurchase">' + parseFloat(item.SumOfCashPaidToStorePurchase).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfCashPaidToEmployee).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToManagement">' + parseFloat(item.SumOfCashPaidToManagement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashShortAddedChange">' + parseFloat(item.SumOfCashShortAddedChange).toFixed(2) + '</td>' +
                                            '<td class="tableAmount TotalInternalCashPaid">' + parseFloat(item.SumOfTotalInternalCashPaid).toFixed(2) + '</td>' +
                                            //'<td class="tableAmount CashPaidToEmmployeeName">' + item.CashPaidToEmmployeeName + '</td>' +
                                            //'<td class="tableAmount CashPaidToManagementName">' + item.CashPaidToManagementName + '</td>' +
                                            '<td class="tableAmount GiftCertificateUSDollar">' + parseFloat(item.SumOfGiftCertificateUSDollar).toFixed(2) + '</td>' +
                                            '<td class="tableAmount GrandTotalCashPaid">' + parseFloat(item.SumOfGrandTotalCashPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashOnHand">' + parseFloat(item.SumOfCashOnHand).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashReceivedRentOther">' + parseFloat(item.SumOfCashReceivedRentOther).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CarWash">' + parseFloat(item.SumOfCarWash).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblCashSettlementMonthlyReportBody.append(row);
                                    });
                                    $("#lbl_MCashRecieved").text(GlbReport.SumOfCashRecieved.toFixed(2));
                                    $("#lbl_MAvailableCashToDepositInBank").text(GlbReport.SumOfAvailableCashToDepositInBank.toFixed(2));
                                    $("#lbl_MActualBankDeposit").text(GlbReport.SumOfActualBankDeposit.toFixed(2));
                                    $("#lbl_MCashPayOutFromTill").text(GlbReport.SumOfCashPayOutFromTill.toFixed(2));
                                    $("#lbl_MCashPayoutFromDrawer").text(GlbReport.SumOfCashPayoutFromDrawer.toFixed(2));
                                    $("#lbl_MCashLottoPayOutFromTill").text(GlbReport.SumOfCashLottoPayOutFromTill.toFixed(2));
                                    $("#lbl_MTotalPayout").text(GlbReport.SumOfTotalPayout.toFixed(2));
                                    $("#lbl_MCashPaidToStorePurchase").text(GlbReport.SumOfCashPaidToStorePurchase.toFixed(2));
                                    $("#lbl_MCashPaidToEmployee").text(GlbReport.SumOfCashPaidToEmployee.toFixed(2));
                                    $("#lbl_MCashPaidToManagement").text(GlbReport.SumOfCashPaidToManagement.toFixed(2));
                                    $("#lbl_MCashShortAddedChange").text(GlbReport.SumOfCashShortAddedChange.toFixed(2));
                                    $("#lbl_MTotalInternalCashPaid").text(GlbReport.SumOfTotalInternalCashPaid.toFixed(2));
                                    $("#lbl_MGiftCertificateUSDollar").text(GlbReport.SumOfGiftCertificateUSDollar.toFixed(2));
                                    $("#lbl_MGrandTotalCashPaid").text(GlbReport.SumOfGrandTotalCashPaid.toFixed(2));
                                    $("#lbl_MToSafeDrop").text(GlbReport.SumOfToSafeDrop.toFixed(2));
                                    $("#lbl_MCashInHand").text(GlbReport.SumOfCashInHand.toFixed(2));
                                    $("#lbl_MDifference").text(GlbReport.SumOfDifference.toFixed(2));
                                    $("#lbl_MCashOnHand").text(GlbReport.SumOfCashOnHand.toFixed(2));
                                    $("#lbl_MCashReceivedRentOther").text(GlbReport.SumOfCashReceivedRentOther.toFixed(2));
                                    $("#lbl_MCarWash").text(GlbReport.SumOfCarWash.toFixed(2));

                                    // Apply red color to ANY negative numeric cells (rows + footer)
                                    applyCashSettlementNegativeColors(tblCashSettlementMonthlyReport[0]);
                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="25" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblCashSettlementMonthlyReportBody.append(row);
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
                        url: 'CashSettlement.aspx/GetCashSettlementReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblCashSettlementDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.CashRecieved = parseFloat(GlbReport.CashRecieved) + parseFloat(item.CashRecieved);
                                        GlbReport.AvailableCashToDepositInBank = parseFloat(GlbReport.AvailableCashToDepositInBank) + parseFloat(item.AvailableCashToDepositInBank);
                                        GlbReport.ActualBankDeposit = parseFloat(GlbReport.ActualBankDeposit) + parseFloat(item.ActualBankDeposit);
                                        GlbReport.CashPayOutFromTill = parseFloat(GlbReport.CashPayOutFromTill) + parseFloat(item.CashPayOutFromTill);
                                        GlbReport.CashPayoutFromDrawer = parseFloat(GlbReport.CashPayoutFromDrawer) + parseFloat(item.CashPayoutFromDrawer);
                                        GlbReport.CashLottoPayOutFromTill = parseFloat(GlbReport.CashLottoPayOutFromTill) + parseFloat(item.CashLottoPayOutFromTill);
                                        GlbReport.TotalPayout = parseFloat(GlbReport.TotalPayout) + parseFloat(item.TotalPayout);
                                        GlbReport.CashPaidToStorePurchase = parseFloat(GlbReport.CashPaidToStorePurchase) + parseFloat(item.CashPaidToStorePurchase);
                                        GlbReport.CashPaidToEmployee = parseFloat(GlbReport.CashPaidToEmployee) + parseFloat(item.CashPaidToEmployee);
                                        GlbReport.CashPaidToManagement = parseFloat(GlbReport.CashPaidToManagement) + parseFloat(item.CashPaidToManagement);
                                        GlbReport.CashShortAddedChange = parseFloat(GlbReport.CashShortAddedChange) + parseFloat(item.CashShortAddedChange);
                                        GlbReport.TotalInternalCashPaid = parseFloat(GlbReport.TotalInternalCashPaid) + parseFloat(item.TotalInternalCashPaid);
                                        GlbReport.GiftCertificateUSDollar = parseFloat(GlbReport.GiftCertificateUSDollar) + parseFloat(item.GiftCertificateUSDollar);
                                        GlbReport.GrandTotalCashPaid = parseFloat(GlbReport.GrandTotalCashPaid) + parseFloat(item.GrandTotalCashPaid);
                                        GlbReport.ToSafeDrop = parseFloat(GlbReport.ToSafeDrop) + parseFloat(item.ToSafeDrop);
                                        GlbReport.CashInHand = parseFloat(GlbReport.CashInHand) + parseFloat(item.CashInHand);
                                        GlbReport.Difference = parseFloat(GlbReport.Difference) + parseFloat(item.Difference);
                                        GlbReport.CashOnHand = parseFloat(GlbReport.CashOnHand) + parseFloat(item.CashOnHand);
                                        GlbReport.CashReceivedRentOther = parseFloat(GlbReport.CashReceivedRentOther) + parseFloat(item.CashReceivedRentOther);
                                        GlbReport.CarWash = parseFloat(GlbReport.CarWash) + parseFloat(item.CarWash);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td><a id="aid" href="../EOD/NewCashPayOut.aspx?dt=' + item.StrTransactionDocDate + '&sid=' + item.SiteId + '&id=' + item.EODCashpayoutId + '&loginid=' + item.InitiateBy+'" target="_blank">' + item.StrTransactionDocDate + '</a></td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td class="TotalVolume PaymentBy">' + item.PaymentBy + '</td>' +
                                            '<td class="tableAmount CashRecieved">' + parseFloat(item.CashRecieved).toFixed(2) + '</td>' +
                                            '<td class="tableAmount AvailableCashToDepositInBank">' + parseFloat(item.AvailableCashToDepositInBank).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ActualBankDeposit">' + parseFloat(item.ActualBankDeposit).toFixed(2) + '</td>' +
                                            '<td class="tableAmount ToSafeDrop">' + parseFloat(item.ToSafeDrop).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashInHand">' + parseFloat(item.CashInHand).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff Difference">' + parseFloat(item.Difference).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPayOutFromTill">' + parseFloat(item.CashPayOutFromTill).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPayoutFromDrawer">' + parseFloat(item.CashPayoutFromDrawer).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashLottoPayOutFromTill">' + parseFloat(item.CashLottoPayOutFromTill).toFixed(2) + '</td>' +
                                            '<td class="tableAmount TotalPayout">' + parseFloat(item.TotalPayout).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToStorePurchase">' + parseFloat(item.CashPaidToStorePurchase).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.CashPaidToEmployee).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToManagement">' + parseFloat(item.CashPaidToManagement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashShortAddedChange">' + parseFloat(item.CashShortAddedChange).toFixed(2) + '</td>' +
                                            '<td class="tableAmount TotalInternalCashPaid">' + parseFloat(item.TotalInternalCashPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmmployeeName">' + item.CashPaidToEmmployeeName + '</td>' +
                                            '<td class="tableAmount CashPaidToManagementName">' + item.CashPaidToManagementName + '</td>' +
                                            '<td class="tableAmount GiftCertificateUSDollar">' + parseFloat(item.GiftCertificateUSDollar).toFixed(2) + '</td>' +
                                            '<td class="tableAmount GrandTotalCashPaid">' + parseFloat(item.GrandTotalCashPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashOnHand">' + parseFloat(item.CashOnHand).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashReceivedRentOther">' + parseFloat(item.CashReceivedRentOther).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CarWash">' + parseFloat(item.CarWash).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblCashSettlementDailyReportBody.append(row);
                                    });
                                    $("#lbl_CashRecieved").text(GlbReport.CashRecieved.toFixed(2));
                                    $("#lbl_AvailableCashToDepositInBank").text(GlbReport.AvailableCashToDepositInBank.toFixed(2));
                                    $("#lbl_ActualBankDeposit").text(GlbReport.ActualBankDeposit.toFixed(2));
                                    $("#lbl_CashPayOutFromTill").text(GlbReport.CashPayOutFromTill.toFixed(2));
                                    $("#lbl_CashPayoutFromDrawer").text(GlbReport.CashPayoutFromDrawer.toFixed(2));
                                    $("#lbl_CashLottoPayOutFromTill").text(GlbReport.CashLottoPayOutFromTill.toFixed(2));
                                    $("#lbl_TotalPayout").text(GlbReport.TotalPayout.toFixed(2));
                                    $("#lbl_CashPaidToStorePurchase").text(GlbReport.CashPaidToStorePurchase.toFixed(2));
                                    $("#lbl_CashPaidToEmployee").text(GlbReport.CashPaidToEmployee.toFixed(2));
                                    $("#lbl_CashPaidToManagement").text(GlbReport.CashPaidToManagement.toFixed(2));
                                    $("#lbl_CashShortAddedChange").text(GlbReport.CashShortAddedChange.toFixed(2));
                                    $("#lbl_TotalInternalCashPaid").text(GlbReport.TotalInternalCashPaid.toFixed(2));
                                    $("#lbl_GiftCertificateUSDollar").text(GlbReport.GiftCertificateUSDollar.toFixed(2));
                                    $("#lbl_GrandTotalCashPaid").text(GlbReport.GrandTotalCashPaid.toFixed(2));
                                    $("#lbl_ToSafeDrop").text(GlbReport.ToSafeDrop.toFixed(2));
                                    $("#lbl_CashInHand").text(GlbReport.CashInHand.toFixed(2));
                                    $("#lbl_Difference").text(GlbReport.Difference.toFixed(2));
                                    $("#lbl_CashOnHand").text(GlbReport.CashOnHand.toFixed(2));
                                    $("#lbl_CashReceivedRentOther").text(GlbReport.CashReceivedRentOther.toFixed(2));
                                    $("#lbl_CarWash").text(GlbReport.CarWash.toFixed(2));

                                    // Apply red color to ANY negative numeric cells (rows + footer)
                                    applyCashSettlementNegativeColors(tblCashSettlementDailyReport[0]);
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="26" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblCashSettlementDailyReportBody.append(row);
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

        function applyCashSettlementNegativeColors(root) {
            try {
                var $root = root ? $(root) : $(document);
                var eps = 0.0005;

                function parseNumber(text) {
                    var t = (text || '').toString();
                    t = t.replace(/\u00A0/g, ' '); // NBSP
                    t = t.replace(/,/g, '').trim();
                    if (t === '') return NaN;
                    // support accounting format: (123.45)
                    var isParenNeg = /^\s*\(.*\)\s*$/.test(t);
                    if (isParenNeg) t = t.replace(/^\s*\(|\)\s*$/g, '').trim();
                    // extract number token
                    var m = t.match(/-?\d+(\.\d+)?/);
                    var v = m ? parseFloat(m[0]) : NaN;
                    if (isNaN(v)) return v;
                    if (isParenNeg) return -Math.abs(v);
                    return v;
                }

                function getTextOrValue($el) {
                    if (!$el || $el.length === 0) return '';
                    var tag = (($el[0].tagName || '') + '').toLowerCase();
                    if (tag === 'input' || tag === 'textarea' || tag === 'select') return ($el.val() || '').toString();
                    var $inner = $el.find('input,textarea,select,label').first();
                    if ($inner.length) {
                        if ($inner.is('input,textarea,select')) return ($inner.val() || '').toString();
                        return ($inner.text() || '').toString();
                    }
                    return ($el.text() || '').toString();
                }

                // Only scan numeric columns: .tableAmount (avoids Site/PaymentBy text columns)
                $root.find('td.tableAmount, th.tableAmount').each(function () {
                    var $cell = $(this);
                    var v = parseNumber(getTextOrValue($cell));
                    if (!isNaN(v) && v < -eps) $cell.addClass('neg-value');
                    else $cell.removeClass('neg-value');
                });
            } catch (e) { /* ignore */ }
        }
        function reset() {
            $("#lbl_CashRecieved").text("");
            $("#lbl_AvailableCashToDepositInBank").text("");
            $("#lbl_ActualBankDeposit").text("");
            $("#lbl_CashPayOutFromTill").text("");
            $("#lbl_CashPayoutFromDrawer").text("");
            $("#lbl_CashLottoPayOutFromTill").text("");
            $("#lbl_TotalPayout").text("");
            $("#lbl_CashPaidToStorePurchase").text("");
            $("#lbl_CashPaidToEmployee").text("");
            $("#lbl_CashPaidToManagement").text("");
            $("#lbl_CashShortAddedChange").text("");
            $("#lbl_TotalInternalCashPaid").text("");
            $("#lbl_GiftCertificateUSDollar").text("");
            $("#lbl_GrandTotalCashPaid").text("");
            $("#lbl_ToSafeDrop").text("");
            $("#lbl_CashInHand").text("");
            $("#lbl_Difference").text("");
            $("#lbl_CashOnHand").text("");
            $("#lbl_CashReceivedRentOther").text("");
            $("#lbl_CarWash").text("");

            $("#lbl_MCashRecieved").text("");
            $("#lbl_MAvailableCashToDepositInBank").text("");
            $("#lbl_MActualBankDeposit").text("");
            $("#lbl_MCashPayOutFromTill").text("");
            $("#lbl_MCashPayoutFromDrawer").text("");
            $("#lbl_MCashLottoPayOutFromTill").text("");
            $("#lbl_MTotalPayout").text("");
            $("#lbl_MCashPaidToStorePurchase").text("");
            $("#lbl_MCashPaidToEmployee").text("");
            $("#lbl_MCashPaidToManagement").text("");
            $("#lbl_MCashShortAddedChange").text("");
            $("#lbl_MTotalInternalCashPaid").text("");
            $("#lbl_MGiftCertificateUSDollar").text("");
            $("#lbl_MGrandTotalCashPaid").text("");
            $("#lbl_MToSafeDrop").text("");
            $("#lbl_MCashInHand").text("");
            $("#lbl_MDifference").text("");
            $("#lbl_MCashOnHand").text("");
            $("#lbl_MCashReceivedRentOther").text("");
            $("#lbl_MCarWash").text("");
            GlbReport = {
                CashRecieved: 0,
                AvailableCashToDepositInBank: 0,
                ActualBankDeposit: 0,
                CashPayOutFromTill: 0,
                CashPayoutFromDrawer: 0,
                CashLottoPayOutFromTill: 0,
                TotalPayout: 0,
                CashPaidToStorePurchase: 0,
                CashPaidToEmployee: 0,
                CashPaidToManagement: 0,
                CashShortAddedChange: 0,
                TotalInternalCashPaid: 0,
                GiftCertificateUSDollar: 0,
                GrandTotalCashPaid: 0,
                ToSafeDrop: 0,
                CashInHand: 0,
                Difference: 0,
                CashOnHand: 0,
                CashReceivedRentOther: 0,
                CarWash: 0,

                SumOfCashRecieved: 0,
                SumOfAvailableCashToDepositInBank: 0,
                SumOfActualBankDeposit: 0,
                SumOfCashPayOutFromTill: 0,
                SumOfCashPayoutFromDrawer: 0,
                SumOfCashLottoPayOutFromTill: 0,
                SumOfTotalPayout: 0,
                SumOfCashPaidToStorePurchase: 0,
                SumOfCashPaidToEmployee: 0,
                SumOfCashPaidToManagement: 0,
                SumOfCashShortAddedChange: 0,
                SumOfTotalInternalCashPaid: 0,
                SumOfGiftCertificateUSDollar: 0,
                SumOfGrandTotalCashPaid: 0,
                SumOfToSafeDrop: 0,
                SumOfCashInHand: 0,
                SumOfDifference: 0,
                SumOfCashOnHand: 0,
                SumOfCashReceivedRentOther: 0,
                SumOfCarWash: 0
            };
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
            tblCashSettlementDailyReportBody.empty();
            tblCashSettlementMonthlyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {
            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblCashSettlementDailyReport.hide();
                tblCashSettlementMonthlyReport.show();
            } else {
                tblCashSettlementMonthlyReport.hide();
                tblCashSettlementDailyReport.show();
            }
        }
        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetCompanyForDropdown',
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
                url: 'CashSettlement.aspx/GetSiteByCompanyNameForDropdown',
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
