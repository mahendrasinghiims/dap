<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="PayrollReport.aspx.cs" Inherits="IMS.Report.PayrollReport" %>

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
                <li class="active">Payroll Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Payroll Report</h3>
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
                                        <div class="col-sm-10" style="margin-left: 17%;">
                                            <input type="button" title="Search" id="btnSearch"
                                                onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive" style="height: 100%;">
                                    <table id="tblReport" class="table table-striped table-hover table-bordered table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th style="text-align: center" class="thead1">#</th>
                                                <th style="text-align: center" class="thead1">Company</th>
                                                <th style="text-align: center" class="thead1">Site</th>
                                                <th style="text-align: center" class="thead1">Year</th>
                                                <th style="text-align: center" class="thead1">Month</th>
                                                <th style="text-align: center" class="thead1">Employee Name</th>
                                                <th style="text-align: center" class="thead1">Month Hours</th>
                                                <th style="text-align: center" class="thead1">Wage Rate</th>
                                                <th style="text-align: center" class="thead1">Incentives</th>
                                                <th style="text-align: center" class="thead1">Amount</th>
                                                <th style="text-align: center" class="thead1">Payroll Hours	</th>
                                                <th style="text-align: center" class="thead1">OT Hours</th>
                                                <th style="text-align: center" class="thead1">Stat 1.5 Hours</th>
                                                <th style="text-align: center" class="thead1">Stat Hours</th>
                                                <th style="text-align: center" class="thead1">Payroll Amount</th>
                                                <th style="text-align: center" class="thead1">Tax</th>
                                                <%--                                                <th style="text-align: center" class="thead1">Amount To Be Paid</th>--%>
                                                <th style="text-align: center" class="thead1">Personal Loan</th>
                                                <th style="text-align: center" class="thead1">Advance</th>
                                                <th style="text-align: center" class="thead1">Difference</th>
                                                <th style="text-align: center" class="thead1">Final Adjustment</th>
                                                <th style="text-align: center" class="thead1">Cash Rate</th>
                                                <th style="text-align: center" class="thead1">Cash Payment</th>
                                                <th style="text-align: center" class="thead1">Balance To Be Pay</th>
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
                <div id="dialog" class="modal" style="display: none;max-height: 600px;height: 600px;overflow-y: auto;">
                    <div class="modal-dialog">
                        <div class="modal-content">

                            <!-- Modal Header -->
                            <div class="modal-header">
                                <h4 class="modal-title">Attendance Details</h4>
                                <button type="button" id="btnDismiss" class="close" data-dismiss="modal">&times;</button>
                            </div>

                            <!-- Modal Body -->
                            <div class="modal-body">
                                <table id="tbl_rpt" class="table scrolltable">
                                    <thead>
                                    </thead>
                                    <tbody>
                                    </tbody>
                                </table>
                            </div>

                            <!-- Modal Footer -->
                            <div class="modal-footer">
                                <button type="button"  id="btnDismiss1" class="btn btn-secondary" data-dismiss="modal">Close</button>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

        </section>

    </div>

    <script type="text/javascript">

        const tblReportBody = $('#tblReport tbody');
        const tblReportReport = $("#tblReport");
        var sessionSiteCode = '<%= Session["SId"] %>';

        $(document).ready(function () {
            bindYear();
            getCompantList();
            $('#ddlCompany').change(function () {
                getSiteByCompany();
                if ($('#ddlCompany').val() !== '') {
                    getEmployee();
                }
                bindTable();
            });
            $('#ddlSite').change(function () {
                if ($('#ddlSite').val() !== '') {
                    getEmployee();
                }
                bindTable();
            });
            $("#btnDismiss").on("click", function () {
                $("#dialog").hide();
            });
            $("#btnDismiss1").on("click", function () {
                $("#dialog").hide();
            });
        });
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
                url: 'PayrollReport.aspx/GetCompanyForDropdown',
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
                url: 'PayrollReport.aspx/GetSiteByCompanyNameForDropdown',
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
        function bindTable() {
            debugger;
            tblReportBody.empty();
            let payrollCompId = $("#ddlCompany").val();
            var compId = $("#ddlSite").val();
            var yearVal = $('#yearDropdown').val() || 0;
            var monthVal = $("#ddlMonth").val();
            var employeeId = $("#ddlEmployee").val() || "";
            var dataToSend = {
                payrollCompanyId: payrollCompId,
                year: yearVal,
                month: monthVal,
                CompId: compId,
                empId: employeeId
            };
            debugger;
            if (yearVal > 0 && monthVal > 0) {
                $.ajax({
                    type: 'POST',
                    url: 'PayrollReport.aspx/GetPayrollReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        tblReportBody.empty();
                        if (response != null && response.d != null) {
                            var data = response.d;
                            data = $.parseJSON(data);
                            if (data.length > 0) {
                                $.each(data, function (index, item) {
                                    var row = '<tr>' +
                                        '<td style="text-align:center">' + (index + 1) + '</td>' +
                                        '<td style="text-align:center">' + item.PayrollCompanyName + '</td>' +
                                        '<td style="text-align:center">' + item.Sitename + '</td>' +
                                        '<td style="text-align:center">' + item.StatementYear + '</td>' +
                                        '<td style="text-align:center">' + item.Months + '</td>' +
                                        '<td style="text-align:center">' + item.EmpName + '</td>' +
                                        '<td style="text-align:center" id="lblMonthHrs">' + item.MonthHours.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.WageRate.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.Incentives.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.TotalAmount.toFixed(2) + '</td>' +
                                        /*'<td style="text-align:right">' + item.PayrollRate + '</td>' +*/
                                        '<td style="text-align:right">' + item.PayrollHours.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.OTHours.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.Stathrs_1_5.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.Stathrs.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.PayrollAmount.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.TaxAmount.toFixed(2) + '</td>' +
                                        //'<td style="text-align:right">' + item.AmountToBePaid.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.PersonalLoan.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.Advance.toFixed(2) + '</td>' +
                                        '<td style="text-align:right" class="report-diff">' + item.Difference.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.FinalAdjustment.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.CashRate.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + item.CashPayment.toFixed(2) + '</td>' +
                                        '<td style="text-align:right">' + (item.BalanceToBePay || 0).toFixed(2) + '</td>' +

                                        '<td style="text-align:right; display:none"><label>' + item.EmpId + '</label></td>' +
                                        '</tr>';
                                    tblReportBody.append(row);
                                });
                            }
                            else {
                                var row = '<tr>' +
                                    '<td colspan="30" class="text-center"> NO RECORDS FOUND </td>' +
                                    '</tr>';
                                tblReportBody.append(row);
                            }

                        }
                    },
                    error: function (error) {
                        console.log('Error:', error);
                    }
                });
            }
            else {
                var row = '<tr>' +
                    '<td colspan="30" class="text-center"> NO RECORDS FOUND </td>' +
                    '</tr>';
                tblReportBody.append(row);
            }
        }
        function formatAmount(inputValue) {
            var cleanValue = inputValue.replace(/,/g, '');
            var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            return formattedValue;
        }

        function getEmployee() {
            var dataToSend = {
                companyName: $('#ddlCompany option:selected').val() || 0,
                siteCode: $("#ddlSite").val() || "",
            };
            $.ajax({
                type: 'POST',
                url: 'PayrollReport.aspx/GetEmployeeForDropdown',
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
        $(document).on("click", "[id*=lblMonthHrs]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td:nth-child(24)").text();

            // var eid = row.find("td").eq(23).eq(0).innerText;
            var yr = $("#yearDropdown").val();
            var mnt = $("#ddlMonth").val();
            eid = eid + "-" + yr + "-" + mnt;
            $.ajax({
                type: "POST",
                url: "PayrollReport.aspx/GetCurrentAttend",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    debugger;
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Shift</label></th><th><label style="font-size:16px;">Date</label></th><th><label style="font-size:16px;">In Time</label></th><th><label style="font-size:16px;">Out Time</label></th><th><label style="font-size:16px;">Total Hours</label></th><th><label style="font-size:16px;">Remark</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").show();
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });
        });
    </script>
</asp:Content>
