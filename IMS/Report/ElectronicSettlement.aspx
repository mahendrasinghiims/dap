<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ElectronicSettlement.aspx.cs" Inherits="IMS.Report.ElectronicSettlement" %>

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
                <li class="active">Electronic Settlement Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Electronic Settlement Report</h3>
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
                                <div class="table-responsive">
                                    <table id="tblElectronicSettlementReport" class="table1 table table-striped table-hover table-bordered1 border-1 ">
                                        <thead>
                                            <tr >
                                                <th class="thead1">#</th>
                                                <th class="thead1">Date</th>
                                                <th class="thead1">Total Fuel Volume</th>
                                                <th class="thead1">Total Fuel Sale</th>
                                                <th class="thead1">Total Non Cash Transaction</th>
                                                <th class="thead1">GiftCard Sale</th>
                                                <th class="thead1">Rentable Sale GM Rent</th>
                                                <th class="thead1">Cigarette Sale</th>
                                                <th class="thead1">CarWash Rent</th>
                                                <th class="thead1">Total Gst Paid On Rentable Sales</th>
                                                <th class="thead1">Skip Rent</th>
                                                <th class="thead1">Skip Rent GST</th>
                                                <th class="thead1">Uber Eats Rent</th>
                                                <th class="thead1">Uber Eats GST</th>
                                                <th class="thead1">Doordash Rent</th>
                                                <th class="thead1">Doordash Rent Gst</th>
                                                <th class="thead1">Skip Uber Doordash Adjustments</th>
                                                <th class="thead1">Fuel Commission</th>
                                                <th class="thead1">Gst Received On Fuel Commission</th>
                                                <th class="thead1">Skip Cstore Sale & Gst Refund</th>
                                                <th class="thead1">Doordash Cstore Sale & Gst Refund</th>
                                                <th class="thead1">Uber Cstore Sale & Gst Refund</th>
                                                <th class="thead1">Other Charges</th>
                                                <th class="thead1">Other Credits</th>
                                                <th class="thead1">Total Settlement from PDI</th>
                                                <th class="thead1">EFT Notification</th>
                                                <th class="thead1">Fuel Sale</th>
                                                <th class="thead1">Total POS</th>
                                                <th class="thead1">Total Fuel Volume Liters</th>
                                                <th class="thead1">Journie Fuel Merch Reimbursement</th>
                                                <th class="thead1">Difference POS</th>
                                                <th class="thead1">Total Daily Rent</th>
                                                <th class="thead1">Total Daily Charges</th>
                                                <th class="thead1">Total Daily Credits</th>
                                                <th class="thead1">Settlements</th>
                                                <th class="thead1">Difference Settlements</th>
                                                <th class="thead1">Difference EFT Notifications</th>
                                                <th class="thead1">Grand Total GST Paid</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="2"><strong style="font-size:18px; font-weight:700">Total:</strong>  </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalVolume"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalFuelSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalNonCashTransaction"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_GiftCardSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_RentableSaleGMRent"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CigaretteSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_CarWashRent"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalGstPaidOnRentableSales"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SkipRent"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SkipRentGST"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_UberEatsRent"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_UberEatsGst"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_DoordashRent"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_DoordashRentGst"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SkipUberDoordashAdjustments"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_FuelCommission"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_GSTFuelCommision"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_SkipCstoreSaleandGstRefund"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_DoordashCstoreSaleandGstRefund"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_UberCstoreSaleandGstRefund"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_OtherCharges"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_OtherCredits"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalSettlementfromPDI"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_EFTNotification"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_FuelSale"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalPOS"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalFuelVolumeLiters"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_JournieFuelMerchReimbursement"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_DifferencePOS"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalDailyRent"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalDailyCharges"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_TotalDailyCredits"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_Settlements"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_DifferenceSettlements"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_DifferenceEFTNotifications"></label>
                                                </td>
                                                <td class="tableAmount">
                                                    <label id="lbl_GrandTotalGSTPaid"></label>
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

        var GlbReport = {
            TotalVolume: 0,
            TotalFuelSale: 0,
            FuelCommission: 0,
            GSTFuelCommision: 0,
            TotalNonCashTransaction: 0,
            GiftCardSale: 0,
            RentableSaleGMRent: 0,
            CigaretteSale: 0,
            CarWashRent: 0,
            TotalGstPaidOnRentableSales: 0,
            SkipRent: 0,
            SkipRentGST: 0,
            UberEatsRent: 0,
            UberEatsGst: 0,
            DoordashRent: 0,
            DoordashRentGst: 0,
            SkipUberDoordashAdjustments: 0,
            FuelCommission: 0,
            GstReceivedOnFuelCommission: 0,
            SkipCstoreSaleandGstRefund: 0,
            DoordashCstoreSaleandGstRefund: 0,
            UberCstoreSaleandGstRefund: 0,
            OtherCharges: 0,
            OtherCredits: 0,
            TotalSettlementfromPDI: 0,
            EFTNotification: 0,
            FuelSale: 0,
            TotalPOS: 0,
            TotalFuelVolumeLiters: 0,
            JournieFuelMerchReimbursement: 0,
            DifferencePOS: 0,
            TotalDailyRent: 0,
            TotalDailyCharges: 0,
            TotalDailyCredits: 0,
            Settlements: 0,
            DifferenceSettlements: 0,
            DifferenceEFTNotifications: 0,
            GrandTotalGSTPaid: 0
        };

        var sessionSiteCode = '<%= Session["SId"] %>';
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
                url: 'Fuel.aspx/GetFuelReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    var tableBody = $('#tblElectronicSettlementReport tbody');
                    tableBody.empty();
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            $.each(data, function (index, item) {

                                GlbReport.TotalFuelSale = parseFloat(GlbReport.TotalFuelSale) + parseFloat(item.TotalFuelSale);
                                GlbReport.TotalVolume = parseFloat(GlbReport.TotalVolume) + parseFloat(item.TotalVolume);
                                GlbReport.TotalNonCashTransaction = parseFloat(GlbReport.TotalNonCashTransaction) + parseFloat(item.TotalNonCashTransaction);
                                GlbReport.FuelCommission = parseFloat(GlbReport.FuelCommission) + parseFloat(item.FuelCommission);
                                GlbReport.GSTFuelCommision = parseFloat(GlbReport.GSTFuelCommision) + parseFloat(item.GSTFuelCommision);
                                GlbReport.GiftCardSale = parseFloat(GlbReport.GiftCardSale) + parseFloat(item.GiftCardSale);
                                GlbReport.RentableSaleGMRent = parseFloat(GlbReport.RentableSaleGMRent) + parseFloat(item.RentableSaleGMRent);
                                GlbReport.CigaretteSale = parseFloat(GlbReport.CigaretteSale) + parseFloat(item.CigaretteSale);
                                GlbReport.CarWashRent = parseFloat(GlbReport.CarWashRent) + parseFloat(item.CarWashRent);
                                GlbReport.TotalGstPaidOnRentableSales = parseFloat(GlbReport.TotalGstPaidOnRentableSales) + parseFloat(item.TotalGstPaidOnRentableSales);
                                GlbReport.SkipRent = parseFloat(GlbReport.SkipRent) + parseFloat(item.SkipRent);
                                GlbReport.SkipRentGST = parseFloat(GlbReport.SkipRentGST) + parseFloat(item.SkipRentGST);
                                GlbReport.UberEatsRent = parseFloat(GlbReport.UberEatsRent) + parseFloat(item.UberEatsRent);
                                GlbReport.UberEatsGst = parseFloat(GlbReport.UberEatsGst) + parseFloat(item.UberEatsGst);
                                GlbReport.DoordashRent = parseFloat(GlbReport.DoordashRent) + parseFloat(item.DoordashRent);
                                GlbReport.DoordashRentGst = parseFloat(GlbReport.DoordashRentGst) + parseFloat(item.DoordashRentGst);
                                GlbReport.SkipUberDoordashAdjustments = parseFloat(GlbReport.SkipUberDoordashAdjustments) + parseFloat(item.SkipUberDoordashAdjustments);
                                GlbReport.FuelCommission = parseFloat(GlbReport.FuelCommission) + parseFloat(item.FuelCommission);
                                GlbReport.GstReceivedOnFuelCommission = parseFloat(GlbReport.GstReceivedOnFuelCommission) + parseFloat(item.GstReceivedOnFuelCommission);
                                GlbReport.SkipCstoreSaleandGstRefund = parseFloat(GlbReport.SkipCstoreSaleandGstRefund) + parseFloat(item.SkipCstoreSaleandGstRefund);
                                GlbReport.DoordashCstoreSaleandGstRefund = parseFloat(GlbReport.DoordashCstoreSaleandGstRefund) + parseFloat(item.DoordashCstoreSaleandGstRefund);
                                GlbReport.UberCstoreSaleandGstRefund = parseFloat(GlbReport.UberCstoreSaleandGstRefund) + parseFloat(item.UberCstoreSaleandGstRefund);
                                GlbReport.OtherCharges = parseFloat(GlbReport.OtherCharges) + parseFloat(item.OtherCharges);
                                GlbReport.OtherCredits = parseFloat(GlbReport.OtherCredits) + parseFloat(item.OtherCredits);
                                GlbReport.TotalSettlementfromPDI = parseFloat(GlbReport.TotalSettlementfromPDI) + parseFloat(item.TotalSettlementfromPDI);
                                GlbReport.EFTNotification = parseFloat(GlbReport.EFTNotification) + parseFloat(item.EFTNotification);
                                GlbReport.FuelSale = parseFloat(GlbReport.FuelSale) + parseFloat(item.FuelSale);
                                GlbReport.TotalPOS = parseFloat(GlbReport.TotalPOS) + parseFloat(item.TotalPOS);
                                GlbReport.TotalFuelVolumeLiters = parseFloat(GlbReport.TotalFuelVolumeLiters) + parseFloat(item.TotalFuelVolumeLiters);
                                GlbReport.JournieFuelMerchReimbursement = parseFloat(GlbReport.JournieFuelMerchReimbursement) + parseFloat(item.JournieFuelMerchReimbursement);
                                GlbReport.DifferencePOS = parseFloat(GlbReport.DifferencePOS) + parseFloat(item.DifferencePOS);
                                GlbReport.TotalDailyRent = parseFloat(GlbReport.TotalDailyRent) + parseFloat(item.TotalDailyRent);
                                GlbReport.TotalDailyCharges = parseFloat(GlbReport.TotalDailyCharges) + parseFloat(item.TotalDailyCharges);
                                GlbReport.TotalDailyCredits = parseFloat(GlbReport.TotalDailyCredits) + parseFloat(item.TotalDailyCredits);
                                GlbReport.Settlements = parseFloat(GlbReport.Settlements) + parseFloat(item.Settlements);
                                GlbReport.DifferenceSettlements = parseFloat(GlbReport.DifferenceSettlements) + parseFloat(item.DifferenceSettlements);
                                GlbReport.DifferenceEFTNotifications = parseFloat(GlbReport.DifferenceEFTNotifications) + parseFloat(item.DifferenceEFTNotifications);
                                GlbReport.GrandTotalGSTPaid = parseFloat(GlbReport.GrandTotalGSTPaid) + parseFloat(item.GrandTotalGSTPaid);

                                var row = '<tr>' +
                                    '<td>' + (index + 1) + '</td>' +
                                    '<td>' + item.StrSessionDate + '</td>' +
                                    '<td class="TotalVolume tableAmount">' + parseFloat(item.TotalVolume).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalFuelSale">' + parseFloat(item.TotalFuelSale).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalNonCashTransaction">' + parseFloat(item.TotalNonCashTransaction).toFixed(2) + '</td>' +
                                    '<td class="tableAmount GiftCardSale">' + parseFloat(item.GiftCardSale).toFixed(2) + '</td>' +
                                    '<td class="tableAmount RentableSaleGMRent">' + parseFloat(item.RentableSaleGMRent).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CigaretteSale">' + parseFloat(item.CigaretteSale).toFixed(2) + '</td>' +
                                    '<td class="tableAmount CarWashRent">' + parseFloat(item.CarWashRent).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalGstPaidOnRentableSales">' + parseFloat(item.TotalGstPaidOnRentableSales).toFixed(2) + '</td>' +
                                    '<td class="tableAmount SkipRent">' + parseFloat(item.SkipRent).toFixed(2) + '</td>' +
                                    '<td class="tableAmount SkipRentGST">' + parseFloat(item.SkipRentGST).toFixed(2) + '</td>' +
                                    '<td class="tableAmount UberEatsRent">' + parseFloat(item.UberEatsRent).toFixed(2) + '</td>' +
                                    '<td class="tableAmount UberEatsGst">' + parseFloat(item.UberEatsGst).toFixed(2) + '</td>' +
                                    '<td class="tableAmount DoordashRent">' + parseFloat(item.DoordashRent).toFixed(2) + '</td>' +
                                    '<td class="tableAmount DoordashRentGst">' + parseFloat(item.DoordashRentGst).toFixed(2) + '</td>' +
                                    '<td class="tableAmount SkipUberDoordashAdjustments">' + parseFloat(item.SkipUberDoordashAdjustments).toFixed(2) + '</td>' +
                                    '<td class="tableAmount FuelCommission">' + parseFloat(item.FuelCommission).toFixed(2) + '</td>' +
                                    '<td class="tableAmount GSTFuelCommision">' + parseFloat(item.GSTFuelCommision).toFixed(2) + '</td>' +
                                    '<td class="tableAmount SkipCstoreSaleandGstRefund">' + parseFloat(item.SkipCstoreSaleandGstRefund).toFixed(2) + '</td>' +
                                    '<td class="tableAmount DoordashCstoreSaleandGstRefund">' + parseFloat(item.DoordashCstoreSaleandGstRefund).toFixed(2) + '</td>' +
                                    '<td class="tableAmount UberCstoreSaleandGstRefund">' + parseFloat(item.UberCstoreSaleandGstRefund).toFixed(2) + '</td>' +
                                    '<td class="tableAmount OtherCharges">' + parseFloat(item.OtherCharges).toFixed(2) + '</td>' +
                                    '<td class="tableAmount OtherCredits">' + parseFloat(item.OtherCredits).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalSettlementfromPDI">' + parseFloat(item.TotalSettlementfromPDI).toFixed(2) + '</td>' +
                                    '<td class="tableAmount EFTNotification">' + parseFloat(item.EFTNotification).toFixed(2) + '</td>' +
                                    '<td class="tableAmount FuelSale">' + parseFloat(item.FuelSale).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalPOS">' + parseFloat(item.TotalPOS).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalFuelVolumeLiters">' + parseFloat(item.TotalFuelVolumeLiters).toFixed(2) + '</td>' +
                                    '<td class="tableAmount JournieFuelMerchReimbursement">' + parseFloat(item.JournieFuelMerchReimbursement).toFixed(2) + '</td>' +
                                    '<td class="tableAmount DifferencePOS">' + parseFloat(item.DifferencePOS).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalDailyRent">' + parseFloat(item.TotalDailyRent).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalDailyCharges">' + parseFloat(item.TotalDailyCharges).toFixed(2) + '</td>' +
                                    '<td class="tableAmount TotalDailyCredits">' + parseFloat(item.TotalDailyCredits).toFixed(2) + '</td>' +
                                    '<td class="tableAmount Settlements">' + parseFloat(item.Settlements).toFixed(2) + '</td>' +
                                    '<td class="tableAmount DifferenceSettlements">' + parseFloat(item.DifferenceSettlements).toFixed(2) + '</td>' +
                                    '<td class="tableAmount DifferenceEFTNotifications">' + parseFloat(item.DifferenceEFTNotifications).toFixed(2) + '</td>' +
                                    '<td class="tableAmount GrandTotalGSTPaid">' + parseFloat(item.GrandTotalGSTPaid).toFixed(2) + '</td>' +
                                    '</tr>';
                                tableBody.append(row);
                            });
                            $("#lbl_TotalVolume").text(GlbReport.TotalVolume.toFixed(2));
                            $("#lbl_TotalFuelSale").text(GlbReport.TotalFuelSale.toFixed(2));
                            $("#lbl_TotalNonCashTransaction").text(GlbReport.TotalNonCashTransaction.toFixed(2));
                            $("#lbl_GiftCardSale").text(GlbReport.GiftCardSale.toFixed(2));
                            $("#lbl_RentableSaleGMRent").text(GlbReport.RentableSaleGMRent.toFixed(2));
                            $("#lbl_CigaretteSale").text(GlbReport.CigaretteSale.toFixed(2));
                            $("#lbl_CarWashRent").text(GlbReport.CarWashRent.toFixed(2));
                            $("#lbl_TotalGstPaidOnRentableSales").text(GlbReport.TotalGstPaidOnRentableSales.toFixed(2));
                            $("#lbl_SkipRent").text(GlbReport.SkipRent.toFixed(2));
                            $("#lbl_SkipRentGST").text(GlbReport.SkipRentGST.toFixed(2));
                            $("#lbl_UberEatsRent").text(GlbReport.UberEatsRent.toFixed(2));
                            $("#lbl_UberEatsGst").text(GlbReport.UberEatsGst.toFixed(2));
                            $("#lbl_DoordashRent").text(GlbReport.DoordashRent.toFixed(2));
                            $("#lbl_DoordashRentGst").text(GlbReport.DoordashRentGst.toFixed(2));
                            $("#lbl_SkipUberDoordashAdjustments").text(GlbReport.SkipUberDoordashAdjustments.toFixed(2));
                            $("#lbl_FuelCommission").text(GlbReport.FuelCommission.toFixed(2));
                            $("#lbl_GSTFuelCommision").text(GlbReport.GSTFuelCommision.toFixed(2));
                            $("#lbl_SkipCstoreSaleandGstRefund").text(GlbReport.SkipCstoreSaleandGstRefund.toFixed(2));
                            $("#lbl_DoordashCstoreSaleandGstRefund").text(GlbReport.DoordashCstoreSaleandGstRefund.toFixed(2));
                            $("#lbl_UberCstoreSaleandGstRefund").text(GlbReport.UberCstoreSaleandGstRefund.toFixed(2));
                            $("#lbl_OtherCharges").text(GlbReport.OtherCharges.toFixed(2));
                            $("#lbl_OtherCredits").text(GlbReport.OtherCredits.toFixed(2));
                            $("#lbl_TotalSettlementfromPDI").text(GlbReport.TotalSettlementfromPDI.toFixed(2));
                            $("#lbl_EFTNotification").text(GlbReport.EFTNotification.toFixed(2));
                            $("#lbl_FuelSale").text(GlbReport.FuelSale.toFixed(2));
                            $("#lbl_TotalPOS").text(GlbReport.TotalPOS.toFixed(2));
                            $("#lbl_TotalFuelVolumeLiters").text(GlbReport.TotalFuelVolumeLiters.toFixed(2));
                            $("#lbl_JournieFuelMerchReimbursement").text(GlbReport.JournieFuelMerchReimbursement.toFixed(2));
                            $("#lbl_DifferencePOS").text(GlbReport.DifferencePOS.toFixed(2));
                            $("#lbl_TotalDailyRent").text(GlbReport.TotalDailyRent.toFixed(2));
                            $("#lbl_TotalDailyCharges").text(GlbReport.TotalDailyCharges.toFixed(2));
                            $("#lbl_TotalDailyCredits").text(GlbReport.TotalDailyCredits.toFixed(2));
                            $("#lbl_Settlements").text(GlbReport.Settlements.toFixed(2));
                            $("#lbl_DifferenceSettlements").text(GlbReport.DifferenceSettlements.toFixed(2));
                            $("#lbl_DifferenceEFTNotifications").text(GlbReport.DifferenceEFTNotifications.toFixed(2));
                            $("#lbl_GrandTotalGSTPaid").text(GlbReport.GrandTotalGSTPaid.toFixed(2));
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
            $("#lbl_TotalVolume").text("");
            $("#lbl_TotalFuelSale").text("");
            $("#lbl_TotalNonCashTransaction").text("");
            $("#lbl_GiftCardSale").text("");
            $("#lbl_RentableSaleGMRent").text("");
            $("#lbl_CigaretteSale").text("");
            $("#lbl_CarWashRent").text("");
            $("#lbl_TotalGstPaidOnRentableSales").text("");
            $("#lbl_SkipRent").text("");
            $("#lbl_SkipRentGST").text("");
            $("#lbl_UberEatsRent").text("");
            $("#lbl_UberEatsGst").text("");
            $("#lbl_DoordashRent").text("");
            $("#lbl_DoordashRentGst").text("");
            $("#lbl_SkipUberDoordashAdjustments").text("");
            $("#lbl_FuelCommission").text("");
            $("#lbl_GSTFuelCommision").text("");
            $("#lbl_SkipCstoreSaleandGstRefund").text("");
            $("#lbl_DoordashCstoreSaleandGstRefund").text("");
            $("#lbl_UberCstoreSaleandGstRefund").text("");
            $("#lbl_OtherCharges").text("");
            $("#lbl_OtherCredits").text("");
            $("#lbl_TotalSettlementfromPDI").text("");
            $("#lbl_EFTNotification").text("");
            $("#lbl_FuelSale").text("");
            $("#lbl_TotalPOS").text("");
            $("#lbl_TotalFuelVolumeLiters").text("");
            $("#lbl_JournieFuelMerchReimbursement").text("");
            $("#lbl_DifferencePOS").text("");
            $("#lbl_TotalDailyRent").text("");
            $("#lbl_TotalDailyCharges").text("");
            $("#lbl_TotalDailyCredits").text("");
            $("#lbl_Settlements").text("");
            $("#lbl_DifferenceSettlements").text("");
            $("#lbl_DifferenceEFTNotifications").text("");
            $("#lbl_GrandTotalGSTPaid").text("");
            GlbReport = {
                TotalVolume: 0,
                TotalFuelSale: 0,
                FuelCommission: 0,
                GSTFuelCommision: 0,
                TotalNonCashTransaction: 0,
                GiftCardSale: 0,
                RentableSaleGMRent: 0,
                CigaretteSale: 0,
                CarWashRent: 0,
                TotalGstPaidOnRentableSales: 0,
                SkipRent: 0,
                SkipRentGST: 0,
                UberEatsRent: 0,
                UberEatsGst: 0,
                DoordashRent: 0,
                DoordashRentGst: 0,
                SkipUberDoordashAdjustments: 0,
                FuelCommission: 0,
                GstReceivedOnFuelCommission: 0,
                SkipCstoreSaleandGstRefund: 0,
                DoordashCstoreSaleandGstRefund: 0,
                UberCstoreSaleandGstRefund: 0,
                OtherCharges: 0,
                OtherCredits: 0,
                TotalSettlementfromPDI: 0,
                EFTNotification: 0,
                FuelSale: 0,
                TotalPOS: 0,
                TotalFuelVolumeLiters: 0,
                JournieFuelMerchReimbursement: 0,
                DifferencePOS: 0,
                TotalDailyRent: 0,
                TotalDailyCharges: 0,
                TotalDailyCredits: 0,
                Settlements: 0,
                DifferenceSettlements: 0,
                DifferenceEFTNotifications: 0,
                GrandTotalGSTPaid: 0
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
