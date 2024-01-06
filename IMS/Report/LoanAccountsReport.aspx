<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="LoanAccountsReport.aspx.cs" Inherits="IMS.Report.LoanAccountsReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <script src="../Scripts/commonReport.js"></script>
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
                <li class="active">Loan Account Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Loan Account Report</h3>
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
                                        <table id="tblMonthlyReport" class="tableMonthly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1" style="text-align: center;">#</th>
                                                    <th class="thead1" style="text-align: center;">Year</th>
                                                    <th class="thead1" style="text-align: center;">Month</th>
                                                    <th class="thead1" style="text-align: center;">Site</th>
                                                    <th class="thead1" style="text-align: center;">Consultant</th>

                                                    <th class="thead1" style="text-align: center;">Charges</th>
                                                    <th class="thead1" style="text-align: center;">Final Charges</th>
                                                    <th class="thead1" style="text-align: center;">Client Discount</th>
                                                    <th class="thead1" style="text-align: center;">Payment Amount</th>

                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="5" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>
                                                    <td class="tableAmount tb_ColFoot">
                                                        <label id="M_lable1"></label>
                                                    </td>
                                                    <td class="tableAmount tb_ColFoot">
                                                        <label id="M_lable2"></label>
                                                    </td>
                                                    <td class="tableAmount tb_ColFoot">
                                                        <label id="M_lable3"></label>
                                                    </td>
                                                    <td class="tableAmount tb_ColFoot">
                                                        <label id="M_lable4"></label>
                                                    </td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                        <table id="tblDailyReport" class="tableDaily table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1" style="text-align: center;">#</th>
                                                    <th class="thead1" style="text-align: center;">Date</th>
                                                    <th class="thead1" style="text-align: center;">Site</th>
                                                    <th class="thead1" style="text-align: center;">Consultant</th>
                                                    <th class="thead1" style="text-align: center;">Payment Date</th>
                                                    <th class="thead1" style="text-align: center;">Client Name</th>
                                                    <th class="thead1" style="text-align: center;">Education</th>
                                                    <th class="thead1" style="text-align: center;">IELTS</th>
                                                    <th class="thead1" style="text-align: center;">Visa Type</th>
                                                    <th class="thead1" style="text-align: center;">Visa Scheme</th>
                                                    <th class="thead1" style="text-align: center;">Paid To</th>
                                                    <th class="thead1" style="text-align: center;">Mode Of Payment</th>
                                                    <th class="thead1" style="text-align: center;">Payment Remark</th>

                                                   
                                                    <th class="thead1" style="text-align: center;">Charges</th>
                                                    <th class="thead1" style="text-align: center;">Final Charges</th>
                                                    <th class="thead1" style="text-align: center;">Client Discount</th>
                                                    <th class="thead1" style="text-align: center;">Payment Amount</th>
                                           </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="13" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>
                                                    <td class="tableAmount tb_ColFoot">
                                                        <label id="D_lable1"></label>
                                                    </td>
                                                    <td class="tableAmount tb_ColFoot">
                                                        <label id="D_lable2"></label>
                                                    </td>
                                                    <td class="tableAmount tb_ColFoot">
                                                        <label id="D_lable3"></label>
                                                    </td>
                                                    <td class="tableAmount tb_ColFoot">
                                                        <label id="D_lable4"></label>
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
        let count = 0;
        const tblMonthlyReportBody = $('#tblMonthlyReport tbody');
        const tblMonthlyReport = $("#tblMonthlyReport");

        const tblDailyReportBody = $('#tblDailyReport tbody');
        const tblDailyReport = $("#tblDailyReport");
        var GlbReport = {
            Charges: 0,
            FinalCharges: 0,
            ClientDiscount: 0,
            PaymentAmount: 0,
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
                            name: isChecked ? `LoanAccountMonthlyReport.xlsx` : `LoanAccountDailyReport.xlsx`,
                            sheet: {
                                name: 'Loan Account Report'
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
                    customHeading = siteName + ' Loan Account Monthly Report';
                }
                else {
                    table = document.getElementsByClassName("tbl_Dailys")[0];
                    customHeading = siteName + ' Loan Account Daily Report';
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
                        url: 'LoanAccountsReport.aspx/GetLoanAccountReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            reset();
                            tblMonthlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.Charges = parseFloat(GlbReport.Charges || 0) + parseFloat(item.Charges);
                                        GlbReport.FinalCharges = parseFloat(GlbReport.FinalCharges || 0) + parseFloat(item.FinalCharges);
                                        GlbReport.ClientDiscount = parseFloat(GlbReport.ClientDiscount || 0) + parseFloat(item.ClientDiscount);
                                            GlbReport.PaymentAmount = parseFloat(GlbReport.PaymentAmount || 0) + parseFloat(item.PaymentAmount);
                                        var row = '<tr>' +
                                            '<td style="text-align: center;">' + (index + 1) + '</td>' +
                                            '<td style="text-align: center;">' + item.YearNumber + '</td>' +
                                            '<td style="text-align: center;">' + item.MonthName + '</td>' +
                                            '<td style="text-align: center;">' + item.SiteName + '</td>' +
                                            '<td style="text-align: center;">' + item.ConsultantName + '</td>' +


                                            '<td class="tableAmount">' + parseFloat(item.Charges).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.FinalCharges).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.ClientDiscount).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.PaymentAmount).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblMonthlyReportBody.append(row);
                                    });
                                    $("#M_lable1").text(GlbReport.Charges.toFixed(2));
                                    $("#M_lable2").text(GlbReport.FinalCharges.toFixed(2));
                                    $("#M_lable3").text(GlbReport.ClientDiscount.toFixed(2));
                                    $("#M_lable4").text(GlbReport.PaymentAmount.toFixed(2));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="9" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblMonthlyReportBody.append(row);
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
                        url: 'LoanAccountsReport.aspx/GetLoanAccountReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            reset();
                            tblDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.Charges = parseFloat(GlbReport.Charges || 0) + parseFloat(item.Charges);
                                        GlbReport.FinalCharges = parseFloat(GlbReport.FinalCharges || 0) + parseFloat(item.FinalCharges);
                                        GlbReport.ClientDiscount = parseFloat(GlbReport.ClientDiscount || 0) + parseFloat(item.ClientDiscount);
                                        GlbReport.PaymentAmount = parseFloat(GlbReport.PaymentAmount || 0) + parseFloat(item.PaymentAmount);
                                        var row = '<tr>' +
                                            '<td style="text-align: center;">' + (index + 1) + '</td>' +
                                            '<td style="text-align: center;">' + item.StrTransactionDate + '</td>' +
                                            '<td style="text-align: center;">' + item.SiteName + '</td>' +
                                            '<td style="text-align: center;">' + item.ConsultantName + '</td>' +
                                            '<td style="text-align: center;">' + item.StrPaymentDate + '</td>' +
                                            '<td style="text-align: center;">' + item.ClientName + '</td>' +
                                            '<td style="text-align: center;">' + item.Education + '</td>' +
                                            '<td style="text-align: center;">' + item.IELTS + '</td>' +
                                            '<td style="text-align: center;">' + item.VisaType + '</td>' +
                                            '<td style="text-align: center;">' + item.VisaScheme + '</td>' +
                                            '<td style="text-align: center;">' + item.PaidTo + '</td>' +
                                            '<td style="text-align: center;">' + item.MOP + '</td>' +
                                            '<td style="text-align: center;">' + item.PaymentRemark + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.Charges).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.FinalCharges).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.ClientDiscount).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.PaymentAmount).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblDailyReportBody.append(row);
                                    });

                                    $("#D_lable1").text(GlbReport.Charges.toFixed(2));
                                    $("#D_lable2").text(GlbReport.FinalCharges.toFixed(2));
                                    $("#D_lable3").text(GlbReport.ClientDiscount.toFixed(2));
                                    $("#D_lable4").text(GlbReport.PaymentAmount.toFixed(2));
                                    }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="17" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblDailyReportBody.append(row);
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
        function reset() {
            $("#M_lable1").text("");
            $("#M_lable2").text("");
            $("#M_lable3").text("");

            $("#D_lable1").text("");
            $("#D_lable2").text("");
            $("#D_lable3").text("");
            GlbReport = {
                usdReceive: 0,
                usdDeposit: 0,
                Balance: 0
            };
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
            tblMonthlyReportBody.empty();
            tblDailyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {

            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblDailyReport.hide();
                tblMonthlyReport.show();
            } else {
                tblMonthlyReport.hide();
                tblDailyReport.show();
            }
        }
        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'LoanAccountsReport.aspx/GetCompanyForDropdown',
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
                value: 0,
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
                url: 'LoanAccountsReport.aspx/GetSiteByCompanyNameForDropdown',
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
                    value: item.SiteId != null ? item.SiteId : item.SiteCode,
                    text: item.SiteName
                }));
            });
        }
    </script>
</asp:Content>
