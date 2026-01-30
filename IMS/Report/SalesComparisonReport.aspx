<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="SalesComparisonReport.aspx.cs" Inherits="IMS.Report.SalesComparisonReport" %>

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
        .tb_DiffCol {
            background-color: #f95738;
        }

        .tb_Col {
            text-align: center;
            background-color: #F4D35E;
        }

        .tb_ColDiff {
            background-color: #f95738;
        }

        .tb_ColFoot {
            background-color: #a8dadc;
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
                <li class="active">Sales Comparison Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Sales Comparison Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Month Wise" data-off="Year Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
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
                                    <%--<div class="row mb-3 col-sm-3">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>--%>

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

                                    <div class="row mb-3 col-sm-3">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" disabled autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-3">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" disabled autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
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
                                    <table id="tblSalesComparisonReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1" style="text-align: center;">#</th>
                                                <th class="thead1" style="text-align: center;">Year</th>
                                                <th class="thead1" style="text-align: center;">Site</th>

                                                <th class="thead1" style="text-align: center;">Sum Of Current Year C-Store Sale</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year C-Store Sale</th>
                                                <th class="thead1" style="text-align: center;">C-Store Sale Difference</th>
                                                <th class="thead1" style="text-align: center;">C-Store Sale Difference(In %)</th>

                                                <th class="thead1" style="text-align: center;">Sum Of Current Year Fuel Sale</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year Fuel Sale</th>
                                                <th class="thead1" style="text-align: center;">Fuel Sale Difference</th>
                                                <th class="thead1" style="text-align: center;">Fuel Sale Difference(In %)</th>

                                                <th class="thead1" style="text-align: center;">Sum Of Current Year Fuel Volume(litre)</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year Fuel Volume(litre)</th>
                                                <th class="thead1" style="text-align: center;">Fuel Volume Difference</th>
                                                <th class="thead1" style="text-align: center;">Fuel Volume Difference(In %)</th>

                                                <th class="thead1" style="text-align: center;">Sum Of Current Year Fuel Commission</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year Fuel Commission</th>
                                                <th class="thead1" style="text-align: center;">Fuel Commission Difference</th>
                                                <th class="thead1" style="text-align: center;">Fuel Volume Difference(In %)</th>
                                            </tr>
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
        const tbltblSalesComparisonReportBody = $('#tblSalesComparisonReport tbody');
        const tblSalesComparisonReport = $("#tblSalesComparisonReport");

        const $yearDropdown = $('#yearDropdown');
        const monthDropdown = $('#ddlMonth');

        var sessionSiteCode = '<%= Session["SId"] %>';
        $(document).ready(function () {
            bindYear();
            getCurrentMonthDateRange();
            getSiteList();
            bindMonths();
            $yearDropdown.prop("disabled", true);
            $('#ddlMonth').change(function () {
                monthBind();
            });




            $('#yearDropdown').change(function () {
                var currentYear = $yearDropdown.val();
                var firstDate = new Date(currentYear, 0, 1);
                var lastDate = new Date(currentYear, 12, 0);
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
            var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
            var day = String(date.getDate()).padStart(2, '0');
            return `${day}-${monthAbbreviation}-${year}`;
        }
        function bindTable() {
            let isMonthlyReport = $("#chkToggle").is(':checked');
            var siteId = $("#ddlSite").val() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            let monthVal = 0;
            var yearVal = $yearDropdown.val() || 0;
            if (isMonthlyReport)
                monthVal = monthDropdown.val();

            var dataToSend = {
                siteCode: siteId,
                year: yearVal,
                month: monthVal,
                fromDate: fromDate,
                toDate: toDate
            };
            if (fromDate !== "" && toDate !== "") {
                $.ajax({
                    type: 'POST',
                    url: 'SalesComparisonReport.aspx/GetSalesComparisonReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        tbltblSalesComparisonReportBody.empty();
                        if (response != null && response.d != null) {
                            var data = response.d;
                            data = $.parseJSON(data);
                            if (data.length > 0) {
                                $.each(data, function (index, item) {
                                    var row = '<tr>' +
                                        '<td style="text-align: center;">' + (index + 1) + '</td>' +
                                        '<td style="text-align: center;">' + item.CurrentYear + '</td>' +
                                        '<td style="text-align: center;">' + item.SiteName + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_CStoreSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_CStoreSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_CStoreSale).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyCStoreSaleDifferenceInPercent + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_FuelSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_FuelSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_FuelSale).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyFuelSaleDifferenceInPercent + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_FuelCommission).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_FuelCommission).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_FuelCommission).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyFuelCommissionDifferenceInPercent + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_TotalFuelVolumeLiters).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_TotalFuelVolumeLiters).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_TotalFuelVolumeLiters).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyTotalFuelVolumeLitersDifferenceInPercent + '</td>' +

                                        '</tr>';
                                    tbltblSalesComparisonReportBody.append(row);
                                });

                            }
                            else {
                                var row = '<tr>' +
                                    '<td colspan="19" class="text-center"> NO RECORDS FOUND </td>' +
                                    '</tr>';
                                tbltblSalesComparisonReportBody.append(row);
                            }
                        }
                    },
                    error: function (error) {
                        console.log('Error:', error);
                    }
                });
            }
        }
        function bindMonths() {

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


        function toggle_Report() {
            debugger;
            let isMonthlyReport = $("#chkToggle").is(':checked');
            const currentYearSelect = new Date().getFullYear();
            if (!isMonthlyReport) {
                $("#ddlMonth").val(0);
                $("#ddlMonth").prop("disabled", true);
                $yearDropdown.prop("disabled", false);
            }
            else {

                $("#ddlMonth").val(0);

                $("#ddlMonth").prop("disabled", false);
                $yearDropdown.prop("disabled", true);
                $yearDropdown.val(currentYearSelect);
            }
            monthBind();
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function monthBind() {
            debugger;
            let selectedMonth = parseInt($("#ddlMonth").val(), 10);
            let currentYear = (new Date()).getFullYear();
            let firstDate = new Date(currentYear, selectedMonth - 1, 1);
            let lastDate = new Date(currentYear, selectedMonth, 0);
            let firstDateString = formatDate(firstDate);
            let lastDateString = formatDate(lastDate);
            $("#fm_Datepicker").val(firstDateString);
            $("#to_Datepicker").val(lastDateString);
            bindTable();

        }

        function bindYear() {
            const currentYearSelect = new Date().getFullYear();
            let currentYear = 2020, endYear = 2050;


            for (var year = currentYear; year <= endYear; year++) {
                $yearDropdown.append($('<option>', {
                    value: year,
                    text: year
                }));
            }
            $yearDropdown.val(currentYearSelect);
        }
    </script>
</asp:Content>
