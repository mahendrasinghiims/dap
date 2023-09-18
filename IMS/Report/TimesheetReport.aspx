<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="TimesheetReport.aspx.cs" Inherits="IMS.Report.TimesheetReport" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
        <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

        <%------------------- Toggle Reports-----------------%>
            <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
                rel="stylesheet">
            <script type="text/javascript"
                src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
            <%------------------- Toggle Reports-----------------%>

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
                    .toggle.ios,
                    .toggle-on.ios,
                    .toggle-off.ios {
                        border-radius: 20px;
                    }

                    .toggle.ios .toggle-handle {
                        border-radius: 20px;
                    }

                    table>thead:first-child>tr:first-child>th {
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
                        text-align: right;
                        /* Set the alignment to right */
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
                                        <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox"
                                            data-on="Month Wise" data-off="Day Wise" data-toggle="toggle"
                                            class="chkToggle" data-style="ios" />
                                    </div>
                                </div>
                            </div>

                            <div class="box-body">
                                <div class="col-md-12">

                                    <div class="row mb-3">
                                        <br />
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Site" title="Site" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlSite"
                                                    onchange="bindTable()"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Employee" title="Employee" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Employee</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlEmployee"
                                                    onchange="bindTable()"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Month" title="Month" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlMonth"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="From" title="From" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                            <div class="col-sm-10">
                                                <input type="text" autocomplete="off"
                                                    class="form-control form-control-sm" id="fm_Datepicker" />
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="To" title="To" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                            <div class="col-sm-10">
                                                <input type="text" autocomplete="off"
                                                    class="form-control form-control-sm" id="to_Datepicker" />
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <div class="col-sm-10" style="margin-left: 17%;">
                                                <input type="button" title="Search" id="btnSearch"
                                                    onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="div1 table-responsive" style="height: 100%;">
                                        <table id="tblTimesheetSiteReport"
                                            class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                            </thead>
                                            <tbody>
                                            </tbody>

                                        </table>

                                    </div>

                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </div>

        <script type="text/javascript">

            const tblTimesheetSiteReportBody = $('#tblTimesheetSiteReport tbody');
            const tblTimesheetSiteReport = $("#tblTimesheetSiteReport");
            const tblFuelCommissionDailyReportBody = $('#tblFuelCommissionDailyReport tbody');
            const tblFuelCommissionDailyReport = $("#tblFuelCommissionDailyReport");

            const tblTimesheetSiteReportThead = $('#tblTimesheetSiteReport thead');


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
                getEmployee();

                getCurrentMonthDateRange();
                getSiteList();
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

            });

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
                var yearVal = 2022;
                var monthVal = 12;
                var dataToSend = {
                    isMonthly: isChecked,
                    siteCode: siteId,
                    empId: empId,
                    year: yearVal,
                    month: monthVal
                };

                if (isChecked) {
                    $.ajax({
                        type: 'POST',
                        url: 'TimesheetReport.aspx/GetTimesheetReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {


                            tblTimesheetSiteReportBody.empty();
                            tblTimesheetSiteReportThead.empty();


                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    let rowHead = '<tr><th colspan="2" class="thead1">NAMES:</th>';
                                    $.each(data, function (index, item) {
                                        let rowrow = '<th class="thead1">' + item.EmployeeName + '</th>';

                                        rowHead = rowHead + rowrow;

                                    });
                                    rowHead = rowHead + "</tr>";
                                    tblTimesheetSiteReportThead.append(rowHead);
                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="13" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblTimesheetSiteReportBody.append(row);
                                }

                                let someRow = '<tr><td id="nTable" colspan = "' + (data.length + 2) + '"></td></tr>';
                                tblTimesheetSiteReportBody.append(someRow);

                                let newTable = $("#nTable");

                                someRow = '';
                                // someRow = '<table><tr><td>Hello</td><td>Hello</td></tr></table> ';
                                someRow = '<table style="width: 100%;"><thead><tr>';
                                const noColumn = 2 + (data.length * 2);
                                for (let i = 1; i <= noColumn; i++) {
                                    if (i === 1)
                                        someRow = someRow + '<th class="thead1" style="width: 8%;">Date</th>';
                                    if (i === 2)
                                        someRow = someRow + '<th class="thead1" style="width: 9%;">Day</th>';

                                    if (i > 2) {
                                        if (i % 2 == 0)
                                            someRow = someRow + '<th class="thead1">Hours</th>';
                                        else
                                            someRow = someRow + '<th class="thead1">Timing</th>';
                                    }
                                }
                                someRow = someRow + '</tr></thead>';
                                someRow = someRow + '<tbody>';

                                for (let i = 1; i <= data[0].NumOfDaysInMonth; i++) {
                                    someRow = someRow + '<tr>';
                                    let innerTableRow = '';
                                    for (let j = 1; j <= noColumn; j++) {
                                        let specificDate = new Date(yearVal - 1, monthVal - 1, i);
                                        let employeeList = data.filter(item => item.RowRank === i);
                                        debugger;
                                        // var eemployeeList = employeeList[0].TimesheetDetail;

                                        const dateString = "/Date(1672165800000)/";
                                        const milliseconds = parseInt(dateString.match(/\d+/)[0]);

                                        // Create a JavaScript Date object
                                        const date = new Date(milliseconds);
                                        specificDate = new Date(yearVal , monthVal - 1, i);
                                        innerTableRow = '<td>' + i + ' ' + getMonthName(yearVal, monthVal) + '</td>' +
                                            '<td> ' + specificDate.toLocaleDateString('en-US', { weekday: 'short' }); +' </td>' +
                                                '<td></td>';
                                    }
                                    someRow = someRow + innerTableRow;
                                    someRow = someRow + '</tr>';
                                }

                                someRow = someRow + '</tbody>';

                                someRow = someRow + '</table>';
                                newTable.append(someRow);

                                //var row = '<tr>' +
                                //    '<td>' + (index + 1) + '</td>' +
                                //    '<td>' + item.MonthName + '</td>' +
                                //    '<td>' + item.SiteName + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.SumOfTotalSaleExcludeGST).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.SumOfTotalCarWashSale).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.SumOfTotalFuelCommission).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.SumOfTotalGSTReceivedOnSale).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.SumOfTotalGSTReceivedOnFuelCommission).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.SumOfTotalGSTPaidOnInvoice).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.SumOfTotalGSTPaidOnRent).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
                                //    '<td class="tableAmount">' + parseFloat(item.TotalGSTBalance).toFixed(2) + '</td>' +
                                //    '</tr>';
                                //tblFuelCommissionMontlyReportBody.append(row);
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
                        url: 'GSTReportz.aspx/GetGSTReportzz',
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
                                            '<td class="tableAmount">' + item.TotalSaleExcludeGST.toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalCarWashSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalFuelCommission).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTReceivedOnSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTReceivedOnFuelCommission).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTPaidOnInvoice).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalGSTPaidOnRent).toFixed(2) + '</td>' +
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


            function getMonthName(year, month) {
                // Create a Date object with the given year and month
                const date = new Date(year, month - 1, 1); // Subtract 1 from the month to account for zero-based indexing

                // Create an array of month names
                const monthNames = [
                    "Jan", "Feb", "Mar", "Apr", "May", "Jun",
                    "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
                ];

                // Get the month name from the array based on the month index
                const monthName = monthNames[date.getMonth()];

                return monthName;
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

            function getEmployee() {
                $.ajax({
                    type: 'POST',
                    url: 'EmployeePayment.aspx/GetEmployeeDropdown',
                    data: {},
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        if (response != null && response.d != null) {
                            var data = response.d;
                            data = $.parseJSON(data);
                            const ddlEmp = $('#ddlEmployee');
                            $('#ddlEmployee').empty();
                            ddlEmp.append($('<option>', {
                                value: '',
                                text: 'Select an option'
                            }));
                            $.each(data, function (index, item) {
                                ddlEmp.append($('<option>', {
                                    value: item.EmpId,
                                    text: item.EmpName
                                }));
                            });
                        }
                    },
                    error: function (error) {
                        console.log('Error:', error);
                    }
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

                reset();
                showHideTables()
                if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                    bindTable();
                }
            }

            function showHideTables() {


            }

        </script>
    </asp:Content>