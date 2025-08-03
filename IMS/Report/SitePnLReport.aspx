<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SitePnLReport.aspx.cs" Inherits="IMS.Report.SitePnLReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%------------------- Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
        rel="stylesheet">
    <script type="text/javascript"
        src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <script src="../Scripts/commonReport.js"></script>
    <%------------------- Toggle Reports-----------------%>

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
        .toggle.ios,
        .toggle-on.ios,
        .toggle-off.ios {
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
                <li class="active">Site P&L Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Site P&L Report</h3>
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
                                        <label for="Year" title="Year" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Year</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="yearDropdown">
                                                <option>Select Year</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Month" title="Month" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Site" title="Site" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite">
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <div class="col-sm-10" style="margin-left: 17%;">
                                            <input type="button" title="Search" id="btnSearch"
                                                onclick=" loadPnLReport()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive tbl_Timesheet" style="height: 100%;">
                                    <%--<table id="pnlReportTable" border="1" class="pnlReportTable table table-striped table-hover table-bordered table1  table-bordered1 border-1">
                                        <thead>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td colspan="4">Credit</td>
                                                <td colspan="5">Debit</td>
                                            </tr>
                                            <tr>
                                                <th>Month</th>
                                                <th>POS Sale</th>
                                                <th>Bank Drop</th>
                                                <th>Account transfers (From Bank)</th>
                                                <th>Settlement (Credit )</th>
                                                <th>Direct Reconcile (Credit)</th>
                                                <th>Vendor Payments</th>
                                                <th>Credit card payments</th>
                                                <th>Settlement (Debit)</th>
                                                <th>Direct Reconcile (Debit) </th>
                                                <th>PnL</th>
                                            </tr>
                                        </thead>
                                        <tbody></tbody>
                                    </table>--%>

                                    <table id="pnlReportTable" border="1" class="pnlReportTable table table-striped table-hover table-bordered table1 table-bordered1 border-1">
                                        <thead>
                                            <tr>
                                                <td></td>
                                                <td></td>
                                                <td colspan="4">Credit</td>
                                                <td colspan="5">Debit</td>
                                            </tr>
                                            <tr>
                                                <th>Month</th>
                                                <th>POS Sale</th>
                                                <th>Bank Drop</th>
                                                <th>Account transfers (From Bank)</th>
                                                <th>Settlement (Credit )</th>
                                                <th>Direct Reconcile (Credit)</th>
                                                <th>Vendor Payments</th>
                                                <th>Credit card payments</th>
                                                <th>Settlement (Debit)</th>
                                                <th>Direct Reconcile (Debit) </th>
                                                <th>PnL</th>
                                            </tr>
                                        </thead>
                                        <tbody></tbody>
                                        <!-- tfoot will be added dynamically -->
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
        const tblTimesheetSiteReportBody = $('#pnlReportTable tbody');
        const tblTimesheetSiteReport = $("#pnlReportTable");
        const tblTimesheetSiteReportThead = $('#pnlReportTable thead');


        var sessionSiteCode = '<%= Session["SId"] %>';

        $(document).ready(function () {
            bindYear();
            $("#btnExport").click(function () {
                if (confirm("Are you sure you want to download this report?")) {
                    let table = "";
                    table = document.getElementsByClassName("pnlReportTable");
                    if (count > 0) {
                        TableToExcel.convert(table[0], {
                            name: `SitePnLReport.xlsx`,
                            sheet: {
                                name: 'Site PnL Report'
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
                table = document.getElementsByClassName("tbl_Timesheet")[0];
                customHeading = siteName + ' Site Hours Report';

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
        function bindYear() {
            var currentYear = 2020;
            var endYear = 2050;
            var $yearDropdown = $('#yearDropdown');

            for (var year = currentYear; year <= endYear; year++) {
                $yearDropdown.append($('<option>', {
                    value: year,
                    text: year
                }));
            }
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
        function loadPnLReport1() {
            var sitecode = $("#ddlSite").val();
            var year = $("#yearDropdown").val();
            var month = $("#ddlMonth").val();
            var dataToSend = {
                siteCode: sitecode,
                year: parseInt(year),
                month: parseInt(month)
            };

            $.ajax({
                type: 'POST',
                url: 'SitePnLReport.aspx/GetPnlReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (data) {
                    var tbody = $('#pnlReportTable tbody');
                    tbody.empty(); // Clear old rows

                    // Parse the JSON string returned by the WebMethod
                    var parsedData = JSON.parse(data.d);

                    // If parsedData is an array (multiple months), loop through it
                    if (Array.isArray(parsedData)) {
                        $.each(parsedData, function (i, item) {
                            var row = '<tr>' +
                                '<td>' + item.MonthName + '</td>' +
                                '<td>' + item.SalePos + '</td>' +
                                '<td>' + item.BankDeposit + '</td>' +
                                '<td>' + item.FromBank + '</td>' +
                                '<td>' + item.SettlementCredit + '</td>' +
                                '<td>' + item.DirectReconsileCredit + '</td>' +
                                '<td>' + item.VendorPayment + '</td>' +
                                '<td>' + item.CreditCardPayment + '</td>' +
                                '<td>' + item.SettlementDebit + '</td>' +
                                '<td>' + item.DirectReconsileDebit + '</td>' +
                                '<td>' + item.PnL + '</td>' +
                                '</tr>';
                            tbody.append(row);
                            count++;
                        });
                    } else {
                        // Single object
                        var row = '<tr>' +
                            '<td>' + parsedData.MonthName + '</td>' +
                            '<td>' + parsedData.SalePos + '</td>' +
                            '<td>' + parsedData.BankDeposit + '</td>' +
                            '<td>' + parsedData.FromBank + '</td>' +
                            '<td>' + parsedData.SettlementCredit + '</td>' +
                            '<td>' + parsedData.DirectReconsileCredit + '</td>' +
                            '<td>' + parsedData.VendorPayment + '</td>' +
                            '<td>' + parsedData.CreditCardPayment + '</td>' +
                            '<td>' + parsedData.SettlementDebit + '</td>' +
                            '<td>' + parsedData.DirectReconsileDebit + '</td>' +
                            '<td>' + parsedData.PnL + '</td>' +
                            '</tr>';
                        tbody.append(row);
                        count++;
                    }
                },
                error: function (err) {
                    alert("Failed to load report data.");
                    console.log(err);
                }
            });
        }
        function loadPnLReport() {
            debugger;
            var sitecode = $("#ddlSite").val();
            var year = $("#yearDropdown").val();
            var month = $("#ddlMonth").val();
            var dataToSend = {
                siteCode: sitecode,
                year: parseInt(year),
                month: parseInt(month)
            };

            $.ajax({
                type: 'POST',
                url: 'SitePnLReport.aspx/GetPnlReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (data) {
                    var tbody = $('#pnlReportTable tbody');
                    tbody.empty(); // Clear old rows

                    var parsedData = JSON.parse(data.d);

                    // Totals
                    var totalSalePos = 0, totalBankDeposit = 0, totalFromBank = 0, totalSettlementCredit = 0, totalDirectReconsileCredit = 0;
                    var totalVendorPayment = 0, totalCreditCardPayment = 0, totalSettlementDebit = 0, totalDirectReconsileDebit = 0;
                    var totalPnL = 0;

                    function appendRow(item) {
                        var row = '<tr>' +
                            '<td>' + item.MonthName + '</td>' +
                            '<td>' + item.SalePos + '</td>' +
                            '<td>' + item.BankDeposit + '</td>' +
                            '<td>' + item.FromBank + '</td>' +
                            '<td>' + item.SettlementCredit + '</td>' +
                            '<td>' + item.DirectReconsileCredit + '</td>' +
                            '<td>' + item.VendorPayment + '</td>' +
                            '<td>' + item.CreditCardPayment + '</td>' +
                            '<td>' + item.SettlementDebit + '</td>' +
                            '<td>' + item.DirectReconsileDebit + '</td>' +
                            '<td>' + item.PnL + '</td>' +
                            '</tr>';
                        tbody.append(row);

                        // Accumulate totals
                        totalSalePos += parseFloat(item.SalePos) || 0;
                        totalBankDeposit += parseFloat(item.BankDeposit) || 0;
                        totalFromBank += parseFloat(item.FromBank) || 0;
                        totalSettlementCredit += parseFloat(item.SettlementCredit) || 0;
                        totalDirectReconsileCredit += parseFloat(item.DirectReconsileCredit) || 0;

                        totalVendorPayment += parseFloat(item.VendorPayment) || 0;
                        totalCreditCardPayment += parseFloat(item.CreditCardPayment) || 0;
                        totalSettlementDebit += parseFloat(item.SettlementDebit) || 0;
                        totalDirectReconsileDebit += parseFloat(item.DirectReconsileDebit) || 0;

                        totalPnL += parseFloat(item.PnL) || 0;
                        count++;
                    }

                    if (Array.isArray(parsedData)) {
                        $.each(parsedData, function (i, item) {
                            appendRow(item);
                        });
                    } else {
                        appendRow(parsedData);
                    }

                    // Calculate Total Credit and Total Debit
                    var totalCredit = totalBankDeposit + totalFromBank + totalSettlementCredit + totalDirectReconsileCredit;
                    var totalDebit = totalVendorPayment + totalCreditCardPayment + totalSettlementDebit + totalDirectReconsileDebit;
                    var balance = totalCredit - totalDebit;

                    // Add Total Row
                    var totalRow = '<tr style="font-weight:bold; background-color:#f1f1f1;">' +
                        '<td>Total</td>' +
                        '<td>' + totalSalePos.toFixed(2) + '</td>' +
                        '<td>' + totalBankDeposit.toFixed(2) + '</td>' +
                        '<td>' + totalFromBank.toFixed(2) + '</td>' +
                        '<td>' + totalSettlementCredit.toFixed(2) + '</td>' +
                        '<td>' + totalDirectReconsileCredit.toFixed(2) + '</td>' +
                        '<td>' + totalVendorPayment.toFixed(2) + '</td>' +
                        '<td>' + totalCreditCardPayment.toFixed(2) + '</td>' +
                        '<td>' + totalSettlementDebit.toFixed(2) + '</td>' +
                        '<td>' + totalDirectReconsileDebit.toFixed(2) + '</td>' +
                        '<td>' + totalPnL.toFixed(2) + '</td>' +
                        '</tr>';

                    // Add Balance Row
                    var balanceRow = '<tr style="font-weight:bold; background-color:#d0ffd0;">' +
                        '<td colspan="11" style="text-align:right;">Total Credit: ' + totalCredit.toFixed(2) +
                        ' - Total Debit: ' + totalDebit.toFixed(2) +
                        ' = Balance: ' + balance.toFixed(2) + '</td>' +
                        '</tr>';

                    tbody.append(totalRow);
                    tbody.append(balanceRow);
                },
                error: function (err) {
                    alert("Failed to load report data.");
                    console.log(err);
                }
            });
        }

        function formatAmount(inputValue) {
            var cleanValue = inputValue.replace(/,/g, '');
            var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            return formattedValue;
        }

    </script>
</asp:Content>
