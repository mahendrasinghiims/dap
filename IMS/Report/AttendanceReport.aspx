<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AttendanceReport.aspx.cs" Inherits="IMS.Report.AttendanceReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%------------------- Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
        rel="stylesheet">
    <script type="text/javascript"
        src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <script src="../Scripts/commonReport.js"></script>
    <%------------------- Toggle Reports-----------------%>
    <script src="https://cdn.jsdelivr.net/npm/table-to-excel/dist/tableToExcel.min.js"></script>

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
                <li class="active">Payroll Hours Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Payroll Hours Report</h3>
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
                                    <%-- <div class="row mb-3 col-sm-4">
                                        <label for="Company" title="Company" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Company</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCompany">
                                            </select>
                                        </div>
                                    </div>--%>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Site" title="Site" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlEmpSite">
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Year" title="Year" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Year</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="yearDropdown">
                                                <option>Select Year</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Month" title="Month" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-4">
                                        <label for="Employee" title="Employee" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Employee</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlEmployee"
                                                onchange="bindTable()">
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="From" title="From" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" disabled
                                                class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="To" title="To" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" disabled
                                                class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div style="height: 100px;"></div>
                                    <div style="text-align: center;" class="row mb-12">
                                        <div class="col-sm-10" style="margin-left: 17%;">
                                            <input type="button" title="Search" id="btnSearch"
                                                onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive tbl_Timesheet" style="height: 100%;">
                                    <table id="tblTimesheetSiteReport"
                                        class="tableTimeSheet table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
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
        </section>
    </div>

    <script type="text/javascript">
        var count = 0;
        const tblTimesheetSiteReportBody = $('#tblTimesheetSiteReport tbody');
        const tblTimesheetSiteReport = $("#tblTimesheetSiteReport");
        const tblFuelCommissionDailyReportBody = $('#tblFuelCommissionDailyReport tbody');
        const tblFuelCommissionDailyReport = $("#tblFuelCommissionDailyReport");
        const tblTimesheetSiteReportThead = $('#tblTimesheetSiteReport thead');
        debugger;

        var sessionSiteCode = '<%= Session["SId"] %>';
        var CompId = '<%= Session["CompId"] %>';
        var RoleId = '<%= Session["RoleId"] %>';

        $(document).ready(function () {
            bindYear();
            getSiteList();
            $('#ddlEmpSite').change(function () {
                if ($('#ddlEmpSite').val() !== '' && $('#ddlMonth').val() !== '' && $('#yearDropdown').val() !== '') {
                    getEmployee();
                }
            });
            $('#ddlMonth').change(function () {
                if ($('#ddlEmpSite').val() !== '' && $('#ddlMonth').val() !== '' && $('#yearDropdown').val() !== '') {
                    getEmployee();
                }
            });
            $('#yearDropdown').change(function () {
                if ($('#ddlEmpSite').val() !== '' && $('#ddlMonth').val() !== '' && $('#yearDropdown').val() !== '') {
                    getEmployee();
                }
            });
            //$("#btnExport").click(function () {
            //    if (confirm("Are you sure you want to download this report?")) {
            //        let table = "";
            //        table = document.getElementsByClassName("tableTimeSheet");
            //        if (count > 0) {
            //            TableToExcel.convert(table[0], {
            //                name: `TimesheetReport.xlsx`,
            //                sheet: {
            //                    name: 'Timesheet Report'
            //                }
            //            });
            //        }
            //        else {
            //            alert("NO RECORDS FOUND!")
            //        }
            //    }
            //    else {
            //        return false;
            //    }
            //});
            //$("#btnExport").click(function () {
            //    if (confirm("Are you sure you want to download this report?")) {
            //        let table = document.getElementsByClassName("tableTimeSheet");
            //        if (count > 0) {
            //            const hiddenTable = table[0].cloneNode(true);
            //            hiddenTable.style.display = "none";
            //            document.body.appendChild(hiddenTable);

            //            TableToExcel.convert(hiddenTable, {
            //                name: "TimesheetReport.xlsx",
            //                sheet: {
            //                    name: "Timesheet Report"
            //                }
            //            });

            //            document.body.removeChild(hiddenTable);
            //        } else {
            //            alert("NO RECORDS FOUND!");
            //        }
            //    }
            //});

            $("#btnExport").click(function () {
                if (confirm("Are you sure you want to download this report?")) {
                    let table = document.getElementsByClassName("tableTimeSheet")[0];
                    if (!table) {
                        alert("Table not found!");
                        return;
                    }

                    // Calculate the number of data rows (excluding header)
                    let count = table.getElementsByTagName("tbody")[0].getElementsByTagName("tr").length;
                    if (count === 0) {
                        alert("NO RECORDS FOUND!");
                        return;
                    }

                    // Create a clean table for export
                    const exportTable = document.createElement('table');
                    const thead = table.getElementsByTagName('thead')[0].cloneNode(true);
                    const tbody = table.getElementsByTagName('tbody')[0].cloneNode(true);

                    exportTable.appendChild(thead);
                    exportTable.appendChild(tbody);

                    // Optionally preserve some styling or remove only specific attributes
                    $(exportTable).find('*').removeAttr('style'); // Remove all styles
                    // OR: $(exportTable).find('*').removeAttr('width height'); // Remove specific styles

                    // Temporarily append to body and export
                    document.body.appendChild(exportTable);

                    TableToExcel.convert(exportTable, {
                        name: "TimesheetReport.xlsx",
                        sheet: {
                            name: "Timesheet Report"
                        },
                        fileExtension: 'xlsx' // Ensure .xlsx extension
                    });

                    // Clean up
                    document.body.removeChild(exportTable);
                }
            });
        });
        function printContent() {
            if (confirm("Are you sure you want to download this report?")) {
                let table = document.getElementsByClassName("tableTimeSheet")[0];
                var customHeading = "";
                var siteName = $("#ddlEmpSite option:selected").text() !== "Select an option"
                    ? $("#ddlEmpSite option:selected").text()
                    : "";
                customHeading = siteName + " Timesheet Report";

                if (table && table.rows.length > 1) { // Check if table has data rows
                    var style = "<style>";
                    style += "table {width: 100%; font: 17px Calibri; table-layout: fixed; overflow: visible; }";
                    style += "table, th, td {border: solid 1px #DDD; border-collapse: collapse; padding: 2px 3px; text-align: center; white-space: nowrap; }";
                    style += "th, td {max-width: 0; overflow: hidden; text-overflow: ellipsis; }"; // Control width and overflow
                    style += "th {background-color: #f2f2f2; color: black; }";
                    style += "tr {page-break-inside: avoid; page-break-after: auto; }";
                    style += "@media print {";
                    style += "@page { size: landscape; margin: 0.25in; }"; // Tighter margins for more space
                    style += "body { margin: 0; }";
                    style += "table { width: 100%; max-width: 100%; }"; // Ensure table uses full width
                    style += "th, td { min-width: 50px; max-width: 100px; word-wrap: break-word; }"; // Set min/max widths
                    style += "tr:last-child { page-break-before: avoid; }"; // Prevent Total row from breaking
                    style += "}"; // End media print
                    style += "</style>";

                    var content = "<html><head><title>" + customHeading + "</title>" + style + "</head><body>";
                    content += "<h2 style='text-align: center;'>" + customHeading + "</h2>";
                    content += table.outerHTML; // Use outerHTML to include <thead> and <tbody>
                    content += "</body></html>";

                    var win = window.open('', '', 'height=700,width=700');
                    win.document.write(content);
                    win.document.close();
                    win.focus(); // Ensure the window is in focus
                    win.print();
                    win.close();
                } else {
                    alert("NO RECORDS FOUND!");
                }
            }
            return false; // Prevent default action if triggered by a form
        }
        function printContent2() {
            if (confirm("Are you sure you want to download this report?")) {
                let table = document.getElementsByClassName("tableTimeSheet")[0];
                var customHeading = "";
                var siteName = $("#ddlEmpSite option:selected").text() !== "Select an option"
                    ? $("#ddlEmpSite option:selected").text()
                    : "";
                customHeading = siteName + " Timesheet Report";

                if (table && table.rows.length > 1) { // Check if table has data rows
                    var style = "<style>";
                    style += "table {width: 100%; font: 17px Calibri; page-break-inside: auto; }";
                    style += "table, th, td {border: solid 1px #DDD; border-collapse: collapse; padding: 2px 3px; text-align: center; }";
                    style += "th {background-color: #f2f2f2; color: black; }";
                    style += "tr {page-break-inside: avoid; page-break-after: auto; }";
                    style += "@media print { @page { margin: 0.5in; } body { margin: 0; } }";
                    style += "</style>";

                    var content = "<html><head><title>" + customHeading + "</title>" + style + "</head><body>";
                    content += "<h2 style='text-align: center;'>" + customHeading + "</h2>";
                    content += table.outerHTML; // Use outerHTML to include <thead> and <tbody>
                    content += "</body></html>";

                    var win = window.open('', '', 'height=700,width=700');
                    win.document.write(content);
                    win.document.close();
                    win.focus(); // Ensure the window is in focus
                    win.print();
                    win.close();
                } else {
                    alert("NO RECORDS FOUND!");
                }
            }
            return false; // Prevent default action if triggered by a form
        }
        function printContent1() {
            if (confirm("Are you sure you want to download this report?")) {
                let table = "";
                var customHeading = "";
                var siteName = "";
                if ($('#ddlEmpSite option:selected').text() != "Select an option")
                    siteName = $('#ddlEmpSite option:selected').text();
                table = document.getElementsByClassName("tableTimeSheet")[0];
                customHeading = siteName + ' Timesheet Report';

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
        function bindYear() {
            var currentYear = 2020;
            var endYear = 2050;
            var $yearDropdown = $('#yearDropdown');

            for (var year = currentYear; year <= endYear; year++) {
                $yearDropdown.append($('<option>', {
                    value: year,
                    text: year
                }));
            }
        }
        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'AttendanceReport.aspx/GetCompanyForDropdown',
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
            debugger;
            var dataToSend = {
                companyName: $('#ddlCompany option:selected').val() || 0
            };
            $.ajax({
                type: 'POST',
                url: 'AttendanceReport.aspx/GetSiteByCompanyNameForDropdown',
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
            const dropdown = $('#ddlEmpSite');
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
        function bindTable() {
            debugger;
            let siteId = $("#ddlEmpSite").val() || "";
            var compId = $('#ddlCompany option:selected').val();
            var empId = $("#ddlEmployee").val() || "";
            var yearVal = $('#yearDropdown').val() || 0;
            var monthVal = $("#ddlMonth").val();
            var dataToSend = {
                siteCode: siteId,
                companyName: compId || 0,
                empId: empId,
                year: yearVal,
                month: monthVal
            };

            if (yearVal > 0 && monthVal > 0) {
                $.ajax({
                    type: 'POST',
                    url: 'AttendanceReport.aspx/GetTimesheetReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        tblTimesheetSiteReportBody.empty();
                        tblTimesheetSiteReportThead.empty();

                        if (response != null && response.d != null) {
                            var data = response.d;
                            data = JSON.parse(data);
                            if (data.EmployeeList.length > 0) {
                                count = data.EmployeeList.length;

                                // Build the header row with employee names
                                let headerRow = '<tr>';
                                headerRow += '<th class="thead1" style="width: 80px; min-width: 80px; max-width: 80px;">Date</th>';
                                headerRow += '<th class="thead1" style="width: 80px; min-width: 80px; max-width: 80px;">Day</th>';
                                $.each(data.EmployeeList, function (index, item) {
                                    headerRow += '<th class="thead1" colspan="2" style="width: 120px; min-width: 120px; max-width: 120px;">' + item.EmployeeName + '</th>';
                                });
                                headerRow += '<th class="thead1" style="width: 80px;">Total Hours</th>';
                                headerRow += '<th class="thead1" style="width: 80px;">Working Hours</th>';
                                headerRow += '<th class="thead1" style="width: 80px;">Business Hours</th>';
                                headerRow += '<th class="thead1" style="width: 80px;">Diff.</th>';
                                headerRow += '<th class="thead1" style="width: 100px;">Extra Hr. Reasons</th>';
                                headerRow += '</tr>';

                                // Add a sub-header row for Timing and Hours
                                let subHeaderRow = '<tr>';
                                subHeaderRow += '<th class="thead1"></th><th class="thead1"></th>'; // Placeholder for Date and Day
                                for (let i = 0; i < data.EmployeeList.length; i++) {
                                    subHeaderRow += '<th class="thead1" style="width: 60px;">Timing</th>';
                                    subHeaderRow += '<th class="thead1" style="width: 60px;">Hours</th>';
                                }
                                subHeaderRow += '<th></th><th></th><th></th><th></th><th></th>'; // Placeholders for summary columns
                                subHeaderRow += '</tr>';

                                tblTimesheetSiteReportThead.append(headerRow + subHeaderRow);

                                // Build the body
                                let bodyRows = '';
                                let totalHours = Array(data.EmployeeList.length).fill(0);
                                let totalWorkingHours = 0;
                                let totalBusinessHours = 0;
                                let totalDiff = 0;

                                for (let d = 1; d <= data.NumOfDaysInMonth; d++) {
                                    let rowDate = data.TimesheetDetail.filter((item) => item.RowDateRank === d);
                                    bodyRows += '<tr>';
                                    bodyRows += '<td style="width: 80px; min-width: 80px; max-width: 80px;">' + rowDate[0].StrDate + '</td>';
                                    bodyRows += '<td style="width: 80px; min-width: 80px; max-width: 80px;">' + rowDate[0].Day + '</td>';

                                    for (let k = 1; k <= data.EmployeeList.length; k++) {
                                        let empData = rowDate.filter(c => c.RowRank === k);
                                        totalHours[k - 1] += parseFloat(empData[0].StrHours || 0);
                                        bodyRows += '<td style="width: 60px; min-width: 60px; max-width: 60px;">' + empData[0].Timings + '</td>';
                                        bodyRows += '<td style="width: 60px; min-width: 60px; max-width: 60px;">' + empData[0].StrHours + '</td>';
                                    }

                                    totalWorkingHours += parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0);
                                    totalBusinessHours += parseFloat(data.TimesheetDetail[0].BusinessHours || 0);
                                    if (parseFloat(rowDate[rowDate.length - 1].WorkingHours) > 0) {
                                        totalDiff += parseFloat(data.TimesheetDetail[0].BusinessHours || 0) - parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0);
                                    }

                                    bodyRows += '<td>-</td>'; // Placeholder for Total Hours
                                    bodyRows += '<td>' + rowDate[rowDate.length - 1].WorkingHours + '</td>';
                                    bodyRows += '<td>' + data.TimesheetDetail[0].BusinessHours + '</td>';
                                    bodyRows += '<td>' + (parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0) - parseFloat(data.TimesheetDetail[0].BusinessHours || 0)).toFixed(2) + '</td>';
                                    bodyRows += '<td>' + rowDate[rowDate.length - 1].Remark + '</td>';
                                    bodyRows += '</tr>';
                                }

                                // Add Total Row
                                let totalRow = '<tr><td colspan="2" style="font-weight: bold;">Total</td>';
                                totalHours.forEach((total) => {
                                    totalRow += '<td colspan="2" style="font-weight: bold; text-align: right;">' + total.toFixed(2) + '</td>';
                                });
                                totalRow += '<td>-</td>';
                                totalRow += '<td style="font-weight: bold;">' + totalWorkingHours.toFixed(2) + '</td>';
                                totalRow += '<td style="font-weight: bold;">' + totalBusinessHours.toFixed(2) + '</td>';
                                totalRow += '<td style="font-weight: bold;">' + totalDiff.toFixed(2) + '</td><td></td></tr>';

                                bodyRows += totalRow;

                                tblTimesheetSiteReportBody.append('<tr><td colspan="' + (2 + data.EmployeeList.length * 2 + 5) + '">' + bodyRows + '</td></tr>');
                            } else {
                                var row = '<tr><td colspan="13" class="text-center">NO RECORDS FOUND</td></tr>';
                                tblTimesheetSiteReportBody.append(row);
                            }
                        }
                    },
                    error: function (error) {
                        console.log('Error:', error);
                    }
                });
            }
        }
        function bindTable2() {
            debugger;
            let siteId = $("#ddlEmpSite").val() || "";
            var compId = $('#ddlCompany option:selected').val();
            var empId = $("#ddlEmployee").val() || "";
            var yearVal = $('#yearDropdown').val() || 0;
            var monthVal = $("#ddlMonth").val();
            var dataToSend = {
                siteCode: siteId,
                companyName: compId || 0,
                empId: empId,
                year: yearVal,
                month: monthVal
            };

            if (yearVal > 0 && monthVal > 0) {
                $.ajax({
                    type: 'POST',
                    url: 'AttendanceReport.aspx/GetTimesheetReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        tblTimesheetSiteReportBody.empty();
                        tblTimesheetSiteReportThead.empty();
                        if (response != null && response.d != null) {
                            var data = response.d;
                            data = JSON.parse(data);
                            if (data.EmployeeList.length > 0) {
                                count = data.EmployeeList.length;
                                let rowHead = '<tr><th class="thead1" style="width: 162px; min-width: 162px;max-width: 162px;">NAMES:</th>';
                                $.each(data.EmployeeList, function (index, item) {
                                    let rowrow = '<th class="thead1" style="width: 120px; min-width: 120px;max-width: 120px;">' + item.EmployeeName + '</th>';
                                    rowHead = rowHead + rowrow;
                                });
                                rowHead = rowHead + '<th class="thead1" style="width: 120px;">Total Hours</th>'; // Add Total Hours header
                                rowHead = rowHead + '<th colspan="4" class="thead1"></th></tr>';
                                tblTimesheetSiteReportThead.append(rowHead);

                                let someRow = '<tr><td id="nTable" colspan = "' + (data.EmployeeList.length + 7) + '" style="padding: 0;"></td></tr>';
                                tblTimesheetSiteReportBody.append(someRow);
                                let newTable = $("#nTable");
                                someRow = '';
                                someRow = '<table style="width: 100%;"><thead><tr>';
                                const noColumn = 2 + (data.EmployeeList.length * 2);
                                for (let i = 1; i <= noColumn; i++) {
                                    if (i === 1)
                                        someRow = someRow + '<th class="thead1" style="width:25px; min-width:25px;max-width:25px;">Date</th>';
                                    if (i === 2)
                                        someRow = someRow + '<th class="thead1" style="width:25px; min-width:25px;max-width:25px;">Day</th>';
                                    if (i > 2) {
                                        if (i % 2 == 0)
                                            someRow = someRow + '<th class="thead1" style="width:10px; min-width:10px;max-width:10px;">Hours</th>';
                                        else
                                            someRow = someRow + '<th class="thead1" style="width:10px; min-width:10px;max-width:10px;">Timing</th>';
                                    }
                                }
                                someRow = someRow + '<th class="thead1" style="width: ">Total Hours</th>'; // Add Total Hours column
                                someRow = someRow + '<th class="thead1" style="width: ;">Working Hours</th><th class="thead1" style="width: ">Business Hours</th><th class="thead1" style="width: ">Diff.</th><th class="thead1" style="width:">Extra Hr. Reasons</th></tr></thead>';
                                someRow = someRow + '<tbody>';
                                let noOfEmp = data.EmployeeList.length;

                                //Initialize total hours for each employee
                                let totalHours = Array(noOfEmp).fill(0);
                                let totalWorkingHours = 0;
                                let totalBusinessHours = 0;
                                let totalDiff = 0;
                                for (let d = 1; d <= data.NumOfDaysInMonth; d++) {
                                    someRow = someRow + '<tr>';
                                    let innerTableRow = '';
                                    let rowDate = data.TimesheetDetail.filter((item) => item.RowDateRank === d);
                                    innerTableRow = '<td style="width:80px; min-width: 80px;max-width: 80px;">' + rowDate[0].StrDate + '</td>' +
                                        '<td style="width:80px; min-width: 80px;max-width: 80px;"> ' + rowDate[0].Day + ' </td>';

                                    for (let k = 1; k <= noOfEmp; k++) {
                                        let empData = rowDate.filter(c => c.RowRank === k);
                                        totalHours[k - 1] += parseFloat(empData[0].StrHours || 0); // Accumulate total hours
                                        innerTableRow = innerTableRow + '<td style="width: 60px; min-width: 60px;max-width: 60px;">' + empData[0].Timings + '</td>' +
                                            '<td style="width: 60px; min-width: 60px;max-width: 60px;"> ' + empData[0].StrHours + ' </td>';
                                    }

                                    totalWorkingHours += parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0);
                                    totalBusinessHours += parseFloat(data.TimesheetDetail[0].BusinessHours || 0);
                                    if (parseFloat(rowDate[rowDate.length - 1].WorkingHours) > 0) {
                                        totalDiff += parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0) - parseFloat(data.TimesheetDetail[0].BusinessHours || 0);
                                    }
                                    innerTableRow = innerTableRow +
                                        '<td > - </td>' // Placeholder for Total Hours
                                        + '<td > ' + rowDate[rowDate.length - 1].WorkingHours + ' </td>'
                                        + '<td> ' + data.TimesheetDetail[0].BusinessHours + ' </td>'
                                        + '<td > ' + rowDate[rowDate.length - 1].HoursDifference + ' </td>'
                                        + '<td > ' + (parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0) - parseFloat(data.TimesheetDetail[0].BusinessHours || 0)).toFixed(2) + ' </td>'
                                        + '<td> ' + rowDate[rowDate.length - 1].Remark + ' </td>';

                                    someRow = someRow + innerTableRow;
                                    someRow = someRow + '</tr>';
                                }

                                // Add Total Hours Row
                                let totalRow = '<tr><td colspan="2" style="font-weight:bold;">Total</td>';
                                totalHours.forEach((total) => {
                                    totalRow += `<td colspan="2" style="font-weight:bold;text-align:right">${total.toFixed(2)}</td>`;
                                });
                                totalRow += `<td style="font-weight:bold;"> - </td>`
                                    + `<td style="font-weight:bold;">${totalWorkingHours.toFixed(2)}</td>`
                                    + `<td style="font-weight:bold;">${totalBusinessHours.toFixed(2)}</td>`
                                    + `<td style="font-weight:bold;">${totalDiff.toFixed(2)}</td><td></td></tr>`;
                                totalRow += '</tr>';
                                someRow += totalRow;

                                someRow = someRow + '</table>';
                                newTable.append(someRow);
                            }
                            else {
                                count = 0;
                                var row = '<tr>' +
                                    '<td colspan="13" class="text-center"> NO RECORDS FOUND </td>' +
                                    '</tr>';
                                tblTimesheetSiteReportBody.append(row);
                            }
                        }
                    },
                    error: function (error) {
                        console.log('Error:', error);
                    }
                });
            }
        }
        function formatAmount(inputValue) {
            var cleanValue = inputValue.replace(/,/g, '');
            var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            return formattedValue;
        }

        function getEmployee() {
            var dataToSend = {
                siteCode: $("#ddlEmpSite").val() || "",
                month: $("#ddlMonth").val() || 0,
                year: $("#yearDropdown").val() || 0
            };
            $.ajax({
                type: 'POST',
                url: 'AttendanceReport.aspx/GetEmployeeForDropdown',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        const ddlEmp = $('#ddlEmployee');
                        $('#ddlEmployee').empty();
                        ddlEmp.append($('<option>', {
                            value: '',
                            text: 'Select an option'
                        }));
                        $.each(data, function (index, item) {
                            ddlEmp.append($('<option>', {
                                value: item.EmpId,
                                text: item.EmpName
                            }));
                        });
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function getSiteList11() {
            var SiteCode = { sessionSiteCode };
            $.ajax({
                type: 'POST',
                url: 'AttendanceReport.aspx/GetSiteBySiteId',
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
        function getSiteList() {
            var SiteCode = sessionSiteCode; // Ensure sessionSiteCode is defined and not null/undefined
            $.ajax({
                type: 'POST',
                url: 'AttendanceReport.aspx/GetSiteBySiteId',
                data: JSON.stringify({ SiteCode: SiteCode }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response && response.d) {
                        var data = $.parseJSON(response.d);
                        if (data.length > 0) {
                            populateDropdown(data);
                        } else {
                            console.log('No data found.');
                        }
                    }
                },
                error: function (xhr, status, error) {
                    console.log('Error:', xhr.responseText || status);
                }
            });
        }

        function populateDropdown(data) {
            const dropdown = $('#ddlEmpSite');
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

