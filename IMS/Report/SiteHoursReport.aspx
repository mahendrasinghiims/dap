<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SiteHoursReport.aspx.cs" Inherits="IMS.Report.SiteHoursReport" %>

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
                <li class="active">Site Hours Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Site Hours Report</h3>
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
                                        <label for="Site" title="Site" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite">
                                            </select>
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
                                    <div class="row mb-3 col-sm-4">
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


        var sessionSiteCode = '<%= Session["SId"] %>';

        $(document).ready(function () {
            bindYear();
            $('#ddlSite').change(function () {
                if ($('#ddlSite').val() !== '') {
                    getEmployee();
                }
            });
            $("#btnExport").click(function () {
                if (confirm("Are you sure you want to download this report?")) {
                    let table = "";
                    table = document.getElementsByClassName("tableTimeSheet");
                    if (count > 0) {
                        TableToExcel.convert(table[0], {
                            name: `SiteHoursReport.xlsx`,
                            sheet: {
                                name: 'Site Hours Report'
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
                table = document.getElementsByClassName("tbl_Timesheet")[0];
                customHeading = siteName + ' Site Hours Report';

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
        function bindTable() {
            let siteId = $("#ddlSite").val() || "";
            var empId = $("#ddlEmployee").val() || "";
            var yearVal = $('#yearDropdown').val() || 0;
            var monthVal = $("#ddlMonth").val();

            function convertTimeToMinutes(timeStr) {
                if (!timeStr) return 0;
                let [h, m] = timeStr.toString().split('.');
                let hours = parseInt(h) || 0;
                let minutes = parseInt(m) || 0;
                if (m && m.length === 1) minutes = parseInt(m) * 10;
                else if (m && m.length === 2 && parseInt(m) > 59) minutes = Math.round(parseFloat("0." + m) * 60);
                return (hours * 60 + minutes);
            }

            function formatMinutesAsDecimal(mins) {
                let hrs = Math.floor(mins / 60);
                let rem = mins % 60;
                return (hrs + rem / 60).toFixed(2);
            }

            var dataToSend = {
                siteCode: siteId,
                empId: empId,
                year: yearVal,
                month: monthVal
            };

            if (yearVal > 0 && monthVal > 0) {
                $.ajax({
                    type: 'POST',
                    url: 'SiteHoursReport.aspx/GetTimesheetReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        tblTimesheetSiteReportBody.empty();
                        tblTimesheetSiteReportThead.empty();
                        
                        if (response && response.d) {
                            var data = JSON.parse(response.d);
                            count = data.EmployeeList.length;
                            if (data.EmployeeList.length > 0) {
                                const empCount = data.EmployeeList.length;
                                const totalColumns = 2 + (empCount * 2) + 4;

                                // 🔹 Header Row 1: NAMES
                                let rowHead = '<tr>';
                                rowHead += '<th class="thead1" colspan="' + totalColumns + '" style="text-align:left;">NAMES:</th>';
                                rowHead += '</tr>';

                                // 🔹 Header Row 2: Employee Names
                                let employeeHeaderRow = '<tr>';
                                employeeHeaderRow += '<th class="thead1" style="width: 80px;">Date</th>';
                                employeeHeaderRow += '<th class="thead1" style="width: 80px;">Day</th>';
                                data.EmployeeList.forEach(emp => {
                                    employeeHeaderRow += '<th class="thead1" colspan="2" style="width: 120px;">' + emp.EmployeeName + '</th>';
                                });
                                employeeHeaderRow += '<th class="thead1" style="width: 80px;">Working Hours</th>';
                                employeeHeaderRow += '<th class="thead1" style="width: 80px;">Business Hours</th>';
                                employeeHeaderRow += '<th class="thead1" style="width: 80px;">Diff.</th>';
                                employeeHeaderRow += '<th class="thead1" style="width: 120px;">Extra Hr. Reasons</th>';
                                employeeHeaderRow += '</tr>';

                                // 🔹 Header Row 3: Timing & Hours
                                let subHeaderRow = '<tr>';
                                subHeaderRow += '<th class="thead1"></th><th class="thead1"></th>';
                                for (let i = 0; i < empCount; i++) {
                                    subHeaderRow += '<th class="thead1" style="width: 60px;">Timing</th>';
                                    subHeaderRow += '<th class="thead1" style="width: 60px;">Hours</th>';
                                }
                                subHeaderRow += '<th class="thead1"></th><th class="thead1"></th><th class="thead1"></th><th class="thead1"></th>';
                                subHeaderRow += '</tr>';

                                tblTimesheetSiteReportThead.append(rowHead + employeeHeaderRow + subHeaderRow);

                                // 🔹 Body Rows
                                let bodyHtml = '';
                                let totalEmpMinutes = Array(empCount).fill(0);
                                let totalWorkingMinutes = 0;
                                let totalBusinessMinutes = 0;
                                let totalDiffMinutes = 0;

                                for (let d = 1; d <= data.NumOfDaysInMonth; d++) {
                                    let dayData = data.TimesheetDetail.filter(item => item.RowDateRank === d);
                                    if (!dayData || dayData.length === 0) continue;

                                    bodyHtml += '<tr>';
                                    bodyHtml += '<td>' + dayData[0].StrDate + '</td>';
                                    bodyHtml += '<td>' + dayData[0].Day + '</td>';

                                    for (let k = 1; k <= empCount; k++) {
                                        let empData = dayData.find(c => c.RowRank === k);
                                        let minutes = convertTimeToMinutes(empData?.StrHours);
                                        totalEmpMinutes[k - 1] += minutes;

                                        bodyHtml += '<td>' + (empData?.Timings || '') + '</td>';
                                        bodyHtml += '<td>' + (empData?.StrHours || '') + '</td>';
                                    }

                                    let workingMins = convertTimeToMinutes(dayData[dayData.length - 1].WorkingHours);
                                    let businessMins = convertTimeToMinutes(data.TimesheetDetail[0].BusinessHours);
                                    let diffMins = workingMins - businessMins;

                                    totalWorkingMinutes += workingMins;
                                    totalBusinessMinutes += businessMins;
                                    totalDiffMinutes += diffMins;

                                    bodyHtml += '<td>' + formatMinutesAsDecimal(workingMins) + '</td>';
                                    bodyHtml += '<td>' + formatMinutesAsDecimal(businessMins) + '</td>';
                                    bodyHtml += '<td>' + formatMinutesAsDecimal(diffMins) + '</td>';
                                    bodyHtml += '<td>' + (dayData[dayData.length - 1].Remark || '') + '</td>';
                                    bodyHtml += '</tr>';
                                }

                                // 🔹 Total Row
                                bodyHtml += '<tr style="font-weight:bold;background:#f0f0f0;">';
                                bodyHtml += '<td></td><td>Total</td>';
                                totalEmpMinutes.forEach(totalMins => {
                                    bodyHtml += '<td></td><td>' + formatMinutesAsDecimal(totalMins) + '</td>';
                                });
                                bodyHtml += '<td>' + formatMinutesAsDecimal(totalWorkingMinutes) + '</td>';
                                bodyHtml += '<td>' + formatMinutesAsDecimal(totalBusinessMinutes) + '</td>';
                                bodyHtml += '<td>' + formatMinutesAsDecimal(totalDiffMinutes) + '</td>';
                                bodyHtml += '<td></td></tr>';

                                tblTimesheetSiteReportBody.append(bodyHtml);
                            } else {
                                tblTimesheetSiteReportBody.append('<tr><td colspan="13" class="text-center">NO RECORDS FOUND</td></tr>');
                            }
                        }
                    },
                    error: function (error) {
                        console.log("Error:", error);
                    }
                });
            }
        }
        function bindTable3() {
            let siteId = $("#ddlSite").val() || "";
            var empId = $("#ddlEmployee").val() || "";
            var yearVal = $('#yearDropdown').val() || 0;
            var monthVal = $("#ddlMonth").val();

            // Utility: convert "8.30" to minutes
            function convertTimeToMinutes(timeStr) {
                if (!timeStr) return 0;
                let [h, m] = timeStr.toString().split('.');
                let hours = parseInt(h) || 0;
                let minutes = parseInt(m) || 0;

                if (m && m.length === 1) minutes = parseInt(m) * 10;
                else if (m && m.length === 2 && parseInt(m) > 59) minutes = Math.round(parseFloat("0." + m) * 60);

                return (hours * 60 + minutes);
            }

            // Utility: convert total minutes to HH.MM format
            function formatMinutesAsDecimal(mins) {
                let hrs = Math.floor(mins / 60);
                let rem = mins % 60;
                return (hrs + rem / 60).toFixed(2);
            }

            var dataToSend = {
                siteCode: siteId,
                empId: empId,
                year: yearVal,
                month: monthVal
            };

            if (yearVal > 0 && monthVal > 0) {
                $.ajax({
                    type: 'POST',
                    url: 'SiteHoursReport.aspx/GetTimesheetReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        tblTimesheetSiteReportBody.empty();
                        tblTimesheetSiteReportThead.empty();

                        if (response != null && response.d != null) {
                            var data = JSON.parse(response.d);
                            count = data.EmployeeList.length;
                            if (data.EmployeeList.length > 0) {
                                let rowHead = '<tr><th class="thead1" style="width: 162px;">NAMES:</th>';
                                $.each(data.EmployeeList, function (index, item) {
                                    rowHead += '<th class="thead1" style="width: 120px;">' + item.EmployeeName + '</th>';
                                });
                                rowHead += '<th colspan="4" class="thead1"></th></tr>';
                                tblTimesheetSiteReportThead.append(rowHead);

                                let someRow = '<tr><td id="nTable" colspan="' + (data.EmployeeList.length + 6) + '" style="padding: 0;"></td></tr>';
                                tblTimesheetSiteReportBody.append(someRow);

                                let newTable = $("#nTable");
                                someRow = '';
                                someRow += '<table style="width: 100%;"><thead><tr>';

                                const noColumn = 2 + (data.EmployeeList.length * 2);

                                for (let i = 1; i <= noColumn; i++) {
                                    if (i === 1)
                                        someRow += '<th class="thead1" style="width:25px;">Date</th>';
                                    else if (i === 2)
                                        someRow += '<th class="thead1" style="width:25px;">Day</th>';
                                    else {
                                        if (i % 2 == 1)
                                            someRow += '<th class="thead1" style="width:10px;">Timing</th>';
                                        else
                                            someRow += '<th class="thead1" style="width:10px;">Hours</th>';
                                    }
                                }

                                someRow += '<th class="thead1">Working Hours</th><th class="thead1">Business Hours</th><th class="thead1">Diff.</th><th class="thead1">Extra Hr. Reasons</th></tr></thead>';
                                someRow += '<tbody>';

                                let noOfEmp = data.EmployeeList.length;
                                let totalHoursPerEmp = new Array(noOfEmp).fill(0);
                                let totalWorkingMinutes = 0;
                                let totalBusinessMinutes = 0;
                                let totalDiffMinutes = 0;

                                for (let d = 1; d <= data.NumOfDaysInMonth; d++) {
                                    someRow += '<tr>';
                                    let innerTableRow = '';
                                    let rowDate = data.TimesheetDetail.filter(item => item.RowDateRank === d);

                                    innerTableRow += '<td style="width:80px;">' + rowDate[0].StrDate + '</td>';
                                    innerTableRow += '<td style="width:80px;">' + rowDate[0].Day + '</td>';

                                    for (let k = 1; k <= noOfEmp; k++) {
                                        let empData = rowDate.find(c => c.RowRank === k);
                                        let minutes = convertTimeToMinutes(empData?.StrHours);
                                        totalHoursPerEmp[k - 1] += minutes;

                                        innerTableRow += '<td style="width: 60px;">' + (empData?.Timings || '') + '</td>';
                                        innerTableRow += '<td style="width: 60px;">' + (empData?.StrHours || '') + '</td>';
                                    }

                                    let workingMins = convertTimeToMinutes(rowDate[rowDate.length - 1].WorkingHours);
                                    let businessMins = convertTimeToMinutes(data.TimesheetDetail[0].BusinessHours);
                                    let diffMins = workingMins - businessMins;

                                    totalWorkingMinutes += workingMins;
                                    totalBusinessMinutes += businessMins;
                                    totalDiffMinutes += diffMins;

                                    innerTableRow += '<td>' + formatMinutesAsDecimal(workingMins) + '</td>';
                                    innerTableRow += '<td>' + formatMinutesAsDecimal(businessMins) + '</td>';
                                    innerTableRow += '<td>' + formatMinutesAsDecimal(diffMins) + '</td>';
                                    innerTableRow += '<td>' + (rowDate[rowDate.length - 1].Remark || '') + '</td>';

                                    someRow += innerTableRow + '</tr>';
                                }

                                // Add Total Row
                                someRow += '<tr style="font-weight:bold; background-color:#f0f0f0;">';
                                someRow += '<td></td><td>Total</td>';

                                for (let i = 0; i < noOfEmp; i++) {
                                    someRow += '<td></td><td>' + formatMinutesAsDecimal(totalHoursPerEmp[i]) + '</td>';
                                }

                                someRow += '<td>' + formatMinutesAsDecimal(totalWorkingMinutes) + '</td>';
                                someRow += '<td>' + formatMinutesAsDecimal(totalBusinessMinutes) + '</td>';
                                someRow += '<td>' + formatMinutesAsDecimal(totalDiffMinutes) + '</td>';
                                someRow += '<td></td></tr>';

                                someRow += '</tbody></table>';
                                newTable.append(someRow);
                            } else {
                                let row = '<tr><td colspan="13" class="text-center"> NO RECORDS FOUND </td></tr>';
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
            let siteId = $("#ddlSite").val() || "";
            var empId = $("#ddlEmployee").val() || "";
            var yearVal = $('#yearDropdown').val() || 0;
            var monthVal = $("#ddlMonth").val();

            var dataToSend = {
                siteCode: siteId,
                empId: empId,
                year: yearVal,
                month: monthVal
            };

            if (yearVal > 0 && monthVal > 0) {
                $.ajax({
                    type: 'POST',
                    url: 'SiteHoursReport.aspx/GetTimesheetReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        tblTimesheetSiteReportBody.empty();
                        tblTimesheetSiteReportThead.empty();

                        if (response != null && response.d != null) {
                            var data = JSON.parse(response.d);

                            if (data.EmployeeList.length > 0) {
                                let rowHead = '<tr><th class="thead1" style="width: 162px; min-width: 162px;max-width: 162px;">NAMES:</th>';
                                $.each(data.EmployeeList, function (index, item) {
                                    rowHead += '<th class="thead1" style="width: 120px; min-width: 120px;max-width: 120px;">' + item.EmployeeName + '</th>';
                                });
                                rowHead += '<th colspan="4" class="thead1"></th></tr>';
                                tblTimesheetSiteReportThead.append(rowHead);

                                let someRow = '<tr><td id="nTable" colspan="' + (data.EmployeeList.length + 6) + '" style="padding: 0;"></td></tr>';
                                tblTimesheetSiteReportBody.append(someRow);

                                let newTable = $("#nTable");
                                someRow = '';
                                someRow += '<table style="width: 100%;"><thead><tr>';

                                const noColumn = 2 + (data.EmployeeList.length * 2);

                                for (let i = 1; i <= noColumn; i++) {
                                    if (i === 1)
                                        someRow += '<th class="thead1" style="width:25px; min-width:25px;max-width:25px;">Date</th>';
                                    else if (i === 2)
                                        someRow += '<th class="thead1" style="width:25px; min-width:25px;max-width:25px;">Day</th>';
                                    else {
                                        if (i % 2 == 1)
                                            someRow += '<th class="thead1" style="width:10px; min-width:10px;max-width:10px;">Timing</th>';
                                        else
                                            someRow += '<th class="thead1" style="width:10px; min-width:10px;max-width:10px;">Hours</th>';
                                    }
                                }

                                someRow += '<th class="thead1">Working Hours</th><th class="thead1">Business Hours</th><th class="thead1">Diff.</th><th class="thead1">Extra Hr. Reasons</th></tr></thead>';
                                someRow += '<tbody>';

                                let noOfEmp = data.EmployeeList.length;
                                let totalHoursPerEmp = new Array(noOfEmp).fill(0);
                                let totalWorkingHours = 0;
                                let totalBusinessHours = 0;
                                let totalDiff = 0;

                                for (let d = 1; d <= data.NumOfDaysInMonth; d++) {
                                    someRow += '<tr>';
                                    let innerTableRow = '';
                                    let rowDate = data.TimesheetDetail.filter(item => item.RowDateRank === d);

                                    innerTableRow += '<td style="width:80px;">' + rowDate[0].StrDate + '</td>';
                                    innerTableRow += '<td style="width:80px;">' + rowDate[0].Day + '</td>';

                                    for (let k = 1; k <= noOfEmp; k++) {
                                        let empData = rowDate.find(c => c.RowRank === k);
                                        let hourVal = parseFloat(empData?.StrHours || 0);
                                        totalHoursPerEmp[k - 1] += hourVal;

                                        innerTableRow += '<td style="width: 60px;">' + (empData?.Timings || '') + '</td>';
                                        innerTableRow += '<td style="width: 60px;">' + (empData?.StrHours || '') + '</td>';
                                    }

                                    let workingHr = parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0);
                                    let businessHr = parseFloat(data.TimesheetDetail[0].BusinessHours || 0);
                                    let diff = workingHr - businessHr;

                                    totalWorkingHours += workingHr;
                                    totalBusinessHours += businessHr;
                                    totalDiff += diff;

                                    innerTableRow += '<td>' + workingHr.toFixed(2) + '</td>';
                                    innerTableRow += '<td>' + businessHr.toFixed(2) + '</td>';
                                    innerTableRow += '<td>' + diff.toFixed(2) + '</td>';
                                    innerTableRow += '<td>' + (rowDate[rowDate.length - 1].Remark || '') + '</td>';

                                    someRow += innerTableRow + '</tr>';
                                }

                                // ✅ Add Total Row
                                someRow += '<tr style="font-weight:bold; background-color:#f0f0f0;">';
                                someRow += '<td></td><td>Total</td>';

                                for (let i = 0; i < noOfEmp; i++) {
                                    someRow += '<td></td><td>' + totalHoursPerEmp[i].toFixed(2) + '</td>';
                                }

                                someRow += '<td>' + totalWorkingHours.toFixed(2) + '</td>';
                                someRow += '<td>' + totalBusinessHours.toFixed(2) + '</td>';
                                someRow += '<td>' + totalDiff.toFixed(2) + '</td>';
                                someRow += '<td></td></tr>';

                                someRow += '</tbody></table>';
                                newTable.append(someRow);
                            } else {
                                let row = '<tr><td colspan="13" class="text-center"> NO RECORDS FOUND </td></tr>';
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
        function bindTable1() {
            let siteId = $("#ddlSite").val() || "";
            // var compId = $('#ddlCompany option:selected').val();
            var empId = $("#ddlEmployee").val() || "";
            var yearVal = $('#yearDropdown').val() || 0;
            var monthVal = $("#ddlMonth").val();
            var dataToSend = {
                siteCode: siteId,
                empId: empId,
                year: yearVal,
                month: monthVal
            };

            if (yearVal > 0 && monthVal > 0) {
                $.ajax({
                    type: 'POST',
                    url: 'SiteHoursReport.aspx/GetTimesheetReport',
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
                                let rowHead = '<tr><th class="thead1" style="width: 162px; min-width: 162px;max-width: 162px;">NAMES:</th>';
                                $.each(data.EmployeeList, function (index, item) {
                                    let rowrow = '<th class="thead1" style="width: 120px; min-width: 120px;max-width: 120px;">' + item.EmployeeName + '</th>';
                                    rowHead = rowHead + rowrow;
                                });
                                rowHead = rowHead + '<th colspan="4" class="thead1"></th></tr>';
                                tblTimesheetSiteReportThead.append(rowHead);

                                let someRow = '<tr><td id="nTable" colspan = "' + (data.EmployeeList.length + 6) + '" style="padding: 0;"></td></tr>';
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
                                someRow = someRow + '<th class="thead1" style="width: ;">Working Hours</th><th class="thead1" style="width: ">Business Hours</th><th class="thead1" style="width: ">Diff.</th><th class="thead1" style="width:">Extra Hr. Reasons</th></tr></thead>';
                                someRow = someRow + '<tbody>';
                                let noOfEmp = data.EmployeeList.length;

                                for (let d = 1; d <= data.NumOfDaysInMonth; d++) {
                                    someRow = someRow + '<tr>';
                                    let innerTableRow = '';
                                    let rowDate = data.TimesheetDetail.filter((item) => item.RowDateRank === d)
                                    innerTableRow = '<td style="width:80px; min-width: 80px;max-width: 80px;">' + rowDate[0].StrDate + '</td>' +
                                        '<td style="width:80px; min-width: 80px;max-width: 80px;"> ' + rowDate[0].Day + ' </td>';

                                    for (let k = 1; k <= noOfEmp; k++) {
                                        let empData = rowDate.filter(c => c.RowRank === k);
                                        debugger;
                                        innerTableRow = innerTableRow + '<td style="width: 60px; min-width: 60px;max-width: 60px;">' + empData[0].Timings + '</td>' +
                                            '<td style="width: 60px; min-width: 60px;max-width: 60px;"> ' + empData[0].StrHours + ' </td>';
                                    }

                                    innerTableRow = innerTableRow +
                                        '<td > ' + rowDate[rowDate.length - 1].WorkingHours + ' </td>'
                                        + '<td> ' + data.TimesheetDetail[0].BusinessHours + ' </td>'
                                        + '<td class="report-diff"> ' + rowDate[rowDate.length - 1].HoursDifference + ' </td>'
                                        + '<td> ' + rowDate[rowDate.length - 1].Remark + ' </td>';

                                    someRow = someRow + innerTableRow;
                                    someRow = someRow + '</tr>';
                                }
                                someRow = someRow + '</table>';
                                newTable.append(someRow);

                                count = someRow.length;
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
                companyName: 0,
                siteCode: $("#ddlSite").val() || "",
            };
            $.ajax({
                type: 'POST',
                url: 'SiteHoursReport.aspx/GetEmployeeForDropdown',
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

    </script>
</asp:Content>
