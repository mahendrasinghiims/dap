<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="FuelCommissionReport.aspx.cs" Inherits="IMS.Report.FuelCommissionReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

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
                <li class="active">Fuel Commission Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Fuel Commission Report</h3>

                        </div>
                        <div class="col-sm-10">
                            <input type="checkbox" checked data-toggle="toggle" /> Monthly
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-3">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-3">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>


                                    <div class="row mb-3 col-sm-3">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-3">
                                        <div class="col-sm-10" style="margin-left: 17%;">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <table id="tblCashSettlementReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Some Of Total Fuel Volume</th>
                                                <th class="thead1">Some Of Total Fuel Sale</th>
                                                <th class="thead1">Some Of Total Fuel Commission</th>
                                                <th class="thead1">Some Of GST Received On F.C.</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="2"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalFuelVolume"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalFuelSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfTotalFuelCommission"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SumOfGSTReceivedOnFC"></label>
                                                </td>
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
    <div class="modal fade" id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="exampleModalLongTitle">Info</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <p class="blockquote">No record found! Please check with other dates.</p>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">

        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {
            SumOfTotalFuelVolume: 0,
            SumOfTotalFuelSale: 0,
            SumOfTotalFuelCommission: 0,
            SumOfGSTReceivedOnFC: 0
        };
        $(document).ready(function () {
            getCurrentMonthDateRange();
            getSiteList();

            bindMonths();
            $('#ddlMonth').change(function () {
                var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                var currentYear = (new Date()).getFullYear();
                var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                var lastDate = new Date(currentYear, selectedMonth, 0);
                var firstDateString = formatDate(firstDate);
                var lastDateString = formatDate(lastDate);
                $("#fm_Datepicker").val(firstDateString);
                $("#to_Datepicker").val(lastDateString);
            });

        });
        function formatDate(date) {
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var day = String(date.getDate()).padStart(2, '0');
            return `${year}-${month}-${day}`;
        }
        function bindTable() {
            reset();
            var siteId = $("#ddlSite").val() || "";
            var empId = $("#ddlEmployee").val() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                siteCode: siteId,
                empId: empId,
                fromDate: fromDate,
                toDate: toDate
            };
            $.ajax({
                type: 'POST',
                url: 'FuelCommissionReport.aspx/GetFuelCommissionReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    var tableBody = $('#tblCashSettlementReport tbody');
                    tableBody.empty();
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            $.each(data, function (index, item) {
                                GlbReport.SumOfTotalFuelVolume = parseFloat(GlbReport.SumOfTotalFuelVolume) + parseFloat(item.SumOfTotalFuelVolume);
                                GlbReport.SumOfTotalFuelSale = parseFloat(GlbReport.SumOfTotalFuelSale) + parseFloat(item.SumOfTotalFuelSale);
                                GlbReport.SumOfTotalFuelCommission = parseFloat(GlbReport.SumOfTotalFuelCommission) + parseFloat(item.SumOfTotalFuelCommission);
                                GlbReport.SumOfGSTReceivedOnFC = parseFloat(GlbReport.SumOfGSTReceivedOnFC) + parseFloat(item.SumOfGSTReceivedOnFC);


                                var row = '<tr>' +
                                    '<td>' + (index + 1) + '</td>' +
                                    '<td>' + item.MonthName + '</td>' +
                                    '<td class="TotalVolume PaymentBy">' + item.SumOfTotalFuelVolume + '</td>' +
                                    '<td class="tableAmount CashPaidToEmmployeeName">' + parseFloat(item.SumOfTotalFuelSale).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfTotalFuelCommission).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.SumOfGSTReceivedOnFC).toFixed(2) + '</td>' +
                                    '</tr>';
                                tableBody.append(row);
                            });

                            debugger;
                            $("#lbl_SumOfTotalFuelVolume").text(GlbReport.SumOfTotalFuelVolume.toFixed(2));
                            $("#lbl_SumOfTotalFuelSale").text(GlbReport.SumOfTotalFuelSale.toFixed(2));
                            $("#lbl_SumOfTotalFuelCommission").text(GlbReport.SumOfTotalFuelCommission.toFixed(2));
                            $("#lbl_SumOfGSTReceivedOnFC").text(GlbReport.SumOfGSTReceivedOnFC.toFixed(2));

                        }
                        else {
                            reset();
                            /*$("#exampleModalCenter").modal('show');*/
                            var row = '<tr>' +
                                '<td colspan="6" class="text-center"> NO RECORDS FOUND </td>' +
                                '</tr>';
                            tableBody.append(row);
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function bindMonths() {
            var monthDropdown = $('#ddlMonth');
            var months = [
                "Select Month", "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"
            ];
            var option = "";
            for (var i = 0; i < months.length; i++) {
                option = $('<option>', {
                    value: i,
                    text: months[i]
                });
                monthDropdown.append(option);
            }
        }
        function reset() {
            $("#lbl_CashPaidToEmployee").text("");

            $("#lbl_SumOfTotalFuelVolume").text("");
            $("#lbl_SumOfTotalFuelSale").text("");
            $("#lbl_SumOfTotalFuelCommission").text("");
            $("#lbl_SumOfGSTReceivedOnFC").text("");

            GlbReport = {
                SumOfTotalFuelVolume: 0,
                SumOfTotalFuelSale: 0,
                SumOfTotalFuelCommission: 0,
                SumOfGSTReceivedOnFC: 0
            };
        }
        function getSiteList() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetSite',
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

    </script>
</asp:Content>

