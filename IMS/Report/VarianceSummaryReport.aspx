<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="VarianceSummaryReport.aspx.cs" Inherits="IMS.Report.VarianceSummaryReport" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
        <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
        <script src="../Scripts/commonReport.js"></script>

        <%------------------- Export Reports-----------------%>
            <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.3.js"
                integrity="sha256-nQLuAZGRRcILA+6dMBOvcRh5Pe310sBpanc6+QBmyVM=" crossorigin="anonymous"></script>
            <script type="text/javascript"
                src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
            <%------------------- Export Reports-----------------%>

                <script type="text/javascript">
                    $(function () {
                        $(".select2").select2();
                        $('#fm_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
                        $('#to_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
                    });
                </script>

                <style type="text/css">
                    .div1 {
                        max-height: 550px;
                        overflow: auto;
                    }

                    .thead1 {
                        border-top: 2px solid #000000 !important;
                        background-color: #3c8dbc !important;
                        color: #fff !important;
                        text-align: center;
                        vertical-align: middle !important;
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

                    .cell-multiline {
                        white-space: normal !important;
                    }

                    .diff-col {
                        border-left: 4px solid #000000 !important;
                    }

                    .cat-row {
                        font-weight: 700;
                        padding: 2px 0;
                        border-bottom: 1px solid rgba(0, 0, 0, .15);
                    }

                    .val-row {
                        padding: 2px 0;
                        line-height: 18px;
                        white-space: nowrap;
                        /* keep 1 line per item so diffs align */
                    }

                    /* Loading overlay + progress bar */
                    .vs-loading-overlay {
                        position: fixed;
                        inset: 0;
                        background: rgba(255, 255, 255, .65);
                        z-index: 9999;
                        display: none;
                        /* toggled via .is-active to enable flex centering */
                        align-items: center;
                        justify-content: center;
                    }

                    .vs-loading-overlay.is-active {
                        display: flex;
                    }

                    .vs-loading-box {
                        width: 420px;
                        max-width: calc(100vw - 32px);
                        background: #fff;
                        border: 1px solid #ddd;
                        border-radius: 8px;
                        padding: 16px;
                        box-shadow: 0 10px 30px rgba(0, 0, 0, .12);
                    }

                    .vs-loading-title {
                        font-weight: 700;
                        margin-bottom: 10px;
                    }

                    .vs-progress {
                        width: 100%;
                        height: 10px;
                        background: #e9ecef;
                        border-radius: 999px;
                        overflow: hidden;
                    }

                    .vs-progress>div {
                        height: 100%;
                        width: 40%;
                        background: #3c8dbc;
                        border-radius: 999px;
                        animation: vs-indeterminate 1.1s infinite ease-in-out;
                    }

                    @keyframes vs-indeterminate {
                        0% {
                            transform: translateX(-120%);
                        }

                        100% {
                            transform: translateX(280%);
                        }
                    }

                    /* Sticky 2-row header (like AttendanceReport) */
                    .tableVarianceSummary thead tr:first-child th {
                        position: sticky;
                        top: 0;
                        z-index: 4;
                    }

                    .tableVarianceSummary thead tr:nth-child(2) th {
                        position: sticky;
                        /* Dynamic offset (row-1 height may change due to wrapping) */
                        top: var(--vs-thead-row1-height, 52px);
                        z-index: 3;
                    }

                    /* Ensure sticky header cells stay opaque while scrolling */
                    .tableVarianceSummary thead th {
                        background-color: #3c8dbc !important;
                    }

                    /* VarianceSummaryReport: make negative Difference explicitly red */
                    .report-diff.diff-negative,
                    .report-diff.diff-negative *,
                    .report-diff .val-row.diff-negative,
                    .report-diff .val-row.diff-negative * {
                        color: red !important;
                        font-weight: 700;
                    }

                    /* VarianceSummaryReport: make positive Difference explicitly green */
                    .report-diff.diff-positive,
                    .report-diff.diff-positive *,
                    .report-diff .val-row.diff-positive,
                    .report-diff .val-row.diff-positive * {
                        color: green !important;
                        font-weight: 700;
                    }
                </style>
    </asp:Content>

    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="content-wrapper" style="min-height: 560px;">
            <section class="content-header">
                <h1><a href="Dashboard.aspx">Welcome To Retail ERP</a></h1>
                <ol class="breadcrumb">
                    <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                    <li class="active">Variance Summary Report</li>
                </ol>
            </section>

            <section class="content">
                <div class="row">
                    <div class="col-md-12">
                        <div class="box box-primary">
                            <div class="box-header with-border">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <h3 class="box-title" style="padding: 4%;">Variance Summary Report</h3>
                                    </div>
                                    <div class="col-sm-8" style="float: right">
                                        <i style="font-size: 24px; float: right; color: #1d6f42" class="fa"
                                            id="btnExport">&#xf1c3;</i>
                                        <span style="width: 5px; float: right">&nbsp;</span>
                                        <i style="font-size: 24px; float: right; color: red" class="fa" id="print"
                                            onclick="printContent()">&#xf1c1;</i>
                                    </div>
                                </div>
                            </div>

                            <div class="box-body">
                                <div class="col-md-12">
                                    <div class="row mb-3">
                                        <br />
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Company" title="Company" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Company</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlCompany"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Site" title="Site" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlSite"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="From" title="From" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                            <div class="col-sm-10">
                                                <input type="text" autocomplete="off"
                                                    class="form-control form-control-sm" id="fm_Datepicker" />
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="To" title="To" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                            <div class="col-sm-10">
                                                <input type="text" autocomplete="off"
                                                    class="form-control form-control-sm" id="to_Datepicker" />
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <div class="col-sm-10">
                                                <input type="button" title="Search" id="btnSearch" onclick="bindTable()"
                                                    class="btn btn-primary" value="Search" />
                                            </div>
                                        </div>
                                    </div>

                                    <br />
                                    <div class="div1 table-responsive">
                                        <table id="tblVarianceSummaryReport"
                                            class="tableVarianceSummary table table-striped table-hover table-bordered table1 table-bordered1 border-1">
                                            <thead>
                                                <tr>
                                                    <th class="thead1" rowspan="2" style="min-width: 110px;">Date</th>

                                                    <th class="thead1" colspan="2" style="min-width: 260px;">Variance
                                                        Report Back office</th>
                                                    <th class="thead1" colspan="2" style="min-width: 260px;">Variance
                                                        Report Front office</th>

                                                    <th class="thead1" colspan="2" style="min-width: 260px;">Inventory
                                                        Report - Back office</th>
                                                    <th class="thead1" colspan="2" style="min-width: 260px;">Inventory
                                                        Report - Front office</th>

                                                    <th class="thead1" colspan="2" style="min-width: 260px;">Milk - all
                                                        items</th>
                                                    <th class="thead1" colspan="2" style="min-width: 260px;">WWF - all
                                                        items</th>

                                                    <th class="thead1" colspan="3" style="min-width: 390px;">Electronic
                                                        Settlement Report</th>
                                                    <th class="thead1" colspan="2" style="min-width: 260px;">Bank Drop
                                                    </th>
                                                    <th class="thead1" colspan="2" style="min-width: 260px;">Lotto
                                                        Online</th>

                                                    <th class="thead1" rowspan="2" style="min-width: 140px;">Sum of
                                                        Difference</th>
                                                </tr>
                                                <tr>
                                                    <th class="thead1">Category name</th>
                                                    <th class="thead1">Differences</th>

                                                    <th class="thead1">Category name</th>
                                                    <th class="thead1">Difference</th>

                                                    <th class="thead1">Item Name</th>
                                                    <th class="thead1">Differences</th>

                                                    <th class="thead1">Item Name</th>
                                                    <th class="thead1">Differences</th>

                                                    <th class="thead1">Item Name</th>
                                                    <th class="thead1">Difference</th>

                                                    <th class="thead1">Item Name</th>
                                                    <th class="thead1">Difference</th>

                                                    <th class="thead1">Sum of difference POS</th>
                                                    <th class="thead1">Sum of difference settlements</th>
                                                    <th class="thead1">EFT EftNotification Diff</th>

                                                    <th class="thead1">Category name</th>
                                                    <th class="thead1">Difference</th>

                                                    <th class="thead1">Difference Sold</th>
                                                    <th class="thead1">Difference Payout</th>
                                                </tr>
                                            </thead>
                                            <tbody></tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="20" style="font-weight: 700; text-align: right;">Total:
                                                    </td>
                                                    <td class="tableAmount report-diff"><label
                                                            id="lbl_TotalSumDiff"></label></td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </div>

        <div id="vsLoading" class="vs-loading-overlay" aria-live="polite" aria-busy="true">
            <div class="vs-loading-box">
                <div class="vs-loading-title">Report Processing</div>
                <div class="vs-progress">
                    <div></div>
                </div>
                <div style="margin-top:10px; font-size:12px; color:#555;">Please wait while data is loading.</div>
            </div>
        </div>

        <script type="text/javascript">
            let count = 0;
            const tblBody = $('#tblVarianceSummaryReport tbody');
            const tbl = $('#tblVarianceSummaryReport');

            $(document).ready(function () {
                reset();
                getCurrentMonthDateRange();
                getCompantList();
                syncVarianceHeaderOffsets();
                setTimeout(syncVarianceHeaderOffsets, 0);
                setTimeout(syncVarianceHeaderOffsets, 250);

                $('#ddlCompany').change(function () {
                    getSiteByCompany();
                });

                $('#ddlSite').change(function () {
                    // optional auto-bind when site changes
                });

                $("#btnExport").click(function () {
                    exportReport();
                });
            });

            $(window).on('resize', function () {
                syncVarianceHeaderOffsets();
            });

            function syncVarianceHeaderOffsets() {
                try {
                    const table = document.getElementById("tblVarianceSummaryReport");
                    if (!table) return;
                    const row1 = table.querySelector("thead tr:first-child");
                    if (!row1) return;
                    const h = row1.offsetHeight || 52;
                    table.style.setProperty("--vs-thead-row1-height", h + "px");
                } catch (e) { /* no-op */ }
            }

            function reset() {
                $("#lbl_TotalSumDiff").text("");
            }

            function fmtText(v) {
                if (v === null || v === undefined) return "";
                return ("" + v);
            }

            function fmtNum(v, decimals) {
                if (decimals === undefined) decimals = 2;
                if (v === null || v === undefined || v === "") return "";
                const n = parseFloat(v);
                if (isNaN(n)) return "";
                return n.toFixed(decimals);
            }

            function isNonZero(v) {
                if (v === null || v === undefined || v === "") return false;
                const n = parseFloat(v);
                if (isNaN(n)) return false;
                return n !== 0;
            }

            // Colors difference values red (negative) / green (positive).
            // Styles are written inline with !important so print/export windows and
            // late-loading stylesheets cannot override them.
            function applyVarianceDiffColors(tableEl) {
                if (!tableEl) return;

                function parseNumeric(text) {
                    if (text === null || text === undefined) return NaN;
                    var match = ('' + text).replace(/[^0-9.\-]/g, '').match(/-?\d+(\.\d+)?/);
                    return match ? parseFloat(match[0]) : NaN;
                }

                function clear(el) {
                    if (el.classList) el.classList.remove('diff-negative', 'diff-positive');
                    el.style.removeProperty('color');
                    el.style.removeProperty('font-weight');
                }

                function paint(el, value) {
                    clear(el);
                    if (isNaN(value) || value === 0) return;
                    var color = value < 0 ? 'red' : 'green';
                    if (el.classList) el.classList.add(value < 0 ? 'diff-negative' : 'diff-positive');
                    el.style.setProperty('color', color, 'important');
                    el.style.setProperty('font-weight', '700', 'important');
                    var inner = el.querySelectorAll('a, span, div, label, b, strong');
                    for (var i = 0; i < inner.length; i++) {
                        inner[i].style.setProperty('color', color, 'important');
                    }
                }

                var cells = tableEl.querySelectorAll('tbody .report-diff, tfoot .report-diff');
                for (var c = 0; c < cells.length; c++) {
                    var cell = cells[c];
                    var valRows = cell.querySelectorAll('.val-row');
                    if (valRows.length > 0) {
                        clear(cell);
                        for (var r = 0; r < valRows.length; r++) {
                            paint(valRows[r], parseNumeric(valRows[r].textContent || valRows[r].innerText));
                        }
                    } else {
                        paint(cell, parseNumeric(cell.textContent || cell.innerText));
                    }
                }
            }

            function bindTable() {
                reset();
                tblBody.empty();
                $("#vsLoading").addClass("is-active");
                const siteId = $("#ddlSite").val() || "";
                const fromDate = $("#fm_Datepicker").val();
                const toDate = $("#to_Datepicker").val();

                if (!siteId || fromDate === "" || toDate === "") {
                    tblBody.append('<tr><td colspan="21" class="text-center">Please select Company, Site and Date range.</td></tr>');
                    $("#vsLoading").removeClass("is-active");
                    return;
                }

                const dataToSend = { siteCode: siteId, fromDate: fromDate, toDate: toDate };
                $.ajax({
                    type: 'POST',
                    url: 'VarianceSummaryReport.aspx/GetVarianceSummaryReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    complete: function () {
                        $("#vsLoading").removeClass("is-active");
                    },
                    success: function (response) {
                        tblBody.empty();
                        if (response != null && response.d != null) {
                            let data = response.d;
                            data = $.parseJSON(data);
                            if (data.length > 0) {
                                let totalSumDiff = 0;
                                let displayedCount = 0;

                                $.each(data, function (index, item) {
                                    // Show record only if any "Difference" is > 0 or < 0 (i.e., non-zero)
                                    const showRow =
                                        isNonZero(item.VarianceBackOfficeDifference) ||
                                        isNonZero(item.VarianceFrontOfficeDifference) ||
                                        isNonZero(item.InventoryBackOfficeDifference) ||
                                        isNonZero(item.InventoryFrontOfficeDifference) ||
                                        isNonZero(item.MilkDifference) ||
                                        isNonZero(item.WwfDifference) ||
                                        isNonZero(item.ElectronicDifferencePOS) ||
                                        isNonZero(item.ElectronicDifferenceSettlements) ||
                                        isNonZero(item.EftNotification) ||
                                        isNonZero(item.BankDropDifference) ||
                                        isNonZero(item.LottoOnlineDifferenceSold) ||
                                        isNonZero(item.LottoOnlineDifferencePayout) ||
                                        isNonZero(item.SumOfDifference);

                                    if (!showRow) return; // skip 0-difference records

                                    displayedCount++;
                                    totalSumDiff += parseFloat(item.SumOfDifference || 0);

                                    const row = '<tr>' +
                                        '<td>' + fmtText(item.StrDate) + '</td>' +

                                        '<td class="cell-multiline">' + fmtText(item.VarianceBackOfficeCategoryName) + '</td>' +
                                        '<td class="tableAmount report-diff cell-multiline diff-col">' + fmtText(item.VarianceBackOfficeDifferenceText || fmtNum(item.VarianceBackOfficeDifference)) + '</td>' +
                                        '<td class="cell-multiline">' + fmtText(item.VarianceFrontOfficeCategoryName) + '</td>' +
                                        '<td class="tableAmount report-diff cell-multiline diff-col">' + fmtText(item.VarianceFrontOfficeDifferenceText || fmtNum(item.VarianceFrontOfficeDifference)) + '</td>' +

                                        '<td class="cell-multiline">' + fmtText(item.InventoryBackOfficeItemName) + '</td>' +
                                        '<td class="tableAmount report-diff cell-multiline diff-col">' + fmtText(item.InventoryBackOfficeDifferenceText || fmtNum(item.InventoryBackOfficeDifference)) + '</td>' +
                                        '<td class="cell-multiline">' + fmtText(item.InventoryFrontOfficeItemName) + '</td>' +
                                        '<td class="tableAmount report-diff cell-multiline diff-col">' + fmtText(item.InventoryFrontOfficeDifferenceText || fmtNum(item.InventoryFrontOfficeDifference)) + '</td>' +

                                        '<td class="cell-multiline">' + fmtText(item.MilkItemName) + '</td>' +
                                        '<td class="tableAmount report-diff cell-multiline diff-col">' + (parseFloat(item.MilkDifference || 0) !== 0 ? '<a href="../PhysInventory/PhyInvMilk.aspx?EODDt=' + item.StrDate + '&sid=' + siteId + '" target="_blank" style="color:inherit; text-decoration:underline;">' + fmtText(item.MilkDifferenceText || fmtNum(item.MilkDifference)) + '</a>' : fmtText(item.MilkDifferenceText || fmtNum(item.MilkDifference))) + '</td>' +
                                        '<td class="cell-multiline">' + fmtText(item.WwfItemName) + '</td>' +
                                        '<td class="tableAmount report-diff cell-multiline diff-col">' + (parseFloat(item.WwfDifference || 0) !== 0 ? '<a href="../PhysInventory/PhyInvWWF.aspx?EODDt=' + item.StrDate + '&sid=' + siteId + '" target="_blank" style="color:inherit; text-decoration:underline;">' + fmtText(item.WwfDifferenceText || fmtNum(item.WwfDifference)) + '</a>' : fmtText(item.WwfDifferenceText || fmtNum(item.WwfDifference))) + '</td>' +

                                        '<td class="tableAmount report-diff">' + (parseFloat(item.ElectronicDifferencePOS || 0) !== 0 ? '<a href="../EOD/ElectronicSettlement_PDI.aspx?dt=' + item.StrDate + '&sid=' + siteId + '" target="_blank" style="color:inherit; text-decoration:underline;">' + fmtNum(item.ElectronicDifferencePOS) + '</a>' : fmtNum(item.ElectronicDifferencePOS)) + '</td>' +
                                        '<td class="tableAmount report-diff">' + (parseFloat(item.ElectronicDifferenceSettlements || 0) !== 0 ? '<a href="../EOD/ElectronicSettlement_PDI.aspx?dt=' + item.StrDate + '&sid=' + siteId + '" target="_blank" style="color:inherit; text-decoration:underline;">' + fmtNum(item.ElectronicDifferenceSettlements) + '</a>' : fmtNum(item.ElectronicDifferenceSettlements)) + '</td>' +
                                        '<td class="tableAmount report-diff">' + (parseFloat(item.EftNotification || 0) !== 0 ? '<a href="../EOD/ElectronicSettlement_PDI.aspx?dt=' + item.StrDate + '&sid=' + siteId + '" target="_blank" style="color:inherit; text-decoration:underline;">' + fmtNum(item.EftNotification) + '</a>' : fmtNum(item.EftNotification)) + '</td>' +
                                        //'<td class="tableAmount report-diff">' + fmtNum(item.EftNotification) + '</td>' +

                                        '<td>' + fmtText(item.BankDropName) + '</td>' +
                                        '<td class="tableAmount report-diff">' + (parseFloat(item.BankDropDifference || 0) !== 0 ? '<a href="../EOD/BankDrops.aspx?EODDt=' + item.StrDate + '&SId=' + siteId + '" target="_blank" style="color:inherit; text-decoration:underline;">' + fmtNum(item.BankDropDifference) + '</a>' : fmtNum(item.BankDropDifference)) + '</td>' +

                                        '<td class="tableAmount report-diff">' + (parseFloat(item.LottoOnlineDifferenceSold || 0) !== 0 ? '<a href="../EOD/Lotto.aspx?EODDt=' + item.StrDate + '&SId=' + siteId + '" target="_blank" style="color:inherit; text-decoration:underline;">' + fmtNum(item.LottoOnlineDifferenceSold) + '</a>' : fmtNum(item.LottoOnlineDifferenceSold)) + '</td>' +
                                        '<td class="tableAmount report-diff">' + (parseFloat(item.LottoOnlineDifferencePayout || 0) !== 0 ? '<a href="../EOD/Lotto.aspx?EODDt=' + item.StrDate + '&SId=' + siteId + '" target="_blank" style="color:inherit; text-decoration:underline;">' + fmtNum(item.LottoOnlineDifferencePayout) + '</a>' : fmtNum(item.LottoOnlineDifferencePayout)) + '</td>' +

                                        '<td class="tableAmount report-diff">' + fmtNum(item.SumOfDifference) + '</td>' +
                                        '</tr>';

                                    tblBody.append(row);
                                });

                                count = displayedCount;
                                if (displayedCount > 0) {
                                    $("#lbl_TotalSumDiff").text(fmtNum(totalSumDiff));
                                    applyVarianceDiffColors(tbl[0]);
                                } else {
                                    $("#lbl_TotalSumDiff").text("");
                                    tblBody.append('<tr><td colspan="21" class="text-center">NO RECORDS FOUND</td></tr>');
                                }
                            } else {
                                count = 0;
                                tblBody.append('<tr><td colspan="21" class="text-center">NO RECORDS FOUND</td></tr>');
                            }
                        }
                    },
                    error: function (error) {
                        count = 0;
                        console.log('Error:', error);
                        tblBody.append('<tr><td colspan="21" class="text-center">Error loading report.</td></tr>');
                    }
                });
            }

            function exportReport() {
                if (confirm("Are you sure you want to download this report?")) {
                    let table = document.getElementsByClassName("tableVarianceSummary")[0];
                    if (!table) { alert("Table not found!"); return; }
                    const rowCount = table.getElementsByTagName("tbody")[0].getElementsByTagName("tr").length;
                    if (rowCount === 0) { alert("NO RECORDS FOUND!"); return; }

                    const sitename = $("#ddlSite option:selected").text();
                    const filename = (sitename ? sitename + "-" : "") + "VarianceSummaryReport.xlsx";

                    const exportTable = document.createElement('table');
                    const thead = table.getElementsByTagName('thead')[0].cloneNode(true);
                    const tbody = table.getElementsByTagName('tbody')[0].cloneNode(true);
                    const tfoot = table.getElementsByTagName('tfoot')[0].cloneNode(true);
                    exportTable.appendChild(thead);
                    exportTable.appendChild(tbody);
                    exportTable.appendChild(tfoot);
                    $(exportTable).find('*').removeAttr('style');

                    // Flatten multi-line div rows into real line breaks for Excel
                    // so "Item Name" and "Differences" stay aligned like PDF/print.
                    (function flattenForExcel() {
                        const cells = exportTable.querySelectorAll('td,th');
                        if (!cells || cells.length === 0) return;

                        const encode = (s) => {
                            const d = document.createElement('div');
                            d.textContent = (s == null ? '' : ('' + s));
                            return d.innerHTML;
                        };

                        cells.forEach(cell => {
                            const rows = cell.querySelectorAll('.val-row');
                            if (rows && rows.length > 0) {
                                const lines = Array.from(rows)
                                    .map(r => (r.textContent || '').trim())
                                    .filter(Boolean);
                                cell.innerHTML = lines.map(encode).join('<br/>');
                                cell.style.whiteSpace = 'pre-wrap';
                                cell.style.verticalAlign = 'top';
                            }
                        });
                    })();

                    document.body.appendChild(exportTable);

                    TableToExcel.convert(exportTable, {
                        name: filename,
                        sheet: { name: "Variance Summary" },
                        fileExtension: 'xlsx'
                    });

                    document.body.removeChild(exportTable);
                }
            }

            function printContent() {
                if (confirm("Are you sure you want to print this report?")) {
                    let table = document.getElementsByClassName("tableVarianceSummary")[0];
                    if (!table || table.rows.length <= 2) { alert("NO RECORDS FOUND!"); return false; }

                    const siteName = $("#ddlSite option:selected").text();
                    const heading = (siteName ? siteName + " - " : "") + "Variance Summary Report";

                    let style = "<style>";
                    style += "table {width: 100%; font: 12px Calibri; table-layout: fixed; }";
                    style += "table, th, td {border: solid 1px #DDD; border-collapse: collapse; padding: 2px 3px; text-align: center; white-space: nowrap;}";
                    style += "th {background-color: #f2f2f2; color: black; }";
                    style += ".report-diff.diff-negative, .report-diff.diff-negative *, .report-diff .val-row.diff-negative, .report-diff .val-row.diff-negative * { color: red !important; font-weight: 700; }";
                    style += ".report-diff.diff-positive, .report-diff.diff-positive *, .report-diff .val-row.diff-positive, .report-diff .val-row.diff-positive * { color: green !important; font-weight: 700; }";
                    style += "@media print { @page { size: landscape; margin: 0.25in; } }";
                    style += "</style>";

                    applyVarianceDiffColors(table);

                    let content = "<html><head><title>" + heading + "</title>" + style + "</head><body>";
                    content += "<h2 style='text-align:center;'>" + heading + "</h2>";
                    content += table.outerHTML;
                    content += "</body></html>";

                    const win = window.open('', '', 'height=800,width=1200');
                    win.document.write(content);
                    win.document.close();
                    applyVarianceDiffColors(win.document.querySelector('.tableVarianceSummary'));
                    win.focus();
                    win.print();
                    win.close();
                }
                return false;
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
                            let data = $.parseJSON(response.d);
                            $("#fm_Datepicker").val(data.FirstDate);
                            $("#to_Datepicker").val(data.LastDate);
                        }
                    }
                });
            }

            function getCompantList() {
                $.ajax({
                    type: 'POST',
                    url: 'VarianceSummaryReport.aspx/GetCompanyForDropdown',
                    data: {},
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        if (response != null && response.d != null) {
                            let data = $.parseJSON(response.d);
                            populateCompanyDropdown(data);
                        }
                    }
                });
            }

            function populateCompanyDropdown(data) {
                const dropdown = $('#ddlCompany');
                dropdown.empty();
                dropdown.append($('<option>', { value: 0, text: 'Select an option' }));
                $.each(data, function (index, item) {
                    dropdown.append($('<option>', {
                        value: item.PayrollCompanyId,
                        text: item.PayrollCompanyName
                    }));
                });
            }

            function getSiteByCompany() {
                const dataToSend = { companyName: $('#ddlCompany option:selected').val() || 0 };
                $.ajax({
                    type: 'POST',
                    url: 'VarianceSummaryReport.aspx/GetSiteByCompanyNameForDropdown',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        if (response != null && response.d != null) {
                            let data = $.parseJSON(response.d);
                            populateSiteDropdown(data);
                        }
                    }
                });
            }

            function populateSiteDropdown(data) {
                const dropdown = $('#ddlSite');
                dropdown.empty();
                dropdown.append($('<option>', { value: '', text: 'Select an option' }));
                $.each(data, function (index, item) {
                    dropdown.append($('<option>', {
                        value: item.SiteId != null ? item.SiteId : item.SiteCode,
                        text: item.SiteName
                    }));
                });
            }
        </script>
    </asp:Content>