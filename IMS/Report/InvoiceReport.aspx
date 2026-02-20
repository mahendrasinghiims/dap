<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="InvoiceReport.aspx.cs"
    Inherits="IMS.Report.InvoiceReport" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
        <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
        <%------------------- Toggle Reports-----------------%>
            <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
                rel="stylesheet">
            <script type="text/javascript"
                src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
            <%------------------- Toggle Reports-----------------%>
                <%------------------- Export Reports-----------------%>
                    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.3.js"
                        integrity="sha256-nQLuAZGRRcILA+6dMBOvcRh5Pe310sBpanc6+QBmyVM="
                        crossorigin="anonymous"></script>
                    <script type="text/javascript"
                        src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
                    <%------------------- Export Reports-----------------%>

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

                            /* InvoiceReport: make negative Difference explicitly red */
                            .report-diff.diff-negative,
                            .report-diff.diff-negative * {
                                color: red !important;
                                font-weight: 700;
                            }

                            /* InvoiceReport: make positive Difference explicitly green */
                            .report-diff.diff-positive,
                            .report-diff.diff-positive * {
                                color: green !important;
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
                    <li class="active">Cash Invoice Report</li>
                </ol>
            </section>
            <section class="content">
                <div class="row">
                    <div class="col-md-12">
                        <div class="box box-primary">
                            <div class="box-header with-border">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <h3 class="box-title" style="padding: 4%;">Cash Invoice Report</h3>
                                    </div>
                                    <div class="col-sm-1">
                                        <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox"
                                            data-on="Month Wise" data-off="Day Wise" data-toggle="toggle"
                                            class="chkToggle" data-style="ios" />
                                    </div>
                                    <div class="col-sm-8" style="float: right">
                                        <i style="font-size: 24px; float: right; color: #1d6f42" class="fa"
                                            id="btnExport">&#xf1c3;</i>
                                        <span style="width: 5px; float: right">&nbsp; </span>
                                        <i style="font-size: 24px; float: right; color: red" class="fa" id="print"
                                            onclick="printContent()">&#xf1c1;</i>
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
                                            <label for="Site" title="Month" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlSite"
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
                                            <div class="col-sm-10">
                                                <input type="button" title="Search" id="btnSearch"
                                                    onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div id="tbl_Month" class="tbl_Months">
                                        <table id="tblInvoiceMonthlyReport"
                                            class="tableMonthly table table-striped table-hover table-bordered table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th style="text-align: center" class="thead1">#</th>
                                                    <th style="text-align: center" class="thead1">Year</th>
                                                    <th style="text-align: center" class="thead1">Month</th>
                                                    <th style="text-align: center" class="thead1">Site</th>
                                                    <th style="text-align: center" class="thead1">Sum Of Total Invoice
                                                        Amount(Cash)</th>
                                                    <th style="text-align: center" class="thead1">Sum Of GST</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="4" style="text-align: center"><strong
                                                            style="font-size: 18px; font-weight: 700;">Total:</strong>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lblM_InvoiceAmount"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lblM_GST"></label>
                                                    </td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                        <table id="tblInvoiceDailyReport"
                                            class="tableDaily table table-striped table-hover table-bordered table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th style="text-align: center" class="thead1">#</th>
                                                    <th style="text-align: center" class="thead1">Date</th>
                                                    <th style="text-align: center" class="thead1">Site</th>
                                                    <th style="text-align: center" class="thead1">Vendor</th>
                                                    <th style="text-align: center" class="thead1">File</th>
                                                    <th style="text-align: center" class="thead1">Invoice Amount</th>
                                                    <th style="text-align: center" class="thead1">GST</th>
                                                    <th style="text-align: center" class="thead1">Total</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="5" style="text-align: center"><strong
                                                            style="font-size: 18px; font-weight: 700;">Total:</strong>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_InvoiceAmount"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_GST"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_Total"></label>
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
            </section>
        </div>

        <script type="text/javascript">
            var count = 0;
            const tblInvoiceMonthlyReportBody = $('#tblInvoiceMonthlyReport tbody');
            const tblInvoiceMonthlyReport = $("#tblInvoiceMonthlyReport");

            const tblInvoiceDailyReportBody = $('#tblInvoiceDailyReport tbody');
            const tblInvoiceDailyReport = $("#tblInvoiceDailyReport");
            var GlbReport = {
                SumOfAmountPaidByDrawer: 0,
                SumOfInvoiceGSTAmount: 0,
                AmountPaidByDrawer: 0,
                InvoiceGSTAmount: 0,
                InvoiceTotalAmount: 0
            };
            $(document).ready(function () {
                reset();
                showHideTables();
                getCurrentMonthDateRange();
                getSiteList();
                getCompantList();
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
                                    name: isChecked ? `CashInvoiceMonthlyReport.xlsx` : `CashInvoiceDailyReport.xlsx`,
                                    sheet: {
                                        name: 'Cash Invoice Report'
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
                $('#aid').on('click', function (e) {
                    debugger;
                    e.preventDefault();
                    var downloadLink = $(this).attr('href');
                    window.location.href = '~/FileUpload/' + downloadLink; // Trigger the download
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
                        customHeading = siteName + ' Cash Invoice Monthly Report';
                    }
                    else {
                        table = document.getElementsByClassName("tbl_Dailys")[0];
                        customHeading = siteName + ' Cash Invoice Daily Report';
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
                            url: 'InvoiceReport.aspx/GetInvoiceReport',
                            data: JSON.stringify(dataToSend),
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            async: true,
                            success: function (response) {
                                tblInvoiceMonthlyReportBody.empty();
                                if (response != null && response.d != null) {
                                    var data = response.d;
                                    data = $.parseJSON(data);
                                    if (data.length > 0) {
                                        count = data.length;
                                        $.each(data, function (index, item) {
                                            GlbReport.SumOfAmountPaidByDrawer = parseFloat(GlbReport.SumOfAmountPaidByDrawer) + parseFloat(item.SumOfAmountPaidByDrawer);
                                            GlbReport.SumOfInvoiceGSTAmount = parseFloat(GlbReport.SumOfInvoiceGSTAmount) + parseFloat(item.SumOfInvoiceGSTAmount);
                                            var row = '<tr>' +
                                                '<td style="text-align:center">' + (index + 1) + '</td>' +
                                                '<td style="text-align:center">' + item.YearNumber + '</td>' +
                                                '<td style="text-align:center">' + item.MonthName + '</td>' +
                                                '<td style="text-align:center">' + item.SiteName + '</td>' +
                                                '<td style="text-align:right" class="report-diff">' + item.SumOfAmountPaidByDrawer.toFixed(2) + '</td>' +
                                                '<td style="text-align:right" class="report-diff">' + item.SumOfInvoiceGSTAmount.toFixed(2) + '</td>' +
                                                '</tr>';
                                            tblInvoiceMonthlyReportBody.append(row);
                                        });

                                        $("#lblM_InvoiceAmount").text(GlbReport.SumOfAmountPaidByDrawer.toFixed(2));
                                        $("#lblM_GST").text(GlbReport.SumOfInvoiceGSTAmount.toFixed(2));

                                        // ensure negative styling is applied immediately
                                        if (window.applyReportNegativeDiffColors) {
                                            window.applyReportNegativeDiffColors(tblInvoiceMonthlyReport[0]);
                                        }
                                    }
                                    else {
                                        count = 0;
                                        reset();
                                        var row = '<tr>' +
                                            '<td colspan="6" class="text-center"> NO RECORDS FOUND </td>' +
                                            '</tr>';
                                        tblInvoiceMonthlyReportBody.append(row);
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
                            url: 'InvoiceReport.aspx/GetInvoiceReport',
                            data: JSON.stringify(dataToSend),
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            async: true,
                            success: function (response) {
                                tblInvoiceDailyReportBody.empty();
                                if (response != null && response.d != null) {
                                    var data = response.d;
                                    data = $.parseJSON(data);
                                    if (data.length > 0) {
                                        count = data.length;
                                        $.each(data, function (index, item) {
                                            GlbReport.AmountPaidByDrawer = parseFloat(GlbReport.AmountPaidByDrawer) + parseFloat(item.AmountPaidByDrawer);
                                            GlbReport.InvoiceGSTAmount = parseFloat(GlbReport.InvoiceGSTAmount) + parseFloat(item.InvoiceGSTAmount);
                                            GlbReport.InvoiceTotalAmount = parseFloat(GlbReport.InvoiceTotalAmount) + parseFloat(item.InvoiceTotalAmount);

                                            var row = '<tr>' +
                                                '<td style="text-align:center">' + (index + 1) + '</td>' +
                                                '<td style="text-align:center"><a id="aid" href="../EOD/Invoice.aspx?EODDt=' + item.StrReceiptDate + '&VId=' + item.InvoiceID + '&SId=' + item.SiteCode + '" target="_blank">' + item.StrReceiptDate + '</a></td>' +
                                                '<td style="text-align:center">' + item.SiteName + '</td>' +
                                                '<td style="text-align:center">' + item.VendorName + '</td>' +
                                                '<td style="text-align:center"><a id="aid" href="../../FileUpload/' + item.SaleLink + '" target="_blank">' + item.InvoiceFileName + '</a></td>' +
                                                '<td style="text-align:right" class="report-diff">' + item.AmountPaidByDrawer + '</td>' +
                                                '<td style="text-align:right" class="report-diff">' + item.InvoiceGSTAmount + '</td>' +
                                                '<td style="text-align:right" class="report-diff">' + item.InvoiceTotalAmount + '</td>' +
                                                '</tr>';
                                            tblInvoiceDailyReportBody.append(row);
                                        });

                                        $("#lbl_InvoiceAmount").text(GlbReport.AmountPaidByDrawer.toFixed(2));
                                        $("#lbl_GST").text(GlbReport.InvoiceGSTAmount.toFixed(2));
                                        $("#lbl_Total").text(GlbReport.InvoiceTotalAmount.toFixed(2));

                                        // ensure negative styling is applied immediately
                                        if (window.applyReportNegativeDiffColors) {
                                            window.applyReportNegativeDiffColors(tblInvoiceDailyReport[0]);
                                        }
                                    }
                                    else {
                                        count = 0;
                                        reset();
                                        var row = '<tr>' +
                                            '<td colspan="7" class="text-center"> NO RECORDS FOUND </td>' +
                                            '</tr>';
                                        tblInvoiceDailyReportBody.append(row);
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
            function reset() {
                $("#lblM_InvoiceAmount").text("");
                $("#lblM_GST").text("");
                $("#lbl_InvoiceAmount").text("");
                $("#lbl_GST").text("");
                $("#lbl_Total").text("");
                GlbReport = {
                    SumOfAmountPaidByDrawer: 0,
                    SumOfInvoiceGSTAmount: 0,
                    AmountPaidByDrawer: 0,
                    InvoiceGSTAmount: 0,
                    InvoiceTotalAmount: 0
                };
            }


            function toggle_Report() {
                tblInvoiceDailyReportBody.empty();
                tblInvoiceMonthlyReportBody.empty();
                reset();
                showHideTables()
                if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                    bindTable();
                }
            }

            function showHideTables() {

                let isChecked = $("#chkToggle").is(':checked');
                if (isChecked) {
                    tblInvoiceDailyReport.hide();
                    tblInvoiceMonthlyReport.show();
                } else {
                    tblInvoiceMonthlyReport.hide();
                    tblInvoiceDailyReport.show();
                }
            }

            function getCompantList() {
                $.ajax({
                    type: 'POST',
                    url: 'InvoiceReport.aspx/GetCompanyForDropdown',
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
                    url: 'InvoiceReport.aspx/GetSiteByCompanyNameForDropdown',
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