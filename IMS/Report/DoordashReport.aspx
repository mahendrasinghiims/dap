<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="DoordashReport.aspx.cs" Inherits="IMS.Report.DoordashReport" %>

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

        .tb_Col {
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
                <li class="active">Doordash Sale Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Doordash Sale Report</h3>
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
                                    <table id="tblDoordashMonthlyReport" class="tableMonthly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1" style="text-align: center;">#</th>
                                                <th class="thead1" style="text-align: center;">Year</th>
                                                <th class="thead1" style="text-align: center;">Month</th>

                                                <th class="thead1" style="text-align: center;width:200px">Site</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Doordash Sale</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Bottle Deposit</th>
                                                <th class="thead1" style="text-align: center;">Total</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Total Refund</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Difference</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="4" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MDoordashSalefromReconcillation"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MDoordashSaleFromPortal"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot report-diff">
                                                    <label id="lbl_MDoordashSaleDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MDoordashSettlement"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot report-diff">
                                                    <label id="lbl_MDiffSettlement"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                   </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                        <table id="tblDoordashDailyReport" class="tableDaily table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1" style="text-align: center;">#</th>
                                                <th class="thead1" style="text-align: center;">Date</th>

                                                <th class="thead1" style="text-align: center;width:200px">Site</th>
                                                <th class="thead1" style="text-align: center;">Doordash Sale</th>
                                                <th class="thead1" style="text-align: center;">Bottle Deposit</th>
                                                <th class="thead1" style="text-align: center;">Total</th>
                                                <th class="thead1" style="text-align: center;">Total Refund</th>
                                                <th class="thead1" style="text-align: center;">Difference</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_DoordashSalefromReconcillation"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_DoordashSaleFromPortal"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot report-diff">
                                                    <label id="lbl_DoordashSaleDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_DoordashSettlement"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot report-diff">
                                                    <label id="lbl_DiffSettlement"></label>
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

        const tblDoordashMonthlyReportBody = $('#tblDoordashMonthlyReport tbody');
        const tblDoordashMonthlyReport = $("#tblDoordashMonthlyReport");
                 
        const tblDoordashDailyReportBody = $('#tblDoordashDailyReport tbody');
        const tblDoordashDailyReport = $("#tblDoordashDailyReport");
        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {
            DoordashSalefromReconcillation: 0,
            DoordashSaleFromPortal: 0,
            DoordashSaleDiff: 0,
            DoordashSettlement: 0,
            DiffSettlement: 0,

            SumOfDoordashSalefromReconcillation: 0,
            SumOfDoordashSaleFromPortal: 0,
            SumOfDoordashSaleDiff: 0,
            SumOfDoordashSettlement: 0,
            SumOfDiffSettlement:0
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
                            name: isChecked ? `DoordashMonthlyReport.xlsx` : `DoordashDailyReport.xlsx`,
                            sheet: {
                                name: 'Doordash Report'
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
                    customHeading = siteName + ' Doordash Monthly Report';
                }
                else {
                    table = document.getElementsByClassName("tbl_Dailys")[0];
                    customHeading = siteName + ' Doordash Daily Report';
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
            var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
            var day = String(date.getDate()).padStart(2, '0');
            return `${day}-${monthAbbreviation}-${year}`;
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
                        url: 'DoordashReport.aspx/GetDoordashSaleReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblDoordashMonthlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.SumOfDoordashSalefromReconcillation = parseFloat(GlbReport.SumOfDoordashSalefromReconcillation || 0) + parseFloat(item.SumOfDoordashSalefromReconcillation);
                                        GlbReport.SumOfDoordashSaleFromPortal = parseFloat(GlbReport.SumOfDoordashSaleFromPortal || 0) + parseFloat(item.SumOfDoordashSaleFromPortal);
                                        GlbReport.SumOfDoordashSaleDiff = parseFloat(GlbReport.SumOfDoordashSaleDiff || 0) + parseFloat(item.SumOfDoordashSaleDiff);
                                        GlbReport.SumOfDoordashSettlement = parseFloat(GlbReport.SumOfDoordashSettlement || 0) + parseFloat(item.SumOfDoordashSettlement);
                                        GlbReport.SumOfDiffSettlement = parseFloat(GlbReport.SumOfDiffSettlement || 0) + parseFloat(item.SumOfDiffSettlement);
                                        var row = '<tr>' +
                                            '<td style="text-align: center;">' + (index + 1) + '</td>' + 
                                            '<td style="text-align: center;">' + item.YearNumber + '</td>' +
                                            '<td style="text-align: center;">' + item.MonthName + '</td>' +
                                            '<td style="text-align: center;">' + item.SiteName + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfDoordashSalefromReconcillation).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfDoordashSaleFromPortal).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff">' + parseFloat(item.SumOfDoordashSaleDiff).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.SumOfDoordashSettlement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff">' + parseFloat(item.SumOfDiffSettlement).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblDoordashMonthlyReportBody.append(row);
                                    });
                                    $("#lbl_MDoordashSalefromReconcillation").text(GlbReport.SumOfDoordashSalefromReconcillation.toFixed(2));
                                    $("#lbl_MDoordashSaleFromPortal").text(GlbReport.SumOfDoordashSaleFromPortal.toFixed(2));
                                    $("#lbl_MDoordashSaleDiff").text(GlbReport.SumOfDoordashSaleDiff.toFixed(2));
                                    $("#lbl_MDoordashSettlement").text(GlbReport.SumOfDoordashSettlement.toFixed(2));
                                    $("#lbl_MDiffSettlement").text(GlbReport.SumOfDiffSettlement.toFixed(2));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="9" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblDoordashMonthlyReportBody.append(row);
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
                        url: 'DoordashReport.aspx/GetDoordashSaleReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblDoordashDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.DoordashSalefromReconcillation = parseFloat(GlbReport.DoordashSalefromReconcillation || 0) + parseFloat(item.DoordashSalefromReconcillation);
                                        GlbReport.DoordashSaleFromPortal = parseFloat(GlbReport.DoordashSaleFromPortal || 0) + parseFloat(item.DoordashSaleFromPortal);
                                        GlbReport.DoordashSaleDiff = parseFloat(GlbReport.DoordashSaleDiff || 0) + parseFloat(item.DoordashSaleDiff);
                                        GlbReport.DoordashSettlement = parseFloat(GlbReport.DoordashSettlement || 0) + parseFloat(item.DoordashSettlement);
                                        GlbReport.DiffSettlement = parseFloat(GlbReport.DiffSettlement || 0) + parseFloat(item.DiffSettlement);
                                        var row = '<tr>' +
                                            '<td style="text-align: center;">' + (index + 1) + '</td>' +
                                            '<td style="text-align: center;"><a id="aid" href="../EOD/DoordashSale.aspx?dt=' + item.StrDate + '&sid=' + item.SiteCode + '" target="_blank">' + item.StrDate + '</a></td>' +

                                            '<td style="text-align: center;">' + item.SiteName + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.DoordashSalefromReconcillation).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.DoordashSaleFromPortal).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff">' + parseFloat(item.DoordashSaleDiff).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.DoordashSettlement).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff">' + parseFloat(item.DiffSettlement).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblDoordashDailyReportBody.append(row);
                                    });

                                    $("#lbl_DoordashSalefromReconcillation").text(GlbReport.DoordashSalefromReconcillation.toFixed(2));
                                    $("#lbl_DoordashSaleFromPortal").text(GlbReport.DoordashSaleFromPortal.toFixed(2));
                                    $("#lbl_DoordashSaleDiff").text(GlbReport.DoordashSaleDiff.toFixed(2));
                                    $("#lbl_DoordashSettlement").text(GlbReport.DoordashSettlement.toFixed(2));
                                    $("#lbl_DiffSettlement").text(GlbReport.DiffSettlement.toFixed(2));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="8" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblDoordashDailyReportBody.append(row);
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

            $("#lbl_DoordashSalefromReconcillation").text("");
            $("#lbl_DoordashSaleFromPortal").text("");
            $("#lbl_DoordashSaleDiff").text("");
            $("#lbl_DoordashSettlement").text("");
            $("#lbl_DiffSettlement").text("");

            $("#lbl_MDoordashSalefromReconcillation").text("");
            $("#lbl_MDoordashSaleFromPortal").text("");
            $("#lbl_MDoordashSaleDiff").text("");
            $("#lbl_MDoordashSettlement").text("");
            $("#lbl_MDiffSettlement").text("");
            GlbReport = {
                DoordashSalefromReconcillation: 0,
                DoordashSaleFromPortal: 0,
                DoordashSaleDiff: 0,
                DoordashSettlement: 0,
                DiffSettlement: 0,

                SumOfDoordashSalefromReconcillation: 0,
                SumOfDoordashSaleFromPortal: 0,
                SumOfDoordashSaleDiff: 0,
                SumOfDoordashSettlement: 0,
                SumOfDiffSettlement: 0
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
            tblDoordashMonthlyReportBody.empty();
            tblDoordashDailyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {

            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblDoordashDailyReport.hide();
                tblDoordashMonthlyReport.show();
            } else {
                tblDoordashMonthlyReport.hide();
                tblDoordashDailyReport.show();
            }
        }

        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'DoordashReport.aspx/GetCompanyForDropdown',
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
                url: 'DoordashReport.aspx/GetSiteByCompanyNameForDropdown',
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
