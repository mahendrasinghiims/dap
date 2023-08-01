<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TenderDetails.aspx.cs" MasterPageFile="~/Controls/IMS.Master"
    Inherits="IMS.EOD.TenderDetails" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        <%-- function calculation() {
            var screenTotal = 0;
            var salesandtaxTotal = 0;
            var tenderTotal = 0;
            var cstoresale = 0, differenceSale = 0, shortage = 0;

            $(".ttl").each(function () {
                screenTotal += parseFloat(this.value);
                //$("#ContentPlaceHolder1_txtTotAllCat").val(screenTotal);
                $('#<%=txtTotAllCat.ClientID %>').val(screenTotal);
                cstoresale = $("#ContentPlaceHolder1_txtCStoreSale").val();
                if (cstoresale > 0) {
                    var otherSale = (cstoresale - screenTotal).toFixed(3);
                    $("#ContentPlaceHolder1_TextOtherSale").val(otherSale);
                }
                if (cstoresale > 0 && screenTotal > 0) {
                    differenceSale = (cstoresale - screenTotal).toFixed(3);
                    $("#ContentPlaceHolder1_txtDifference").val(differenceSale);
                }
            });

            $(".ttl1").each(function () {
                salesandtaxTotal += parseFloat(this.value);
                $("#ContentPlaceHolder1_txtSalesTaxTotal").val(salesandtaxTotal.toFixed(2));
                //shortage = Math.abs(salesandtaxTotal - tenderTotal);
                shortage = (tenderTotal - salesandtaxTotal);
                $("#ContentPlaceHolder1_txtOverShort").val(shortage.toFixed(2));
            }); 
            $(".ttltender").each(function () {
                tenderTotal += parseFloat(this.value);
                $("#ContentPlaceHolder1_txttotalTender").val(tenderTotal.toFixed(2));
                shortage = (tenderTotal - salesandtaxTotal).toFixed(2);
                $("#ContentPlaceHolder1_txtOverShort").val(shortage);
            });
        };--%>
        function calculation() {
            //alert('hi');
            var screenTotal = 0;
            var salesandtaxTotal = 0;
            var tenderTotal = 0;
            var cstoresale = 0, differenceSale = 0, shortage = 0;

            $(".ttl").each(function () {
                screenTotal += parseFloat(this.value);
                //$("#ContentPlaceHolder1_txtTotAllCat").val(screenTotal);
                $('#<%=txtTotAllCat.ClientID %>').val(screenTotal.toFixed(2));
                cstoresale = $("#ContentPlaceHolder1_txtCStoreSale").val();
                if (cstoresale > 0) {
                    var otherSale = (cstoresale - screenTotal).toFixed(2);
                    $("#ContentPlaceHolder1_TextOtherSale").val(otherSale);
                }
                if (cstoresale > 0 && screenTotal > 0) {
                    differenceSale = (cstoresale - screenTotal).toFixed(2);
                    $("#ContentPlaceHolder1_txtDifference").val(differenceSale);
                }
            });
            var otherSale = (cstoresale - screenTotal).toFixed(2);
            var final = (parseFloat(screenTotal) + parseFloat(otherSale));

            //alert(final);
            $('#<%=txtTotAllCat.ClientID %>').val(final);

            differenceSale = (parseFloat(final) - parseFloat(cstoresale)).toFixed(2);
            //alert('screen total');
            //alert(screenTotal);
            //alert(differenceSale);
            $("#ContentPlaceHolder1_txtDifference").val(differenceSale);

            ; $(".ttl1").each(function () {
                salesandtaxTotal += parseFloat(this.value);
                $("#ContentPlaceHolder1_txtSalesTaxTotal").val(salesandtaxTotal.toFixed(2));
                //shortage = Math.abs(salesandtaxTotal - tenderTotal);
                shortage = (tenderTotal - salesandtaxTotal).toFixed(2);
                $("#ContentPlaceHolder1_txtOverShort").val(shortage);
            });
            $(".ttltender").each(function () {
                tenderTotal += parseFloat(this.value);
                $("#ContentPlaceHolder1_txttotalTender").val(tenderTotal.toFixed(2));
                shortage = (tenderTotal - salesandtaxTotal).toFixed(2);
                $("#ContentPlaceHolder1_txtOverShort").val(shortage);
            });
        };
        $(document).ready(function () {
            calculation();
            $('.ttl').on('change', function (evt) {
                calculation();
            });
            $('.ttl1').on('change', function (evt) {
                calculation();
            });
            $('.ttl2').on('change', function (evt) {
                calculation();
            });
            $('.ttltender').on('change', function (evt) {
                calculation();
            });

        });
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Consolidate Sale</li>
        </ol>
        <div class="row" id="form" runat="server">
            <div class="col-md-12">
                <div class="box box-primary">
                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                        <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                            <ItemTemplate>
                                <table class="table">
                                    <tr>
                                        <td colspan="2">
                                            <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>--%>
                                                <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <br />
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 550px;">
                                <div class="col-md-5">
                                    <div class="col-md-6">
                                        <asp:Label ID="Label2" runat="server" Text="Sales Doc Id : "></asp:Label>
                                        <asp:TextBox ID="txtDocNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6" style="pointer-events: none">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>C-Store
                                            Sale</b></i></span>
                                            <asp:TextBox ID="txtCStoreSale" runat="server" class="form-control ttl2"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Tobacco
                                            Sale</i></span>
                                            <asp:TextBox ID="txtTobaccoSale" runat="server" class="form-control ttl "
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Online Lotto 
                                            Sale</i></span>
                                            <asp:TextBox ID="txtOnlineLottoSale" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Scratch
                                            & Win</i></span>
                                            <asp:TextBox ID="txtScratchandWin" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Milk
                                            Sale</i></span>
                                            <asp:TextBox ID="txtMilkSale" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;WWF
                                            Sale</i></span>
                                            <asp:TextBox ID="txtWWF" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <%--<div class="input-group">
                                    <span class="input-group-addon"><i>Deposite & Levies</i></span>
                                    <asp:TextBox ID="txtDNL" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>--%>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;PhoneCard
                                            Sale</i></span>
                                            <asp:TextBox ID="txtPhoneCardSale" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;GiftCard
                                            Sale</i></span>
                                            <asp:TextBox ID="txtGiftCardSale" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Activation
                                            Fee</i></span>
                                            <asp:TextBox ID="txtActivationFee" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Other
                                            Sale</i></span>
                                            <asp:TextBox ID="TextOtherSale" runat="server" class="form-control" Text="0.000" Style="text-align: right; pointer-events: none"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;e-Cigarette Sales</i></span>
                                            <asp:TextBox ID="txtCigaretteSales" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>Total All Categories</b></i>

                                            </span>
                                            <asp:Label ID="lblAmount" runat="server"> </asp:Label>
                                            <asp:TextBox ID="txtTotAllCat" runat="server" class="form-control"
                                                Text="0.000" Style="font-weight: bold; text-align: right; pointer-events: none"></asp:TextBox>
                                        </div>
                                        <br />
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>
                                            Difference</b></i></span>
                                            <asp:TextBox ID="txtDifference" runat="server" class="form-control" Text="0.000" Style="font-weight: bold; text-align: right; pointer-events: none"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-7">
                                    <div class="row">
                                        <div class="col-md-6">

                                            <table class="table">
                                                <tr>
                                                    <th style="width: 200px; background-color: #DEB886;">Sales and Tax
                                                    </th>
                                                    <th style="width: 100px; text-align: right; background-color: #DEB886;"></th>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Merchandise</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtMerchandise" class="form-control ttl1" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Fuel</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtFuel" class="form-control ttl1" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Tax</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtTax" class="form-control ttl1" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Container deposits</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtContainerDep" class="form-control ttl1" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Discounts</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtDiscount" class="form-control ttl1" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Gift Card Activation</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtGiftCardActivation" class="form-control ttl1" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Car Wash </span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtCarWash" class="form-control ttl1" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td>
                                                        <span>&nbsp;</span>
                                                    </td>
                                                    <td style="text-align: right;">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>&nbsp;</span>
                                                    </td>
                                                    <td style="text-align: right;">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>&nbsp;</span>
                                                    </td>
                                                    <td style="text-align: right;">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="background-color: #DEB886;">
                                                        <span><b>Total :</b></span>
                                                    </td>
                                                    <td style="background-color: #DEB886; text-align: right;">
                                                        <asp:TextBox ID="txtSalesTaxTotal" class="form-control" runat="server" Text="0.000" Width="140px" Style="font-weight: bold; pointer-events: none"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>Over/Short :
                                                </b></i></span>
                                                <asp:TextBox ID="txtOverShort" runat="server" class="form-control"
                                                    Text="0.000" Style="text-align: right; pointer-events: none"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-6">
                                            <table class="table">
                                                <tr>
                                                    <th style="width: 200px; background-color: #DEB886;">Tender
                                                    </th>
                                                    <th style="width: 100px; text-align: right; background-color: #DEB886;"></th>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Airmile Cash</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtAirmileCash" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>AirMiles Collector</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtAirMilesCollector" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Debit+Interac</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtDebit" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Credit</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtCredit" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Lottery Winner</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtLottoWinner" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Uber Eats+Skip the Dishes+Doordash</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtUberEats" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Cash</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtCash" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr style="visibility: hidden">
                                                    <td>
                                                        <span>Payout</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtPayout" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr style="visibility: hidden">
                                                    <td>
                                                        <span>Safe Drop</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtSafeDrop" class="form-control ttltender" runat="server" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="background-color: #DEB886;">
                                                        <span><b>Total :</b></span>
                                                    </td>
                                                    <td style="background-color: #DEB886; text-align: right;">
                                                        <asp:TextBox ID="txttotalTender" runat="server" Text="0.000" diabled Style="font-weight: bold; pointer-events: none"></asp:TextBox>
                                                    </td>
                                                </tr>

                                            </table>

                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Comment"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine"
                                                Style="width: 450px"></asp:TextBox>
                                        </div>

                                    </div>
                                </div>
                                <div class="clearfix"></div>
                                <br />
                            </div>
                            <div class="clearfix"></div>
                            <div class="col-md-4" style="margin-left: 1%">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" OnClick="btnSubmit_Click" Text="Submit"></asp:Button>
                            </div>
                            <div class="col-md-4">
                                <asp:Label ID="lblMsg" runat="server"></asp:Label>
                            </div>
                            <div class="clearfix"></div>
                            <br />
                        </div>
                        <br />
                        <br />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
    <asp:HiddenField ID="hdnTenderId" runat="server" />
</asp:Content>

