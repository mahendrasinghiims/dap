<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CashSettlement.aspx.cs" Inherits="IMS.Report.CashSettlement" %>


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
        table>thead:first-child>tr:first-child>th{
            border-top: 2px solid #000000 !important;
            border-top:0px !important;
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
                <li class="active">Cash Settlement Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Cash Settlement Report</h3>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-3">
                                        <label for="Site" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-3">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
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
                                    <div class="row mb-3 col-sm-1">
                                        <div class="col-sm-10">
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
                                                <th class="thead1">Date</th>
                                                <th class="thead1">Payment By</th>
                                                <th class="thead1">Cash Recieved</th>
                                                <th class="thead1">Available Cash To Deposit In Bank</th>
                                                <th class="thead1">Actual Bank Deposit</th>
                                                <th class="thead1">Cash Payout From Till</th>
                                                <th class="thead1">Cash Payout From Drawer</th>
                                                <th class="thead1">Cash Lotto Payout From Till</th>
                                                <th class="thead1">Total Payout</th>
                                                <th class="thead1">Cash Paid To Store Purchase</th>
                                                <th class="thead1">Cash Paid To Employee</th>
                                                <th class="thead1">Cash Paid To Management</th>
                                                <th class="thead1">Cash Short Added Change</th>
                                                <th class="thead1">Total Cash Internal Paid</th>
                                                <th class="thead1">Cash Paid To Employee Name</th>
                                                <th class="thead1">Cash Paid To Management Name</th>
                                                <th class="thead1">Gift Certificate($)</th>
                                                <th class="thead1">Grand Total Cash Paid</th>
                                                <th class="thead1">Safe Drop</th>
                                                <th class="thead1">Cash In Hand</th>
                                                <th class="thead1">Difference</th>
                                                <th class="thead1">Cash On Hand</th>
                                                <th class="thead1">Other</th>
                                                <th class="thead1">Car Wash</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="3"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount">
                                                    <label id="lbl_CashRecieved"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_AvailableCashToDepositInBank"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_ActualBankDeposit"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPayOutFromTill"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPayoutFromDrawer"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashLottoPayOutFromTill"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalPayout"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPaidToStorePurchase"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPaidToEmployee"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPaidToManagement"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashShortAddedChange"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalInternalCashPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPaidToEmmployeeName"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashPaidToManagementName"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_GiftCertificateUSDollar"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_GrandTotalCashPaid"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_ToSafeDrop"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashInHand"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_Difference"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashOnHand"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CashReceivedRentOther"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CarWash"></label>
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
            CashRecieved: 0,
            AvailableCashToDepositInBank: 0,
            ActualBankDeposit: 0,
            CashPayOutFromTill: 0,
            CashPayoutFromDrawer: 0,
            CashLottoPayOutFromTill: 0,
            TotalPayout: 0,
            CashPaidToStorePurchase: 0,
            CashPaidToEmployee: 0,
            CashPaidToManagement: 0,
            CashShortAddedChange: 0,
            TotalInternalCashPaid: 0,
            GiftCertificateUSDollar: 0,
            GrandTotalCashPaid: 0,
            ToSafeDrop: 0,
            CashInHand: 0,
            Difference: 0,
            CashOnHand: 0,
            CashReceivedRentOther: 0,
            CarWash: 0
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
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                siteCode: siteId,
                fromDate: fromDate,
                toDate: toDate
            };
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetCashSettlementReport',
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
                                GlbReport.CashRecieved = parseFloat(GlbReport.CashRecieved) + parseFloat(item.CashRecieved);
                                GlbReport.AvailableCashToDepositInBank = parseFloat(GlbReport.AvailableCashToDepositInBank) + parseFloat(item.AvailableCashToDepositInBank);
                                GlbReport.ActualBankDeposit = parseFloat(GlbReport.ActualBankDeposit) + parseFloat(item.ActualBankDeposit);
                                GlbReport.CashPayOutFromTill = parseFloat(GlbReport.CashPayOutFromTill) + parseFloat(item.CashPayOutFromTill);
                                GlbReport.CashPayoutFromDrawer = parseFloat(GlbReport.CashPayoutFromDrawer) + parseFloat(item.CashPayoutFromDrawer);
                                GlbReport.CashLottoPayOutFromTill = parseFloat(GlbReport.CashLottoPayOutFromTill) + parseFloat(item.CashLottoPayOutFromTill);
                                GlbReport.TotalPayout = parseFloat(GlbReport.TotalPayout) + parseFloat(item.TotalPayout);
                                GlbReport.CashPaidToStorePurchase = parseFloat(GlbReport.CashPaidToStorePurchase) + parseFloat(item.CashPaidToStorePurchase);
                                GlbReport.CashPaidToEmployee = parseFloat(GlbReport.CashPaidToEmployee) + parseFloat(item.CashPaidToEmployee);
                                GlbReport.CashPaidToManagement = parseFloat(GlbReport.CashPaidToManagement) + parseFloat(item.CashPaidToManagement);
                                GlbReport.CashShortAddedChange = parseFloat(GlbReport.CashShortAddedChange) + parseFloat(item.CashShortAddedChange);
                                GlbReport.TotalInternalCashPaid = parseFloat(GlbReport.TotalInternalCashPaid) + parseFloat(item.TotalInternalCashPaid);
                                GlbReport.GiftCertificateUSDollar = parseFloat(GlbReport.GiftCertificateUSDollar) + parseFloat(item.GiftCertificateUSDollar);
                                GlbReport.GrandTotalCashPaid = parseFloat(GlbReport.GrandTotalCashPaid) + parseFloat(item.GrandTotalCashPaid);
                                GlbReport.ToSafeDrop = parseFloat(GlbReport.ToSafeDrop) + parseFloat(item.ToSafeDrop);
                                GlbReport.CashInHand = parseFloat(GlbReport.CashInHand) + parseFloat(item.CashInHand);
                                GlbReport.Difference = parseFloat(GlbReport.Difference) + parseFloat(item.Difference);
                                GlbReport.CashOnHand = parseFloat(GlbReport.CashOnHand) + parseFloat(item.CashOnHand);
                                GlbReport.CashReceivedRentOther = parseFloat(GlbReport.CashReceivedRentOther) + parseFloat(item.CashReceivedRentOther);
                                GlbReport.CarWash = parseFloat(GlbReport.CarWash) + parseFloat(item.CarWash);
                                var row = '<tr>' +
                                    '<td>' + (index + 1) + '</td>' +
                                    '<td>' + item.StrTransactionDocDate + '</td>' +
                                    '<td class="TotalVolume PaymentBy">' + item.PaymentBy + '</td>' +
                                    '<td class="tableAmount CashRecieved">' + parseFloat(item.CashRecieved).toFixed(2) + '</td>' +
                                    '<td class="tableAmount AvailableCashToDepositInBank">' + parseFloat(item.AvailableCashToDepositInBank).toFixed(2) + '</td>' +
                                    '<td class="tableAmount ActualBankDeposit">' + parseFloat(item.ActualBankDeposit).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashPayOutFromTill">' + parseFloat(item.CashPayOutFromTill).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashPayoutFromDrawer">' + parseFloat(item.CashPayoutFromDrawer).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashLottoPayOutFromTill">' + parseFloat(item.CashLottoPayOutFromTill).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalPayout">' + parseFloat(item.TotalPayout).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashPaidToStorePurchase">' + parseFloat(item.CashPaidToStorePurchase).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashPaidToEmployee">' + parseFloat(item.CashPaidToEmployee).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashPaidToManagement">' + parseFloat(item.CashPaidToManagement).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashShortAddedChange">' + parseFloat(item.CashShortAddedChange).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalInternalCashPaid">' + parseFloat(item.TotalInternalCashPaid).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashPaidToEmmployeeName">' + item.CashPaidToEmmployeeName + '</td>' +
                                    '<td class="tableAmount CashPaidToManagementName">' + item.CashPaidToManagementName + '</td>' +
                                    '<td class="tableAmount GiftCertificateUSDollar">' + parseFloat(item.GiftCertificateUSDollar).toFixed(2) + '</td>' +
                                    '<td class="tableAmount GrandTotalCashPaid">' + parseFloat(item.GrandTotalCashPaid).toFixed(2) + '</td>' +
                                    '<td class="tableAmount ToSafeDrop">' + parseFloat(item.ToSafeDrop).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashInHand">' + parseFloat(item.CashInHand).toFixed(2) + '</td>' +
                                    '<td class="tableAmount Difference">' + parseFloat(item.Difference).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashOnHand">' + parseFloat(item.CashOnHand).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CashReceivedRentOther">' + parseFloat(item.CashReceivedRentOther).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CarWash">' + parseFloat(item.CarWash).toFixed(2) + '</td>' +
                                    '</tr>';
                                tableBody.append(row);
                            });
                            $("#lbl_CashRecieved").text(GlbReport.CashRecieved.toFixed(2));
                            $("#lbl_AvailableCashToDepositInBank").text(GlbReport.AvailableCashToDepositInBank.toFixed(2));
                            $("#lbl_ActualBankDeposit").text(GlbReport.ActualBankDeposit.toFixed(2));
                            $("#lbl_CashPayOutFromTill").text(GlbReport.CashPayOutFromTill.toFixed(2));
                            $("#lbl_CashPayoutFromDrawer").text(GlbReport.CashPayoutFromDrawer.toFixed(2));
                            $("#lbl_CashLottoPayOutFromTill").text(GlbReport.CashLottoPayOutFromTill.toFixed(2));
                            $("#lbl_TotalPayout").text(GlbReport.TotalPayout.toFixed(2));
                            $("#lbl_CashPaidToStorePurchase").text(GlbReport.CashPaidToStorePurchase.toFixed(2));
                            $("#lbl_CashPaidToEmployee").text(GlbReport.CashPaidToEmployee.toFixed(2));
                            $("#lbl_CashPaidToManagement").text(GlbReport.CashPaidToManagement.toFixed(2));
                            $("#lbl_CashShortAddedChange").text(GlbReport.CashShortAddedChange.toFixed(2));
                            $("#lbl_TotalInternalCashPaid").text(GlbReport.TotalInternalCashPaid.toFixed(2));
                            $("#lbl_GiftCertificateUSDollar").text(GlbReport.GiftCertificateUSDollar.toFixed(2));
                            $("#lbl_GrandTotalCashPaid").text(GlbReport.GrandTotalCashPaid.toFixed(2));
                            $("#lbl_ToSafeDrop").text(GlbReport.ToSafeDrop.toFixed(2));
                            $("#lbl_CashInHand").text(GlbReport.CashInHand.toFixed(2));
                            $("#lbl_Difference").text(GlbReport.Difference.toFixed(2));
                            $("#lbl_CashOnHand").text(GlbReport.CashOnHand.toFixed(2));
                            $("#lbl_CashReceivedRentOther").text(GlbReport.CashReceivedRentOther.toFixed(2));
                            $("#lbl_CarWash").text(GlbReport.CarWash.toFixed(2));
                        }
                        else {
                            reset();
                            $("#exampleModalCenter").modal('show');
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
            $("#lbl_CashRecieved").text("");
            $("#lbl_AvailableCashToDepositInBank").text("");
            $("#lbl_ActualBankDeposit").text("");
            $("#lbl_CashPayOutFromTill").text("");
            $("#lbl_CashPayoutFromDrawer").text("");
            $("#lbl_CashLottoPayOutFromTill").text("");
            $("#lbl_TotalPayout").text("");
            $("#lbl_CashPaidToStorePurchase").text("");
            $("#lbl_CashPaidToEmployee").text("");
            $("#lbl_CashPaidToManagement").text("");
            $("#lbl_CashShortAddedChange").text("");
            $("#lbl_TotalInternalCashPaid").text("");
            $("#lbl_GiftCertificateUSDollar").text("");
            $("#lbl_GrandTotalCashPaid").text("");
            $("#lbl_ToSafeDrop").text("");
            $("#lbl_CashInHand").text("");
            $("#lbl_Difference").text("");
            $("#lbl_CashOnHand").text("");
            $("#lbl_CashReceivedRentOther").text("");
            $("#lbl_CarWash").text("");
            GlbReport = {
                CashRecieved: 0,
                AvailableCashToDepositInBank: 0,
                ActualBankDeposit: 0,
                CashPayOutFromTill: 0,
                CashPayoutFromDrawer: 0,
                CashLottoPayOutFromTill: 0,
                TotalPayout: 0,
                CashPaidToStorePurchase: 0,
                CashPaidToEmployee: 0,
                CashPaidToManagement: 0,
                CashShortAddedChange: 0,
                TotalInternalCashPaid: 0,
                GiftCertificateUSDollar: 0,
                GrandTotalCashPaid: 0,
                ToSafeDrop: 0,
                CashInHand: 0,
                Difference: 0,
                CashOnHand: 0,
                CashReceivedRentOther: 0,
                CarWash: 0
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
