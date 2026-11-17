<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="PSTPayableReport.aspx.cs" Inherits="IMS.Report.PSTPayableReport" %>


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
                <li class="active">PST Payable Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">PST Payable Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Monthly" data-off="Quaterly" data-toggle="toggle" class="chkToggle" data-style="ios" />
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
                                        <label for="Company" title="Company" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Company</label>
                                        <div class="col-sm-10">
                                            <%--<select class="form-control" id="ddlSite" onchange="bindTable()"></select>--%>
                                            <select class="form-control" id="ddlCompany"></select>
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
                                            <input type="text" disabled autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>


                                    <div class="row mb-3 col-sm-4">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" disabled autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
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
                                    <div id="tbl_Month" class="tbl_Months">
                                    <table id="tblFuelCommissionMontlyReport" class="tableMonthly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Company Name</th>

                                                <th class="thead1">Total PST Paid</th>
                                                <th class="thead1">Total PST Received</th>
                                                <th class="thead1">Total PST Payable</th>
                                                <th class="thead1">Total Amount Paid</th>
                                                <th class="thead1">Total Balance</th>
                                               <%-- <th class="thead1">IsQuaterly</th>
                                                <th class="thead1">Quarter Name</th>--%>
                                                <th class="thead1">Is Penality</th>
                                                <th class="thead1">Penality Amount</th>
                                                <th class="thead1">Penality Amount Paid</th>
                                                <th class="thead1">Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalPSTPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalPSTReceived"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalPSTPayable"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalAmountPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MTotalBalance"></label>
                                                </td>
                                                 <td >
                                                    <label id="lbl_MPenality"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MPenalityAmount"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_MPenalityAmountPaid"></label>
                                                </td>
                                                <td >
                                                    <label id="lbl_MRemarks"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                         </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                    <table id="tblFuelCommissionDailyReport" class="tableDaily table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Quarter Name</th>
                                                <th class="thead1">Company Name</th>

                                                <th class="thead1">Total PST Paid</th>
                                                <th class="thead1">Total PST Received</th>
                                                <th class="thead1">Total PST Payable</th>
                                                <th class="thead1">Total Amount Paid</th>
                                                <th class="thead1">Total Balance</th>
                                                <th class="thead1">Is Penality</th>
                                                <th class="thead1">Penality Amount</th>
                                                <th class="thead1">Penality Amount Paid</th>
                                                <th class="thead1">Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_TotalPSTPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalPSTReceived"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalPSTPayable"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalAmountPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalBalance"></label>
                                                </td>
                                                <td >
                                                    <label id="lbl_Penality"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_PenalityAmount"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_PenalityAmountPaid"></label>
                                                </td>
                                                <td >
                                                    <label id="lbl_Remarks"></label>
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
        var tblFuelCommissionMontlyReportBody = $('#tblFuelCommissionMontlyReport tbody');
        var tblFuelCommissionMontlyReport = $("#tblFuelCommissionMontlyReport");
        var tblFuelCommissionDailyReportBody = $('#tblFuelCommissionDailyReport tbody');
        var tblFuelCommissionDailyReport = $("#tblFuelCommissionDailyReport");

        var ddlMonth = $('#divMonth');
        var quarterSelector = $('#divQuarter');
        var sessionSiteCode = '<%= Session["SId"] %>';

        var GlbReport = {
            TotalPSTPaid: 0,
            TotalPSTReceived: 0,
            TotalPSTPayable: 0,
            TotalAmountPaid: 0,
            TotalBalance: 0,
            PenalityAmount: 0,
            PenalityAmountPaid: 0
        };
        $(document).ready(function () {
            reset();
            showHideTables();
            getCurrentMonthDateRange();
            getCompanyList();
            bindMonths();
            toggle_Report();
            $('#ddlMonth').change(function () {
                var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                var currentYear = (new Date()).getFullYear();
                var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                var lastDate = new Date(currentYear, selectedMonth, 0);
                var firstDateString = formatDateString(firstDate);
                var lastDateString = formatDateString(lastDate);
                $("#fm_Datepicker").val(firstDateString);
                $("#to_Datepicker").val(lastDateString);
                bindTable();
            });
            $("#quarterSelector").change(function () {
                var quarter = parseInt($("#quarterSelector").val());
                var currentDate = new Date();
                var currentYear = currentDate.getFullYear();
                var dateRange = getQuarterDateRange(quarter, currentYear);
                if (dateRange) {
                    var startDate = formatDateString(dateRange.start.toLocaleDateString());
                    var endDate = formatDateString(dateRange.end.toLocaleDateString());
                    $("#fm_Datepicker").val(startDate);
                    $("#to_Datepicker").val(endDate);
                    bindTable();
                }
            });

            $("#ddlCompany").on("change", function () {
               
                let monthVal = $('#ddlMonth').val() || 0;
                let compVal = $('#ddlCompany').val() || 0;
                let qtVal = $('#quarterSelector').val() || 0;
                if (compVal > 0 && (monthVal > 0 || qtVal > 0) && $("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                    bindTable();
                }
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
                            name: isChecked ? `PSTPayableMonthlyReport.xlsx` : `PSTPayableQuaterlyReport.xlsx`,
                            sheet: {
                                name: 'PST Payable Report'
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
                    customHeading = siteName + ' PST Payable Monthly Report';
                }
                else {
                    table = document.getElementsByClassName("tbl_Dailys")[0];
                    customHeading = siteName + ' PST Payable Quaterly Report';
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
            let comp = $("#ddlCompany option:selected").text() || "";
            let paramName = "";
            if (isChecked)
                paramName = $("#ddlMonth option:selected").text() || "";
            else
                paramName = $("#quarterSelector option:selected").text() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                company: comp,
                paramName: paramName,
                isMonthly: isChecked
            };
            debugger;
            if (fromDate !== "" && toDate !== "") {
                if (isChecked) {
                    $.ajax({
                        type: 'POST',
                        url: 'PSTPayableReport.aspx/GetPSTPayableReport',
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
                                        GlbReport.TotalPSTPaid = parseFloat(GlbReport.TotalPSTPaid) + parseFloat(item.TotalPSTPaid);
                                        GlbReport.TotalPSTReceived = parseFloat(GlbReport.TotalPSTReceived) + parseFloat(item.TotalPSTReceived);
                                        GlbReport.TotalPSTPayable = parseFloat(GlbReport.TotalPSTPayable) + parseFloat(item.TotalPSTPayable);
                                        GlbReport.TotalAmountPaid = parseFloat(GlbReport.TotalAmountPaid) + parseFloat(item.TotalAmountPaid);
                                        GlbReport.TotalBalance = parseFloat(GlbReport.TotalBalance) + parseFloat(item.TotalBalance);
                                        GlbReport.PenalityAmount = parseFloat(GlbReport.PenalityAmount||0) + parseFloat(item.PenalityAmount);
                                        GlbReport.PenalityAmountPaid = parseFloat(GlbReport.PenalityAmountPaid||0) + parseFloat(item.PenalityAmountPaid);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.CompanyName + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalPSTPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalPSTReceived).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalPSTPayable).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalAmountPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalBalance).toFixed(2) + '</td>' +
                                            //'<td class="tableAmount">' + item.IsQuaterly + '</td>' +
                                            //'<td class="tableAmount">' + item.QuarterName + '</td>' +
                                            '<td class="tableAmount">' + item.IsPenality + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.PenalityAmount).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.PenalityAmountPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + item.Remarks + '</td>' +
                                            '</tr>';
                                        tblFuelCommissionMontlyReportBody.append(row);
                                    });
                                    $("#lbl_MTotalPSTPaid").text(formatAmount(GlbReport.TotalPSTPaid.toFixed(2)));
                                    $("#lbl_MTotalPSTReceived").text(formatAmount(GlbReport.TotalPSTReceived.toFixed(2)));
                                    $("#lbl_MTotalPSTPayable").text(formatAmount(GlbReport.TotalPSTPayable.toFixed(2)));
                                    $("#lbl_MTotalAmountPaid").text(formatAmount(GlbReport.TotalAmountPaid.toFixed(2)));
                                    $("#lbl_MTotalBalance").text(formatAmount(GlbReport.TotalBalance.toFixed(2)));

                                    $("#lbl_MPenalityAmount").text(formatAmount(GlbReport.PenalityAmount.toFixed(2)));
                                    $("#lbl_MPenalityAmountPaid").text(formatAmount(GlbReport.PenalityAmountPaid.toFixed(2)));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    $("#div1").removeClass("div1");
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
                        url: 'PSTPayableReport.aspx/GetPSTPayableReport',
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
                                        GlbReport.TotalPSTPaid = parseFloat(GlbReport.TotalPSTPaid) + parseFloat(item.TotalPSTPaid);
                                        GlbReport.TotalPSTReceived = parseFloat(GlbReport.TotalPSTReceived) + parseFloat(item.TotalPSTReceived);
                                        GlbReport.TotalPSTPayable = parseFloat(GlbReport.TotalPSTPayable) + parseFloat(item.TotalPSTPayable);
                                        GlbReport.TotalAmountPaid = parseFloat(GlbReport.TotalAmountPaid) + parseFloat(item.TotalAmountPaid);
                                        GlbReport.TotalBalance = parseFloat(GlbReport.TotalBalance) + parseFloat(item.TotalBalance);
                                        GlbReport.PenalityAmount = parseFloat(GlbReport.PenalityAmount || 0) + parseFloat(item.PenalityAmount);
                                        GlbReport.PenalityAmountPaid = parseFloat(GlbReport.PenalityAmountPaid || 0) + parseFloat(item.PenalityAmountPaid);
                                        
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.QuarterName + '</td>' +
                                            '<td>' + item.CompanyName + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.TotalPSTPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalPSTReceived).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalPSTPayable).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalAmountPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.TotalBalance).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + item.IsPenality + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.PenalityAmount).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.PenalityAmountPaid).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + item.Remarks + '</td>' +
                                            '</tr>';
                                        tblFuelCommissionDailyReportBody.append(row);
                                    });
                                    $("#lbl_TotalPSTPaid").text(formatAmount(GlbReport.TotalPSTPaid.toFixed(2)));
                                    $("#lbl_TotalPSTReceived").text(formatAmount(GlbReport.TotalPSTReceived.toFixed(2)));
                                    $("#lbl_TotalPSTPayable").text(formatAmount(GlbReport.TotalPSTPayable.toFixed(2)));
                                    $("#lbl_TotalAmountPaid").text(formatAmount(GlbReport.TotalAmountPaid.toFixed(2)));
                                    $("#lbl_TotalBalance").text(formatAmount(GlbReport.TotalBalance.toFixed(2)));
                                    $("#lbl_PenalityAmount").text(formatAmount(GlbReport.PenalityAmount.toFixed(2)));
                                    $("#lbl_PenalityAmountPaid").text(formatAmount(GlbReport.PenalityAmountPaid.toFixed(2)));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    $("#div1").removeClass("div1");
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
            $("#lbl_TotalPSTPaid").text("");
            $("#lbl_TotalPSTReceived").text("");
            $("#lbl_TotalPSTPayable").text("");
            $("#lbl_TotalAmountPaid").text("");
            $("#lbl_TotalBalance").text("");
            $("#lbl_MTotalPSTPaid").text("");
            $("#lbl_MTotalPSTReceived").text("");
            $("#lbl_MTotalPSTPayable").text("");
            $("#lbl_MTotalAmountPaid").text("");
            $("#lbl_MTotalBalance").text("");
            GlbReport = {
                TotalPSTPaid: 0,
                TotalPSTReceived: 0,
                TotalPSTPayable: 0,
                TotalAmountPaid: 0,
                TotalBalance: 0,
                PenalityAmount: 0,
                PenalityAmountPaid: 0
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
                            /*bindTable();*/
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function getQuarterDateRange(quarter, year) {
            debugger;
            var startDate, endDate;

            switch (quarter) {
                case 1:
                    startDate = new Date(year, 0, 1);
                    endDate = new Date(year, 2, 31);
                    break;
                case 2:
                    startDate = new Date(year, 3, 1);
                    endDate = new Date(year, 5, 30);
                    break;
                case 3:
                    startDate = new Date(year, 6, 1);
                    endDate = new Date(year, 8, 30);
                    break;
                case 4:
                    startDate = new Date(year, 9, 1);
                    endDate = new Date(year, 11, 31);
                    break;
                default:
                    return null;
            }

            return { start: startDate, end: endDate };
        }
        function toggle_Report() {
            tblFuelCommissionDailyReportBody.empty();
            tblFuelCommissionMontlyReportBody.empty();
            let monthVal = $('#ddlMonth').val() || 0;
            let compVal = $('#ddlCompany').val() || 0;
            let qtVal = $('#quarterSelector').val(0);
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }
        function showHideTables() {
            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                $('#quarterSelector').val(0);
                quarterSelector.hide();
                ddlMonth.show();
                let currentMonth = (new Date()).getMonth()+1;
                var currentYear = (new Date()).getFullYear();
                var firstDate = new Date(currentYear, currentMonth - 1, 1);
                var lastDate = new Date(currentYear, currentMonth, 0);
                var firstDateString = formatDateString(firstDate);
                var lastDateString = formatDateString(lastDate);
                $("#fm_Datepicker").val(firstDateString);
                $("#to_Datepicker").val(lastDateString);
                tblFuelCommissionDailyReport.hide();
                tblFuelCommissionMontlyReport.show();
            } else {
                $('#ddlMonth').val(0);
                quarterSelector.show();
                ddlMonth.hide();
                var currentDate = new Date();
                var currentYear = currentDate.getFullYear();
                var dateRange = getQuarterDateRange(1, currentYear);
                if (dateRange) {
                    var startDate = formatDateString(dateRange.start.toLocaleDateString());
                    var endDate = formatDateString(dateRange.end.toLocaleDateString());
                    $("#fm_Datepicker").val(startDate);
                    $("#to_Datepicker").val(endDate);
                }
                tblFuelCommissionMontlyReport.hide();
                tblFuelCommissionDailyReport.show();
            }
        }
        function formatDateString(dateString) {
            var date = new Date(dateString);
            var day = String(date.getDate()).padStart(2, '0');
            var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
            var year = date.getFullYear();
            var formattedDate = `${day}-${monthAbbreviation}-${year}`;
            return formattedDate;
        }
        function getCompanyList() {
            $.ajax({
                type: 'POST',
                url: 'CompanyReport.aspx/GetPayrollCompany',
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
    </script>
</asp:Content>



