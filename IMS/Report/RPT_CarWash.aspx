<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="RPT_CarWash.aspx.cs" Inherits="IMS.Report.RPT_CarWash" %>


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
        .tb_Col{
            background-color:#F4D35E;
        }
        .tb_ColDiff{
            background-color:#f95738;
        }
        .tb_ColFoot{
            background-color:#a8dadc;
        }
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
                <li class="active">CarWash Detailed Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">CarWash Detailed Report</h3>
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

                                                <th class="thead1">Item Sale POS</th>
                                                <th class="thead1">GST Collected</th>
                                                <th class="thead1">Total Sales POS</th>

                                                <th class="thead1">Automotive Products & Others</th>
                                                <th class="thead1">GST On Automotive</th>
                                                <th class="thead1">Tap & Wash</th>
                                                <th class="thead1">1 Min Car Wash(T&P)</th>
                                                <th class="thead1">GST On 1 Min Car Wash</th>
                                                <th class="thead1">Total</th>
                                                <th class="thead1">Sales Difference</th>

                                                <th class="thead1">Total POS</th>
                                                <th class="thead1">Tap & Wash Payout</th>
                                                <th class="thead1">Canadian Cash</th>
                                                <th class="thead1">Difference</th>

                                                <th class="thead1">Dummy Coin Sold</th>
                                                <th class="thead1">Car Wash Money Coins</th>
                                                <th class="thead1">Dummy Coins</th>
                                                <th class="thead1">Total Coins</th>
                                                <th class="thead1">Cash Difference(Actual Cash)</th>

                                                <th class="thead1">Accupump Tap & Wash</th>
                                                <th class="thead1">Accupump Cash Income Includes Dummy</th>
                                                <th class="thead1">Difference</th>

                                                <th class="thead1">CarWash Rent PDI</th>
                                                <th class="thead1">Car Wash Rent Calculation</th>
                                                <th class="thead1">Difference</th>
                                                 <th class="thead1">Total Car Wash Sale</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="2" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_ItemSalePos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_GSTCollected"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_TotalSalePos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_AutomativeProdOther"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_GSTOnAutomative"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_TapWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_OneMinCarWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_GSTOnOneMinCarWash"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_Total"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff">
                                                    <label id="lbl_SaleDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_TotalPos"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_TapWashPayment"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_CanadianCash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff">
                                                    <label id="lbl_Diff"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_DummyCoinSold"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_CarWashMoneyCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_DummyCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_Col">
                                                    <label id="lbl_TotalCoins"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff">
                                                    <label id="lbl_CashDiff"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_AccupumpTapWash"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_AccupumpCashIncomeIncludeDummy"></label>
                                                </td>
                                                <td class="tableAmount tb_ColDiff">
                                                    <label id="lbl_DiffCashAccuVSActual"></label>
                                                </td>

                                                 <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_CarwasRentPDI"></label>
                                                </td>
                                                 <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_CarwashRentCalculation"></label>
                                                </td>
                                                 <td class="tableAmount tb_ColDiff">
                                                    <label id="lbl_CarwashDiffLast"></label>
                                                </td>
                                                 <td class="tableAmount tb_Col">
                                                    <label id="lbl_TotalCarWashSale"></label>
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
            ItemSalePos: 0,
            GSTCollected: 0,
            TotalSalePos: 0,

            TotalPos: 0,
            TapWashPayment: 0,
            CanadianCash: 0,
            Diff: 0,

            AutomativeProdOther: 0,
            GSTOnAutomative: 0,
            TapWash: 0,
            OneMinCarWash: 0,
            GSTOnOneMinCarWash: 0,
            Total: 0,
            SaleDiff: 0,

            DummyCoinSold: 0,
            CarWashMoneyCoins: 0,
            DummyCoins: 0,
            TotalCoins: 0,
            CashDiff: 0,

            AccupumpTapWash: 0,
            AccupumpCashIncomeIncludeDummy: 0,
            DiffCashAccuVSActual: 0,

            CarwasRentPDI: 0,
            CarwashRentCalculation: 0,
            CarwashDiffLast: 0,
            TotalCarWashSale: 0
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
                url: 'RPT_CarWash.aspx/GetDetailedCarWashReport',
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
                                GlbReport.ItemSalePos = parseFloat(GlbReport.ItemSalePos||0) + parseFloat(item.ItemSalePos);
                                GlbReport.GSTCollected = parseFloat(GlbReport.GSTCollected || 0) + parseFloat(item.GSTCollected);
                                GlbReport.TotalSalePos = parseFloat(GlbReport.TotalSalePos || 0) + parseFloat(item.TotalSalePos);

                                GlbReport.TotalPos = parseFloat(GlbReport.TotalPos || 0) + parseFloat(item.TotalPos);
                                GlbReport.TapWashPayment = parseFloat(GlbReport.TapWashPayment || 0) + parseFloat(item.TapWashPayment);
                                GlbReport.CanadianCash = parseFloat(GlbReport.CanadianCash || 0) + parseFloat(item.CanadianCash);
                                GlbReport.Diff = parseFloat(GlbReport.Diff || 0) + parseFloat(item.Diff);

                                GlbReport.AutomativeProdOther = parseFloat(GlbReport.AutomativeProdOther || 0) + parseFloat(item.AutomativeProdOther);
                                GlbReport.GSTOnAutomative = parseFloat(GlbReport.GSTOnAutomative || 0) + parseFloat(item.GSTOnAutomative);
                                GlbReport.TapWash = parseFloat(GlbReport.TapWash || 0) + parseFloat(item.TapWash);
                                GlbReport.OneMinCarWash = parseFloat(GlbReport.OneMinCarWash || 0) + parseFloat(item.OneMinCarWash);
                                GlbReport.GSTOnOneMinCarWash = parseFloat(GlbReport.GSTOnOneMinCarWash || 0) + parseFloat(item.GSTOnOneMinCarWash);
                                GlbReport.Total = parseFloat(GlbReport.Total || 0) + parseFloat(item.Total);
                                GlbReport.SaleDiff = parseFloat(GlbReport.SaleDiff || 0) + parseFloat(item.SaleDiff);

                                GlbReport.DummyCoinSold = parseFloat(GlbReport.DummyCoinSold || 0) + parseFloat(item.DummyCoinSold);
                                GlbReport.CarWashMoneyCoins = parseFloat(GlbReport.CarWashMoneyCoins || 0) + parseFloat(item.CarWashMoneyCoins);
                                GlbReport.DummyCoins = parseFloat(GlbReport.DummyCoins || 0) + parseFloat(item.DummyCoins);
                                GlbReport.TotalCoins = parseFloat(GlbReport.TotalCoins || 0) + parseFloat(item.TotalCoins);
                                GlbReport.CashDiff = parseFloat(GlbReport.CashDiff || 0) + parseFloat(item.CashDiff);

                                GlbReport.AccupumpTapWash = parseFloat(GlbReport.AccupumpTapWash || 0) + parseFloat(item.AccupumpTapWash);
                                GlbReport.AccupumpCashIncomeIncludeDummy = parseFloat(GlbReport.TotAccupumpCashIncomeIncludeDummyal || 0) + parseFloat(item.AccupumpCashIncomeIncludeDummy);
                                GlbReport.DiffCashAccuVSActual = parseFloat(GlbReport.DiffCashAccuVSActual || 0) + parseFloat(item.DiffCashAccuVSActual);

                                GlbReport.CarwasRentPDI = parseFloat(GlbReport.CarwasRentPDI || 0) + parseFloat(item.CarwasRentPDI);
                                GlbReport.CarwashRentCalculation = parseFloat(GlbReport.CarwashRentCalculation || 0) + parseFloat(item.CarwashRentCalculation);
                                GlbReport.CarwashDiffLast = parseFloat(GlbReport.CarwashDiffLast || 0) + parseFloat(item.CarwashDiffLast);
                                GlbReport.TotalCarWashSale = parseFloat(GlbReport.TotalCarWashSale || 0) + parseFloat(item.TotalCarWashSale);

                                var row = '<tr>' +
                                    '<td>' + (index + 1) + '</td>' +
                                    '<td>' + item.StrDate + '</td>' +

                                    '<td class="tableAmount">' + parseFloat(item.ItemSalePos).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.GSTCollected).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_Col">' + parseFloat(item.TotalSalePos).toFixed(2) + '</td>' +

                                    '<td class="tableAmount">' + parseFloat(item.AutomativeProdOther).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.GSTOnAutomative).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TapWash).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.OneMinCarWash).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.GSTOnOneMinCarWash).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_Col">' + parseFloat(item.Total).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_ColDiff">' + parseFloat(item.SaleDiff).toFixed(2) + '</td>' +

                                    '<td class="tableAmount tb_Col">' + parseFloat(item.TotalPos).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TapWashPayment).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.CanadianCash).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_ColDiff">' + item.Diff + '</td>' +

                                    '<td class="tableAmount">' + item.DummyCoinSold + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.CarWashMoneyCoins).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.DummyCoins).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_Col">' + parseFloat(item.TotalCoins).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_ColDiff">' + parseFloat(item.CashDiff).toFixed(2) + '</td>' +

                                    '<td class="tableAmount">' + parseFloat(item.AccupumpTapWash).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.AccupumpCashIncomeIncludeDummy).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_ColDiff">' + parseFloat(item.DiffCashAccuVSActual).toFixed(2) + '</td>' +

                                    '<td class="tableAmount">' + parseFloat(item.CarwasRentPDI).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.CarwashRentCalculation).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_ColDiff">' + parseFloat(item.CarwashDiffLast).toFixed(2) + '</td>' +
                                    '<td class="tableAmount tb_Col">' + parseFloat(item.TotalCarWashSale).toFixed(2) + '</td>' +
                                    '</tr>';
                                tableBody.append(row);
                            });
                            $("#lbl_ItemSalePos").text(GlbReport.ItemSalePos.toFixed(2));
                            $("#lbl_GSTCollected").text(GlbReport.GSTCollected.toFixed(2));
                            $("#lbl_TotalSalePos").text(GlbReport.TotalSalePos.toFixed(2));

                            $("#lbl_AutomativeProdOther").text(GlbReport.AutomativeProdOther.toFixed(2));
                            $("#lbl_GSTOnAutomative").text(GlbReport.GSTOnAutomative.toFixed(2));
                            $("#lbl_TapWash").text(GlbReport.TapWash.toFixed(2));
                            $("#lbl_OneMinCarWash").text(GlbReport.OneMinCarWash.toFixed(2));
                            $("#lbl_GSTOnOneMinCarWash").text(GlbReport.GSTOnOneMinCarWash.toFixed(2));
                            $("#lbl_Total").text(GlbReport.Total.toFixed(2));
                            $("#lbl_SaleDiff").text(GlbReport.SaleDiff.toFixed(2));

                            $("#lbl_TotalPos").text(GlbReport.TotalPos.toFixed(2));
                            $("#lbl_TapWashPayment").text(GlbReport.TapWashPayment.toFixed(2));
                            $("#lbl_CanadianCash").text(GlbReport.CanadianCash.toFixed(2));
                            $("#lbl_Diff").text(GlbReport.Diff.toFixed(2));

                            $("#lbl_DummyCoinSold").text(GlbReport.DummyCoinSold.toFixed(2));
                            $("#lbl_CarWashMoneyCoins").text(GlbReport.CarWashMoneyCoins.toFixed(2));
                            $("#lbl_DummyCoins").text(GlbReport.DummyCoins.toFixed(2));
                            $("#lbl_TotalCoins").text(GlbReport.TotalCoins.toFixed(2));
                            $("#lbl_CashDiff").text(GlbReport.CashDiff.toFixed(2));

                            $("#lbl_AccupumpTapWash").text(GlbReport.AccupumpTapWash.toFixed(2));
                            $("#lbl_AccupumpCashIncomeIncludeDummy").text(GlbReport.AccupumpCashIncomeIncludeDummy.toFixed(2));
                            $("#lbl_DiffCashAccuVSActual").text(GlbReport.DiffCashAccuVSActual.toFixed(2));

                            $("#lbl_CarwasRentPDI").text(GlbReport.CarwasRentPDI.toFixed(2));
                            $("#lbl_CarwashRentCalculation").text(GlbReport.CarwashRentCalculation.toFixed(2));
                            $("#lbl_CarwashDiffLast").text(GlbReport.CarwashDiffLast.toFixed(2));
                            $("#lbl_TotalCarWashSale").text(GlbReport.TotalCarWashSale.toFixed(2));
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
            $("#lbl_ItemSalePos").text("");
            $("#lbl_GSTCollected").text("");
            $("#lbl_TotalSalePos").text("");

            $("#lbl_AutomativeProdOther").text("");
            $("#lbl_GSTOnAutomative").text("");
            $("#lbl_TapWash").text("");
            $("#lbl_OneMinCarWash").text("");
            $("#lbl_GSTOnOneMinCarWash").text("");
            $("#lbl_Total").text("");
            $("#lbl_SaleDiff").text("");

            $("#lbl_TotalPos").text("");
            $("#lbl_TapWashPayment").text("");
            $("#lbl_CanadianCash").text("");
            $("#lbl_Diff").text("");

            $("#lbl_DummyCoinSold").text("");
            $("#lbl_CarWashMoneyCoins").text("");
            $("#lbl_DummyCoins").text("");
            $("#lbl_TotalCoins").text("");
            $("#lbl_CashDiff").text("");

            $("#lbl_AccupumpTapWash").text("");
            $("#lbl_AccupumpCashIncomeIncludeDummy").text("");
            $("#lbl_DiffCashAccuVSActual").text("");

            $("#lbl_CarwasRentPDI").text("");
            $("#lbl_CarwashRentCalculation").text("");
            $("#lbl_CarwashDiffLast").text("");
            $("#lbl_TotalCarWashSale").text("");
            GlbReport = {
                ItemSalePos: 0,
                GSTCollected: 0,
                TotalSalePos: 0,

                TotalPos: 0,
                TapWashPayment: 0,
                CanadianCash: 0,
                Diff: 0,

                AutomativeProdOther: 0,
                GSTOnAutomative: 0,
                TapWash: 0,
                OneMinCarWash: 0,
                GSTOnOneMinCarWash: 0,
                Total: 0,
                SaleDiff: 0,

                DummyCoinSold: 0,
                CarWashMoneyCoins: 0,
                DummyCoins: 0,
                TotalCoins: 0,
                CashDiff: 0,

                AccupumpTapWash: 0,
                AccupumpCashIncomeIncludeDummy: 0,
                DiffCashAccuVSActual: 0,

                CarwasRentPDI: 0,
                CarwashRentCalculation: 0,
                CarwashDiffLast: 0,
                TotalCarWashSale: 0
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
