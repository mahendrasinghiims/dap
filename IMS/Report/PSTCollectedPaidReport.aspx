<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="PSTCollectedPaidReport.aspx.cs" Inherits="IMS.Report.PSTCollectedPaidReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>

    <%-------------------  Export Reports-----------------%>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
    <%-------------------  Export Reports-----------------%>
    <script type="text/javascript">
        $(function () {
            $('#fm_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#to_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            initSiteSelect();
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
            overflow: auto;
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
            text-align: center;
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
        }

        #ddlSite + .select2-container {
            width: 100% !important;
        }

            #ddlSite + .select2-container .select2-selection--multiple {
                min-height: 34px;
                max-height: 72px;
                overflow-y: auto;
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
                <li class="active">PST Collected and Paid Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">PST Collected and Paid Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Month Wise" data-off="Day Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                                <div class="col-sm-8" style="float: right">
                                    <i style="font-size: 24px; float: right; color: #1d6f42" class="fa" id="btnExport">&#xf1c3;</i>
                                    <span style="width: 5px; float: right">&nbsp;</span>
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
                                            <select class="form-control" id="ddlCompany"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" multiple="multiple"></select>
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
                                        <div class="col-sm-10" style="margin-left: 17%;">
                                            <input type="button" title="Search" id="btnSearch" onclick="bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <div id="tbl_Month" class="tbl_Months">
                                        <table id="tblPSTCollectedPaidMonthly" class="tableMonthly table table-striped table-hover table-bordered table1 table-bordered1 border-1">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Year</th>
                                                    <th class="thead1">Month</th>
                                                    <th class="thead1">Site Name</th>
                                                    <th class="thead1">Sales PST Collected</th>
                                                    <th class="thead1">PDI PST Received</th>
                                                    <th class="thead1">Other PST Received</th>
                                                    <th class="thead1">Total PST Received</th>
                                                    <th class="thead1">Invoice PST Paid</th>
                                                    <th class="thead1">PDI PST Paid</th>
                                                    <th class="thead1">Other PST Paid</th>
                                                    <th class="thead1">Total PST Paid</th>
                                                    <th class="thead1">Total PST Payable</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong></td>
                                                    <td class="tableAmount"><label id="lbl_M_SalesPstCollected"></label></td>
                                                    <td class="tableAmount"><label id="lbl_M_PdiPstCollectedReceived"></label></td>
                                                    <td class="tableAmount"><label id="lbl_M_OtherPstReceived"></label></td>
                                                    <td class="tableAmount"><label id="lbl_M_TotalPstReceived"></label></td>
                                                    <td class="tableAmount"><label id="lbl_M_InvoicePstPaid"></label></td>
                                                    <td class="tableAmount"><label id="lbl_M_PdiPstPaid"></label></td>
                                                    <td class="tableAmount"><label id="lbl_M_OtherPstPaid"></label></td>
                                                    <td class="tableAmount"><label id="lbl_M_TotalPstPaid"></label></td>
                                                    <td class="tableAmount"><label id="lbl_M_TotalPstPayable"></label></td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                        <table id="tblPSTCollectedPaidDaily" class="tableDaily table table-striped table-hover table-bordered table1 table-bordered1 border-1">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">From</th>
                                                    <th class="thead1">To</th>
                                                    <th class="thead1">Site Name</th>
                                                    <th class="thead1">Sales PST Collected</th>
                                                    <th class="thead1">PDI PST Received</th>
                                                    <th class="thead1">Other PST Received</th>
                                                    <th class="thead1">Total PST Received</th>
                                                    <th class="thead1">Invoice PST Paid</th>
                                                    <th class="thead1">PDI PST Paid</th>
                                                    <th class="thead1">Other PST Paid</th>
                                                    <th class="thead1">Total PST Paid</th>
                                                    <th class="thead1">Total PST Payable</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong></td>
                                                    <td class="tableAmount"><label id="lbl_D_SalesPstCollected"></label></td>
                                                    <td class="tableAmount"><label id="lbl_D_PdiPstCollectedReceived"></label></td>
                                                    <td class="tableAmount"><label id="lbl_D_OtherPstReceived"></label></td>
                                                    <td class="tableAmount"><label id="lbl_D_TotalPstReceived"></label></td>
                                                    <td class="tableAmount"><label id="lbl_D_InvoicePstPaid"></label></td>
                                                    <td class="tableAmount"><label id="lbl_D_PdiPstPaid"></label></td>
                                                    <td class="tableAmount"><label id="lbl_D_OtherPstPaid"></label></td>
                                                    <td class="tableAmount"><label id="lbl_D_TotalPstPaid"></label></td>
                                                    <td class="tableAmount"><label id="lbl_D_TotalPstPayable"></label></td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                </div>
                                <p style="font-style: italic; color: #555; margin-top: 15px;">
                                    Note: All invoices entered as per date selection and all those invoices should be marked as PST PAID to Govt (Reconcile Status = Reconcile).
                                </p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript">
        var count = 0;
        var tblMonthlyBody = $('#tblPSTCollectedPaidMonthly tbody');
        var tblDailyBody = $('#tblPSTCollectedPaidDaily tbody');

        var GlbReport = {
            SalesPstCollected: 0,
            PdiPstCollectedReceived: 0,
            OtherPstReceived: 0,
            TotalPstReceived: 0,
            InvoicePstPaid: 0,
            PdiPstPaid: 0,
            OtherPstPaid: 0,
            TotalPstPaid: 0,
            TotalPstPayable: 0
        };

        $(document).ready(function () {
            reset();
            showHideTables();
            getCurrentMonthDateRange();
            getCompanyList();
            bindMonths();
            initSiteSelect();
            toggle_Report();

            $('#ddlCompany').change(function () { getSiteByCompany(true); });
            $('#ddlMonth').change(function () {
                var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                if (selectedMonth <= 0) return;
                var currentYear = (new Date()).getFullYear();
                var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                var lastDate = new Date(currentYear, selectedMonth, 0);
                $("#fm_Datepicker").val(formatDate(firstDate));
                $("#to_Datepicker").val(formatDate(lastDate));
                bindTable();
            });

            $("#btnExport").click(function () {
                if (!confirm("Are you sure you want to download this report?")) return false;
                var isChecked = $("#chkToggle").is(':checked');
                var table = isChecked
                    ? document.getElementsByClassName("tableMonthly")
                    : document.getElementsByClassName("tableDaily");
                if (count > 0 && table && table[0]) {
                    TableToExcel.convert(table[0], {
                        name: isChecked ? 'PSTCollectedPaidMonthlyReport.xlsx' : 'PSTCollectedPaidDailyReport.xlsx',
                        sheet: { name: 'PST Collected Paid' }
                    });
                } else {
                    alert("NO RECORDS FOUND!");
                }
            });
        });

        function initSiteSelect() {
            var $ddl = $('#ddlSite');
            if ($ddl.hasClass('select2-hidden-accessible')) {
                $ddl.select2('destroy');
            }
            $ddl.select2({
                placeholder: 'Select site(s)',
                allowClear: true,
                width: '100%',
                closeOnSelect: false
            });
        }

        function getSelectedSiteCodes() {
            var selected = $('#ddlSite').val();
            if (selected == null || selected === undefined) return '';
            var arr = $.isArray(selected) ? selected.slice() : [selected];
            arr = $.grep(arr, function (v) { return v !== null && v !== undefined && String(v).length > 0; });
            if (arr.length === 0) return '';
            arr.sort();
            return arr.join(',');
        }

        function populateSiteDropdown(sites, selectAll) {
            var $ddl = $('#ddlSite');
            if ($ddl.hasClass('select2-hidden-accessible')) {
                $ddl.select2('destroy');
            }
            $ddl.empty();
            var allValues = [];
            $.each(sites || [], function (i, item) {
                var value = item.SiteId != null ? item.SiteId : item.SiteCode;
                if (!value) return;
                allValues.push(String(value));
                $ddl.append($('<option>', { value: value, text: item.SiteName }));
            });
            initSiteSelect();
            if (selectAll && allValues.length > 0) {
                $ddl.val(allValues).trigger('change');
            } else {
                $ddl.val(null).trigger('change');
            }
        }

        function num(val) {
            var parsed = parseFloat(val);
            return isNaN(parsed) ? 0 : parsed;
        }

        function fmt(val) {
            return num(val).toFixed(2);
        }

        function formatAmount(amount) {
            return parseFloat(amount || 0).toFixed(2);
        }

        function resetTotals() {
            GlbReport.SalesPstCollected = 0;
            GlbReport.PdiPstCollectedReceived = 0;
            GlbReport.OtherPstReceived = 0;
            GlbReport.TotalPstReceived = 0;
            GlbReport.InvoicePstPaid = 0;
            GlbReport.PdiPstPaid = 0;
            GlbReport.OtherPstPaid = 0;
            GlbReport.TotalPstPaid = 0;
            GlbReport.TotalPstPayable = 0;
        }

        function reset() {
            count = 0;
            resetTotals();
            tblMonthlyBody.empty();
            tblDailyBody.empty();
            $('#lbl_M_SalesPstCollected, #lbl_M_PdiPstCollectedReceived, #lbl_M_OtherPstReceived, #lbl_M_TotalPstReceived, #lbl_M_InvoicePstPaid, #lbl_M_PdiPstPaid, #lbl_M_OtherPstPaid, #lbl_M_TotalPstPaid, #lbl_M_TotalPstPayable').text('');
            $('#lbl_D_SalesPstCollected, #lbl_D_PdiPstCollectedReceived, #lbl_D_OtherPstReceived, #lbl_D_TotalPstReceived, #lbl_D_InvoicePstPaid, #lbl_D_PdiPstPaid, #lbl_D_OtherPstPaid, #lbl_D_TotalPstPaid, #lbl_D_TotalPstPayable').text('');
        }

        function accumulate(item) {
            GlbReport.SalesPstCollected += num(item.SalesPstCollected);
            GlbReport.PdiPstCollectedReceived += num(item.PdiPstCollectedReceived);
            GlbReport.OtherPstReceived += num(item.OtherPstReceived);
            GlbReport.TotalPstReceived += num(item.TotalPstReceived);
            GlbReport.InvoicePstPaid += num(item.InvoicePstPaid);
            GlbReport.PdiPstPaid += num(item.PdiPstPaid);
            GlbReport.OtherPstPaid += num(item.OtherPstPaid);
            GlbReport.TotalPstPaid += num(item.TotalPstPaid);
            GlbReport.TotalPstPayable += num(item.TotalPstPayable);
        }

        function renderFooter(prefix) {
            $('#' + prefix + '_SalesPstCollected').text(formatAmount(GlbReport.SalesPstCollected));
            $('#' + prefix + '_PdiPstCollectedReceived').text(formatAmount(GlbReport.PdiPstCollectedReceived));
            $('#' + prefix + '_OtherPstReceived').text(formatAmount(GlbReport.OtherPstReceived));
            $('#' + prefix + '_TotalPstReceived').text(formatAmount(GlbReport.TotalPstReceived));
            $('#' + prefix + '_InvoicePstPaid').text(formatAmount(GlbReport.InvoicePstPaid));
            $('#' + prefix + '_PdiPstPaid').text(formatAmount(GlbReport.PdiPstPaid));
            $('#' + prefix + '_OtherPstPaid').text(formatAmount(GlbReport.OtherPstPaid));
            $('#' + prefix + '_TotalPstPaid').text(formatAmount(GlbReport.TotalPstPaid));
            $('#' + prefix + '_TotalPstPayable').text(formatAmount(GlbReport.TotalPstPayable));
        }

        function getSiteLabel(item) {
            if (item.IsConsolidated) {
                var companyName = $('#ddlCompany option:selected').text() || '';
                return 'Consolidated' + (companyName && companyName !== 'Select an option' ? ' - ' + companyName : '');
            }
            return item.SiteName || item.SiteCode || '';
        }

        function bindTable() {
            var companyVal = $('#ddlCompany').val();
            if (!companyVal) {
                reset();
                var msg = '<tr><td colspan="13" class="text-center">Please select a company to view the report.</td></tr>';
                if ($("#chkToggle").is(':checked')) tblMonthlyBody.append(msg); else tblDailyBody.append(msg);
                return;
            }

            var siteCode = getSelectedSiteCodes();
            if (!siteCode) {
                reset();
                var msgSite = '<tr><td colspan="13" class="text-center">Please select at least one site.</td></tr>';
                if ($("#chkToggle").is(':checked')) tblMonthlyBody.append(msgSite); else tblDailyBody.append(msgSite);
                return;
            }

            var isChecked = $("#chkToggle").is(':checked');
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            if (!fromDate || !toDate) {
                reset();
                var msgDate = '<tr><td colspan="13" class="text-center">Please select From and To dates.</td></tr>';
                if (isChecked) tblMonthlyBody.append(msgDate); else tblDailyBody.append(msgDate);
                return;
            }

            reset();
            showHideTables();

            $.ajax({
                type: 'POST',
                url: 'PSTCollectedPaidReport.aspx/GetPSTCollectedPaidReport',
                data: JSON.stringify({
                    isMonthly: !!isChecked,
                    siteCode: siteCode,
                    fromDate: fromDate,
                    toDate: toDate
                }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                cache: false,
                success: function (response) {
                    if (response == null || response.d == null) {
                        appendNoRecords(isChecked);
                        return;
                    }

                    var data = $.parseJSON(response.d);
                    if (!data || data.length === 0) {
                        appendNoRecords(isChecked);
                        return;
                    }

                    count = data.length;
                    $.each(data, function (index, item) {
                        accumulate(item);
                        if (isChecked) {
                            tblMonthlyBody.append(
                                '<tr>' +
                                '<td>' + (index + 1) + '</td>' +
                                '<td>' + (item.YearNumber || '') + '</td>' +
                                '<td>' + (item.MonthName || '') + '</td>' +
                                '<td>' + getSiteLabel(item) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.SalesPstCollected) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.PdiPstCollectedReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.OtherPstReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalPstReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.InvoicePstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.PdiPstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.OtherPstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalPstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalPstPayable) + '</td>' +
                                '</tr>'
                            );
                        } else {
                            tblDailyBody.append(
                                '<tr>' +
                                '<td>' + (index + 1) + '</td>' +
                                '<td>' + (item.StrFromDate || '') + '</td>' +
                                '<td>' + (item.StrToDate || '') + '</td>' +
                                '<td>' + getSiteLabel(item) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.SalesPstCollected) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.PdiPstCollectedReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.OtherPstReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalPstReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.InvoicePstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.PdiPstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.OtherPstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalPstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalPstPayable) + '</td>' +
                                '</tr>'
                            );
                        }
                    });

                    renderFooter(isChecked ? 'lbl_M' : 'lbl_D');
                },
                error: function (error) {
                    console.log(error);
                    appendNoRecords(isChecked);
                }
            });
        }

        function appendNoRecords(isMonthly) {
            count = 0;
            var row = '<tr><td colspan="13" class="text-center">NO RECORDS FOUND</td></tr>';
            if (isMonthly) tblMonthlyBody.append(row); else tblDailyBody.append(row);
        }

        function showHideTables() {
            var isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                $("#tbl_Month").show();
                $("#tbl_Daily").hide();
            } else {
                $("#tbl_Month").hide();
                $("#tbl_Daily").show();
            }
        }

        function toggle_Report() {
            showHideTables();
            bindTable();
        }

        function bindMonths() {
            var months = ["Select Month", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
            $('#ddlMonth').empty();
            for (var i = 0; i < months.length; i++) {
                $('#ddlMonth').append($('<option>', { value: i, text: months[i] }));
            }
            $('#ddlMonth').val((new Date()).getMonth() + 1);
        }

        function getCurrentMonthDateRange() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetCurrentMonthDateRange',
                data: '{}',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = $.parseJSON(response.d);
                        $("#fm_Datepicker").val(data.FirstDate);
                        $("#to_Datepicker").val(data.LastDate);
                    }
                }
            });
        }

        function getCompanyList() {
            $.ajax({
                type: 'POST',
                url: 'PSTCollectedPaidReport.aspx/GetCompanyForDropdown',
                data: '{}',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var dropdown = $('#ddlCompany');
                    dropdown.empty().append($('<option>', { value: '', text: 'Select an option' }));
                    if (response != null && response.d != null) {
                        $.each($.parseJSON(response.d), function (i, item) {
                            dropdown.append($('<option>', {
                                value: item.PayrollCompanyId,
                                text: item.PayrollCompanyName
                            }));
                        });
                    }
                }
            });
        }

        function getSiteByCompany(autoLoad) {
            var companyName = $('#ddlCompany').val() || '';
            if (!companyName) {
                populateSiteDropdown([], false);
                reset();
                return;
            }

            $.ajax({
                type: 'POST',
                url: 'PSTCollectedPaidReport.aspx/GetSiteByCompanyNameForDropdown',
                data: JSON.stringify({ companyName: companyName }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response != null && response.d != null) {
                        var sites = $.parseJSON(response.d);
                        populateSiteDropdown(sites, true);
                        if (autoLoad) bindTable();
                    } else {
                        populateSiteDropdown([], false);
                    }
                },
                error: function () {
                    populateSiteDropdown([], false);
                }
            });
        }

        function formatDate(date) {
            var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
            var day = ('0' + date.getDate()).slice(-2);
            return day + '-' + months[date.getMonth()] + '-' + date.getFullYear();
        }

        function printContent() {
            if (!confirm("Are you sure you want to print this report?")) return false;
            if (count <= 0) {
                alert("NO RECORDS FOUND!");
                return;
            }

            var isChecked = $("#chkToggle").is(':checked');
            var table = isChecked
                ? document.getElementsByClassName("tbl_Months")[0]
                : document.getElementsByClassName("tbl_Dailys")[0];
            var siteText = getSelectedSiteCodes() ? 'Selected Sites' : '';
            var customHeading = (isChecked ? 'PST Collected and Paid Monthly Report' : 'PST Collected and Paid Daily Report')
                + (siteText ? ' - ' + siteText : '');

            var style = "<style>";
            style += "table {width: 100%;font: 14px Calibri;}";
            style += "table, th, td {border: solid 1px #DDD; border-collapse: collapse; padding: 2px 3px; text-align: center;}";
            style += ".tableAmount {text-align: right;}";
            style += "</style>";

            var win = window.open('', '', 'height=700,width=1000');
            win.document.write(style);
            win.document.write('<h3>' + customHeading + '</h3>');
            win.document.write(table.innerHTML);
            win.document.close();
            win.document.title = customHeading;
            win.print();
            win.close();
        }
    </script>
</asp:Content>
