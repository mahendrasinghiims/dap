<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="PSTCollectedPaidEntryReport.aspx.cs" Inherits="IMS.Report.PSTCollectedPaidEntryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
    <script type="text/javascript">
        $(function () {
            $('#fm_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            $('#to_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            initSiteSelect();
        });
    </script>
    <style type="text/css">
        .div1 {
            max-height: 420px;
            overflow: auto;
            margin-bottom: 20px;
        }

        .thead1 {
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

        .section-title {
            font-size: 16px;
            font-weight: 700;
            margin: 18px 0 10px;
            padding: 8px 12px;
            background: #f4f4f4;
            border-left: 4px solid #3c8dbc;
        }

        .entry-block {
            border: 1px solid #d2d6de;
            background: #fafcff;
            padding: 15px;
            margin-bottom: 20px;
        }

            .entry-block.row-selected {
                border-color: #3c8dbc;
                box-shadow: 0 0 0 2px rgba(60, 141, 188, 0.2);
            }

        .entry-meta {
            margin-bottom: 12px;
            font-size: 14px;
        }

            .entry-meta strong {
                min-width: 90px;
                display: inline-block;
            }

            .entry-meta span {
                margin-right: 18px;
            }

        .pst-table {
            width: 100%;
            margin-bottom: 10px;
        }

            .pst-table th, .pst-table td {
                border: 2px solid #000 !important;
                padding: 8px;
            }

            .pst-table thead th {
                background-color: #3c8dbc;
                color: #fff;
                text-align: center;
            }

            .pst-table .amount {
                text-align: right;
            }

        .pst-summary-row {
            margin-top: 10px;
            font-size: 15px;
            font-weight: 700;
        }

        #ddlSite + .select2-container {
            width: 100% !important;
        }

            #ddlSite + .select2-container .select2-selection--multiple {
                min-height: 34px;
                max-height: 72px;
                overflow-y: auto;
            }

        .entry-row {
            cursor: pointer;
        }

            .entry-row.row-selected {
                background: #d9edf7 !important;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1><a href="Dashboard.aspx">Welcome To Retail ERP</a></h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">PST Collected and Paid Entry Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-8">
                                    <h3 class="box-title" style="padding: 4%;">PST Collected and Paid Entry Report</h3>
                                </div>
                                <div class="col-sm-4" style="float: right">
                                    <i style="font-size: 24px; float: right; color: #1d6f42" class="fa" id="btnExport" title="Export">&#xf1c3;</i>
                                    <span style="width: 5px; float: right">&nbsp;</span>
                                    <i style="font-size: 24px; float: right; color: red" class="fa" id="print" onclick="printContent()" title="Print">&#xf1c1;</i>
                                </div>
                            </div>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-4">
                                        <label class="col-sm-2 col-form-label col-form-label-sm" style="padding: 5px">Company</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCompany"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label class="col-sm-2 col-form-label col-form-label-sm" style="padding: 5px">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" multiple="multiple"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label class="col-sm-2 col-form-label col-form-label-sm" style="padding: 5px">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label class="col-sm-2 col-form-label col-form-label-sm" style="padding: 5px">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label class="col-sm-2 col-form-label col-form-label-sm" style="padding: 5px">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <div class="col-sm-10" style="margin-left: 17%;">
                                            <input type="button" id="btnSearch" onclick="bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>

                                <div class="section-title">Saved PST Entries</div>
                                <div class="div1 table-responsive" id="divEntries">
                                    <table id="tblSavedEntries" class="tableEntries table table-striped table-hover table-bordered table1 table-bordered1 border-1">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Company</th>
                                                <th class="thead1">Site(s)</th>
                                                <th class="thead1">From</th>
                                                <th class="thead1">To</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Total Sales</th>
                                                <th class="thead1">Sales PST</th>
                                                <th class="thead1">PDI PST Rec.</th>
                                                <th class="thead1">Other PST Rec.</th>
                                                <th class="thead1">Total PST Received</th>
                                                <th class="thead1">Total Invoice Amount</th>
                                                <th class="thead1">Invoice PST Paid</th>
                                                <th class="thead1">PDI PST Paid</th>
                                                <th class="thead1">Other PST Paid</th>
                                                <th class="thead1">Inv. Adj</th>
                                                <th class="thead1">PDI Adj</th>
                                                <th class="thead1">Other Adj</th>
                                                <th class="thead1">Total Adj</th>
                                                <th class="thead1">Total PST Paid</th>
                                                <th class="thead1">PST Paid Date</th>
                                                <th class="thead1">Total PST Payable</th>
                                                <th class="thead1">Invoices</th>
                                            </tr>
                                        </thead>
                                        <tbody></tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="6"><strong>Total:</strong></td>
                                                <td class="tableAmount"><label id="lbl_TotalSales"></label></td>
                                                <td class="tableAmount"><label id="lbl_SalesPstCollected"></label></td>
                                                <td class="tableAmount"><label id="lbl_PdiPstCollectedReceived"></label></td>
                                                <td class="tableAmount"><label id="lbl_OtherPstReceived"></label></td>
                                                <td class="tableAmount"><label id="lbl_TotalPstReceived"></label></td>
                                                <td class="tableAmount"><label id="lbl_TotalInvoiceAmount"></label></td>
                                                <td class="tableAmount"><label id="lbl_InvoicePstPaid"></label></td>
                                                <td class="tableAmount"><label id="lbl_PdiPstPaid"></label></td>
                                                <td class="tableAmount"><label id="lbl_OtherPstPaid"></label></td>
                                                <td class="tableAmount"><label id="lbl_InvoicePstAdjusted"></label></td>
                                                <td class="tableAmount"><label id="lbl_PdiPstAdjusted"></label></td>
                                                <td class="tableAmount"><label id="lbl_OtherPstAdjusted"></label></td>
                                                <td class="tableAmount"><label id="lbl_Adjustment"></label></td>
                                                <td class="tableAmount"><label id="lbl_TotalPstPaid"></label></td>
                                                <td></td>
                                                <td class="tableAmount"><label id="lbl_TotalPstPayable"></label></td>
                                                <td class="tableAmount"><label id="lbl_InvoiceCount"></label></td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>

                                <div class="section-title">Entry Detail (same layout as PST Collected and Paid Entry)</div>
                                <div id="divEntryDetails"></div>

                                <div class="section-title">Saved Invoices (PST Paid)</div>
                                <div class="div1 table-responsive" id="divInvoices">
                                    <table id="tblSavedInvoices" class="tableInvoices table table-striped table-hover table-bordered table1 table-bordered1 border-1">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Entry ID</th>
                                                <th class="thead1">Company</th>
                                                <th class="thead1">Site</th>
                                                <th class="thead1">Invoice No</th>
                                                <th class="thead1">Invoice Date</th>
                                                <th class="thead1">Invoice PST</th>
                                                <th class="thead1">Paid PST</th>
                                                <th class="thead1">Period From</th>
                                                <th class="thead1">Period To</th>
                                            </tr>
                                        </thead>
                                        <tbody></tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="6"><strong>Total:</strong></td>
                                                <td class="tableAmount"><label id="lbl_SumInvoicePST"></label></td>
                                                <td class="tableAmount"><label id="lbl_SumPaidPST"></label></td>
                                                <td colspan="2"></td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>

                                <p style="font-style: italic; color: #555;">
                                    Note: This report shows data saved from PST Collected and Paid Entry.
                                    Click an entry row to highlight its detail block and filter invoices for that entry.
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
        var selectedEntryId = 0;
        var cachedEntries = [];
        var cachedInvoices = [];
        var tblEntriesBody = $('#tblSavedEntries tbody');
        var tblInvoicesBody = $('#tblSavedInvoices tbody');

        $(document).ready(function () {
            reset();
            getCurrentMonthDateRange();
            getCompanyList();
            bindMonths();
            initSiteSelect();

            $('#ddlCompany').change(function () { getSiteByCompany(true); });
            $('#ddlMonth').change(function () {
                var selectedMonth = parseInt($('#ddlMonth').val(), 10);
                if (selectedMonth <= 0) return;
                var currentYear = (new Date()).getFullYear();
                var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                var lastDate = new Date(currentYear, selectedMonth, 0);
                $('#fm_Datepicker').val(formatDate(firstDate));
                $('#to_Datepicker').val(formatDate(lastDate));
                bindTable();
            });

            $('#btnExport').click(function () {
                if (!confirm('Are you sure you want to download this report?')) return false;
                if (count <= 0) {
                    alert('NO RECORDS FOUND!');
                    return;
                }
                var table = document.getElementsByClassName('tableEntries');
                if (table && table[0]) {
                    TableToExcel.convert(table[0], {
                        name: 'PSTCollectedPaidEntryReport.xlsx',
                        sheet: { name: 'Saved PST Entries' }
                    });
                }
            });
        });

        function num(val) {
            var parsed = parseFloat(val);
            return isNaN(parsed) ? 0 : parsed;
        }

        function fmt(val) {
            return num(val).toFixed(2);
        }

        function reset() {
            count = 0;
            selectedEntryId = 0;
            cachedEntries = [];
            cachedInvoices = [];
            tblEntriesBody.empty();
            tblInvoicesBody.empty();
            $('#divEntryDetails').empty();
            $('#lbl_TotalSales, #lbl_SalesPstCollected, #lbl_PdiPstCollectedReceived, #lbl_OtherPstReceived, #lbl_TotalPstReceived').text('');
            $('#lbl_TotalInvoiceAmount, #lbl_InvoicePstPaid, #lbl_PdiPstPaid, #lbl_OtherPstPaid').text('');
            $('#lbl_InvoicePstAdjusted, #lbl_PdiPstAdjusted, #lbl_OtherPstAdjusted, #lbl_Adjustment').text('');
            $('#lbl_TotalPstPaid, #lbl_TotalPstPayable, #lbl_InvoiceCount').text('');
            $('#lbl_SumInvoicePST, #lbl_SumPaidPST').text('');
        }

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

        function getSelectedCompanyName() {
            var text = $('#ddlCompany option:selected').text() || '';
            return (!text || text === 'Select an option') ? '' : text;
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

        function basePaid(finalPaid, adj) {
            return num(finalPaid) - num(adj);
        }

        function buildEntryDetailHtml(item, index) {
            var invAdj = num(item.InvoicePstAdjusted);
            var pdiAdj = num(item.PdiPstAdjusted);
            var otherAdj = num(item.OtherPstAdjusted);
            var totalAdj = num(item.Adjustment);
            if (totalAdj === 0) totalAdj = invAdj + pdiAdj + otherAdj;

            var invBase = basePaid(item.InvoicePstPaid, invAdj);
            var pdiBase = basePaid(item.PdiPstPaid, pdiAdj);
            var otherBase = basePaid(item.OtherPstPaid, otherAdj);

            return '' +
                '<div class="entry-block" id="entryDetail_' + item.ID + '" data-id="' + item.ID + '">' +
                '<div class="entry-meta">' +
                '<span><strong>#' + (index + 1) + '</strong></span>' +
                '<span><strong>Company:</strong> ' + (item.CompanyName || '') + '</span>' +
                '<span><strong>Site(s):</strong> ' + (item.SiteCode || '') + '</span>' +
                '<span><strong>Period:</strong> ' + (item.StrFromDate || '') + ' to ' + (item.StrToDate || '') + '</span>' +
                '<span><strong>Month:</strong> ' + (item.MonthName || '') + '</span>' +
                '<span><strong>Invoices:</strong> ' + num(item.InvoiceCount) + '</span>' +
                '</div>' +
                '<div class="row">' +
                '<div class="col-md-6">' +
                '<table class="pst-table">' +
                '<thead><tr><th style="width:40px">#</th><th>PST RECEIVED</th><th>PST Received</th></tr></thead>' +
                '<tbody>' +
                '<tr><td>1</td><td>Total Sales</td><td class="amount">' + fmt(item.TotalSales) + '</td></tr>' +
                '<tr><td>2</td><td>Sales (Total) PST Collected</td><td class="amount">' + fmt(item.SalesPstCollected) + '</td></tr>' +
                '<tr><td>3</td><td>PDI Calculations - Total PST Collected and received</td><td class="amount">' + fmt(item.PdiPstCollectedReceived) + '</td></tr>' +
                '<tr><td>4</td><td>Other Pst received</td><td class="amount">' + fmt(item.OtherPstReceived) + '</td></tr>' +
                '<tr><td></td><td><strong>Total PST Received (2+3+4)</strong></td><td class="amount"><strong>' + fmt(item.TotalPstReceived) + '</strong></td></tr>' +
                '</tbody></table>' +
                '</div>' +
                '<div class="col-md-6">' +
                '<table class="pst-table">' +
                '<thead><tr><th style="width:40px">#</th><th>PST PAID</th><th>Adjustment</th><th>PST Paid</th></tr></thead>' +
                '<tbody>' +
                '<tr><td>1</td><td>Total Invoice Amount</td><td class="amount"></td><td class="amount">' + fmt(item.TotalInvoiceAmount) + '</td></tr>' +
                '<tr><td>2</td><td>Invoices (Total) PST PAID</td><td class="amount">' + fmt(invAdj) + '</td><td class="amount">' + fmt(item.InvoicePstPaid) + '</td></tr>' +
                '<tr><td>3</td><td>PDI Calculations - Total PST PAID</td><td class="amount">' + fmt(pdiAdj) + '</td><td class="amount">' + fmt(item.PdiPstPaid) + '</td></tr>' +
                '<tr><td>4</td><td>Other Pst Paid</td><td class="amount">' + fmt(otherAdj) + '</td><td class="amount">' + fmt(item.OtherPstPaid) + '</td></tr>' +
                '<tr><td></td><td><strong>Total Pst Paid (2+3+4)</strong></td><td class="amount"><strong>' + fmt(totalAdj) + '</strong></td><td class="amount"><strong>' + fmt(item.TotalPstPaid) + '</strong></td></tr>' +
                '</tbody></table>' +
                '<div class="pst-summary-row">' +
                '<div>Total PST Payable: ' + fmt(item.TotalPstPayable) + ' <small>(Received - Paid)</small></div>' +
                '<div>Total PST Paid: ' + fmt(item.NetPstPayable || item.TotalPstPaid) + '</div>' +
                '<div>PST Paid Date: ' + (item.StrPstPaidDate || '') + '</div>' +
                '<div style="font-weight:normal;font-size:12px;color:#666;margin-top:4px;">Base paid before adj — Invoice: ' + fmt(invBase) + ', PDI: ' + fmt(pdiBase) + ', Other: ' + fmt(otherBase) + '</div>' +
                '</div>' +
                '</div>' +
                '</div>' +
                '</div>';
        }

        function renderEntryDetails(entries) {
            var $wrap = $('#divEntryDetails');
            $wrap.empty();
            if (!entries || entries.length === 0) {
                $wrap.append('<div class="text-center" style="padding:12px;">NO RECORDS FOUND</div>');
                return;
            }
            $.each(entries, function (index, item) {
                $wrap.append(buildEntryDetailHtml(item, index));
            });
        }

        function bindTable() {
            var companyName = getSelectedCompanyName();
            if (!companyName) {
                reset();
                tblEntriesBody.append('<tr><td colspan="23" class="text-center">Please select a company.</td></tr>');
                $('#divEntryDetails').html('<div class="text-center" style="padding:12px;">Please select a company.</div>');
                return;
            }

            var fromDate = $('#fm_Datepicker').val();
            var toDate = $('#to_Datepicker').val();
            if (!fromDate || !toDate) {
                reset();
                tblEntriesBody.append('<tr><td colspan="23" class="text-center">Please select From and To dates.</td></tr>');
                return;
            }

            reset();

            $.ajax({
                type: 'POST',
                url: 'PSTCollectedPaidEntryReport.aspx/GetPSTCollectedPaidSavedReport',
                data: JSON.stringify({
                    companyName: companyName,
                    siteCode: getSelectedSiteCodes(),
                    fromDate: fromDate,
                    toDate: toDate
                }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                cache: false,
                success: function (response) {
                    if (!response || !response.d) {
                        tblEntriesBody.append('<tr><td colspan="23" class="text-center">NO RECORDS FOUND</td></tr>');
                        tblInvoicesBody.append('<tr><td colspan="10" class="text-center">NO RECORDS FOUND</td></tr>');
                        renderEntryDetails([]);
                        return;
                    }

                    var data = $.parseJSON(response.d);
                    cachedEntries = data.Entries || [];
                    cachedInvoices = data.Invoices || [];
                    count = cachedEntries.length;

                    if (cachedEntries.length === 0) {
                        tblEntriesBody.append('<tr><td colspan="23" class="text-center">NO RECORDS FOUND</td></tr>');
                        renderEntryDetails([]);
                    } else {
                        var totals = {
                            TotalSales: 0, SalesPstCollected: 0, PdiPstCollectedReceived: 0, OtherPstReceived: 0, TotalPstReceived: 0,
                            TotalInvoiceAmount: 0, InvoicePstPaid: 0, PdiPstPaid: 0, OtherPstPaid: 0,
                            InvoicePstAdjusted: 0, PdiPstAdjusted: 0, OtherPstAdjusted: 0, Adjustment: 0,
                            TotalPstPaid: 0, TotalPstPayable: 0, InvoiceCount: 0
                        };

                        $.each(cachedEntries, function (index, item) {
                            totals.TotalSales += num(item.TotalSales);
                            totals.SalesPstCollected += num(item.SalesPstCollected);
                            totals.PdiPstCollectedReceived += num(item.PdiPstCollectedReceived);
                            totals.OtherPstReceived += num(item.OtherPstReceived);
                            totals.TotalPstReceived += num(item.TotalPstReceived);
                            totals.TotalInvoiceAmount += num(item.TotalInvoiceAmount);
                            totals.InvoicePstPaid += num(item.InvoicePstPaid);
                            totals.PdiPstPaid += num(item.PdiPstPaid);
                            totals.OtherPstPaid += num(item.OtherPstPaid);
                            totals.InvoicePstAdjusted += num(item.InvoicePstAdjusted);
                            totals.PdiPstAdjusted += num(item.PdiPstAdjusted);
                            totals.OtherPstAdjusted += num(item.OtherPstAdjusted);
                            totals.Adjustment += num(item.Adjustment);
                            totals.TotalPstPaid += num(item.NetPstPayable || item.TotalPstPaid);
                            totals.TotalPstPayable += num(item.TotalPstPayable);
                            totals.InvoiceCount += num(item.InvoiceCount);

                            tblEntriesBody.append(
                                '<tr class="entry-row" data-id="' + item.ID + '">' +
                                '<td>' + (index + 1) + '</td>' +
                                '<td>' + (item.CompanyName || '') + '</td>' +
                                '<td>' + (item.SiteCode || '') + '</td>' +
                                '<td>' + (item.StrFromDate || '') + '</td>' +
                                '<td>' + (item.StrToDate || '') + '</td>' +
                                '<td>' + (item.MonthName || '') + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalSales) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.SalesPstCollected) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.PdiPstCollectedReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.OtherPstReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalPstReceived) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalInvoiceAmount) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.InvoicePstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.PdiPstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.OtherPstPaid) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.InvoicePstAdjusted) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.PdiPstAdjusted) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.OtherPstAdjusted) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.Adjustment) + '</td>' +
                                '<td class="tableAmount">' + fmt(item.NetPstPayable || item.TotalPstPaid) + '</td>' +
                                '<td>' + (item.StrPstPaidDate || '') + '</td>' +
                                '<td class="tableAmount">' + fmt(item.TotalPstPayable) + '</td>' +
                                '<td class="tableAmount">' + num(item.InvoiceCount) + '</td>' +
                                '</tr>'
                            );
                        });

                        $('#lbl_TotalSales').text(fmt(totals.TotalSales));
                        $('#lbl_SalesPstCollected').text(fmt(totals.SalesPstCollected));
                        $('#lbl_PdiPstCollectedReceived').text(fmt(totals.PdiPstCollectedReceived));
                        $('#lbl_OtherPstReceived').text(fmt(totals.OtherPstReceived));
                        $('#lbl_TotalPstReceived').text(fmt(totals.TotalPstReceived));
                        $('#lbl_TotalInvoiceAmount').text(fmt(totals.TotalInvoiceAmount));
                        $('#lbl_InvoicePstPaid').text(fmt(totals.InvoicePstPaid));
                        $('#lbl_PdiPstPaid').text(fmt(totals.PdiPstPaid));
                        $('#lbl_OtherPstPaid').text(fmt(totals.OtherPstPaid));
                        $('#lbl_InvoicePstAdjusted').text(fmt(totals.InvoicePstAdjusted));
                        $('#lbl_PdiPstAdjusted').text(fmt(totals.PdiPstAdjusted));
                        $('#lbl_OtherPstAdjusted').text(fmt(totals.OtherPstAdjusted));
                        $('#lbl_Adjustment').text(fmt(totals.Adjustment));
                        $('#lbl_TotalPstPaid').text(fmt(totals.TotalPstPaid));
                        $('#lbl_TotalPstPayable').text(fmt(totals.TotalPstPayable));
                        $('#lbl_InvoiceCount').text(totals.InvoiceCount);

                        renderEntryDetails(cachedEntries);
                    }

                    renderInvoices(cachedInvoices);

                    $('.entry-row').off('click').on('click', function () {
                        var id = num($(this).data('id'));
                        if (selectedEntryId === id) {
                            selectedEntryId = 0;
                            $('.entry-row, .entry-block').removeClass('row-selected');
                            renderInvoices(cachedInvoices);
                            return;
                        }
                        selectedEntryId = id;
                        $('.entry-row, .entry-block').removeClass('row-selected');
                        $(this).addClass('row-selected');
                        $('#entryDetail_' + id).addClass('row-selected');
                        var el = document.getElementById('entryDetail_' + id);
                        if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
                        var filtered = $.grep(cachedInvoices, function (inv) {
                            return num(inv.PSTCollectedPaidID) === id;
                        });
                        renderInvoices(filtered);
                    });
                },
                error: function (error) {
                    console.log(error);
                    tblEntriesBody.append('<tr><td colspan="23" class="text-center">Unable to load report.</td></tr>');
                    renderEntryDetails([]);
                }
            });
        }

        function renderInvoices(invoices) {
            tblInvoicesBody.empty();
            var list = invoices || [];
            if (list.length === 0) {
                tblInvoicesBody.append('<tr><td colspan="10" class="text-center">NO RECORDS FOUND</td></tr>');
                $('#lbl_SumInvoicePST, #lbl_SumPaidPST').text('');
                return;
            }

            var sumPst = 0, sumPaid = 0;
            $.each(list, function (index, item) {
                sumPst += num(item.InvoicePSTAmount);
                sumPaid += num(item.PaidPSTAmount);
                tblInvoicesBody.append(
                    '<tr>' +
                    '<td>' + (index + 1) + '</td>' +
                    '<td>' + (item.PSTCollectedPaidID || '') + '</td>' +
                    '<td>' + (item.CompanyName || '') + '</td>' +
                    '<td>' + (item.SiteName || item.SiteId || '') + '</td>' +
                    '<td>' + (item.InvoiceNo || '') + '</td>' +
                    '<td>' + (item.StrInvoiceDate || '') + '</td>' +
                    '<td class="tableAmount">' + fmt(item.InvoicePSTAmount) + '</td>' +
                    '<td class="tableAmount">' + fmt(item.PaidPSTAmount) + '</td>' +
                    '<td>' + (item.StrFromDate || '') + '</td>' +
                    '<td>' + (item.StrToDate || '') + '</td>' +
                    '</tr>'
                );
            });
            $('#lbl_SumInvoicePST').text(fmt(sumPst));
            $('#lbl_SumPaidPST').text(fmt(sumPaid));
        }

        function bindMonths() {
            var months = ['Select Month', 'January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
            $('#ddlMonth').empty();
            for (var i = 0; i < months.length; i++) {
                $('#ddlMonth').append($('<option>', { value: i, text: months[i] }));
            }
            $('#ddlMonth').val((new Date()).getMonth() + 1);
        }

        function getCurrentMonthDateRange() {
            $.ajax({
                type: 'POST',
                url: 'PSTCollectedPaidEntryReport.aspx/GetCurrentMonthDateRange',
                data: '{}',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response && response.d) {
                        var data = $.parseJSON(response.d);
                        $('#fm_Datepicker').val(data.FirstDate);
                        $('#to_Datepicker').val(data.LastDate);
                    }
                }
            });
        }

        function getCompanyList() {
            $.ajax({
                type: 'POST',
                url: 'PSTCollectedPaidEntryReport.aspx/GetCompanyForDropdown',
                data: '{}',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var dropdown = $('#ddlCompany');
                    dropdown.empty().append($('<option>', { value: '', text: 'Select an option' }));
                    if (response && response.d) {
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
            var companyVal = $('#ddlCompany').val() || '';
            if (!companyVal) {
                populateSiteDropdown([], false);
                reset();
                return;
            }

            $.ajax({
                type: 'POST',
                url: 'PSTCollectedPaidEntryReport.aspx/GetSiteByCompanyNameForDropdown',
                data: JSON.stringify({ companyName: companyVal }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var sites = response && response.d ? $.parseJSON(response.d) : [];
                    populateSiteDropdown(sites, true);
                    if (autoLoad) bindTable();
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
            if (!confirm('Are you sure you want to print this report?')) return false;
            if (count <= 0) {
                alert('NO RECORDS FOUND!');
                return;
            }
            var style = '<style>table{width:100%;font:12px Calibri;border-collapse:collapse;} td,th{border:1px solid #000;padding:4px;} .tableAmount,.amount{text-align:right;} .section-title{font-weight:700;margin:10px 0;} .entry-block{page-break-inside:avoid;margin-bottom:16px;border:1px solid #ccc;padding:8px;}</style>';
            var win = window.open('', '', 'height=700,width=1100');
            win.document.write(style);
            win.document.write('<h3>PST Collected and Paid Entry Report</h3>');
            win.document.write(document.getElementById('divEntries').innerHTML);
            win.document.write(document.getElementById('divEntryDetails').innerHTML);
            win.document.write(document.getElementById('divInvoices').innerHTML);
            win.document.close();
            win.document.title = 'PST Collected and Paid Entry Report';
            win.print();
            win.close();
        }
    </script>
</asp:Content>
