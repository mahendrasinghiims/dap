<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="GSTReport.aspx.cs" Inherits="IMS.Report.GSTReport" %>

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
            text-align: center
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
                <li class="active">GST Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">GST Report</h3>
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
                                    <br /><div class="row mb-3 col-sm-4">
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
                                        <div class="col-sm-10" style="margin-left: 17%;">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <div id="tbl_Month" class="tbl_Months">
                                        <table id="tblFuelCommissionMontlyReport" class="tableMonthly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Year</th>
                                                    <th class="thead1">Month</th>
                                                    <th class="thead1">Site Name</th>
                                                    <th class="thead1">Sum Of Sales Exculding GST</th>
                                                    <th class="thead1">Sum Of Car Wash Sale</th>
                                                    <th class="thead1">Sum Of Fuel Commission</th>
                                                    <th class="thead1">Sum Of GST Received On Sale</th>
                                                    <th class="thead1">Sum Of GST Received On Fuel Commission</th>
                                                    <th class="thead1">Sum Of GST Paid On Invoice</th>
                                                    <th class="thead1">Sum Of GST Paid On Rent</th>
                                                    <th class="thead1">Sum Of GST Paid</th>
                                                    <th class="thead1">Sum Of GST Received</th>
                                                    <th class="thead1">Sum Of GST Balance</th>

                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                    <td class="tableAmount">
                                                        <label id="lbl_SumOfTotalSaleExcludeGST"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_SumOfTotalCarWashSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_SumOfTotalFuelCommission"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_SumOfTotalGSTReceivedOnSale"></label>
                                                    </td>

                                                    <td class="tableAmount">
                                                        <label id="lbl_SumOfTotalGSTReceivedOnFuelCommission"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_SumOfTotalGSTPaidOnInvoice"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_SumOfTotalGSTPaidOnRent"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalGSTPaid"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalGSTReceived"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalGSTBalance"></label>
                                                    </td>

                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                        <table id="tblFuelCommissionDailyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Date</th>
                                                    <th class="thead1">Site Name</th>
                                                    <th class="thead1">Total Sales Exculding GST</th>
                                                    <th class="thead1">Total Car Wash Sale</th>
                                                    <th class="thead1">Total Fuel Commission</th>
                                                    <th class="thead1">Total GST Received On Sale</th>
                                                    <th class="thead1">Total GST Received On Fuel Commission</th>
                                                    <th class="thead1">Total GST Paid On Invoice</th>
                                                    <th class="thead1">Total GST Paid On Rent</th>
                                                    <th class="thead1">Total GST Paid</th>
                                                    <th class="thead1">Total GST Received</th>
                                                    <th class="thead1">Total GST Balance</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalSaleExcludeGST"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalCarWashSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalFuelCommission"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalGSTReceivedOnSale"></label>
                                                    </td>

                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalGSTReceivedOnFuelCommission"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalGSTPaidOnInvoice"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalGSTPaidOnRent"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_DTotalGSTPaid"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_DTotalGSTReceived"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_DTotalGSTBalance"></label>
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
        const tblFuelCommissionMontlyReportBody = $('#tblFuelCommissionMontlyReport tbody');
        const tblFuelCommissionMontlyReport = $("#tblFuelCommissionMontlyReport");
        const tblFuelCommissionDailyReportBody = $('#tblFuelCommissionDailyReport tbody');
        const tblFuelCommissionDailyReport = $("#tblFuelCommissionDailyReport");

        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {

            SumOfTotalSaleExcludeGST: 0,
            SumOfTotalCarWashSale: 0,
            SumOfTotalFuelCommission: 0,
            SumOfTotalGSTReceivedOnSale: 0,
            SumOfTotalGSTReceivedOnFuelCommission: 0,
            SumOfTotalGSTPaidOnInvoice: 0,
            SumOfTotalGSTPaidOnRent: 0,

            TotalSaleExcludeGST: 0,
            TotalCarWashSale: 0,
            TotalFuelCommission: 0,
            TotalGSTReceivedOnSale: 0,

            TotalGSTReceivedOnFuelCommission: 0,
            TotalGSTPaidOnInvoice: 0,
            TotalGSTPaidOnRent: 0,

            TotalGSTPaid: 0,
            TotalGSTReceived: 0,
            TotalGSTBalance: 0
        };

        $(document).ready(function () {
            reset();
            showHideTables();

            getCurrentMonthDateRange();
            getCompantList();
            getSiteList();
            $('#ddlCompany').change(function () {
                getSiteByCompany();
            });
            bindMonths();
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
                            name: isChecked ? `GSTMonthlyReport.xlsx` : `GSTDailyReport.xlsx`,
                            sheet: {
                                name: 'GST Report'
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
                    customHeading = siteName + ' GST Monthly Report';
                }
                else {
                    table = document.getElementsByClassName("tbl_Dailys")[0];
                    customHeading = siteName + ' GST Daily Report';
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
            var empId = $("#ddlEmployee").val() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                isMonthly: isChecked,
                siteCode: siteId,
                empId: empId,
                fromDate: fromDate,
                toDate: toDate
            };
            if (fromDate !== "" && toDate !== "") {
                if (isChecked) {
                    $.ajax({
                        type: 'POST',
                        url: 'GSTReport.aspx/GetGSTReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblFuelCommissionMontlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {

                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfTotalSaleExcludeGST = parseFloat(GlbReport.SumOfTotalSaleExcludeGST) + parseFloat(item.SumOfTotalSaleExcludeGST);
                                        GlbReport.SumOfTotalCarWashSale = parseFloat(GlbReport.SumOfTotalCarWashSale) + parseFloat(item.SumOfTotalCarWashSale);
                                        GlbReport.SumOfTotalFuelCommission = parseFloat(GlbReport.SumOfTotalFuelCommission) + parseFloat(item.SumOfTotalFuelCommission);
                                        GlbReport.SumOfTotalGSTReceivedOnSale = parseFloat(GlbReport.SumOfTotalGSTReceivedOnSale) + parseFloat(item.SumOfTotalGSTReceivedOnSale);

                                        GlbReport.SumOfTotalGSTReceivedOnFuelCommission = parseFloat(GlbReport.SumOfTotalGSTReceivedOnFuelCommission) + parseFloat(item.SumOfTotalGSTReceivedOnFuelCommission);
                                        GlbReport.SumOfTotalGSTPaidOnInvoice = parseFloat(GlbReport.SumOfTotalGSTPaidOnInvoice) + parseFloat(item.SumOfTotalGSTPaidOnInvoice);
                                        GlbReport.SumOfTotalGSTPaidOnRent = parseFloat(GlbReport.SumOfTotalGSTPaidOnRent) + parseFloat(item.SumOfTotalGSTPaidOnRent);
                                        GlbReport.TotalGSTPaid = parseFloat(GlbReport.TotalGSTPaid) + parseFloat(item.TotalGSTPaid);
                                        GlbReport.TotalGSTReceived = parseFloat(GlbReport.TotalGSTReceived) + parseFloat(item.TotalGSTReceived);
                                        GlbReport.TotalGSTBalance = parseFloat(GlbReport.TotalGSTBalance) + parseFloat(item.TotalGSTBalance);

                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.YearNumber + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalSaleExcludeGST).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalCarWashSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalFuelCommission).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalGSTReceivedOnSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalGSTReceivedOnFuelCommission).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalGSTPaidOnInvoice).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfTotalGSTPaidOnRent).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTBalance).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblFuelCommissionMontlyReportBody.append(row);
                                    });

                                    $("#lbl_SumOfTotalSaleExcludeGST").text(formatAmount(GlbReport.SumOfTotalSaleExcludeGST.toFixed(2)));
                                    $("#lbl_SumOfTotalCarWashSale").text(formatAmount(GlbReport.SumOfTotalCarWashSale.toFixed(2)));
                                    $("#lbl_SumOfTotalFuelCommission").text(formatAmount(GlbReport.SumOfTotalFuelCommission.toFixed(2)));
                                    $("#lbl_SumOfTotalGSTReceivedOnSale").text(formatAmount(GlbReport.SumOfTotalGSTReceivedOnSale.toFixed(2)));
                                    $("#lbl_SumOfTotalGSTReceivedOnFuelCommission").text(formatAmount(GlbReport.SumOfTotalGSTReceivedOnFuelCommission.toFixed(2)));
                                    $("#lbl_SumOfTotalGSTPaidOnInvoice").text(formatAmount(GlbReport.SumOfTotalGSTPaidOnInvoice.toFixed(2)));
                                    $("#lbl_SumOfTotalGSTPaidOnRent").text(formatAmount(GlbReport.SumOfTotalGSTPaidOnRent.toFixed(2)));
                                    $("#lbl_TotalGSTPaid").text(formatAmount(GlbReport.TotalGSTPaid.toFixed(2)));
                                    $("#lbl_TotalGSTReceived").text(formatAmount(GlbReport.TotalGSTReceived.toFixed(2)));
                                    $("#lbl_TotalGSTBalance").text(formatAmount(GlbReport.TotalGSTBalance.toFixed(2)));

                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="14" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblFuelCommissionMontlyReportBody.append(row);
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
                        url: 'GSTReport.aspx/GetGSTReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblFuelCommissionDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.TotalSaleExcludeGST = parseFloat(GlbReport.TotalSaleExcludeGST) + parseFloat(item.TotalSaleExcludeGST);
                                        GlbReport.TotalCarWashSale = parseFloat(GlbReport.TotalCarWashSale) + parseFloat(item.TotalCarWashSale);
                                        GlbReport.TotalFuelCommission = parseFloat(GlbReport.TotalFuelCommission) + parseFloat(item.TotalFuelCommission);
                                        GlbReport.TotalGSTReceivedOnSale = parseFloat(GlbReport.TotalGSTReceivedOnSale) + parseFloat(item.TotalGSTReceivedOnSale);
                                        GlbReport.TotalGSTReceivedOnFuelCommission = parseFloat(GlbReport.TotalGSTReceivedOnFuelCommission) + parseFloat(item.TotalGSTReceivedOnFuelCommission);
                                        GlbReport.TotalGSTPaidOnInvoice = parseFloat(GlbReport.TotalGSTPaidOnInvoice) + parseFloat(item.TotalGSTPaidOnInvoice);
                                        GlbReport.TotalGSTPaidOnRent = parseFloat(GlbReport.TotalGSTPaidOnRent) + parseFloat(item.TotalGSTPaidOnRent);
                                        GlbReport.TotalGSTPaid = parseFloat(GlbReport.TotalGSTPaid) + parseFloat(item.TotalGSTPaid);
                                        GlbReport.TotalGSTReceived = parseFloat(GlbReport.TotalGSTReceived) + parseFloat(item.TotalGSTReceived);
                                        GlbReport.TotalGSTBalance = parseFloat(GlbReport.TotalGSTBalance) + parseFloat(item.TotalGSTBalance);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.StrDate + '</td>' +
                                            '<td>' + item.SiteName + '</td>' +
                                            '<td class="tableAmount"><a id="aid" href="../EOD/TenderDetails_Park.aspx?dt=' + item.StrDate + '&sid=' + item.SiteCode + '" target="_blank">' + item.TotalSaleExcludeGST.toFixed(2) + '</a></td>' +
                                            '<td class="tableAmount"><a id="aid" href="../EOD/Carwash.aspx?dt=' + item.StrDate + '&sid=' + item.SiteCode + '" target="_blank">' + parseFloat(item.TotalCarWashSale).toFixed(2) + '</a></td>' +
                                            '<td class="tableAmount"><a id="aid" href="../EOD/ElectronicSettlement_PDI.aspx?dt=' + item.StrDate + '&sid=' + item.SiteCode + '" target="_blank">' + parseFloat(item.TotalFuelCommission).toFixed(2) + '</a></td>' +
                                            '<td class="tableAmount"><a id="aid" href="../EOD/TenderDetails_Park.aspx?dt=' + item.StrDate + '&sid=' + item.SiteCode + '" target="_blank">' + parseFloat(item.TotalGSTReceivedOnSale).toFixed(2) + '</a></td>' +
                                            '<td class="tableAmount"><a id="aid" href="../EOD/ElectronicSettlement_PDI.aspx?dt=' + item.StrDate + '&sid=' + item.SiteCode + '" target="_blank">' + parseFloat(item.TotalGSTReceivedOnFuelCommission).toFixed(2) + '</a></td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTPaidOnInvoice).toFixed(2) + '</td>' +
                                            '<td class="tableAmount"><a id="aid" href="../EOD/ElectronicSettlement_PDI.aspx?dt=' + item.StrDate + '&sid=' + item.SiteCode + '" target="_blank"> ' + parseFloat(item.TotalGSTPaidOnRent).toFixed(2) + '</a></td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTBalance).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblFuelCommissionDailyReportBody.append(row);
                                    });
                                    $("#lbl_TotalSaleExcludeGST").text(formatAmount(GlbReport.TotalSaleExcludeGST.toFixed(2)));
                                    $("#lbl_TotalCarWashSale").text(formatAmount(GlbReport.TotalCarWashSale.toFixed(2)));
                                    $("#lbl_TotalFuelCommission").text(formatAmount(GlbReport.TotalFuelCommission.toFixed(2)));
                                    $("#lbl_TotalGSTReceivedOnSale").text(formatAmount(GlbReport.TotalGSTReceivedOnSale.toFixed(2)));
                                    $("#lbl_TotalGSTReceivedOnFuelCommission").text(formatAmount(GlbReport.TotalGSTReceivedOnFuelCommission.toFixed(2)));
                                    $("#lbl_TotalGSTPaidOnInvoice").text(formatAmount(GlbReport.TotalGSTPaidOnInvoice.toFixed(2)));
                                    $("#lbl_TotalGSTPaidOnRent").text(formatAmount(GlbReport.TotalGSTPaidOnRent.toFixed(2)));
                                    $("#lbl_DTotalGSTPaid").text(formatAmount(GlbReport.TotalGSTPaid.toFixed(2)));
                                    $("#lbl_DTotalGSTReceived").text(formatAmount(GlbReport.TotalGSTReceived.toFixed(2)));
                                    $("#lbl_DTotalGSTBalance").text(formatAmount(GlbReport.TotalGSTBalance.toFixed(2)));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="13" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblFuelCommissionDailyReportBody.append(row);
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
        function formatAmount(inputValue) {
            var cleanValue = inputValue.replace(/,/g, '');
            var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            return formattedValue;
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

            $("#lbl_SumOfTotalSaleExcludeGST").text('');
            $("#lbl_SumOfTotalCarWashSale").text('');
            $("#lbl_SumOfTotalFuelCommission").text('');
            $("#lbl_SumOfTotalGSTReceivedOnSale").text('');
            $("#lbl_SumOfTotalGSTReceivedOnFuelCommission").text('');
            $("#lbl_SumOfTotalGSTPaidOnInvoice").text('');
            $("#lbl_SumOfTotalGSTPaidOnRent").text('');
            $("#lbl_TotalGSTPaid").text('');
            $("#lbl_TotalGSTReceived").text('');
            $("#lbl_TotalGSTBalance").text('');
            $("#lbl_TotalSaleExcludeGST").text('');
            $("#lbl_TotalCarWashSale").text('');
            $("#lbl_TotalFuelCommission").text('');
            $("#lbl_TotalGSTReceivedOnSale").text('');
            $("#lbl_TotalGSTReceivedOnFuelCommission").text('');
            $("#lbl_TotalGSTPaidOnInvoice").text('');
            $("#lbl_TotalGSTPaidOnRent").text('');
            $("#lbl_DTotalGSTPaid").text('');
            $("#lbl_DTotalGSTReceived").text('');
            $("#lbl_DTotalGSTBalance").text('');

            GlbReport = {
                SumOfTotalSaleExcludeGST: 0,
                SumOfTotalCarWashSale: 0,
                SumOfTotalFuelCommission: 0,
                SumOfTotalGSTReceivedOnSale: 0,
                SumOfTotalGSTReceivedOnFuelCommission: 0,
                SumOfTotalGSTPaidOnInvoice: 0,
                SumOfTotalGSTPaidOnRent: 0,

                TotalSaleExcludeGST: 0,
                TotalCarWashSale: 0,
                TotalFuelCommission: 0,
                TotalGSTReceivedOnSale: 0,

                TotalGSTReceivedOnFuelCommission: 0,
                TotalGSTPaidOnInvoice: 0,
                TotalGSTPaidOnRent: 0,

                TotalGSTPaid: 0,
                TotalGSTReceived: 0,
                TotalGSTBalance: 0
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
                        if (data.FirstDate !== "" && data.LastDate != "") {
                            bindTable();
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }

        function toggle_Report() {

            tblFuelCommissionDailyReportBody.empty();
            tblFuelCommissionMontlyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {

            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblFuelCommissionDailyReport.hide();
                tblFuelCommissionMontlyReport.show();
            } else {
                tblFuelCommissionMontlyReport.hide();
                tblFuelCommissionDailyReport.show();
            }
        }

        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'GSTReport.aspx/GetCompanyForDropdown',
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
                url: 'GSTReport.aspx/GetSiteByCompanyNameForDropdown',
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


