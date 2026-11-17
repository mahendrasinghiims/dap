<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="PSTCollectedPaidReport.aspx.cs" Inherits="IMS.Report.PSTCollectedPaidReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
    <script type="text/javascript">
        $(function () {
            $('#fm_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            $('#to_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            initSiteSelect();
        });
    </script>
    <style type="text/css">
        .toggle.ios, .toggle-on.ios, .toggle-off.ios { border-radius: 20px; }
        .toggle.ios .toggle-handle { border-radius: 20px; }
        .gst-header { margin-bottom: 15px; font-size: 14px; }
        .gst-header span { display: inline-block; min-width: 120px; font-weight: 600; }
        .gst-table { width: 100%; margin-bottom: 25px; }
        .gst-table th, .gst-table td { border: 2px solid #000 !important; padding: 8px; }
        .gst-table thead th { background-color: #3c8dbc; color: #fff; text-align: center; }
        .gst-table .amount { text-align: right; }
        .gst-summary { font-size: 16px; font-weight: 700; margin: 20px 0; }
        .gst-note { font-style: italic; margin-top: 15px; color: #555; }
        .report-block { margin-bottom: 35px; border-bottom: 1px dashed #ccc; padding-bottom: 20px; }
        .gst-filter-row { margin-bottom: 12px; }
        .gst-filter-row .gst-filter-label {
            display: block;
            font-weight: 600;
            margin-bottom: 4px;
            padding-top: 0;
            line-height: 1.4;
        }
        .gst-filter-row .form-control { height: 34px; }
        #ddlSite + .select2-container { width: 100% !important; }
        #ddlSite + .select2-container .select2-selection--multiple {
            min-height: 34px;
            max-height: 72px;
            overflow-y: auto;
        }
        #ddlSite + .select2-container .select2-selection__choice {
            margin-top: 4px;
            margin-bottom: 2px;
        }
        .gst-filter-actions { padding-top: 22px; }
        .gst-section-title {
            font-size: 18px;
            font-weight: 700;
            margin: 10px 0 15px;
            padding: 8px 12px;
            background: #f4f4f4;
            border-left: 4px solid #3c8dbc;
        }
        .report-block.gst-consolidated {
            border-bottom: 2px solid #3c8dbc;
            background: #fafcff;
            padding: 15px 10px 20px;
            margin-bottom: 25px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1><a href="Dashboard.aspx">Welcome To Retail ERP</a></h1>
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
                                <div class="col-sm-4">
                                    <h3 class="box-title">PST Collected and Paid Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="bindTable()" type="checkbox" data-on="Month Wise" data-off="Day Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                                <div class="col-sm-7" style="float: right">
                                    <i style="font-size: 24px; float: right; color: #1d6f42" class="fa" id="btnExport">&#xf1c3;</i>
                                    <span style="width: 5px; float: right">&nbsp;</span>
                                    <i style="font-size: 24px; float: right; color: red" class="fa" id="print" onclick="printContent()">&#xf1c1;</i>
                                </div>
                            </div>
                        </div>
                        <div class="box-body">
                            <div class="row gst-filter-row">
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="ddlCompany">Company</label>
                                    <select class="form-control" id="ddlCompany"></select>
                                </div>
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="ddlSite">Site</label>
                                    <select class="form-control" id="ddlSite" multiple="multiple"></select>
                                </div>
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="ddlMonth">Month</label>
                                    <select class="form-control" id="ddlMonth"></select>
                                </div>
                            </div>
                            <div class="row gst-filter-row">
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="fm_Datepicker">From</label>
                                    <input type="text" autocomplete="off" class="form-control" id="fm_Datepicker" />
                                </div>
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="to_Datepicker">To</label>
                                    <input type="text" autocomplete="off" class="form-control" id="to_Datepicker" />
                                </div>
                                <div class="col-sm-4 gst-filter-actions">
                                    <input type="button" id="btnSearch" onclick="bindTable(); return false;" class="btn btn-primary" value="Search" />
                                </div>
                            </div>
                            <div id="reportContainer"></div>
                            <p class="gst-note">Note: All invoices entered as per date selection and all those invoices should be marked as PST PAID to Govt (Reconcile Status = Reconcile).</p>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript">
        var count = 0;

        $(document).ready(function () {
            clearReport('Please select a company to view the report.');
            getCurrentMonthDateRange();
            getCompanyList();
            bindMonths();
            initSiteSelect();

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
                var table = document.getElementById("pstExportTable");
                if (count > 0 && table) {
                    TableToExcel.convert(table, { name: 'PSTCollectedPaidReport.xlsx', sheet: { name: 'PST Report' } });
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

        function fmt(val) { return parseFloat(val || 0).toFixed(2); }

        function amount(val) {
            var n = parseFloat(val);
            return isNaN(n) ? 0 : n;
        }

        // Visible PST RECEIVED rows: (2) Sales PST Collected + (3) Other Pst received.
        function totalPstReceived23(item) {
            return amount(item.SalesPstCollected) + amount(item.OtherPstReceived);
        }

        // Visible PST PAID rows: (2) Invoices PST PAID + (3) Other Pst Paid.
        function totalPstPaid23(item) {
            return amount(item.InvoicePstPaid) + amount(item.OtherPstPaid);
        }

        function buildReportBlock(item, index) {
            var receivedTotal = totalPstReceived23(item);
            var paidTotal = totalPstPaid23(item);
            var payableTotal = receivedTotal - paidTotal;
            var periodLabel = item.MonthName ? item.MonthName + ' ' + item.YearNumber : item.StrDate;
            var companyName = $('#ddlCompany option:selected').text() || '';
            var siteLabel = item.IsConsolidated
                ? ('Consolidated' + (companyName && companyName !== 'Select an option' ? ' - ' + companyName : ''))
                : (item.SiteName || '');
            var blockClass = item.IsConsolidated ? 'report-block gst-consolidated' : 'report-block';
            return '<div class="' + blockClass + '">' +
                '<div class="gst-header">' +
                '<div><span>Site:</span> ' + siteLabel + '</div>' +
                '<div><span>Period:</span> ' + periodLabel + '</div>' +
                '<div><span>Date:</span> ' + item.StrFromDate + ' to ' + item.StrToDate + '</div>' +
                '</div>' +
                '<div class="row">' +
                '<div class="col-md-6">' +
                '<table class="table gst-table"><thead><tr><th style="width:40px">#</th><th>PST RECEIVED</th><th style="width:140px">Amount</th></tr></thead><tbody>' +
                '<tr><td>1</td><td>Total Sales</td><td class="amount">' + fmt(item.TotalSales) + '</td></tr>' +
                '<tr><td>2</td><td>Sales (Total) PST Collected</td><td class="amount">' + fmt(item.SalesPstCollected) + '</td></tr>' +
               /* '<tr><td>3</td><td>PDI Calculations - Total PST Collected and received</td><td class="amount">' + fmt(item.PdiPstCollectedReceived) + '</td></tr>' +*/
                '<tr><td>3</td><td>Other Pst received</td><td class="amount">' + fmt(item.OtherPstReceived) + '</td></tr>' +
                '<tr><td></td><td><strong>Total PST Received (2+3)</strong></td><td class="amount"><strong>' + fmt(receivedTotal) + '</strong></td></tr>' +
                '</tbody></table></div>' +
                '<div class="col-md-6">' +
                '<table class="table gst-table"><thead><tr><th style="width:40px">#</th><th>PST PAID</th><th style="width:140px">Amount</th></tr></thead><tbody>' +
                '<tr><td>1</td><td>Total Invoice Amount</td><td class="amount">' + fmt(item.TotalInvoiceAmount) + '</td></tr>' +
                '<tr><td>2</td><td>Invoices (Total) PST PAID</td><td class="amount">' + fmt(item.InvoicePstPaid) + '</td></tr>' +
                /*'<tr><td>3</td><td>PDI Calculations - Total PST PAID</td><td class="amount">' + fmt(item.PdiPstPaid) + '</td></tr>' +*/
                '<tr><td>3</td><td>Other Pst Paid</td><td class="amount">' + fmt(item.OtherPstPaid) + '</td></tr>' +
                '<tr><td></td><td><strong>Total Pst Paid (2+3)</strong></td><td class="amount"><strong>' + fmt(paidTotal) + '</strong></td></tr>' +
                '</tbody></table></div></div>' +
                '<div class="gst-summary">Total PST Payable: ' + fmt(payableTotal) + ' &nbsp; (Total PST Received - Total Pst Paid)</div>' +
                '</div>';
        }

        function bindTable() {
            var companyVal = $('#ddlCompany').val();
            if (!companyVal) {
                clearReport('Please select a company to view the report.');
                return;
            }

            var siteCode = getSelectedSiteCodes();
            if (!siteCode) {
                clearReport('Please select at least one site.');
                return;
            }

            var isChecked = $("#chkToggle").is(':checked');
            var dataToSend = {
                isMonthly: !!isChecked,
                siteCode: siteCode,
                fromDate: $("#fm_Datepicker").val(),
                toDate: $("#to_Datepicker").val()
            };
            if (!dataToSend.fromDate || !dataToSend.toDate) {
                clearReport('Please select From and To dates.');
                return;
            }

            $.ajax({
                type: 'POST',
                url: 'PSTCollectedPaidReport.aspx/GetPSTCollectedPaidReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                cache: false,
                success: function (response) {
                    $('#reportContainer').empty();
                    if (response != null && response.d != null) {
                        var data = $.parseJSON(response.d);
                        count = data.length;
                        if (data.length > 0) {
                            var html = '<table id="pstExportTable" style="display:none;"><tbody>';
                            var hasConsolidated = false;
                            var siteSectionStarted = false;
                            var companyName = $('#ddlCompany option:selected').text() || '';

                            $.each(data, function (index, item) {
                                var receivedTotal = totalPstReceived23(item);
                                var paidTotal = totalPstPaid23(item);
                                var payableTotal = receivedTotal - paidTotal;
                                if (item.IsConsolidated && !hasConsolidated) {
                                    $('#reportContainer').append('<div class="gst-section-title">Consolidated' + (companyName ? ' - ' + companyName : '') + '</div>');
                                    hasConsolidated = true;
                                }
                                if (!item.IsConsolidated && hasConsolidated && !siteSectionStarted) {
                                    $('#reportContainer').append('<div class="gst-section-title">Site Wise</div>');
                                    siteSectionStarted = true;
                                }

                                $('#reportContainer').append(buildReportBlock(item, index));
                                html += '<tr><td colspan="3">' + (item.IsConsolidated ? ('Consolidated - ' + companyName) : ('Site: ' + (item.SiteName || ''))) + ' | Period: ' + (item.MonthName || item.StrDate) + '</td></tr>';
                                html += '<tr><td>1</td><td>Total Sales</td><td>' + fmt(item.TotalSales) + '</td></tr>';
                                html += '<tr><td>2</td><td>Sales PST Collected</td><td>' + fmt(item.SalesPstCollected) + '</td></tr>';
                                html += '<tr><td>3</td><td>Other PST Received</td><td>' + fmt(item.OtherPstReceived) + '</td></tr>';
                                html += '<tr><td></td><td>Total PST Received (2+3)</td><td>' + fmt(receivedTotal) + '</td></tr>';
                                html += '<tr><td>1</td><td>Total Invoice Amount</td><td>' + fmt(item.TotalInvoiceAmount) + '</td></tr>';
                                html += '<tr><td>2</td><td>Invoice PST Paid</td><td>' + fmt(item.InvoicePstPaid) + '</td></tr>';
                                html += '<tr><td>3</td><td>Other PST Paid</td><td>' + fmt(item.OtherPstPaid) + '</td></tr>';
                                html += '<tr><td></td><td>Total PST Paid (2+3)</td><td>' + fmt(paidTotal) + '</td></tr>';
                                html += '<tr><td></td><td>Total PST Payable</td><td>' + fmt(payableTotal) + '</td></tr>';
                            });
                            html += '</tbody></table>';
                            $('#reportContainer').append(html);
                        } else {
                            clearReport('NO RECORDS FOUND');
                        }
                    } else {
                        clearReport('NO RECORDS FOUND');
                    }
                },
                error: function (error) {
                    count = 0;
                    console.log(error);
                    clearReport('Unable to load report. Please try again.');
                }
            });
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
                type: 'POST', url: 'CashSettlement.aspx/GetCurrentMonthDateRange', data: {}, contentType: 'application/json; charset=utf-8', dataType: 'json',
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
                type: 'POST', url: 'PSTCollectedPaidReport.aspx/GetCompanyForDropdown', data: {}, contentType: 'application/json; charset=utf-8', dataType: 'json',
                success: function (response) {
                    if (response != null && response.d != null) {
                        var dropdown = $('#ddlCompany');
                        dropdown.empty().append($('<option>', { value: '', text: 'Select an option' }));
                        $.each($.parseJSON(response.d), function (i, item) {
                            dropdown.append($('<option>', { value: item.PayrollCompanyId, text: item.PayrollCompanyName }));
                        });
                    }
                }
            });
        }

        function getSiteByCompany(autoLoad) {
            var companyName = $('#ddlCompany').val() || '';
            if (companyName == "") {
                populateSiteDropdown([], false);
                clearReport('Please select a company to view the report.');
                return;
            }

            $.ajax({
                type: 'POST', url: 'PSTCollectedPaidReport.aspx/GetSiteByCompanyNameForDropdown',
                data: JSON.stringify({ companyName: companyName }),
                contentType: 'application/json; charset=utf-8', dataType: 'json',
                success: function (response) {
                    if (response != null && response.d != null) {
                        var sites = $.parseJSON(response.d);
                        populateSiteDropdown(sites, true);
                        if (autoLoad) {
                            bindTable();
                        }
                    } else {
                        populateSiteDropdown([], false);
                        clearReport('No sites found for the selected company.');
                    }
                },
                error: function () {
                    populateSiteDropdown([], false);
                    clearReport('Unable to load sites for the selected company.');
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
            if (count <= 0) { alert("NO RECORDS FOUND!"); return; }
            var style = "<style>table{width:100%;font:12px Calibri;border-collapse:collapse;} td,th{border:1px solid #000;padding:6px;} .amount{text-align:right;}</style>";
            var win = window.open('', '', 'height=700,width=1000');
            win.document.write(style + document.getElementById('reportContainer').innerHTML);
            win.document.close();
            win.document.title = 'PST Collected and Paid Report';
            win.print();
            win.close();
        }
    </script>
</asp:Content>
