<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SitePnLReport.aspx.cs" Inherits="IMS.Report.SitePnLReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%------------------- Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
        rel="stylesheet">
    <script type="text/javascript"
        src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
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

        /* SitePnLReport: highlight any negative numeric values in red */
        .neg-value,
        .neg-value * {
            color: red !important;
            font-weight: 700;
        }

        /* Keep balance row green by default; turn light red if balance is negative */
        .pnl-balance-row {
            font-weight: bold;
            background-color: #d0ffd0;
        }

        .pnl-balance-row.neg-value {
            background-color: #ffe5e5 !important;
        }

        .pnl-filter-row { margin-bottom: 12px; }
        .pnl-filter-row .pnl-filter-label {
            display: block;
            font-weight: 600;
            margin-bottom: 4px;
            line-height: 1.4;
        }
        .pnl-filter-row .form-control { height: 34px; }
        /* Native multi-select stays hidden; Select2 is the only Site control. */
        #ddlSite.select2-hidden-accessible {
            display: none !important;
        }
        #ddlSite + .select2-container { width: 100% !important; display: block; }
        #ddlSite + .select2-container ~ .select2-container { display: none !important; }
        #ddlSite + .select2-container .select2-selection--multiple {
            min-height: 34px;
            height: auto;
        }
        #ddlSite + .select2-container .select2-selection__choice {
            margin-top: 4px;
            margin-bottom: 2px;
        }
        /* AdminLTE draws a border on the inline search, which looks like a second dropdown. */
        #ddlSite + .select2-container .select2-search--inline .select2-search__field {
            border: none !important;
            outline: none !important;
            box-shadow: none !important;
            background: transparent !important;
            height: 22px;
            margin-top: 4px;
        }
        .pnl-filter-actions { padding-top: 22px; }
        .pnl-section-title {
            font-size: 18px;
            font-weight: 700;
            margin: 10px 0 15px;
            padding: 8px 12px;
            background: #f4f4f4;
            border-left: 4px solid #3c8dbc;
        }
        .pnl-section.pnl-consolidated {
            border-bottom: 2px solid #3c8dbc;
            background: #fafcff;
            padding: 15px 10px 20px;
            margin-bottom: 25px;
        }
        .pnl-section { margin-bottom: 30px; }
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

                                <div class="row pnl-filter-row">
                                    <div class="col-sm-3">
                                        <label class="pnl-filter-label" for="ddlCompany">Company</label>
                                        <select class="form-control" id="ddlCompany"></select>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="pnl-filter-label" for="ddlSite">Site</label>
                                        <select class="form-control" id="ddlSite" multiple="multiple"></select>
                                    </div>
                                    <div class="col-sm-2">
                                        <label class="pnl-filter-label" for="fm_Datepicker">From Date</label>
                                        <input type="text" autocomplete="off" class="form-control" id="fm_Datepicker" />
                                    </div>
                                    <div class="col-sm-2">
                                        <label class="pnl-filter-label" for="to_Datepicker">To Date</label>
                                        <input type="text" autocomplete="off" class="form-control" id="to_Datepicker" />
                                    </div>
                                    <div class="col-sm-2 pnl-filter-actions">
                                        <input type="button" title="Search" id="btnSearch"
                                            onclick="loadPnLReport(); return false;" class="btn btn-primary" value="Search" />
                                    </div>
                                </div>
                                <br />
                                <div class="table-responsive tbl_Timesheet" id="reportContainer"></div>

                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript">
        var count = 0;

        $(document).ready(function () {
            setDefaultDateRange();
            clearReport('Select company and sites, then click Search.');
            initSiteSelect();
            getCompanyList();
            $('#ddlCompany').change(function () { getSiteByCompany(true); });

            $("#btnExport").click(function () {
                if (!confirm("Are you sure you want to download this report?")) return false;
                var table = document.getElementById("pnlExportTable");
                if (count > 0 && table) {
                    TableToExcel.convert(table, {
                        name: 'SitePnLReport.xlsx',
                        sheet: { name: 'Site PnL Report' }
                    });
                } else {
                    alert("NO RECORDS FOUND!");
                }
            });
        });

        function clearReport(message) {
            count = 0;
            $('#reportContainer').html('<p class="text-center">' + (message || 'NO RECORDS FOUND') + '</p>');
        }

        function initSiteSelect() {
            var $ddl = $('#ddlSite');
            $ddl.siblings('.select2-container').remove();
            $ddl.next('.select2-container').remove();
            if ($ddl.hasClass('select2-hidden-accessible')) {
                try { $ddl.select2('destroy'); } catch (e) { }
            }
            $ddl.siblings('.select2-container').remove();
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

        function getCompanyList() {
            $.ajax({
                type: 'POST',
                url: 'SitePnLReport.aspx/GetCompanyForDropdown',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var dropdown = $('#ddlCompany');
                    dropdown.empty().append($('<option>', { value: '', text: 'All' }));
                    if (response != null && response.d != null) {
                        $.each($.parseJSON(response.d), function (i, item) {
                            dropdown.append($('<option>', { value: item.PayrollCompanyId, text: item.PayrollCompanyName }));
                        });
                    }
                    dropdown.val('');
                    getSiteByCompany(false);
                },
                error: function () {
                    $('#ddlCompany').empty().append($('<option>', { value: '', text: 'All' }));
                    getSiteByCompany(false);
                }
            });
        }

        function getSiteByCompany(autoLoad) {
            var companyName = $('#ddlCompany').val() || '';

            $.ajax({
                type: 'POST',
                url: 'SitePnLReport.aspx/GetSiteByCompanyNameForDropdown',
                data: JSON.stringify({ companyName: companyName }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response != null && response.d != null) {
                        var sites = $.parseJSON(response.d);
                        if (!sites || sites.length === 0) {
                            populateSiteDropdown([], false);
                            clearReport(companyName === '' ? 'No sites found.' : 'No sites found for the selected company.');
                            return;
                        }
                        populateSiteDropdown(sites, true);
                        if (autoLoad) {
                            loadPnLReport();
                        }
                    } else {
                        populateSiteDropdown([], false);
                        clearReport(companyName === '' ? 'No sites found.' : 'No sites found for the selected company.');
                    }
                },
                error: function () {
                    populateSiteDropdown([], false);
                    clearReport('Unable to load sites.');
                }
            });
        }

        function sectionTitle(section) {
            var fromList = $('#ddlSite option[value="' + (section.SiteCode || '') + '"]').text();
            return fromList || section.SiteName || section.SiteCode || '';
        }

        function amount(val) {
            var n = parseFloat(val);
            return isNaN(n) ? 0 : n;
        }

        function buildPnLTable(rows) {
            var totalSalePos = 0, totalBankDeposit = 0, totalFromBank = 0, totalToBank = 0;
            var totalSettlementCredit = 0, totalDirectReconsileCredit = 0;
            var totalVendorPayment = 0, totalCreditCardPayment = 0;
            var totalSettlementDebit = 0, totalDirectReconsileDebit = 0, totalPnL = 0;
            var body = '';

            $.each(rows || [], function (i, item) {
                body += '<tr>' +
                    '<td>' + esc(item.SiteLabel || item.SiteName || '') + '</td>' +
                    '<td>' + (item.MonthName || '') + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.SalePos + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.BankDeposit + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.FromBank + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.SettlementCredit + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.DirectReconsileCredit + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.VendorPayment + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.CreditCardPayment + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.SettlementDebit + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.DirectReconsileDebit + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.ToBank + '</td>' +
                    '<td class="tableAmount pnl-num">' + item.PnL + '</td>' +
                    '</tr>';

                totalSalePos += amount(item.SalePos);
                totalBankDeposit += amount(item.BankDeposit);
                totalFromBank += amount(item.FromBank);
                totalSettlementCredit += amount(item.SettlementCredit);
                totalDirectReconsileCredit += amount(item.DirectReconsileCredit);
                totalVendorPayment += amount(item.VendorPayment);
                totalCreditCardPayment += amount(item.CreditCardPayment);
                totalSettlementDebit += amount(item.SettlementDebit);
                totalDirectReconsileDebit += amount(item.DirectReconsileDebit);
                totalToBank += amount(item.ToBank);
                totalPnL += amount(item.PnL);
            });

            var totalCredit = totalBankDeposit + totalFromBank + totalSettlementCredit + totalDirectReconsileCredit;
            var totalDebit = totalVendorPayment + totalCreditCardPayment + totalSettlementDebit + totalDirectReconsileDebit + totalToBank;
            var balance = totalCredit - totalDebit;
            var balanceRowClass = balance < 0 ? 'pnl-balance-row neg-value' : 'pnl-balance-row';

            body += '<tr style="font-weight:bold; background-color:#f1f1f1;">' +
                '<td>Total</td>' +
                '<td></td>' +
                '<td class="tableAmount pnl-num">' + totalSalePos.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalBankDeposit.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalFromBank.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalSettlementCredit.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalDirectReconsileCredit.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalVendorPayment.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalCreditCardPayment.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalSettlementDebit.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalDirectReconsileDebit.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalToBank.toFixed(2) + '</td>' +
                '<td class="tableAmount pnl-num">' + totalPnL.toFixed(2) + '</td>' +
                '</tr>';
            body += '<tr class="' + balanceRowClass + '">' +
                '<td colspan="13" style="text-align:right;">Total Credit: ' + totalCredit.toFixed(2) +
                ' - Total Debit: ' + totalDebit.toFixed(2) +
                ' = Balance: ' + balance.toFixed(2) + '</td>' +
                '</tr>';

            var table = '<table border="1" class="pnlReportTable table table-striped table-hover table-bordered table1 table-bordered1 border-1">' +
                '<thead>' +
                '<tr><td></td><td></td><td></td><td colspan="4">Credit</td><td colspan="6">Debit</td></tr>' +
                '<tr>' +
                '<th>Site</th><th>Month</th><th>POS Sale</th><th>Bank Drop</th><th>Account transfers (From Bank)</th>' +
                '<th>Settlement (Credit )</th><th>Direct Reconcile (Credit)</th><th>Vendor Payments</th>' +
                '<th>Credit card payments</th><th>Settlement (Debit)</th><th>Direct Reconcile (Debit) </th>' +
                '<th>Account transfers (To Bank)</th><th>PnL</th>' +
                '</tr></thead><tbody>' + body + '</tbody></table>';

            return { html: table, rowCount: (rows || []).length };
        }

        function loadPnLReport() {
            var siteCode = getSelectedSiteCodes();
            if (!siteCode) {
                clearReport('Please select at least one site.');
                return;
            }

            var fromDate = $.trim($('#fm_Datepicker').val() || '');
            var toDate = $.trim($('#to_Datepicker').val() || '');
            if (!fromDate || !toDate) {
                clearReport('Please select From Date and To Date.');
                return;
            }

            var fromDt = parseReportDate(fromDate);
            var toDt = parseReportDate(toDate);
            if (!fromDt || !toDt) {
                clearReport('Please enter dates as dd-MMM-yyyy.');
                return;
            }
            if (fromDt > toDt) {
                clearReport('From Date cannot be after To Date.');
                return;
            }

            $.ajax({
                type: 'POST',
                url: 'SitePnLReport.aspx/GetPnlReport',
                data: JSON.stringify({ siteCode: siteCode, fromDate: fromDate, toDate: toDate }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                cache: false,
                success: function (data) {
                    var sections = [];
                    if (data != null && data.d != null) {
                        sections = JSON.parse(data.d) || [];
                    }

                    var siteRows = [];
                    $.each(sections, function (index, section) {
                        if (section.IsConsolidated) return;
                        var siteName = sectionTitle(section);
                        $.each(section.Rows || [], function (i, item) {
                            item.SiteLabel = siteName;
                            siteRows.push(item);
                        });
                    });

                    if (siteRows.length === 0) {
                        clearReport('NO RECORDS FOUND');
                        return;
                    }

                    var built = buildPnLTable(siteRows);
                    count = built.rowCount;
                    var exportHtml = '<table id="pnlExportTable" style="display:none;"><tbody>';
                    exportHtml += '<tr><td>Site</td><td>Month</td><td>POS Sale</td><td>Bank Drop</td><td>Account transfers (From Bank)</td>' +
                        '<td>Settlement (Credit)</td><td>Direct Reconcile (Credit)</td><td>Vendor Payments</td>' +
                        '<td>Credit card payments</td><td>Settlement (Debit)</td><td>Direct Reconcile (Debit)</td>' +
                        '<td>Account transfers (To Bank)</td><td>PnL</td></tr>';
                    $.each(siteRows, function (i, item) {
                        exportHtml += '<tr><td>' + esc(item.SiteLabel || '') + '</td><td>' + (item.MonthName || '') + '</td><td>' + item.SalePos + '</td><td>' + item.BankDeposit + '</td><td>' + item.FromBank + '</td>' +
                            '<td>' + item.SettlementCredit + '</td><td>' + item.DirectReconsileCredit + '</td><td>' + item.VendorPayment + '</td>' +
                            '<td>' + item.CreditCardPayment + '</td><td>' + item.SettlementDebit + '</td><td>' + item.DirectReconsileDebit + '</td>' +
                            '<td>' + item.ToBank + '</td><td>' + item.PnL + '</td></tr>';
                    });
                    exportHtml += '</tbody></table>';
                    var html = built.html;

                    if (count === 0) {
                        clearReport('NO RECORDS FOUND');
                        return;
                    }

                    $('#reportContainer').html(html + exportHtml);
                    applySitePnLNegativeColors($('#reportContainer')[0]);
                },
                error: function (err) {
                    count = 0;
                    console.log(err);
                    clearReport('Unable to load report. Please try again.');
                }
            });
        }

        function printContent() {
            if (!confirm("Are you sure you want to print this report?")) return false;
            if (count <= 0) { alert("NO RECORDS FOUND!"); return; }
            var companyName = $('#ddlCompany option:selected').text() || 'All';
            var fromDate = $('#fm_Datepicker').val() || '';
            var toDate = $('#to_Datepicker').val() || '';
            var customHeading = (companyName || 'All') + ' - Site P&L Report';
            if (fromDate && toDate) customHeading += ' (' + fromDate + ' to ' + toDate + ')';
            var style = "<style>table{width:100%;font:12px Calibri;border-collapse:collapse;} td,th{border:1px solid #000;padding:6px;} .tableAmount{text-align:right;}</style>";
            var win = window.open('', '', 'height=700,width=1000');
            win.document.write(style + document.getElementById('reportContainer').innerHTML);
            win.document.close();
            win.document.title = customHeading;
            win.print();
            win.close();
        }

        function setDefaultDateRange() {
            var now = new Date();
            var first = new Date(now.getFullYear(), now.getMonth(), 1);
            var last = new Date(now.getFullYear(), now.getMonth() + 1, 0);
            $('#fm_Datepicker').val(formatDate(first));
            $('#to_Datepicker').val(formatDate(last));
        }

        function formatDate(date) {
            var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
            var day = ('0' + date.getDate()).slice(-2);
            return day + '-' + months[date.getMonth()] + '-' + date.getFullYear();
        }

        function parseReportDate(value) {
            var parts = (value || '').split('-');
            if (parts.length !== 3) return null;
            var months = { Jan: 0, Feb: 1, Mar: 2, Apr: 3, May: 4, Jun: 5, Jul: 6, Aug: 7, Sep: 8, Oct: 9, Nov: 10, Dec: 11 };
            var day = parseInt(parts[0], 10);
            var month = months[parts[1]];
            var year = parseInt(parts[2], 10);
            if (isNaN(day) || month === undefined || isNaN(year)) return null;
            var parsed = new Date(year, month, day);
            if (parsed.getFullYear() !== year || parsed.getMonth() !== month || parsed.getDate() !== day) return null;
            return parsed;
        }

        function esc(text) {
            return $('<div>').text(text || '').html();
        }

        function applySitePnLNegativeColors(root) {
            try {
                var $root = root ? $(root) : $(document);
                var eps = 0.0005;
                $root.find('td.pnl-num').each(function () {
                    var $cell = $(this);
                    var t = ($cell.text() || '').toString().replace(/,/g, '').trim();
                    if (t === '') {
                        $cell.removeClass('neg-value');
                        return;
                    }
                    var v = parseFloat(t);
                    if (!isNaN(v) && v < -eps) $cell.addClass('neg-value');
                    else $cell.removeClass('neg-value');
                });
            } catch (e) { /* ignore */ }
        }

        function formatAmount(inputValue) {
            var cleanValue = inputValue.replace(/,/g, '');
            var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            return formattedValue;
        }

    </script>
</asp:Content>
