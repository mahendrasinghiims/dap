<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="BankCashReport.aspx.cs" Inherits="IMS.Report.BankCashReport" %>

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
                <li class="active">Bank And Cash Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Bank And Cash Report</h3>
                                </div>
                                <div class="col-sm-1" style="display: none;">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Day Wise" data-off="Month Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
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
                                            <select class="form-control" id="ddlSite" ></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Site" title="Account" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Account</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlaccount"></select>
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
                                         <label for="To" title="Opening Bal" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Opening Bal</label>
                                        <div class="col-sm-10">
                                            <input type="text" class="form-control form-control-sm" id="txtOpeningBal" value="0" readonly="true"  />
                                        </div>
                                    </div>
                                      <div class="row mb-6 col-sm-4"></div>
                                    <div class="row mb-3 col-sm-4">
                                        <div class="col-sm-10">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <div class="col-sm-10">
                                            <a href="InvoiceRecReport.aspx">Invoice Recancilation Report</a>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                        <table id="tblDailyReport" class="tableDaily table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1" style="text-align: center;">#</th>
                                                    <th class="thead1" style="text-align: center;">Date</th>
                                                    <th class="thead1" style="text-align: center;">Site</th>
                                                    <th class="thead1" style="text-align: center;">Description</th>
                                                    <th class="thead1" style="text-align: center;">Inflow</th>
                                                    <th class="thead1" style="text-align: center;">G.S.T Collected </th>
                                                    <th class="thead1" style="text-align: center;">G.S.T Paid </th>
                                                    <th class="thead1" style="text-align: center;">Outflow</th>
                                                    <th class="thead1" style="text-align: center;">Balance CAD</th>
                                                    <th class="thead1" style="text-align: center;">Bank Statment Bal</th>
                                                    <th class="thead1" style="text-align: center;">Opening Bal</th>
                                                    <th class="thead1" style="text-align: center;">Running Net Amt</th>
                                                    <th class="thead1" style="text-align: center;">Diff</th>
                                                    <th class="thead1" style="text-align: center;">BankDropId</th>
                                                    <th class="thead1" style="text-align: center;">InvoiceId</th>
                                                    <th class="thead1" style="text-align: center;">SattlementNo</th>
                                                    <th class="thead1" style="text-align: center;">Sattle Amt</th>
                                                    <th class="thead1" style="text-align: center;">Diff(Inflow-Tot Settl)</th>
                                                    <th class="thead1" style="text-align: center;">DirConcile</th>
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
            usdReceive: 0,
            usdDeposit: 0,
            Balance: 0
        };
        $(document).ready(function () {
            reset();
            showHideTables();
            getCurrentMonthDateRange();
            //getSiteList();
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
                    table = document.getElementsByClassName("tableDaily");
                    if (count > 0) {
                        TableToExcel.convert(table[0], {
                            name: `BankCashDailyReport.xlsx`,
                            sheet: {
                                name: 'Bank Cash Report'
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
        $('#ddlSite').change(function () {
            bindTable();
            getSiteAccountList();
        });
        function printContent() {
            if (confirm("Are you sure you want to download this report?")) {
                let table = "";
                var customHeading = "";
                var siteName = "";
                table = document.getElementsByClassName("tbl_Dailys")[0];
                customHeading = siteName + ' BankCash Daily Report';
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
            var id = $("#ddlaccount").val();            
            var OpeningBalance = $("#txtOpeningBal").val();
            var rowcount = 0;
            var dataToSend = {
                isDaily: isChecked,
                siteCode: siteId,
                fromDate: fromDate,
                toDate: toDate,
                id: id,
                OpeningBalance: OpeningBalance
            };
            if (fromDate !== "" && toDate !== "") {
                $.ajax({
                    type: 'POST',
                    url: 'BankCashReport.aspx/GetBankCashReport',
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
                                var totalBCredit = 0, totalGstCollect = 0, totalGstPaid = 0, totalBDebit = 0;
                                var totalBalance = 0, totalPrincipalBalanceAmount = 0, totalDiff = 0,TotalOpeningBal=0,TotalRNetAmount=0;
                                var totalSettleAmt = 0, totalInflowTotSettlDiff = 0;
                                $.each(data, function (index, item) {
                                    let settlementLinks = '';
                                    let settlementNos = item.SattlementNo.split(',');
                                    settlementNos.forEach(function (no) {
                                        settlementLinks += '<a href="../EOD/TenderDetails_Park_PDI.aspx?tid=' + encodeURIComponent(no) +
                                            '&sid=' + encodeURIComponent(item.SiteId) +
                                            '&dt=' + encodeURIComponent(item.StrTransactionDate) +
                                            '" target="_blank" class="settlement-link" data-id="' + no + '">' + no + '</a><br />';
                                    });

                                    let invoiceLinks = '';
                                    let invoiceIds = item.InvoiceId.split(',');
                                    invoiceIds.forEach(function (no) {
                                        invoiceLinks += '<a href="../EOD/Invoice.aspx?VId=' + encodeURIComponent(no) +
                                            '&sid=' + encodeURIComponent(item.SiteId) +
                                            '&EODDt=' + encodeURIComponent(item.StrTransactionDate) +
                                            '" target="_blank" class="invoice-link" data-id="' + no + '">' + no + '</a><br />';
                                    });

                                    let bankDropLinks = '';
                                    let BankDropNos = item.BankDropId.split(',');
                                    BankDropNos.forEach(function (no) {
                                        bankDropLinks += '<a href="../EOD/BankDrops.aspx?vid=' + encodeURIComponent(no) +
                                            '&sid=' + encodeURIComponent(item.SiteId) +
                                            '&EODDt=' + encodeURIComponent(item.StrTransactionDate) +
                                            '" target="_blank" class="bankDrop-link" data-id="' + no + '">' + no + '</a><br />';
                                    });

                                    totalBCredit += parseFloat(item.BCredit) || 0;
                                    totalGstCollect += parseFloat(item.gstCollect) || 0;
                                    totalGstPaid += parseFloat(item.gstPaid) || 0;
                                    totalBDebit += parseFloat(item.BDebit) || 0;
                                    totalBalance += parseFloat(item.Balance) || 0;
                                    totalPrincipalBalanceAmount += parseFloat(item.PrincipalBalanceAmount) || 0;
                                    TotalOpeningBal += parseFloat(item.OpeningBalance) || 0;
                                    TotalRNetAmount += parseFloat(item.RNetAmount) || 0;
                                    totalDiff += parseFloat(item.Diff) || 0;
                                    totalSettleAmt += parseFloat(item.TotalAmt) || 0;
                                    totalInflowTotSettlDiff += parseFloat(item.SetDiff) || 0;

                                    var rowColor = (index < 2) ? 'style="background-color: #ffffcc;"' : '';
                                    var row = '<tr ' + rowColor + '>' +
                                        '<td style="text-align: center;">' + (index + 1) + '</td>' +
                                        '<td style="text-align:center">' + item.StrTransactionDate + '</td>' +
                                        '<td style="text-align: center;">' + item.SiteName + '</td>' +
                                        '<td style="text-align: center;">' + item.Description + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.BCredit).toFixed(2) + '</td>' +
                                        '<td style="text-align: center;">' + parseFloat(item.gstCollect).toFixed(2) + '</td>' +
                                        '<td style="text-align: center;">' + parseFloat(item.gstPaid).toFixed(2) + '</td>' +                                        
                                        '<td style="text-align: center;">' + parseFloat(item.BDebit).toFixed(2) + '</td>' +
                                        '<td style="text-align: center;">' + item.Balance + '</td>' +
                                        '<td style="text-align: center;">' + item.PrincipalBalanceAmount + '</td>' +
                                        '<td style="text-align: center;">' + item.OpeningBalance + '</td>' +
                                        '<td style="text-align: center;">' + item.RNetAmount + '</td>' +
                                        '<td style="text-align: center;">' + item.Diff + '</td>' +
                                        //'<td style="text-align:center"><a id="aid" href="../park/EOD/BankDrops.aspx?vid=' + item.BankDropId + '&SId=' + item.SiteId + '" target="_blank">' + item.BankDropId + '</a></td>' +
                                        '<td style="text-align:center">' + bankDropLinks + '</td>' +
                                        '<td style="text-align:center">' + invoiceLinks + '</td>' +
                                        //'<td style="text-align:center"><a href="../park/EOD/Invoice.aspx?EODDt=' + item.StrTransactionDate + '&VId=' + item.InvoiceId + '&SId=' + item.SiteId + '" target="_blank">' + item.InvoiceId + '</a></td>' +
                                        //'<td style="text-align:center"><a id="aid" href="../park/EOD/TenderDetails_Park_PDI.aspx?tid=' + item.SattlementNo + '&sid=' + item.SiteId + '&dt=' + item.StrTransactionDate + '" target="_blank">' + item.SattlementNo + '</a></td>' +
                                        //'<td style="text-align:center">' +'<a href="../park/EOD/TenderDetails_Park_PDI.aspx?tid=' + item.SattlementNo +'&sid=' + item.SiteId +'&dt=' + item.StrTransactionDate +'" target="_blank" class="settlement-link" data-id="' + item.SattlementNo + '">' +
                                        '<td style="text-align:center">' + settlementLinks + '</td>'+                                       
                                        '<td style="text-align: center;">' + (parseFloat(item.TotalAmt) || 0).toFixed(2) + '</td>' +
                                        '<td style="text-align: center;">' + (parseFloat(item.SetDiff) || 0).toFixed(2) + '</td>' +
                                        '<td style="text-align: center;">' + item.DirConcile + '</td>' +
                                        '</tr>';
                                    tblDailyReportBody.append(row);
                                });
                                var totalRow = '<tr style="font-weight:bold; background-color:#f0f0f0;">' +
                                    '<td colspan="4" style="text-align:right">TOTAL</td>' +
                                    '<td>' + totalBCredit.toFixed(2) + '</td>' +
                                    '<td>' + totalGstCollect.toFixed(2) + '</td>' +
                                    '<td>' + totalGstPaid.toFixed(2) + '</td>' +
                                    '<td>' + totalBDebit.toFixed(2) + '</td>' +
                                    '<td>' + totalBalance.toFixed(2) + '</td>' +
                                    '<td>' + totalPrincipalBalanceAmount.toFixed(2) + '</td>' +
                                    '<td>' + TotalOpeningBal.toFixed(2) + '</td>' +
                                    '<td>' + TotalRNetAmount.toFixed(2) + '</td>' +
                                    '<td>' + totalDiff.toFixed(2) + '</td>' +
                                    '<td colspan="3"></td>' + // BankDropId / InvoiceId / SattlementNo (non-numeric)
                                    '<td>' + totalSettleAmt.toFixed(2) + '</td>' + // Sattle Amt
                                    '<td>' + totalInflowTotSettlDiff.toFixed(2) + '</td>' + // Diff(Inflow-Tot Settl)
                                    '<td></td>' + // DirConcile
                                    '</tr>';

                                tblDailyReportBody.append(totalRow);
                            }
                            else {
                                count = 0;
                                reset();
                                var row = '<tr>' +
                                    '<td colspan="19" class="text-center"> NO RECORDS FOUND </td>' +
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
        function reset() {
            $("#M_lable1").text("");
            $("#M_lable2").text("");
            $("#M_lable3").text("");

            $("#D_lable1").text("");
            $("#D_lable2").text("");
            $("#D_lable3").text("");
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
                tblMonthlyReport.hide();
                tblDailyReport.show();

            } else {
                tblDailyReport.hide();
                tblMonthlyReport.show();
            }
        }
        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'BankCashReport.aspx/GetCompanyForDropdown',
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
                url: 'BankCashReport.aspx/GetSiteByCompanyNameForDropdown',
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
                            const dropdown = $('#ddlSite');
                            dropdown.empty();
                            dropdown.append($('<option>', {
                                value: '',
                                text: 'Select an option'
                            }));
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

            // If data is not null, populate the dropdown
            if (data !== null) {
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
            } else {
                // If data is null, clear the dropdown
                dropdown.append($('<option>', {
                    value: '',
                    text: 'No options available'
                }));
            }
        }
        function getSiteAccountList() {
            var dataToSend = {
                sitecode: $('#ddlSite option:selected').val() || 0
            };
            $.ajax({
                type: 'POST',
                url: 'BankCashReport.aspx/GetAccountDropdown',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            populateAccountDropdown(data);
                        }
                        else {
                            const dropdown = $('#ddlaccount');
                            dropdown.empty();
                            dropdown.append($('<option>', {
                                value: '',
                                text: 'Select an option'
                            }));
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function populateAccountDropdown(data) {
            const dropdown = $('#ddlaccount');
            dropdown.empty();

            // If data is not null, populate the dropdown
            if (data !== null) {
                dropdown.append($('<option>', {
                    value: '',
                    text: 'Select an option'
                }));

                $.each(data, function (index, item) {
                    dropdown.append($('<option>', {
                        value: item.ID != null ? item.ID : item.AccountNo,
                        text: item.AccountNo
                    }));
                });
            } else {
                // If data is null, clear the dropdown
                dropdown.append($('<option>', {
                    value: '',
                    text: 'No options available'
                }));
            }
        }
        $(document).on('click', '.settlement-link', function (e) {
            var settlementNo = $(this).data('id');  // gets the data-id value
            console.log("Clicked Settlement No:", settlementNo);

            // Optionally you can store, alert, or send it to an API
        });
        $(document).on('click', '.invoice-link', function (e) {
            var invoiceId = $(this).data('id');  // gets the data-id value
            console.log("Clicked Invoice No:", invoiceId);

            // Optionally you can store, alert, or send it to an API
        });
        $(document).on('click', '.bankDrop-link', function (e) {
            var bankDropId = $(this).data('id');  // gets the data-id value
            console.log("Clicked bankDrop No:", bankDropId);

            // Optionally you can store, alert, or send it to an API
        });
    </script>
</asp:Content>
