<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="GSTPayableReport.aspx.cs" Inherits="IMS.Report.GSTPayableReport" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>
    <script type="text/javascript" src="../Scripts/gstPayable.js"></script>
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
            height: 250px;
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
                <li class="active">GST Payable Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">GST Payable Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Monthly" data-off="Quaterly" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                            </div>
                        </div>

                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-4" id="divMonth">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-4" id="divQuarter">
                                        <label for="Quaterly" title="Quaterly" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Quaterly</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="quarterSelector">
                                                <option value="0">Select Quater</option>
                                                <option value="1">Q1</option>
                                                <option value="2">Q2</option>
                                                <option value="3">Q3</option>
                                                <option value="4">Q4</option>
                                            </select>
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
                                        <label style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">&nbsp;</label>

                                        <div class="col-sm-9">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive" id="div1">
                                    <table id="tblFuelCommissionMontlyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Site Name</th>

                                                <th class="thead1">Sum Of GST Paid</th>
                                                <th class="thead1">Sum Of GST Received</th>
                                                <th class="thead1">Sum Of GST Payable</th>
                                                <th class="thead1">Sum Of Amount Paid</th>
                                                <th class="thead1">Sum Of GST Balance</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalGSTPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalGSTReceived"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalGSTPayable"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalAmountPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalBalance"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>

                                    <table id="tblFuelCommissionDailyReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Quarter</th>
                                                <th class="thead1">Site Name</th>

                                                <th class="thead1">Sum Of GST Paid</th>
                                                <th class="thead1">Sum Of GST Received</th>
                                                <th class="thead1">Sum Of GST Payable</th>
                                                <th class="thead1">Sum Of Amount Paid</th>
                                                <th class="thead1">Sum Of GST Balance</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_TotalGSTPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalGSTReceived"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalGSTPayable"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalAmountPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalBalance"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>

                                <div>
                                    <div class="form-group form-check">
                                        <input type="checkbox" class="form-check-input" id="exampleCheck1" checked />
                                        <label class="form-check-label" for="exampleCheck1">Is Penality</label>
                                    </div>
                                    <div class="form-group col-md-4">
                                        <label for="Month">Month</label>
                                        <select class="form-control" id="ddlMonthPenality"></select>
                                    </div>
                                    <div class="form-group col-md-4">
                                        <label for="exampleInputPassword1">Penality Amount</label>
                                        <input type="text" class="text form-control" />
                                    </div>
                                    <div class="form-group col-md-4">
                                        <label for="exampleInputPassword1">Penality Amount Paid</label>
                                        <input type="text" class="text form-control" />
                                    </div>

                                    <div class="form-group col-md-4">
                                        <label for="exampleFormControlFile1">Upload File</label>
                                        <input type="file" class="form-control-file" id="exampleFormControlFile1" />
                                    </div>
                                    <div class="form-group col-md-4">
                                        <label for="exampleFormControlTextarea1">Remarks</label>
                                        <textarea class="form-control" id="exampleFormControlTextarea1" rows="3"></textarea>
                                    </div>
                                    <div class="form-group col-md-4">
                                        <label for="exampleFormControlTextarea1">&nbsp;</label>
                                       <button type="button" class="btn btn-primary" style="margin-top: 10%;">Submit</button>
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

        var tblFuelCommissionMontlyReportBody = $('#tblFuelCommissionMontlyReport tbody');
        var tblFuelCommissionMontlyReport = $("#tblFuelCommissionMontlyReport");
        var tblFuelCommissionDailyReportBody = $('#tblFuelCommissionDailyReport tbody');
        var tblFuelCommissionDailyReport = $("#tblFuelCommissionDailyReport");

        var ddlMonth = $('#divMonth');
        var quarterSelector = $('#divQuarter');
        var sessionSiteCode = '<%= Session["SId"] %>';

        var GlbReport = {
            TotalGSTPaid: 0,
            TotalGSTReceived: 0,
            TotalGSTPayable: 0,
            TotalAmountPaid: 0,
            TotalBalance: 0
        };
        //$(document).ready(function () {
        //    reset();
        //    showHideTables();
        //    getCurrentMonthDateRange();
        //    getSiteList();
        //    bindMonths();
        //    toggle_Report();
        //    $('#ddlMonth').change(function () {
        //        var selectedMonth = parseInt($("#ddlMonth").val(), 10);
        //        var currentYear = (new Date()).getFullYear();
        //        var firstDate = new Date(currentYear, selectedMonth - 1, 1);
        //        var lastDate = new Date(currentYear, selectedMonth, 0);
        //        var firstDateString = formatDateString(firstDate);
        //        var lastDateString = formatDateString(lastDate);
        //        $("#fm_Datepicker").val(firstDateString);
        //        $("#to_Datepicker").val(lastDateString);
        //        bindTable();
        //    });
        //    $("#quarterSelector").change(function () {
        //        var quarter = parseInt($("#quarterSelector").val());
        //        var currentDate = new Date();
        //        var currentYear = currentDate.getFullYear();
        //        var dateRange = getQuarterDateRange(quarter, currentYear);
        //        if (dateRange) {
        //            var startDate = formatDateString(dateRange.start.toLocaleDateString());
        //            var endDate = formatDateString(dateRange.end.toLocaleDateString());
        //            $("#fm_Datepicker").val(startDate);
        //            $("#to_Datepicker").val(endDate);
        //        }
        //    });
        //});
        //function formatDate(date) {
        //    var year = date.getFullYear();
        //    var month = String(date.getMonth() + 1).padStart(2, '0');
        //    var day = String(date.getDate()).padStart(2, '0');
        //    return `${year}-${month}-${day}`;
        //}
        //function bindTable() {
        //    let isChecked = $("#chkToggle").is(':checked');
        //    reset();
        //    var siteId = $("#ddlSite").val() || "";
        //    var empId = $("#ddlEmployee").val() || "";
        //    var fromDate = $("#fm_Datepicker").val();
        //    var toDate = $("#to_Datepicker").val();
        //    var dataToSend = {
        //        isMonthly: isChecked,
        //        siteCode: siteId,
        //        empId: empId,
        //        fromDate: fromDate,
        //        toDate: toDate
        //    };
        //    if (fromDate !== "" && toDate !== "") {
        //        if (isChecked) {
        //            $.ajax({
        //                type: 'POST',
        //                url: 'GSTPayableReport.aspx/GetGSTPayableReport',
        //                data: JSON.stringify(dataToSend),
        //                contentType: 'application/json; charset=utf-8',
        //                dataType: 'json',
        //                async: true,
        //                success: function (response) {
        //                    tblFuelCommissionMontlyReportBody.empty();
        //                    if (response != null && response.d != null) {
        //                        var data = response.d;
        //                        data = $.parseJSON(data);
        //                        if (data.length > 0) {
        //                            $("#div1").addClass("div1");
        //                            $.each(data, function (index, item) {
        //                                GlbReport.TotalGSTPaid = parseFloat(GlbReport.TotalGSTPaid) + parseFloat(item.TotalGSTPaid);
        //                                GlbReport.TotalGSTReceived = parseFloat(GlbReport.TotalGSTReceived) + parseFloat(item.TotalGSTReceived);
        //                                GlbReport.TotalGSTPayable = parseFloat(GlbReport.TotalGSTPayable) + parseFloat(item.TotalGSTPayable);
        //                                GlbReport.TotalAmountPaid = parseFloat(GlbReport.TotalAmountPaid) + parseFloat(item.TotalAmountPaid);
        //                                GlbReport.TotalBalance = parseFloat(GlbReport.TotalBalance) + parseFloat(item.TotalBalance);
        //                                var row = '<tr>' +
        //                                    '<td>' + (index + 1) + '</td>' +
        //                                    '<td>' + item.MonthName + '</td>' +
        //                                    '<td>' + item.SiteName + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTPayable).toFixed(2) + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalAmountPaid).toFixed(2) + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalBalance).toFixed(2) + '</td>' +
        //                                    '</tr>';
        //                                tblFuelCommissionMontlyReportBody.append(row);
        //                            });
        //                            $("#lbl_MTotalGSTPaid").text(formatAmount(GlbReport.TotalGSTPaid.toFixed(2)));
        //                            $("#lbl_MTotalGSTReceived").text(formatAmount(GlbReport.TotalGSTReceived.toFixed(2)));
        //                            $("#lbl_MTotalGSTPayable").text(formatAmount(GlbReport.TotalGSTPayable.toFixed(2)));
        //                            $("#lbl_MTotalAmountPaid").text(formatAmount(GlbReport.TotalAmountPaid.toFixed(2)));
        //                            $("#lbl_MTotalBalance").text(formatAmount(GlbReport.TotalBalance.toFixed(2)));
        //                        }
        //                        else {
        //                            reset();
        //                            $("#div1").removeClass("div1");
        //                            var row = '<tr>' +
        //                                '<td colspan="8" class="text-center"> NO RECORDS FOUND </td>' +
        //                                '</tr>';
        //                            tblFuelCommissionMontlyReportBody.append(row);
        //                        }
        //                    }
        //                },
        //                error: function (error) {
        //                    console.log('Error:', error);
        //                }
        //            });
        //        }
        //        else {
        //            $.ajax({
        //                type: 'POST',
        //                url: 'GSTPayableReport.aspx/GetGSTPayableReport',
        //                data: JSON.stringify(dataToSend),
        //                contentType: 'application/json; charset=utf-8',
        //                dataType: 'json',
        //                async: true,
        //                success: function (response) {
        //                    tblFuelCommissionDailyReportBody.empty();
        //                    if (response != null && response.d != null) {
        //                        var data = response.d;
        //                        data = $.parseJSON(data);
        //                        if (data.length > 0) {
        //                            $("#div1").addClass("div1");
        //                            $.each(data, function (index, item) {
        //                                GlbReport.TotalGSTPaid = parseFloat(GlbReport.TotalGSTPaid) + parseFloat(item.TotalGSTPaid);
        //                                GlbReport.TotalGSTReceived = parseFloat(GlbReport.TotalGSTReceived) + parseFloat(item.TotalGSTReceived);
        //                                GlbReport.TotalGSTPayable = parseFloat(GlbReport.TotalGSTPayable) + parseFloat(item.TotalGSTPayable);
        //                                GlbReport.TotalAmountPaid = parseFloat(GlbReport.TotalAmountPaid) + parseFloat(item.TotalAmountPaid);
        //                                GlbReport.TotalBalance = parseFloat(GlbReport.TotalBalance) + parseFloat(item.TotalBalance);
        //                                var row = '<tr>' +
        //                                    '<td>' + (index + 1) + '</td>' +
        //                                    '<td>' + item.MonthName + '</td>' +
        //                                    '<td>' + item.Quarter + '</td>' +
        //                                    '<td>' + item.SiteName + '</td>' +

        //                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTPayable).toFixed(2) + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalAmountPaid).toFixed(2) + '</td>' +
        //                                    '<td class="tableAmount">' + parseFloat(item.TotalBalance).toFixed(2) + '</td>' +
        //                                    '</tr>';
        //                                tblFuelCommissionDailyReportBody.append(row);
        //                            });
        //                            $("#lbl_TotalGSTPaid").text(formatAmount(GlbReport.TotalGSTPaid.toFixed(2)));
        //                            $("#lbl_TotalGSTReceived").text(formatAmount(GlbReport.TotalGSTReceived.toFixed(2)));
        //                            $("#lbl_TotalGSTPayable").text(formatAmount(GlbReport.TotalGSTPayable.toFixed(2)));
        //                            $("#lbl_TotalAmountPaid").text(formatAmount(GlbReport.TotalAmountPaid.toFixed(2)));
        //                            $("#lbl_TotalBalance").text(formatAmount(GlbReport.TotalBalance.toFixed(2)));
        //                        }
        //                        else {
        //                            reset();
        //                            $("#div1").removeClass("div1");
        //                            var row = '<tr>' +
        //                                '<td colspan="8" class="text-center"> NO RECORDS FOUND </td>' +
        //                                '</tr>';
        //                            tblFuelCommissionDailyReportBody.append(row);
        //                        }
        //                    }
        //                },
        //                error: function (error) {
        //                    console.log('Error:', error);
        //                }
        //            });
        //        }
        //    }
        //}
        //function formatAmount(inputValue) {
        //    var cleanValue = inputValue.replace(/,/g, '');
        //    var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        //    return formattedValue;
        //}
        //function bindMonths() {
        //    var monthDropdown = $('#ddlMonth');
        //    var months = [
        //        "Select Month", "January", "February", "March", "April", "May", "June",
        //        "July", "August", "September", "October", "November", "December"
        //    ];
        //    var option = "";
        //    for (var i = 0; i < months.length; i++) {
        //        option = $('<option>', {
        //            value: i,
        //            text: months[i]
        //        });
        //        monthDropdown.append(option);
        //    }
        //}
        //function reset() {
        //    $("#lbl_TotalGSTPaid").text("");
        //    $("#lbl_TotalGSTReceived").text("");
        //    $("#lbl_TotalGSTPayable").text("");
        //    $("#lbl_TotalAmountPaid").text("");
        //    $("#lbl_TotalBalance").text("");
        //    $("#lbl_MTotalGSTPaid").text("");
        //    $("#lbl_MTotalGSTReceived").text("");
        //    $("#lbl_MTotalGSTPayable").text("");
        //    $("#lbl_MTotalAmountPaid").text("");
        //    $("#lbl_MTotalBalance").text("");
        //    GlbReport = {
        //        TotalGSTPaid: 0,
        //        TotalGSTReceived: 0,
        //        TotalGSTPayable: 0,
        //        TotalAmountPaid: 0,
        //        TotalBalance: 0
        //    };
        //}
        //function getSiteList() {
        //    $.ajax({
        //        type: 'POST',
        //        url: 'CashSettlement.aspx/GetSite',
        //        data: {},
        //        contentType: 'application/json; charset=utf-8',
        //        dataType: 'json',
        //        async: true,
        //        success: function (response) {
        //            if (response != null && response.d != null) {
        //                var data = response.d;
        //                data = $.parseJSON(data);
        //                if (data.length > 0) {
        //                    populateDropdown(data);
        //                }
        //                else {
        //                }
        //            }
        //        },
        //        error: function (error) {
        //            console.log('Error:', error);
        //        }
        //    });
        //}
        //function populateDropdown(data) {
        //    const dropdown = $('#ddlSite');
        //    dropdown.empty();
        //    dropdown.append($('<option>', {
        //        value: '',
        //        text: 'Select an option'
        //    }));
        //    $.each(data, function (index, item) {
        //        dropdown.append($('<option>', {
        //            value: item.SiteId,
        //            text: item.SiteName
        //        }));
        //    });
        //}
        //function getCurrentMonthDateRange() {
        //    $.ajax({
        //        type: 'POST',
        //        url: 'CashSettlement.aspx/GetCurrentMonthDateRange',
        //        data: {},
        //        contentType: 'application/json; charset=utf-8',
        //        dataType: 'json',
        //        async: true,
        //        success: function (response) {
        //            if (response != null && response.d != null) {
        //                var data = response.d;
        //                data = $.parseJSON(data);
        //                $("#fm_Datepicker").val(data.FirstDate);
        //                $("#to_Datepicker").val(data.LastDate);
        //                if (data.FirstDate !== "" && data.LastDate != "") {
        //                    bindTable();
        //                }
        //            }
        //        },
        //        error: function (error) {
        //            console.log('Error:', error);
        //        }
        //    });
        //}
        //function getQuarterDateRange(quarter, year) {
        //    debugger;
        //    var startDate, endDate;

        //    switch (quarter) {
        //        case 1:
        //            startDate = new Date(year, 0, 1);
        //            endDate = new Date(year, 2, 31);
        //            break;
        //        case 2:
        //            startDate = new Date(year, 3, 1);
        //            endDate = new Date(year, 5, 30);
        //            break;
        //        case 3:
        //            startDate = new Date(year, 6, 1);
        //            endDate = new Date(year, 8, 30);
        //            break;
        //        case 4:
        //            startDate = new Date(year, 9, 1);
        //            endDate = new Date(year, 11, 31);
        //            break;
        //        default:
        //            return null;
        //    }

        //    return { start: startDate, end: endDate };
        //}
        //function toggle_Report() {
        //    tblFuelCommissionDailyReportBody.empty();
        //    tblFuelCommissionMontlyReportBody.empty();
        //    reset();
        //    showHideTables()
        //    if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
        //        bindTable();
        //    }
        //}
        //function showHideTables() {
        //    let isChecked = $("#chkToggle").is(':checked');
        //    if (isChecked) {
        //        quarterSelector.hide();
        //        ddlMonth.show();
        //        let currentMonth = (new Date()).getMonth()+1;
        //        var currentYear = (new Date()).getFullYear();
        //        var firstDate = new Date(currentYear, currentMonth - 1, 1);
        //        var lastDate = new Date(currentYear, currentMonth, 0);
        //        var firstDateString = formatDateString(firstDate);
        //        var lastDateString = formatDateString(lastDate);
        //        $("#fm_Datepicker").val(firstDateString);
        //        $("#to_Datepicker").val(lastDateString);
        //        tblFuelCommissionDailyReport.hide();
        //        tblFuelCommissionMontlyReport.show();
        //    } else {
        //        quarterSelector.show();
        //        ddlMonth.hide();
        //        var currentDate = new Date();
        //        var currentYear = currentDate.getFullYear();
        //        var dateRange = getQuarterDateRange(1, currentYear);
        //        if (dateRange) {
        //            var startDate = formatDateString(dateRange.start.toLocaleDateString());
        //            var endDate = formatDateString(dateRange.end.toLocaleDateString());
        //            $("#fm_Datepicker").val(startDate);
        //            $("#to_Datepicker").val(endDate);
        //        }
        //        tblFuelCommissionMontlyReport.hide();
        //        tblFuelCommissionDailyReport.show();
        //    }
        //}
        //function formatDateString(dateString) {
        //    var date = new Date(dateString);
        //    var day = String(date.getDate()).padStart(2, '0');
        //    var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
        //    var year = date.getFullYear();
        //    var formattedDate = `${day}-${monthAbbreviation}-${year}`;
        //    return formattedDate;
        //}
    </script>
</asp:Content>



