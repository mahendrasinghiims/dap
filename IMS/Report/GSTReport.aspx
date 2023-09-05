<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="GSTReport.aspx.cs" Inherits="IMS.Report.GSTReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>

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
                            </div>
                        </div>

                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-3">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-3">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>


                                    <div class="row mb-3 col-sm-3">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>


                                    <div class="row mb-3 col-sm-3">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-1">
                                        <div class="col-sm-10">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <table id="tblFuelCommissionMontlyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Sum Of Sales Exculding GST</th>
                                                <th class="thead1">Sum Of Car Wash Sale</th>
                                                <th class="thead1">Sum Of Fuel Commission</th>
                                                <th class="thead1">Sum Of GST Received On Sale</th>
                                                <th class="thead1">Sum Of GST Received On F.C.</th>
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
                                                <td colspan="2"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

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

                                    <table id="tblFuelCommissionDailyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Date</th>
                                                <th class="thead1">Total Sales Exculding GST</th>
                                                <th class="thead1">Total Car Wash Sale</th>
                                                <th class="thead1">Total Fuel Commission</th>
                                                <th class="thead1">Total GST Received On Sale</th>
                                                <th class="thead1">Total GST Received On F.C.</th>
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
                                                <td colspan="2"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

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
        </section>
    </div>
    <div class="modal fade" id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="exampleModalLongTitle">Info</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <p class="blockquote">No record found! Please check with other dates.</p>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">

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
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td class="tableAmount TotalVolume PaymentBy">' + parseFloat(item.SumOfTotalSaleExcludeGST).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmmployeeName">' + parseFloat(item.SumOfTotalCarWashSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfTotalFuelCommission).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfTotalGSTReceivedOnSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfTotalGSTReceivedOnFuelCommission).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfTotalGSTPaidOnInvoice).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfTotalGSTPaidOnRent).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
                                            '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.TotalGSTBalance).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblFuelCommissionMontlyReportBody.append(row);
                                    });
                                    $("#lbl_SumOfTotalSaleExcludeGST").text(GlbReport.SumOfTotalSaleExcludeGST.toFixed(2));
                                    $("#lbl_SumOfTotalCarWashSale").text(GlbReport.SumOfTotalCarWashSale.toFixed(2));
                                    $("#lbl_SumOfTotalFuelCommission").text(GlbReport.SumOfTotalFuelCommission.toFixed(2));
                                    $("#lbl_SumOfTotalGSTReceivedOnSale").text(GlbReport.SumOfTotalGSTReceivedOnSale.toFixed(2));
                                    $("#lbl_SumOfTotalGSTReceivedOnFuelCommission").text(GlbReport.SumOfTotalGSTReceivedOnFuelCommission.toFixed(2));
                                    $("#lbl_SumOfTotalGSTPaidOnInvoice").text(GlbReport.SumOfTotalGSTPaidOnInvoice.toFixed(2));
                                    $("#lbl_SumOfTotalGSTPaidOnRent").text(GlbReport.SumOfTotalGSTPaidOnRent.toFixed(2));
                                    $("#lbl_TotalGSTPaid").text(GlbReport.TotalGSTPaid.toFixed(2));
                                    $("#lbl_TotalGSTReceived").text(GlbReport.TotalGSTReceived.toFixed(2));
                                    $("#lbl_TotalGSTBalance").text(GlbReport.TotalGSTBalance.toFixed(2));

                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="12" class="text-center"> NO RECORDS FOUND </td>' +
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
                                    $.each(data, function (index, item) {
                                        GlbReport.TotalFuelVolume = parseFloat(GlbReport.TotalFuelVolume) + parseFloat(item.TotalFuelVolume);
                                        GlbReport.TotalFuelSale = parseFloat(GlbReport.TotalFuelSale) + parseFloat(item.TotalFuelSale);
                                        GlbReport.TotalFuelCommission = parseFloat(GlbReport.TotalFuelCommission) + parseFloat(item.TotalFuelCommission);
                                        GlbReport.GstReceivedOnFuelCommission = parseFloat(GlbReport.GstReceivedOnFuelCommission) + parseFloat(item.GstReceivedOnFuelCommission);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.StrTransactionDate + '</td>' +
                                            '<td class="tableAmount">' + item.TotalFuelVolume.toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalFuelSale).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalFuelCommission).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.GstReceivedOnFuelCommission).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblFuelCommissionDailyReportBody.append(row);
                                    });
                                    $("#lbl_TotalFuelVolumeSum").text(GlbReport.TotalFuelVolume.toFixed(2));
                                    $("#lbl_TotalFuelSaleSum").text(GlbReport.TotalFuelSale.toFixed(2));
                                    $("#lbl_TotalFuelCommissionSum").text(GlbReport.TotalFuelCommission.toFixed(2));
                                    $("#lbl_GSTReceivedOnFCSum").text(GlbReport.GstReceivedOnFuelCommission.toFixed(2));

                                }
                                else {
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="12" class="text-center"> NO RECORDS FOUND </td>' +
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
            $("#lbl_CashPaidToEmployee").text("");

            $("#lbl_SumOfTotalFuelVolume").text("");
            $("#lbl_SumOfTotalFuelSale").text("");
            $("#lbl_SumOfTotalFuelCommission").text("");
            $("#lbl_SumOfGSTReceivedOnFC").text("");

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

    </script>
</asp:Content>


