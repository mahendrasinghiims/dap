<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Carwash.aspx.cs" Inherits="IMS.EOD.Carwash" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript" src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
    <script type="text/javascript" src="../Scripts/CarWas.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Car Wash</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="box box-primary">
                    <div class="box-header with-border" style="padding-left: 5%">
                        <h3 class="box-title">Car Wash</h3>
                    </div>

                    <div class="col-md-2" style="padding: 0%; float: right">
                        <a id="aid" href="../Report/RPT_CarWash.aspx" target="_blank" class="btn btn-primary btn-block">View Report</a>
                    </div>
                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                        <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                            <ItemTemplate>
                                <table class="table">
                                    <tr>
                                        <td colspan="2">
                                            <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                    <!-- /.box-header -->

                    <div class="box-body">
                        <div class="container">
                            <div class="row" id="form" runat="server">
                                <div class="col-md-6" style="padding: 0%">
                                    <div class="panel panel-default">
                                        <div class="panel-heading text-center">
                                            <h3 class="panel-title">Data From Carwash Shift End</h3>
                                        </div>
                                        <div class="panel-body" style="height: 250px">
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Date</label>
                                                <div class="col-sm-9">
                                                    <input type="text" onchange="getRecord()" id="txtDate" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Item Sale POS</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_ItemSalePOS" onkeyup="totalSalesPOS()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">GST Collected</label>
                                                <div class="col-sm-9">
                                                    <input type="text" onkeyup="totalSalesPOS()" id="txt_GSTCollected" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Total Sale POS</label>
                                                <div class="col-sm-9">
                                                    <input type="text" disabled id="txt_TotalSalePOS" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6" style="padding: 0%">
                                    <div class="panel panel-default">
                                        <div class="panel-heading">
                                            <h3 class="panel-title">&nbsp;</h3>
                                        </div>
                                        <div class="panel-body" style="height: 250px">
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">Automotive Products & Others</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_AutomotiveProduct" onkeyup="calculateAutoMotiveSection()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">GST On Automotive</label>
                                                <div class="col-sm-3">
                                                    <input type="text" id="txt_GSTAutomotive" onkeyup="calculateAutoMotiveSection()" class="form-control form-control-sm" />
                                                </div>
                                                <label class="col-sm-2 col-form-label">Tap&Wash</label>
                                                <div class="col-sm-4">
                                                    <input type="text" id="txt_TapNWash" onkeyup="calculateAutoMotiveSection()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">Car Wash(1Min)</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_OneMinCarWash" onkeyup="calculateAutoMotiveSection()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                &nbsp;
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">GST On Car Wash(1Min)</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_OneMinGSTOnCarWash" onkeyup="calculateAutoMotiveSection()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">Total</label>
                                                <div class="col-sm-3">
                                                    <input type="text" id="txt_TotalAutomotiveSection" disabled class="form-control form-control-sm" />
                                                </div>

                                                <label class="col-sm-2 col-form-label">Difference</label>
                                                <div class="col-sm-4">
                                                    <input type="text" id="txt_Diff_AutoFromPOS" disabled class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                </div>


                                <div class="col-md-6" style="padding: 0%; margin: 0%; margin-top: -20px;">
                                    <div class="panel panel-default">
                                        <div class="panel-heading">
                                            <h3 class="panel-title">&nbsp;</h3>
                                        </div>
                                        <div class="panel-body" style="height: 220px">
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Total POS</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_TotalPOS" onkeyup="calculatePOSDiff()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Tap & Wash Payout</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_TapWashPayout" onkeyup="calculatePOSDiff()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Canadian Cash</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_CanadianCash" onkeyup="calculatePOSDiff()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Difference</label>
                                                <div class="col-sm-9">
                                                    <input type="text" disabled id="txt_DiffFromCarWashShiftWise" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6" style="padding: 0%; margin: 0%; margin-top: -20px;">
                                    <div class="panel panel-default">
                                        <div class="panel-heading text-center">
                                            <h3 class="panel-title">Physical Count</h3>
                                        </div>
                                        <div class="panel-body" style="height: 220px">
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">Dummy Coin Sold</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_DummyCoinSold" onkeyup="calculatePhysicalSection()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">CarWash Money Coins</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_CarWashMoneyCoins" onkeyup="calculatePhysicalSection()" class="form-control form-control-sm" />
                                                </div>

                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">Dummy Coins</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_DummyCoins" onkeyup="calculatePhysicalSection()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                &nbsp;
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">Total Coins</label>
                                                <div class="col-sm-3">
                                                    <input type="text" disabled id="txt_TotalCoins" class="form-control form-control-sm" />
                                                </div>

                                                <label class="col-sm-2 col-form-label">Difference</label>
                                                <div class="col-sm-4">
                                                    <input type="text" disabled id="txt_PhyDiff" class="form-control form-control-sm" />
                                                </div>
                                            </div>

                                        </div>

                                    </div>
                                </div>

                                <div class="col-md-6" style="padding: 0%; margin: 0%; margin-top: -20px;">
                                    <div class="panel panel-default">
                                        <div class="panel-heading text-center">
                                            <h3 class="panel-title">Data From Accupump</h3>
                                        </div>
                                        <div class="panel-body" style="height: 200px">
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Accupump Tap & Wash</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_AccupumpTapNWash" onkeyup="totalCarWashSale()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Accupump Cash Income</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_AccupumpCashIncome" onkeyup="calculateAccupump()" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row">
                                                <label class="col-sm-3 col-form-label">Difference</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_AccuDifference" disabled class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6" style="padding: 0%; margin: 0%; margin-top: -20px;">
                                    <div class="panel panel-default">
                                        <div class="panel-heading text-center">
                                            <h3 class="panel-title">&nbsp;</h3>
                                        </div>
                                        <div class="panel-body" style="height: 200px">
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">CarWash Rent(PDI)</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_CarwashRent" class="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">CarWash Rent Calculation</label>
                                                <div class="col-sm-9">
                                                    <input type="text" id="txt_CarWashRentCalculation" class="form-control form-control-sm" />
                                                </div>

                                            </div>
                                            <div class="form-group row" style="padding: 0%; margin: 0%">
                                                <label class="col-sm-3 col-form-label">Total CarWash Sale</label>
                                                <div class="col-sm-3">
                                                    <input type="text" id="txt_TotalCarWashSale" disabled class="form-control form-control-sm" />
                                                </div>

                                                <label class="col-sm-2 col-form-label">Difference</label>
                                                <div class="col-sm-4">
                                                    <input type="text" id="txt_RentDiff" disabled class="form-control form-control-sm" />
                                                </div>
                                            </div>

                                        </div>

                                    </div>
                                </div>
                                <div class="col-md-12" >
                                    <div class="col-md-2" >
                                        <label class="col-sm-3 col-form-label">Remark</label>
                                    </div>
                                    <div class="col-md-6" >                                         
                                        <textarea id="txtRemark" name="w3review" rows="4" cols="50" class="form-control form-control-sm"></textarea>
                                    </div>
                                    <div class="col-md-4" ></div>
                                </div>
                                <div class="col-md-2" style="padding: 0%">
                                    <input type="button" class="btn btn-primary btn-block" id="btnSubmit" value="Submit" />
                                </div>

                            </div>
                        </div>


                    </div>

                </div>
                <div class="modal" id="myModal">
                    <div class="modal-dialog">
                        <div class="modal-content">

                            <!-- Modal Header -->
                            <div class="modal-header">
                                <h4 id="MessageHeading" class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                            </div>

                            <!-- Modal body -->
                            <div id="Message" class="modal-body">
                            </div>

                            <!-- Modal footer -->
                            <div class="modal-footer">
                                <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
            <script type="text/javascript">
                var sessionSiteCode = '<%= Session["SId"] %>';
                var sessionDate
                if ('<%= Session["DEODt"] %>' != null && '<%= Session["DEODt"] %>' != '') {
                    sessionDate = '<%= Session["DEODt"] %>';
                }
                if ('<%= Session["EODDt"] %>' != null && '<%= Session["EODDt"] %>' != '') {
                    sessionDate = '<%= Session["EODDt"] %>';
                }
                if ('<%=Session["mRoleID"]%>' == "2") {
                    $("#txt_ItemSalePOS").val("0").prop("disabled", true);
                    $("#txt_GSTCollected").val("0").prop("disabled", true);
                    $("#txt_TotalSalePOS").val("0").prop("disabled", true);
                    $("#txt_TotalPOS").val("0").prop("disabled", true);
                    $("#txt_TapWashPayout").val("0").prop("disabled", true);
                    $("#txt_CanadianCash").val("0").prop("disabled", true);
                    $("#txt_DiffFromCarWashShiftWise").val("0").prop("disabled", true);
                    $("#txt_AutomotiveProduct").val("0").prop("disabled", true);
                    $("#txt_GSTAutomotive").val("0").prop("disabled", true);
                    $("#txt_TapNWash").val("0").prop("disabled", true);
                    $("#txt_OneMinCarWash").val("0").prop("disabled", true);
                    $("#txt_OneMinGSTOnCarWash").val("0").prop("disabled", true);
                    $("#txt_TotalAutomotiveSection").val("0").prop("disabled", true);
                    $("#txt_Diff_AutoFromPOS").val("0").prop("disabled", true);

                    $("#txt_AccupumpTapNWash").val("0").prop("disabled", true);
                    $("#txt_AccupumpCashIncome").val("0").prop("disabled", true);
                    $("#txt_AccuDifference").val("0").prop("disabled", true);
                    $("#txt_CarwashRent").val("0").prop("disabled", true);
                    $("#txt_CarWashRentCalculation").val("0").prop("disabled", true);
                    $("#txt_RentDiff").val("0").prop("disabled", true);
                    $("#txt_TotalCarWashSale").val("0").prop("disabled", true);
                }
                if ('<%=Session["mRoleID"]%>' == "1") {
                    $("#txt_DummyCoinSold").val("0").prop("disabled", true);
                    $("#txt_CarWashMoneyCoins").val("0").prop("disabled", true);
                    $("#txt_DummyCoins").val("0").prop("disabled", true);
                    $("#txt_TotalCoins").val("0").prop("disabled", true);
                    $("#txt_PhyDiff").val("0").prop("disabled", true);
                }

                var empId ='<%= Session["EId"]%>'
                $(function () {
                    //Initialize Select2 Elements
                    $(".select2").select2();
                    $('#txtDate').datepicker({
                        autoclose: true,
                        format: 'dd-M-yyyy'
                    });
                });
                $("#btnSubmit").on("click", function () {
                    var id = cashWashId_pk || 0;
                    var date = $("#txtDate").val();
                    var itemSalePos = $("#txt_ItemSalePOS").val();
                    var gstCollected = $("#txt_GSTCollected").val();
                    var totalSalePos = $("#txt_TotalSalePOS").val();
                    var totalPos = $("#txt_TotalPOS").val();
                    var tapWashPayment = $("#txt_TapWashPayout").val();
                    var canadianCash = $("#txt_CanadianCash").val();
                    var diff = $("#txt_DiffFromCarWashShiftWise").val();
                    var automativeProdOther = $("#txt_AutomotiveProduct").val();
                    var gstOnAutomative = $("#txt_GSTAutomotive").val();
                    var tapWash = $("#txt_TapNWash").val();
                    var oneMinCarWash = $("#txt_OneMinCarWash").val();
                    var gSTOnOneMinCarWash = $("#txt_OneMinGSTOnCarWash").val();
                    var total = $("#txt_TotalAutomotiveSection").val();
                    var saleDiff = $("#txt_Diff_AutoFromPOS").val();
                    var dummyCoinSold = $("#txt_DummyCoinSold").val();
                    var carWashMoneyCoins = $("#txt_CarWashMoneyCoins").val();
                    var dummyCoins = $("#txt_DummyCoins").val();
                    var totalCoins = $("#txt_TotalCoins").val();
                    var cashDiff = $("#txt_PhyDiff").val();
                    var accupumpTapWash = $("#txt_AccupumpTapNWash").val();
                    var accupumpCashIncomeIncludeDummy = $("#txt_AccupumpCashIncome").val();
                    var diffCashAccuVSActual = $("#txt_AccuDifference").val();
                    var carwasRentPDI = $("#txt_CarwashRent").val();
                    var carwashRentCalculation = $("#txt_CarWashRentCalculation").val();
                    var carwashDiffLast = $("#txt_RentDiff").val();
                    var totalCarWashSale = $("#txt_TotalCarWashSale").val();
                    var remark = $("#txtRemark").val();
                    var emp_Id = empId;
                    var dataToSend = {
                        model: {
                            Id: id || 0,
                            ItemSalePos: itemSalePos,
                            GSTCollected: gstCollected,
                            TotalSalePos: totalSalePos,
                            TotalPos: totalPos,
                            TapWashPayment: tapWashPayment,
                            CanadianCash: canadianCash,
                            Diff: diff,
                            AutomativeProdOther: automativeProdOther,
                            GSTOnAutomative: gstOnAutomative,
                            TapWash: tapWash,
                            OneMinCarWash: oneMinCarWash,
                            GSTOnOneMinCarWash: gSTOnOneMinCarWash,
                            Total: total,
                            SaleDiff: saleDiff,
                            DummyCoinSold: dummyCoinSold,
                            CarWashMoneyCoins: carWashMoneyCoins,
                            DummyCoins: dummyCoins,
                            TotalCoins: totalCoins,
                            CashDiff: cashDiff,
                            Date: date,

                            AccupumpTapWash: accupumpTapWash || 0.00,
                            AccupumpCashIncomeIncludeDummy: accupumpCashIncomeIncludeDummy || 0.00,
                            DiffCashAccuVSActual: diffCashAccuVSActual || 0.00,
                            CarwasRentPDI: carwasRentPDI || 0.00,
                            CarwashRentCalculation: carwashRentCalculation || 0.00,
                            CarwashDiffLast: carwashDiffLast || 0.00,
                            TotalCarWashSale: totalCarWashSale || 0.00,
                            SiteCode: sessionSiteCode,
                            Remark: remark,
                            InitiateBy: emp_Id
                        }
                    };
                    $.ajax({
                        type: "POST",
                        url: 'Carwash.aspx/SaveRecord',
                        data: JSON.stringify(dataToSend),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            $("#MessageHeading").text("Success");
                            $("#Message").text(response.d);
                            $("#myModal").modal("show");
                        },
                        error: function (error) {
                            console.log("Error occurred: " + error.responseText);
                            $("#MessageHeading").text("Fail");
                            $("#Message").text(error.responseText);
                            $("#myModal").modal("show");
                        }
                    });
                });
            </script>

            <script type="text/javascript">
                document.addEventListener("DOMContentLoaded", function () {
                    // Get the input element
                    var txtDate = document.getElementById("txtDate");

                    // Bind the input event on the textbox
                    txtDate.addEventListener("input", function (event) {
                        var inputValue = event.target.value;

                        // Define the regular expression for the date format (YYYY-MM-DD)
                        var dateRegex = /^\d{4}-\d{2}-\d{2}$/;

                        // Check if the entered value matches the date format
                        if (!dateRegex.test(inputValue)) {
                            // If the input does not match the format, clear the textbox
                            event.target.value = sessionDate;
                        }
                    });
                });

                document.addEventListener("DOMContentLoaded", function () {
                    var numericInput = document.getElementById("txt_ItemSalePOS");

                    numericInput.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_GSTCollected = document.getElementById("txt_GSTCollected");

                    txt_GSTCollected.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });

                document.addEventListener("DOMContentLoaded", function () {
                    var txt_TotalPOS = document.getElementById("txt_TotalPOS");

                    txt_TotalPOS.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_TapWashPayout = document.getElementById("txt_TapWashPayout");

                    txt_TapWashPayout.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_CanadianCash = document.getElementById("txt_CanadianCash");
                    txt_CanadianCash.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");
                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });

                document.addEventListener("DOMContentLoaded", function () {
                    var txt_AccupumpTapNWash = document.getElementById("txt_AccupumpTapNWash");

                    txt_AccupumpTapNWash.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_AccupumpCashIncome = document.getElementById("txt_AccupumpCashIncome");

                    txt_AccupumpCashIncome.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });

                document.addEventListener("DOMContentLoaded", function () {
                    var txt_AutomotiveProduct = document.getElementById("txt_AutomotiveProduct");

                    txt_AutomotiveProduct.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_GSTAutomotive = document.getElementById("txt_GSTAutomotive");

                    txt_GSTAutomotive.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_TapNWash = document.getElementById("txt_TapNWash");

                    txt_TapNWash.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_OneMinCarWash = document.getElementById("txt_OneMinCarWash");

                    txt_OneMinCarWash.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_OneMinGSTOnCarWash = document.getElementById("txt_OneMinGSTOnCarWash");

                    txt_OneMinGSTOnCarWash.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });

                document.addEventListener("DOMContentLoaded", function () {
                    var txt_DummyCoinSold = document.getElementById("txt_DummyCoinSold");

                    txt_DummyCoinSold.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_CarWashMoneyCoins = document.getElementById("txt_CarWashMoneyCoins");

                    txt_CarWashMoneyCoins.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_DummyCoinSold = document.getElementById("txt_DummyCoinSold");

                    txt_DummyCoinSold.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });

                document.addEventListener("DOMContentLoaded", function () {
                    var txt_DummyCoins = document.getElementById("txt_DummyCoins");

                    txt_DummyCoins.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_CarwashRent = document.getElementById("txt_CarwashRent");

                    txt_CarwashRent.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
                document.addEventListener("DOMContentLoaded", function () {
                    var txt_CarWashRentCalculation = document.getElementById("txt_CarWashRentCalculation");

                    txt_CarWashRentCalculation.addEventListener("input", function (event) {
                        // Remove any non-numeric characters (except decimal point)
                        this.value = this.value.replace(/[^0-9.]/g, "");

                        // Allow only one decimal point
                        var dotCount = (this.value.match(/\./g) || []).length;
                        if (dotCount > 1) {
                            this.value = this.value.replace(/\.+$/, "");
                        }
                    });
                });
            </script>
    </div>
</asp:Content>
