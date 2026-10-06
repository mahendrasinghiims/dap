<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="ElectronicSettlement.aspx.cs" Inherits="IMS.Report.ElectronicSettlement" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
        <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
        <%------------------- Toggle Reports-----------------%>
            <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
                rel="stylesheet">
            <script type="text/javascript"
                src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
            <%------------------- Toggle Reports-----------------%>

                <%------------------- Export Reports-----------------%>
                    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.3.js"
                        integrity="sha256-nQLuAZGRRcILA+6dMBOvcRh5Pe310sBpanc6+QBmyVM="
                        crossorigin="anonymous"></script>
                    <script type="text/javascript"
                        src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
                    <%------------------- Export Reports-----------------%>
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

                            table>thead:first-child>tr:first-child>th {
                                border-top: 2px solid #000000 !important;
                                border-top: 0px !important;
                            }

                            /* Scroll container (like BankCashReport): gives vertical + horizontal scroll */
                            .div1 {
                                max-height: 450px;
                                overflow: auto;
                            }

                            /* Keep header visible while scrolling inside .div1 */
                            .div1 thead th {
                                position: -webkit-sticky;
                                position: sticky;
                                top: 0;
                                z-index: 10;
                                background-color: #3c8dbc;
                                /* match .thead1 */
                            }

                            /* Prevent header/data wrapping so horizontal scrollbar appears when needed */
                            .div1 table th,
                            .div1 table td {
                                white-space: nowrap;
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
                                text-align: right;
                                /* Set the alignment to right */
                            }

                            /* ElectronicSettlement: any negative numeric value should be red */
                            .neg-value,
                            .neg-value * {
                                color: red !important;
                                font-weight: 700;
                            }

                            /* ElectronicSettlement: any positive numeric value should be green */
                            .pos-value,
                            .pos-value * {
                                color: green !important;
                                font-weight: 700;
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
                                <div class="row">
                                    <div class="col-sm-3">
                                        <h3 class="box-title" style="padding: 4%;">Electronic Settlement Report</h3>
                                    </div>
                                    <div class="col-sm-1">
                                        <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox"
                                            data-on="Month Wise" data-off="Day Wise" data-toggle="toggle"
                                            class="chkToggle" data-style="ios" />
                                    </div>
                                    <div class="col-sm-8" style="float: right">
                                        <i style="font-size: 24px; float: right; color: #1d6f42" class="fa"
                                            id="btnExport">&#xf1c3;</i>
                                        <span style="width: 5px; float: right">&nbsp; </span>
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
                                                class="col-sm-2 col-form-label col-form-label-sm">
                                                Company</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlCompany">
                                                </select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Site" title="Month" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlSite"
                                                    onchange="bindTable()"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Month" title="Month" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlMonth"></select>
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
                                                <input type="button" title="Search" id="btnSearch"
                                                    onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="div1 table-responsive">
                                        <div id="tbl_Month" class="tbl_Months">
                                            <table id="tblElectronicSettlementMonthlyReport"
                                                class="tableMonthly table1 table table-striped table-hover table-bordered1 border-1 ">
                                                <thead>
                                                    <tr>
                                                        <th class="thead1">#</th>
                                                        <th class="thead1">Year</th>
                                                        <th class="thead1">Month</th>
                                                        <th class="thead1">Site</th>
                                                        <th class="thead1">Sum Of Fuel Sale</th>
                                                        <th class="thead1">Sum Of Total POS</th>
                                                        <th class="thead1">Sum Of Total Fuel Volume Liters</th>
                                                        <th class="thead1">Sum Of Journie Fuel Merch Reimbursement</th>
                                                        <th class="thead1">Sum Of Total Fuel Volume</th>
                                                        <th class="thead1">Sum Of Total Fuel Sale</th>
                                                        <th class="thead1">Sum Of Total Non Cash Transaction</th>
                                                        <th class="thead1">Sum Of GiftCard Sale</th>
                                                        <th class="thead1">Sum Of Difference POS</th>
                                                        <th class="thead1">Sum Of Skip Rent</th>
                                                        <th class="thead1">Sum Of Skip Rent GST</th>
                                                        <th class="thead1">Sum Of Doordash Rent</th>
                                                        <th class="thead1">Sum Of Doordash Rent Gst</th>
                                                        <th class="thead1">Sum Of Uber Eats Rent</th>
                                                        <th class="thead1">Sum Of Uber Eats GST</th>
                                                        <th class="thead1">Sum Of Skip Uber Doordash Adjustments</th>
                                                        <th class="thead1">Sum Of CarWash Rent</th>
                                                        <th class="thead1">Sum Of Rentable Sale GM Rent</th>
                                                        <th class="thead1">Sum Of Cigarette Sale</th>
                                                        <th class="thead1">Sum Of Total Gst Paid On Rentable Sales</th>
                                                        <th class="thead1">Sum Of Grand Total GST Paid</th>
                                                        <th class="thead1">Sum Of Fuel Commission</th>
                                                        <th class="thead1">Sum Of Gst Received On Fuel Commission</th>
                                                        <th class="thead1">Sum Of Skip Cstore Sale & Gst Refund</th>
                                                        <th class="thead1">Sum Of Doordash Cstore Sale & Gst Refund</th>
                                                        <th class="thead1">Sum Of Uber Cstore Sale & Gst Refund</th>
                                                        <th class="thead1">Sum Of Other Charges</th>
                                                        <th class="thead1">Sum Of Other Credits</th>
                                                        <th class="thead1">Sum Of Total Settlement from PDI</th>
                                                        <th class="thead1">Sum Of EFT Notification</th>
                                                        <th class="thead1">Sum Of Total Daily Rent</th>
                                                        <th class="thead1">Sum Of Total Daily Charges</th>
                                                        <th class="thead1">Sum Of Total Daily Credits</th>
                                                        <th class="thead1">Sum Of Settlements</th>
                                                        <th class="thead1">Sum Of Difference Settlements</th>
                                                        <th class="thead1">Sum Of Difference EFT Notifications</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                </tbody>
                                                <tfoot>
                                                    <tr>
                                                        <td colspan="4"><strong
                                                                style="font-size: 18px; font-weight: 700">Total:</strong>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MFuelSale"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalPOS"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalFuelVolumeLiters"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MJournieFuelMerchReimbursement"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalVolume"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalFuelSale"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalNonCashTransaction"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MGiftCardSale"></label>
                                                        </td>
                                                        <td class="tableAmount report-diff">
                                                            <label id="lbl_MDifferencePOS"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MSkipRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MSkipRentGST"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MDoordashRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MDoordashRentGst"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MUberEatsRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MUberEatsGst"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MSkipUberDoordashAdjustments"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MCarWashRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MRentableSaleGMRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MCigaretteSale"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalGstPaidOnRentableSales"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MGrandTotalGSTPaid"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MFuelCommission"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MGSTFuelCommision"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MSkipCstoreSaleandGstRefund"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MDoordashCstoreSaleandGstRefund"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MUberCstoreSaleandGstRefund"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MOtherCharges"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MOtherCredits"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalSettlementfromPDI"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MEFTNotification"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalDailyRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalDailyCharges"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MTotalDailyCredits"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_MSettlements"></label>
                                                        </td>
                                                        <td class="tableAmount report-diff">
                                                            <label id="lbl_MDifferenceSettlements"></label>
                                                        </td>
                                                        <td class="tableAmount report-diff">
                                                            <label id="lbl_MDifferenceEFTNotifications"></label>
                                                        </td>
                                                    </tr>
                                                </tfoot>
                                            </table>
                                        </div>
                                        <div id="tbl_Daily" class="tbl_Dailys">
                                            <table id="tblElectronicSettlementDailyReport"
                                                class="tableDaily table1 table table-striped table-hover table-bordered1 border-1 ">
                                                <thead>
                                                    <tr>
                                                        <th class="thead1">#</th>
                                                        <th class="thead1">Date</th>
                                                        <th class="thead1">Site</th>
                                                        <th class="thead1">Fuel Sale</th>
                                                        <th class="thead1">Total POS</th>
                                                        <th class="thead1">Total Fuel Volume Liters</th>
                                                        <th class="thead1">Journie Fuel Merch Reimbursement</th>
                                                        <th class="thead1">Total Fuel Volume</th>
                                                        <th class="thead1">Total Fuel Sale</th>
                                                        <th class="thead1">Total Non Cash Transaction</th>
                                                        <th class="thead1">GiftCard Sale</th>
                                                        <th class="thead1">Difference POS</th>
                                                        <th class="thead1">Skip Rent</th>
                                                        <th class="thead1">Skip Rent GST</th>
                                                        <th class="thead1">Doordash Rent</th>
                                                        <th class="thead1">Doordash Rent Gst</th>
                                                        <th class="thead1">Uber Eats Rent</th>
                                                        <th class="thead1">Uber Eats GST</th>
                                                        <th class="thead1">Skip Uber Doordash Adjustments</th>
                                                        <th class="thead1">CarWash Rent</th>
                                                        <th class="thead1">Rentable Sale GM Rent</th>
                                                        <th class="thead1">Cigarette Sale</th>
                                                        <th class="thead1">Total Gst Paid On Rentable Sales</th>
                                                        <th class="thead1">Grand Total GST Paid</th>
                                                        <th class="thead1">Fuel Commission</th>
                                                        <th class="thead1">Gst Received On Fuel Commission</th>
                                                        <th class="thead1">Skip Cstore Sale & Gst Refund</th>
                                                        <th class="thead1">Doordash Cstore Sale & Gst Refund</th>
                                                        <th class="thead1">Uber Cstore Sale & Gst Refund</th>
                                                        <th class="thead1">Other Charges</th>
                                                        <th class="thead1">Other Credits</th>
                                                        <th class="thead1">Total Settlement from PDI</th>
                                                        <th class="thead1">EFT Notification</th>
                                                        <th class="thead1">Total Daily Rent</th>
                                                        <th class="thead1">Total Daily Charges</th>
                                                        <th class="thead1">Total Daily Credits</th>
                                                        <th class="thead1">Settlements</th>
                                                        <th class="thead1">Difference Settlements</th>
                                                        <th class="thead1">Difference EFT Notifications</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                </tbody>
                                                <tfoot>
                                                    <tr>
                                                        <td colspan="3"><strong
                                                                style="font-size: 18px; font-weight: 700">Total:</strong>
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
                                                        <td class="tableAmount report-diff">
                                                            <label id="lbl_DifferencePOS"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_SkipRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_SkipRentGST"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_DoordashRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_DoordashRentGst"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_UberEatsRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_UberEatsGst"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_SkipUberDoordashAdjustments"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_CarWashRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_RentableSaleGMRent"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_CigaretteSale"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_TotalGstPaidOnRentableSales"></label>
                                                        </td>
                                                        <td class="tableAmount">
                                                            <label id="lbl_GrandTotalGSTPaid"></label>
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
                                                        <td class="tableAmount report-diff">
                                                            <label id="lbl_DifferenceSettlements"></label>
                                                        </td>
                                                        <td class="tableAmount report-diff">
                                                            <label id="lbl_DifferenceEFTNotifications"></label>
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
                </div>
            </section>
        </div>

        <script type="text/javascript">
            var count = 0;
            const tblElectronicSettlementDailyReportBody = $('#tblElectronicSettlementDailyReport tbody');
            const tblElectronicSettlementDailyReport = $('#tblElectronicSettlementDailyReport');
            const tblElectronicSettlementMonthlyReportBody = $('#tblElectronicSettlementMonthlyReport tbody');
            const tblElectronicSettlementMonthlyReport = $('#tblElectronicSettlementMonthlyReport');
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
                GrandTotalGSTPaid: 0,

                SumOfTotalFuelSale: 0,
                SumOfTotalFuelVolume: 0,
                SumOfFuelCommission: 0,
                SumOfGstReceivedOnFuelCommission: 0,
                SumOfTotalNonCashTransaction: 0,
                SumOfGiftCardSale: 0,
                SumOfRentableSaleGMRent: 0,
                SumOfCigaretteSale: 0,
                SumOfCarWashRent: 0,
                SumOfTotalGstPaidOnRentableSales: 0,
                SumOfSkipRent: 0,
                SumOfSkipRentGST: 0,
                SumOfUberEatsRent: 0,
                SumOfUberEatsGst: 0,
                SumOfDoordashRent: 0,
                SumOfDoordashRentGst: 0,
                SumOfSkipUberDoordashAdjustments: 0,
                SumOfSkipCstoreSaleandGstRefund: 0,
                SumOfDoordashCstoreSaleandGstRefund: 0,
                SumOfUberCstoreSaleandGstRefund: 0,
                SumOfOtherCharges: 0,
                SumOfOtherCredits: 0,
                SumOfTotalSettlementfromPDI: 0,
                SumOfEFTNotification: 0,
                SumOfFuelSale: 0,
                SumOfTotalPOS: 0,
                SumOfTotalFuelVolumeLiters: 0,
                SumOfJournieFuelMerchReimbursement: 0,
                SumOfDifferencePOS: 0,
                SumOfTotalDailyRent: 0,
                SumOfTotalDailyCharges: 0,
                SumOfTotalDailyCredits: 0,
                SumOfSettlements: 0,
                SumOfDifferenceSettlements: 0,
                SumOfDifferenceEFTNotifications: 0,
                SumOfGrandTotalGSTPaid: 0,

            };

            var sessionSiteCode = '<%= Session["SId"] %>';
            $(document).ready(function () {
                reset();
                showHideTables();
                getCurrentMonthDateRange();
                getSiteList();
                bindMonths();
                getCompantList();
                $('#ddlCompany').change(function () {
                    getSiteByCompany();
                });
                toggle_Report();
                $('#ddlMonth').change(function () {
                    var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                    var currentYear = (new Date()).getFullYear();
                    var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                    var lastDate = new Date(currentYear, selectedMonth, 0);
                    var firstDateString = formatDate(firstDate);
                    var lastDateString = formatDate(lastDate);
                    $("#fm_Datepicker").val(firstDateString);
                    $("#to_Datepicker").val(lastDateString);
                    bindTable()
                });

                $("#btnExport").click(function () {
                    if (confirm("Are you sure you want to download this report?")) {
                        let table = "";
                        let isChecked = $("#chkToggle").is(':checked');
                        if (isChecked)
                            table = document.getElementsByClassName("tableMonthly");
                        else
                            table = document.getElementsByClassName("tableDaily");
                        console.log(table);
                        if (count > 0) {
                            TableToExcel.convert(table[0], {
                                name: isChecked ? `ElectronicSettlementMonthlyReport.xlsx` : `ElectronicSettlementDailyReport.xlsx`,
                                sheet: {
                                    name: 'Electronic Settlement Report'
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
                    let isChecked = $("#chkToggle").is(':checked');
                    if (isChecked) {
                        table = document.getElementsByClassName("tbl_Months")[0];
                        customHeading = siteName + ' Electronic Settlement Monthly Report';
                    }
                    else {
                        table = document.getElementsByClassName("tbl_Dailys")[0];
                        customHeading = siteName + ' Electronic Settlement Daily Report';
                    }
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
            function formatDate(date) {
                var year = date.getFullYear();
                var month = String(date.getMonth() + 1).padStart(2, '0');
                var day = String(date.getDate()).padStart(2, '0');
                return `${year}-${month}-${day}`;
            }
            function bindTable() {
                let isChecked = $("#chkToggle").is(':checked');
                reset();
                var siteId = $("#ddlSite").val() || "";
                var fromDate = $("#fm_Datepicker").val();
                var toDate = $("#to_Datepicker").val();
                var dataToSend = {
                    isMonthly: isChecked,
                    siteCode: siteId,
                    fromDate: fromDate,
                    toDate: toDate
                };
                if (fromDate !== "" && toDate !== "") {
                    if (isChecked) {
                        $.ajax({
                            type: 'POST',
                            url: 'ElectronicSettlement.aspx/GetElectronicSettlementReport',
                            data: JSON.stringify(dataToSend),
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            async: true,
                            success: function (response) {
                                tblElectronicSettlementMonthlyReportBody.empty();
                                if (response != null && response.d != null) {
                                    var data = response.d;
                                    data = $.parseJSON(data);
                                    if (data.length > 0) {
                                        count = data.length;
                                        $.each(data, function (index, item) {

                                            GlbReport.SumOfTotalFuelSale = parseFloat(GlbReport.SumOfTotalFuelSale) + parseFloat(item.SumOfTotalFuelSale);
                                            GlbReport.SumOfTotalFuelVolume = parseFloat(GlbReport.SumOfTotalFuelVolume) + parseFloat(item.SumOfTotalFuelVolume);
                                            GlbReport.SumOfTotalNonCashTransaction = parseFloat(GlbReport.SumOfTotalNonCashTransaction) + parseFloat(item.SumOfTotalNonCashTransaction);
                                            GlbReport.SumOfFuelCommission = parseFloat(GlbReport.SumOfFuelCommission) + parseFloat(item.SumOfFuelCommission);
                                            GlbReport.SumOfGstReceivedOnFuelCommission = parseFloat(GlbReport.SumOfGstReceivedOnFuelCommission) + parseFloat(item.SumOfGstReceivedOnFuelCommission);
                                            GlbReport.SumOfGiftCardSale = parseFloat(GlbReport.SumOfGiftCardSale) + parseFloat(item.SumOfGiftCardSale);
                                            GlbReport.SumOfRentableSaleGMRent = parseFloat(GlbReport.SumOfRentableSaleGMRent) + parseFloat(item.SumOfRentableSaleGMRent);
                                            GlbReport.SumOfCigaretteSale = parseFloat(GlbReport.SumOfCigaretteSale) + parseFloat(item.SumOfCigaretteSale);
                                            GlbReport.SumOfCarWashRent = parseFloat(GlbReport.SumOfCarWashRent) + parseFloat(item.SumOfCarWashRent);
                                            GlbReport.SumOfTotalGstPaidOnRentableSales = parseFloat(GlbReport.SumOfTotalGstPaidOnRentableSales) + parseFloat(item.SumOfTotalGstPaidOnRentableSales);
                                            GlbReport.SumOfSkipRent = parseFloat(GlbReport.SumOfSkipRent) + parseFloat(item.SumOfSkipRent);
                                            GlbReport.SumOfSkipRentGST = parseFloat(GlbReport.SumOfSkipRentGST) + parseFloat(item.SumOfSkipRentGST);
                                            GlbReport.SumOfUberEatsRent = parseFloat(GlbReport.SumOfUberEatsRent) + parseFloat(item.SumOfUberEatsRent);
                                            GlbReport.SumOfUberEatsGst = parseFloat(GlbReport.SumOfUberEatsGst) + parseFloat(item.SumOfUberEatsGst);
                                            GlbReport.SumOfDoordashRent = parseFloat(GlbReport.SumOfDoordashRent) + parseFloat(item.SumOfDoordashRent);
                                            GlbReport.SumOfDoordashRentGst = parseFloat(GlbReport.SumOfDoordashRentGst) + parseFloat(item.SumOfDoordashRentGst);
                                            GlbReport.SumOfSkipUberDoordashAdjustments = parseFloat(GlbReport.SumOfSkipUberDoordashAdjustments) + parseFloat(item.SumOfSkipUberDoordashAdjustments);
                                            GlbReport.SumOfSkipCstoreSaleandGstRefund = parseFloat(GlbReport.SumOfSkipCstoreSaleandGstRefund) + parseFloat(item.SumOfSkipCstoreSaleandGstRefund);
                                            GlbReport.GstReceivedOnFuelCommission = parseFloat(GlbReport.GstReceivedOnFuelCommission) + parseFloat(item.GstReceivedOnFuelCommission);
                                            GlbReport.SumOfDoordashCstoreSaleandGstRefund = parseFloat(GlbReport.SumOfDoordashCstoreSaleandGstRefund) + parseFloat(item.SumOfDoordashCstoreSaleandGstRefund);
                                            GlbReport.SumOfUberCstoreSaleandGstRefund = parseFloat(GlbReport.SumOfUberCstoreSaleandGstRefund) + parseFloat(item.SumOfUberCstoreSaleandGstRefund);
                                            GlbReport.SumOfOtherCharges = parseFloat(GlbReport.SumOfOtherCharges) + parseFloat(item.SumOfOtherCharges);
                                            GlbReport.SumOfOtherCredits = parseFloat(GlbReport.SumOfOtherCredits) + parseFloat(item.SumOfOtherCredits);
                                            GlbReport.SumOfTotalSettlementfromPDI = parseFloat(GlbReport.SumOfTotalSettlementfromPDI) + parseFloat(item.SumOfTotalSettlementfromPDI);
                                            GlbReport.SumOfEFTNotification = parseFloat(GlbReport.SumOfEFTNotification) + parseFloat(item.SumOfEFTNotification);
                                            GlbReport.SumOfFuelSale = parseFloat(GlbReport.SumOfFuelSale) + parseFloat(item.SumOfFuelSale);
                                            GlbReport.SumOfTotalPOS = parseFloat(GlbReport.SumOfTotalPOS) + parseFloat(item.SumOfTotalPOS);
                                            GlbReport.SumOfTotalFuelVolumeLiters = parseFloat(GlbReport.SumOfTotalFuelVolumeLiters) + parseFloat(item.SumOfTotalFuelVolumeLiters);
                                            GlbReport.SumOfJournieFuelMerchReimbursement = parseFloat(GlbReport.SumOfJournieFuelMerchReimbursement) + parseFloat(item.SumOfJournieFuelMerchReimbursement);
                                            GlbReport.SumOfDifferencePOS = parseFloat(GlbReport.SumOfDifferencePOS) + parseFloat(item.SumOfDifferencePOS);
                                            GlbReport.SumOfTotalDailyRent = parseFloat(GlbReport.SumOfTotalDailyRent) + parseFloat(item.SumOfTotalDailyRent);
                                            GlbReport.SumOfTotalDailyCharges = parseFloat(GlbReport.SumOfTotalDailyCharges) + parseFloat(item.SumOfTotalDailyCharges);
                                            GlbReport.SumOfTotalDailyCredits = parseFloat(GlbReport.SumOfTotalDailyCredits) + parseFloat(item.SumOfTotalDailyCredits);
                                            GlbReport.SumOfSettlements = parseFloat(GlbReport.SumOfSettlements) + parseFloat(item.SumOfSettlements);
                                            GlbReport.SumOfDifferenceSettlements = parseFloat(GlbReport.SumOfDifferenceSettlements) + parseFloat(item.SumOfDifferenceSettlements);
                                            GlbReport.SumOfDifferenceEFTNotifications = parseFloat(GlbReport.SumOfDifferenceEFTNotifications) + parseFloat(item.SumOfDifferenceEFTNotifications);
                                            GlbReport.SumOfGrandTotalGSTPaid = parseFloat(GlbReport.SumOfGrandTotalGSTPaid) + parseFloat(item.SumOfGrandTotalGSTPaid);

                                            var row = '<tr>' +
                                                '<td>' + (index + 1) + '</td>' +
                                                '<td>' + item.YearNumber + '</td>' +
                                                '<td>' + item.MonthName + '</td>' +
                                                '<td>' + item.SiteName + '</td>' +
                                                '<td class="tableAmount FuelSale">' + parseFloat(item.SumOfFuelSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalPOS">' + parseFloat(item.SumOfTotalPOS).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalFuelVolumeLiters">' + parseFloat(item.SumOfTotalFuelVolumeLiters).toFixed(2) + '</td>' +
                                                '<td class="tableAmount JournieFuelMerchReimbursement">' + parseFloat(item.SumOfJournieFuelMerchReimbursement).toFixed(2) + '</td>' +
                                                '<td class="TotalVolume tableAmount">' + parseFloat(item.SumOfTotalFuelVolume).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalFuelSale">' + parseFloat(item.SumOfTotalFuelSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalNonCashTransaction">' + parseFloat(item.SumOfTotalNonCashTransaction).toFixed(2) + '</td>' +
                                                '<td class="tableAmount GiftCardSale">' + parseFloat(item.SumOfGiftCardSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount report-diff DifferencePOS">' + parseFloat(item.SumOfDifferencePOS).toFixed(2) + '</td>' +
                                                '<td class="tableAmount SkipRent">' + parseFloat(item.SumOfSkipRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount SkipRentGST">' + parseFloat(item.SumOfSkipRentGST).toFixed(2) + '</td>' +
                                                '<td class="tableAmount DoordashRent">' + parseFloat(item.SumOfDoordashRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount DoordashRentGst">' + parseFloat(item.SumOfDoordashRentGst).toFixed(2) + '</td>' +
                                                '<td class="tableAmount UberEatsRent">' + parseFloat(item.SumOfUberEatsRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount UberEatsGst">' + parseFloat(item.SumOfUberEatsGst).toFixed(2) + '</td>' +
                                                '<td class="tableAmount SkipUberDoordashAdjustments">' + parseFloat(item.SumOfSkipUberDoordashAdjustments).toFixed(2) + '</td>' +
                                                '<td class="tableAmount CarWashRent">' + parseFloat(item.SumOfCarWashRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount RentableSaleGMRent">' + parseFloat(item.SumOfRentableSaleGMRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount CigaretteSale">' + parseFloat(item.SumOfCigaretteSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalGstPaidOnRentableSales">' + parseFloat(item.SumOfTotalGstPaidOnRentableSales).toFixed(2) + '</td>' +
                                                '<td class="tableAmount GrandTotalGSTPaid">' + parseFloat(item.SumOfGrandTotalGSTPaid).toFixed(2) + '</td>' +
                                                '<td class="tableAmount FuelCommission">' + parseFloat(item.SumOfFuelCommission).toFixed(2) + '</td>' +
                                                '<td class="tableAmount GSTFuelCommision">' + parseFloat(item.SumOfGstReceivedOnFuelCommission).toFixed(2) + '</td>' +
                                                '<td class="tableAmount SkipCstoreSaleandGstRefund">' + parseFloat(item.SumOfSkipCstoreSaleandGstRefund).toFixed(2) + '</td>' +
                                                '<td class="tableAmount DoordashCstoreSaleandGstRefund">' + parseFloat(item.SumOfDoordashCstoreSaleandGstRefund).toFixed(2) + '</td>' +
                                                '<td class="tableAmount UberCstoreSaleandGstRefund">' + parseFloat(item.SumOfUberCstoreSaleandGstRefund).toFixed(2) + '</td>' +
                                                '<td class="tableAmount OtherCharges">' + parseFloat(item.SumOfOtherCharges).toFixed(2) + '</td>' +
                                                '<td class="tableAmount OtherCredits">' + parseFloat(item.SumOfOtherCredits).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalSettlementfromPDI">' + parseFloat(item.SumOfTotalSettlementfromPDI).toFixed(2) + '</td>' +
                                                '<td class="tableAmount EFTNotification">' + parseFloat(item.SumOfEFTNotification).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalDailyRent">' + parseFloat(item.SumOfTotalDailyRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalDailyCharges">' + parseFloat(item.SumOfTotalDailyCharges).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalDailyCredits">' + parseFloat(item.SumOfTotalDailyCredits).toFixed(2) + '</td>' +
                                                '<td class="tableAmount Settlements">' + parseFloat(item.SumOfSettlements).toFixed(2) + '</td>' +
                                                '<td class="tableAmount report-diff DifferenceSettlements">' + parseFloat(item.SumOfDifferenceSettlements).toFixed(2) + '</td>' +
                                                '<td class="tableAmount report-diff DifferenceEFTNotifications">' + parseFloat(item.SumOfDifferenceEFTNotifications).toFixed(2) + '</td>' +
                                                '</tr>';
                                            tblElectronicSettlementMonthlyReportBody.append(row);
                                        });
                                        $("#lbl_MTotalVolume").text(GlbReport.SumOfTotalFuelVolume.toFixed(2));
                                        $("#lbl_MTotalFuelSale").text(GlbReport.SumOfTotalFuelSale.toFixed(2));
                                        $("#lbl_MTotalNonCashTransaction").text(GlbReport.SumOfTotalNonCashTransaction.toFixed(2));
                                        $("#lbl_MGiftCardSale").text(GlbReport.SumOfGiftCardSale.toFixed(2));
                                        $("#lbl_MRentableSaleGMRent").text(GlbReport.SumOfRentableSaleGMRent.toFixed(2));
                                        $("#lbl_MCigaretteSale").text(GlbReport.SumOfCigaretteSale.toFixed(2));
                                        $("#lbl_MCarWashRent").text(GlbReport.SumOfCarWashRent.toFixed(2));
                                        $("#lbl_MTotalGstPaidOnRentableSales").text(GlbReport.SumOfTotalGstPaidOnRentableSales.toFixed(2));
                                        $("#lbl_MSkipRent").text(GlbReport.SumOfSkipRent.toFixed(2));
                                        $("#lbl_MSkipRentGST").text(GlbReport.SumOfSkipRentGST.toFixed(2));
                                        $("#lbl_MUberEatsRent").text(GlbReport.SumOfUberEatsRent.toFixed(2));
                                        $("#lbl_MUberEatsGst").text(GlbReport.SumOfUberEatsGst.toFixed(2));
                                        $("#lbl_MDoordashRent").text(GlbReport.SumOfDoordashRent.toFixed(2));
                                        $("#lbl_MDoordashRentGst").text(GlbReport.SumOfDoordashRentGst.toFixed(2));
                                        $("#lbl_MSkipUberDoordashAdjustments").text(GlbReport.SumOfSkipUberDoordashAdjustments.toFixed(2));
                                        $("#lbl_MFuelCommission").text(GlbReport.SumOfFuelCommission.toFixed(2));
                                        $("#lbl_MGSTFuelCommision").text(GlbReport.SumOfGstReceivedOnFuelCommission.toFixed(2));
                                        $("#lbl_MSkipCstoreSaleandGstRefund").text(GlbReport.SumOfSkipCstoreSaleandGstRefund.toFixed(2));
                                        $("#lbl_MDoordashCstoreSaleandGstRefund").text(GlbReport.SumOfDoordashCstoreSaleandGstRefund.toFixed(2));
                                        $("#lbl_MUberCstoreSaleandGstRefund").text(GlbReport.SumOfUberCstoreSaleandGstRefund.toFixed(2));
                                        $("#lbl_MOtherCharges").text(GlbReport.SumOfOtherCharges.toFixed(2));
                                        $("#lbl_MOtherCredits").text(GlbReport.SumOfOtherCredits.toFixed(2));
                                        $("#lbl_MTotalSettlementfromPDI").text(GlbReport.SumOfTotalSettlementfromPDI.toFixed(2));
                                        $("#lbl_MEFTNotification").text(GlbReport.SumOfEFTNotification.toFixed(2));
                                        $("#lbl_MFuelSale").text(GlbReport.SumOfFuelSale.toFixed(2));
                                        $("#lbl_MTotalPOS").text(GlbReport.SumOfTotalPOS.toFixed(2));
                                        $("#lbl_MTotalFuelVolumeLiters").text(GlbReport.SumOfTotalFuelVolumeLiters.toFixed(2));
                                        $("#lbl_MJournieFuelMerchReimbursement").text(GlbReport.SumOfJournieFuelMerchReimbursement.toFixed(2));
                                        $("#lbl_MDifferencePOS").text(GlbReport.SumOfDifferencePOS.toFixed(2));
                                        $("#lbl_MTotalDailyRent").text(GlbReport.SumOfTotalDailyRent.toFixed(2));
                                        $("#lbl_MTotalDailyCharges").text(GlbReport.SumOfTotalDailyCharges.toFixed(2));
                                        $("#lbl_MTotalDailyCredits").text(GlbReport.SumOfTotalDailyCredits.toFixed(2));
                                        $("#lbl_MSettlements").text(GlbReport.SumOfSettlements.toFixed(2));
                                        $("#lbl_MDifferenceSettlements").text(GlbReport.SumOfDifferenceSettlements.toFixed(2));
                                        $("#lbl_MDifferenceEFTNotifications").text(GlbReport.SumOfDifferenceEFTNotifications.toFixed(2));
                                        $("#lbl_MGrandTotalGSTPaid").text(GlbReport.SumOfGrandTotalGSTPaid.toFixed(2));

                                        // Highlight ANY negative numeric values across the whole table (rows + footer)
                                        applyElectronicSettlementNegativeColors(tblElectronicSettlementMonthlyReport[0]);
                                    }
                                    else {
                                        count = 0;
                                        reset();
                                        var row = '<tr>' +
                                            '<td colspan="38"> NO RECORDS FOUND </td>' +
                                            '</tr>';
                                        tblElectronicSettlementMonthlyReportBody.append(row);
                                    }
                                }
                            },
                            error: function (error) {

                                count = 0;
                                console.log('Error:', error);
                            }
                        });
                    }
                    else {
                        $.ajax({
                            type: 'POST',
                            url: 'ElectronicSettlement.aspx/GetElectronicSettlementReport',
                            data: JSON.stringify(dataToSend),
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            async: true,
                            success: function (response) {

                                tblElectronicSettlementDailyReportBody.empty();
                                if (response != null && response.d != null) {
                                    var data = response.d;
                                    data = $.parseJSON(data);
                                    if (data.length > 0) {
                                        count = data.length;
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
                                            GlbReport.SkipRentGST = parseFloat(GlbReport.SkipRentGST) + parseFloat(item.SkipRentGstVal);
                                            GlbReport.UberEatsRent = parseFloat(GlbReport.UberEatsRent) + parseFloat(item.UberEatsRent);
                                            GlbReport.UberEatsGst = parseFloat(GlbReport.UberEatsGst) + parseFloat(item.UberEatsGst);
                                            GlbReport.DoordashRent = parseFloat(GlbReport.DoordashRent) + parseFloat(item.DoordashRent);
                                            GlbReport.DoordashRentGst = parseFloat(GlbReport.DoordashRentGst) + parseFloat(item.DoordashRentGst);
                                            GlbReport.SkipUberDoordashAdjustments = parseFloat(GlbReport.SkipUberDoordashAdjustments) + parseFloat(item.SkipUberDoordashAdjustments);
                                            // FuelCommission was being added twice -> totals were wrong (double)
                                            GlbReport.GstReceivedOnFuelCommission = parseFloat(GlbReport.GstReceivedOnFuelCommission) + parseFloat(item.GstReceivedOnFuelCommission);
                                            GlbReport.SkipCstoreSaleandGstRefund = parseFloat(GlbReport.SkipCstoreSaleandGstRefund) + parseFloat(item.SkipCstoreSaleandGstRefundVal);
                                            GlbReport.DoordashCstoreSaleandGstRefund = parseFloat(GlbReport.DoordashCstoreSaleandGstRefund) + parseFloat(item.DoordashCstoreSaleandGstRefund);
                                            GlbReport.UberCstoreSaleandGstRefund = parseFloat(GlbReport.UberCstoreSaleandGstRefund) + parseFloat(item.UberCstoreSaleandGstRefund);
                                            GlbReport.OtherCharges = parseFloat(GlbReport.OtherCharges) + parseFloat(item.OtherCharges);
                                            GlbReport.OtherCredits = parseFloat(GlbReport.OtherCredits) + parseFloat(item.OtherCredits);
                                            GlbReport.TotalSettlementfromPDI = parseFloat(GlbReport.TotalSettlementfromPDI) + parseFloat(item.TotalSettlementfromPDI);
                                            GlbReport.EFTNotification = parseFloat(GlbReport.EFTNotification) + parseFloat(item.EFTNotification);
                                            GlbReport.FuelSale = parseFloat(GlbReport.FuelSale) + parseFloat(item.FuelSale);
                                            GlbReport.TotalPOS = parseFloat(GlbReport.TotalPOS) + parseFloat(item.TotalPOSVal);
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
                                                '<td><a id="aid" href="../EOD/ElectronicSettlement_PDI.aspx?dt=' + item.StrSessionDate + '&sid=' + item.SiteCode + '" target="_blank">' + item.StrSessionDate + '</a></td>' +
                                                '<td>' + item.SiteName + '</td>' +
                                                '<td class="tableAmount FuelSale">' + parseFloat(item.FuelSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalPOS">' + parseFloat(item.TotalPOSVal).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalFuelVolumeLiters">' + parseFloat(item.TotalFuelVolumeLiters).toFixed(2) + '</td>' +
                                                '<td class="tableAmount JournieFuelMerchReimbursement">' + parseFloat(item.JournieFuelMerchReimbursement).toFixed(2) + '</td>' +
                                                '<td class="TotalVolume tableAmount">' + parseFloat(item.TotalVolume).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalFuelSale">' + parseFloat(item.TotalFuelSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalNonCashTransaction">' + parseFloat(item.TotalNonCashTransaction).toFixed(2) + '</td>' +
                                                '<td class="tableAmount GiftCardSale">' + parseFloat(item.GiftCardSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount report-diff DifferencePOS">' + parseFloat(item.DifferencePOS).toFixed(2) + '</td>' +
                                                '<td class="tableAmount SkipRent">' + parseFloat(item.SkipRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount SkipRentGST">' + parseFloat(item.SkipRentGstVal).toFixed(2) + '</td>' +
                                                '<td class="tableAmount DoordashRent">' + parseFloat(item.DoordashRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount DoordashRentGst">' + parseFloat(item.DoordashRentGst).toFixed(2) + '</td>' +
                                                '<td class="tableAmount UberEatsRent">' + parseFloat(item.UberEatsRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount UberEatsGst">' + parseFloat(item.UberEatsGst).toFixed(2) + '</td>' +
                                                '<td class="tableAmount SkipUberDoordashAdjustments">' + parseFloat(item.SkipUberDoordashAdjustments).toFixed(2) + '</td>' +
                                                '<td class="tableAmount CarWashRent">' + parseFloat(item.CarWashRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount RentableSaleGMRent">' + parseFloat(item.RentableSaleGMRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount CigaretteSale">' + parseFloat(item.CigaretteSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalGstPaidOnRentableSales">' + parseFloat(item.TotalGstPaidOnRentableSales).toFixed(2) + '</td>' +
                                                '<td class="tableAmount GrandTotalGSTPaid">' + parseFloat(item.GrandTotalGSTPaid).toFixed(2) + '</td>' +
                                                '<td class="tableAmount FuelCommission">' + parseFloat(item.FuelCommission).toFixed(2) + '</td>' +
                                                '<td class="tableAmount GSTFuelCommision">' + parseFloat(item.GSTFuelCommision).toFixed(2) + '</td>' +
                                                '<td class="tableAmount SkipCstoreSaleandGstRefund">' + parseFloat(item.SkipCstoreSaleandGstRefundVal).toFixed(2) + '</td>' +
                                                '<td class="tableAmount DoordashCstoreSaleandGstRefund">' + parseFloat(item.DoordashCstoreSaleandGstRefund).toFixed(2) + '</td>' +
                                                '<td class="tableAmount UberCstoreSaleandGstRefund">' + parseFloat(item.UberCstoreSaleandGstRefund).toFixed(2) + '</td>' +
                                                '<td class="tableAmount OtherCharges">' + parseFloat(item.OtherCharges).toFixed(2) + '</td>' +
                                                '<td class="tableAmount OtherCredits">' + parseFloat(item.OtherCredits).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalSettlementfromPDI">' + parseFloat(item.TotalSettlementfromPDI).toFixed(2) + '</td>' +
                                                //'<td class="tableAmount EFTNotification">' + parseFloat(item.EFTNotification).toFixed(2) + '</td>' +
                                                '<td class="tableAmount EFTNotification">' + '<a href="../EOD/ElectronicSettlement_PDI.aspx?sid=' + encodeURIComponent(item.SiteCode) +
                                                '&dt=' + encodeURIComponent(item.StrSessionDate) +
                                                '" target="_blank" class="settlement-link">' + parseFloat(item.TotalSettlementfromPDI).toFixed(2) + '</a></td>' +
                                                '<td class="tableAmount TotalDailyRent">' + parseFloat(item.TotalDailyRent).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalDailyCharges">' + parseFloat(item.TotalDailyCharges).toFixed(2) + '</td>' +
                                                '<td class="tableAmount TotalDailyCredits">' + parseFloat(item.TotalDailyCredits).toFixed(2) + '</td>' +
                                                '<td class="tableAmount Settlements">' + parseFloat(item.Settlements).toFixed(2) + '</td>' +
                                                '<td class="tableAmount report-diff DifferenceSettlements">' + parseFloat(item.DifferenceSettlements).toFixed(2) + '</td>' +
                                                '<td class="tableAmount report-diff DifferenceEFTNotifications">' + parseFloat(item.DifferenceEFTNotifications).toFixed(2) + '</td>' +
                                                '</tr>';
                                            tblElectronicSettlementDailyReportBody.append(row);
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

                                        // Highlight ANY negative numeric values across the whole table (rows + footer)
                                        applyElectronicSettlementNegativeColors(tblElectronicSettlementDailyReport[0]);
                                    }
                                    else {
                                        count = 0;
                                        reset();
                                        var row = '<tr>' +
                                            '<td colspan="38"> NO RECORDS FOUND </td>' +
                                            '</tr>';
                                        tblElectronicSettlementDailyReportBody.append(row);
                                    }
                                }
                            },
                            error: function (error) {
                                count = 0;
                                console.log('Error:', error);
                            }
                        });
                    }
                }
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

                $("#lbl_MTotalVolume").text("");
                $("#lbl_MTotalFuelSale").text("");
                $("#lbl_MTotalNonCashTransaction").text("");
                $("#lbl_MGiftCardSale").text("");
                $("#lbl_MRentableSaleGMRent").text("");
                $("#lbl_MCigaretteSale").text("");
                $("#lbl_MCarWashRent").text("");
                $("#lbl_MTotalGstPaidOnRentableSales").text("");
                $("#lbl_MSkipRent").text("");
                $("#lbl_MSkipRentGST").text("");
                $("#lbl_MUberEatsRent").text("");
                $("#lbl_MUberEatsGst").text("");
                $("#lbl_MDoordashRent").text("");
                $("#lbl_MDoordashRentGst").text("");
                $("#lbl_MSkipUberDoordashAdjustments").text("");
                $("#lbl_MFuelCommission").text("");
                $("#lbl_MGSTFuelCommision").text("");
                $("#lbl_MSkipCstoreSaleandGstRefund").text("");
                $("#lbl_MDoordashCstoreSaleandGstRefund").text("");
                $("#lbl_MUberCstoreSaleandGstRefund").text("");
                $("#lbl_MOtherCharges").text("");
                $("#lbl_MOtherCredits").text("");
                $("#lbl_MTotalSettlementfromPDI").text("");
                $("#lbl_MEFTNotification").text("");
                $("#lbl_MFuelSale").text("");
                $("#lbl_MTotalPOS").text("");
                $("#lbl_MTotalFuelVolumeLiters").text("");
                $("#lbl_MJournieFuelMerchReimbursement").text("");
                $("#lbl_MDifferencePOS").text("");
                $("#lbl_MTotalDailyRent").text("");
                $("#lbl_MTotalDailyCharges").text("");
                $("#lbl_MTotalDailyCredits").text("");
                $("#lbl_MSettlements").text("");
                $("#lbl_MDifferenceSettlements").text("");
                $("#lbl_MDifferenceEFTNotifications").text("");
                $("#lbl_MGrandTotalGSTPaid").text("");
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
                    GrandTotalGSTPaid: 0,

                    SumOfTotalFuelSale: 0,
                    SumOfTotalFuelVolume: 0,
                    SumOfFuelCommission: 0,
                    SumOfGstReceivedOnFuelCommission: 0,
                    SumOfTotalNonCashTransaction: 0,
                    SumOfGiftCardSale: 0,
                    SumOfRentableSaleGMRent: 0,
                    SumOfCigaretteSale: 0,
                    SumOfCarWashRent: 0,
                    SumOfTotalGstPaidOnRentableSales: 0,
                    SumOfSkipRent: 0,
                    SumOfSkipRentGST: 0,
                    SumOfUberEatsRent: 0,
                    SumOfUberEatsGst: 0,
                    SumOfDoordashRent: 0,
                    SumOfDoordashRentGst: 0,
                    SumOfSkipUberDoordashAdjustments: 0,
                    SumOfSkipCstoreSaleandGstRefund: 0,
                    SumOfDoordashCstoreSaleandGstRefund: 0,
                    SumOfUberCstoreSaleandGstRefund: 0,
                    SumOfOtherCharges: 0,
                    SumOfOtherCredits: 0,
                    SumOfTotalSettlementfromPDI: 0,
                    SumOfEFTNotification: 0,
                    SumOfFuelSale: 0,
                    SumOfTotalPOS: 0,
                    SumOfTotalFuelVolumeLiters: 0,
                    SumOfJournieFuelMerchReimbursement: 0,
                    SumOfDifferencePOS: 0,
                    SumOfTotalDailyRent: 0,
                    SumOfTotalDailyCharges: 0,
                    SumOfTotalDailyCredits: 0,
                    SumOfSettlements: 0,
                    SumOfDifferenceSettlements: 0,
                    SumOfDifferenceEFTNotifications: 0,
                    SumOfGrandTotalGSTPaid: 0,
                };
            }

            function applyElectronicSettlementNegativeColors(root) {
                try {
                    var $root = root ? $(root) : $(document);
                    var eps = 0.0005;

                    function parseNumber(text) {
                        var t = (text || '').toString();
                        t = t.replace(/\u00A0/g, ' '); // NBSP
                        t = t.replace(/,/g, '').trim();
                        if (t === '') return NaN;
                        // Support accounting format: (123.45)
                        var isParenNeg = /^\s*\(.*\)\s*$/.test(t);
                        if (isParenNeg) t = t.replace(/^\s*\(|\)\s*$/g, '').trim();
                        var m = t.match(/-?\d+(\.\d+)?/);
                        var v = m ? parseFloat(m[0]) : NaN;
                        if (isNaN(v)) return v;
                        if (isParenNeg) return -Math.abs(v);
                        return v;
                    }

                    function getTextOrValue($el) {
                        if (!$el || $el.length === 0) return '';
                        var tag = (($el[0].tagName || '') + '').toLowerCase();
                        if (tag === 'input' || tag === 'textarea' || tag === 'select') return ($el.val() || '').toString();
                        // Common in footers: <td><label>...</label></td>
                        var $inner = $el.find('input,textarea,select,label,a').first();
                        if ($inner.length) {
                            if ($inner.is('input,textarea,select')) return ($inner.val() || '').toString();
                            return ($inner.text() || '').toString();
                        }
                        return ($el.text() || '').toString();
                    }

                    // Only scan numeric columns: .tableAmount (covers both body + footer totals)
                    $root.find('td.tableAmount, th.tableAmount').each(function () {
                        var $cell = $(this);
                        var v = parseNumber(getTextOrValue($cell));

                        // Remove both classes first
                        $cell.removeClass('neg-value pos-value');

                        // Apply appropriate class based on value
                        if (!isNaN(v)) {
                            if (v < -eps) {
                                $cell.addClass('neg-value');
                            } else if (v > eps) {
                                $cell.addClass('pos-value');
                            }
                        }
                    });
                } catch (e) { /* ignore */ }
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



            function toggle_Report() {
                tblElectronicSettlementDailyReportBody.empty();
                tblElectronicSettlementMonthlyReportBody.empty();
                reset();
                showHideTables()
                if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                    bindTable();
                }
            }

            function showHideTables() {

                let isChecked = $("#chkToggle").is(':checked');
                if (isChecked) {
                    tblElectronicSettlementDailyReport.hide();
                    tblElectronicSettlementMonthlyReport.show();
                } else {
                    tblElectronicSettlementMonthlyReport.hide();
                    tblElectronicSettlementDailyReport.show();
                }
            }

            function getCompantList() {
                $.ajax({
                    type: 'POST',
                    url: 'ElectronicSettlement.aspx/GetCompanyForDropdown',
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
                var dataToSend = {
                    companyName: $('#ddlCompany option:selected').val() || 0
                };
                $.ajax({
                    type: 'POST',
                    url: 'ElectronicSettlement.aspx/GetSiteByCompanyNameForDropdown',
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
                        value: item.SiteId,
                        text: item.SiteName
                    }));
                });
            }
        </script>
    </asp:Content>