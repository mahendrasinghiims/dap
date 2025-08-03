<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="TimesheetReport.aspx.cs" Inherits="IMS.Report.TimesheetReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%------------------- Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
        rel="stylesheet">
    <script type="text/javascript"
        src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <script src="../Scripts/commonReport.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.3.js" integrity="sha256-nQLuAZGRRcILA+6dMBOvcRh5Pe310sBpanc6+QBmyVM=" crossorigin="anonymous"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
    <%------------------- Toggle Reports-----------------%>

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
                <li class="active">Timesheet Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Timesheet Report</h3>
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
                                        <label for="Company" title="Company" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Company</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCompany">
                                            </select>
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
                                                onchange="bindTables()">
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
                                                onclick=" bindTables()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive tbl_Timesheet" style="height: 100%;">
                                    <table id="tblTimesheetSiteReport"
                                        class="tblTimesheetSiteReport table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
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

        const tblTimesheetSiteReportBody = $('#tblTimesheetSiteReport tbody');
        const tblTimesheetSiteReport = $("#tblTimesheetSiteReport");
        const tblFuelCommissionDailyReportBody = $('#tblFuelCommissionDailyReport tbody');
        const tblFuelCommissionDailyReport = $("#tblFuelCommissionDailyReport");

        const tblTimesheetSiteReportThead = $('#tblTimesheetSiteReport thead');

        debugger;
        var sessionSiteCode = '<%= Session["SId"] %>';

        $(document).ready(function () {
            bindYear();
            getCompantList();
            $('#ddlCompany').change(function () {
                getSiteByCompany();
                if ($('#ddlCompany').val() > 0) {
                    getEmployee();
                }
            });
            $('#ddlSite').change(function () {
                if ($('#ddlSite').val() !== '') {
                    getEmployee();
                }
            });
            $("#btnExport").click(function () {
                if (confirm("Are you sure you want to download this report?")) {
                    let table = "";
                    table = document.getElementsByClassName("tblTimesheetSiteReport");
                    if (count > 0) {
                        TableToExcel.convert(table[0], {
                            name: `Timesheet.xlsx`,
                            sheet: {
                                name: 'Timesheet Report'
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
        function getCompantList() {
            debugger;
            $.ajax({
                type: 'POST',
                url: 'TimesheetReport.aspx/GetCompanyForDropdown',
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
            debugger;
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
                companyId: parseInt($('#ddlCompany option:selected').val(), 10),
                year: parseInt($("#yearDropdown").val() || 10),
                month: parseInt($("#ddlMonth").val() || 10)
            };
            $.ajax({
                type: 'POST',
                url: 'TimesheetReport.aspx/GetSiteByCompanyNameForDropdown',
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
                    value: item.SiteCode,
                    text: item.SiteName
                }));
            });
        }
        function bindTables() {
            let siteId = $("#ddlSite").val() || "";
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
                    url: 'TimeSheetReport.aspx/GetTimesheetReport',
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
                                headerRow += '<th class="thead1" style="width: 80px;">Date</th>';
                                headerRow += '<th class="thead1" style="width: 80px;">Day</th>';
                                $.each(data.EmployeeList, function (index, item) {
                                    headerRow += '<th class="thead1" colspan="2" style="width: 120px;">' + item.EmployeeName + '</th>';
                                });

                                if (siteId !== "") {
                                    headerRow += '<th class="thead1" style="width: 80px;">Total Hours</th>';
                                    headerRow += '<th class="thead1" style="width: 80px;">Working Hours</th>';
                                    headerRow += '<th class="thead1" style="width: 80px;">Business Hours</th>';
                                    headerRow += '<th class="thead1" style="width: 80px;">Diff.</th>';
                                    headerRow += '<th class="thead1" style="width: 100px;">Extra Hr. Reasons</th>';
                                }
                                headerRow += '</tr>';

                                // Sub-header row
                                let subHeaderRow = '<tr>';
                                subHeaderRow += '<th class="thead1"></th><th class="thead1"></th>';
                                for (let i = 0; i < data.EmployeeList.length; i++) {
                                    subHeaderRow += '<th class="thead1" style="width: 60px;">Timing</th>';
                                    subHeaderRow += '<th class="thead1" style="width: 60px;">Hours</th>';
                                }

                                if (siteId !== "") {
                                    subHeaderRow += '<th></th><th></th><th></th><th></th><th></th>';
                                }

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
                                    bodyRows += '<td style="width: 80px;">' + rowDate[0].StrDate + '</td>';
                                    bodyRows += '<td style="width: 80px;">' + rowDate[0].Day + '</td>';

                                    for (let k = 1; k <= data.EmployeeList.length; k++) {
                                        let empData = rowDate.filter(c => c.RowRank === k);
                                        //totalHours[k - 1] += parseFloat(empData[0].StrHours || 0);

                                        if (empData[0].StrHours) {
                                            let [hrStr, minStr] = empData[0].StrHours.toString().split('.');
                                            let hrs = parseInt(hrStr) || 0;
                                            let mins = parseInt(minStr) || 0;

                                            // Convert things like .3 to 30 mins properly
                                            if (minStr && minStr.length === 1) mins = parseInt(minStr) * 10;
                                            else if (minStr && minStr.length === 2 && parseInt(minStr) > 59) mins = Math.round((parseFloat("0." + minStr) * 60));

                                            let totalMins = hrs * 60 + mins;
                                            totalHours[k - 1] += totalMins;
                                        }



                                        bodyRows += '<td style="width: 60px;">' + empData[0].Timings + '</td>';
                                        bodyRows += '<td style="width: 60px;">' + empData[0].StrHours + '</td>';
                                    }

                                    if (siteId !== "") {
                                        totalWorkingHours += parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0);
                                        totalBusinessHours += parseFloat(data.TimesheetDetail[0].BusinessHours || 0);
                                        if (parseFloat(rowDate[rowDate.length - 1].WorkingHours) > 0) {
                                            totalDiff += parseFloat(data.TimesheetDetail[0].BusinessHours || 0) - parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0);
                                        }

                                        bodyRows += '<td>-</td>';
                                        bodyRows += '<td>' + rowDate[rowDate.length - 1].WorkingHours + '</td>';
                                        bodyRows += '<td>' + data.TimesheetDetail[0].BusinessHours + '</td>';
                                        bodyRows += '<td>' + (parseFloat(rowDate[rowDate.length - 1].WorkingHours || 0) - parseFloat(data.TimesheetDetail[0].BusinessHours || 0)).toFixed(2) + '</td>';
                                        bodyRows += '<td>' + rowDate[rowDate.length - 1].Remark + '</td>';
                                    }

                                    bodyRows += '</tr>';
                                }

                                // Add Total Row
                                let totalRow = '<tr><td colspan="2" style="font-weight: bold;">Total</td>';
                                //totalHours.forEach((total) => {
                                //    totalRow += '<td colspan="2" style="font-weight: bold; text-align: right;">' + total.toFixed(2) + '</td>';
                                //});

                                totalHours.forEach((totalMins) => {
                                    let totalHrs = Math.floor(totalMins / 60);
                                    let remMins = totalMins % 60;
                                    let decimalHours = totalHrs + (remMins / 60);
                                    totalRow += '<td colspan="2" style="font-weight: bold; text-align: right;">' + decimalHours.toFixed(2) + '</td>';
                                });


                                if (siteId !== "") {
                                    totalRow += '<td>-</td>';
                                    totalRow += '<td style="font-weight: bold;">' + totalWorkingHours.toFixed(2) + '</td>';
                                    totalRow += '<td style="font-weight: bold;">' + totalBusinessHours.toFixed(2) + '</td>';
                                    totalRow += '<td style="font-weight: bold;">' + totalDiff.toFixed(2) + '</td>';
                                    totalRow += '<td></td>';
                                }
                                totalRow += '</tr>';

                                bodyRows += totalRow;

                                let summaryCols = siteId !== "" ? 5 : 0;
                                let totalColspan = 2 + data.EmployeeList.length * 2 + summaryCols;

                                tblTimesheetSiteReportBody.append('<tr><td colspan="' + totalColspan + '">' + bodyRows + '</td></tr>');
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
        function formatAmount(inputValue) {
            var cleanValue = inputValue.replace(/,/g, '');
            var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            return formattedValue;
        }

        function getEmployee() {
            var dataToSend = {
                companyName: $('ddlCompany option:selected').val() || 0,
                siteCode: $('#ddlSite').val() || "",
            };
            $.ajax({
                type: 'POST',
                url: 'TimesheetReport.aspx/GetEmployeeForDropdown',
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
