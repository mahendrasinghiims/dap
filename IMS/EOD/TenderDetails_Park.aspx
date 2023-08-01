<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TenderDetails_Park.aspx.cs" MasterPageFile="~/Controls/IMS.Master"
    Inherits="IMS.EOD.TenderDetails_Park" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;">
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
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 800px;">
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
                                            <span class="input-group-addon"><i><b>C-Store Sale (Item Sales) excluding Gst</b></i></span>
                                            <asp:TextBox ID="txtCStoreSale" runat="server" class="form-control ttl2"
                                                Text="0.000" ReadOnly="true" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i><b>Cigarettes
                                            Sale</b></i></span>
                                            <asp:TextBox ID="txtCigarettes" runat="server" class="form-control ttl2"
                                                Text="0.000" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Tobacco + Cigars</i></span>
                                            <asp:TextBox ID="txtTobaccoSale" runat="server" class="form-control ttl "
                                                Text="0.000" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Online Lotto 
                                            Sale</i></span>
                                            <asp:TextBox ID="txtOnlineLottoSale" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Lotto Scratch</i></span>
                                            <asp:TextBox ID="txtScratchandWin" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Btle Deposit Skip/Uber/Doordash  </i></span>
                                            <asp:TextBox ID="txtBtlDepositSkipDish"  ReadOnly="true" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Skip/Uber/Doordesh Sale</i></span>
                                            <asp:TextBox ID="txtSkipDishes" runat="server"   ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Total online Sale</i></span>
                                            <asp:TextBox ID="txtTotalonlineSale" runat="server"  ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <%--<div class="input-group">
                                    <span class="input-group-addon"><i>Deposite & Levies</i></span>
                                    <asp:TextBox ID="txtDNL" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>--%>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Phone Cards/Gift Cards (Prepaid Cards+Act. Fee's) </i></span>
                                            <asp:TextBox ID="txtPhoneCardSaleAndActFees" runat="server"  ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Misc Charges and Dep </i></span>
                                            <asp:TextBox ID="txtMiscChargesandDep" runat="server"  ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Tot C-Store Sale Gift Card&Gift Cert&Deposit </i></span>
                                            <asp:TextBox ID="txtActivationFee" runat="server"  ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>GST Collected </i></span>
                                            <asp:TextBox ID="txtGSTCollected" runat="server"  ReadOnly="true" class="form-control" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>PST Collected </i></span>
                                            <asp:TextBox ID="txtPSTCollected" runat="server"  ReadOnly="true" class="form-control" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <%--<div class="input-group">
                                            <table class="table">
                                                <tr>
                                                    <th style="width: 280px; background-color: #DEB886;">Calculations
                                                    </th>
                                                    <th style="width: 100px; text-align: right; background-color: #DEB886;"></th>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Difference POS</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtDiffPOS" class="form-control ttl1" Style="pointer-events: none" runat="server" ReadOnly="true" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Total Daily Rent</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtTotalDailyRent" class="form-control ttl1" Style="pointer-events: none" runat="server" ReadOnly="true" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Total Daily Charges</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtTotalDailyCharges" class="form-control ttl1" runat="server" ReadOnly="true" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Total Daily Credits</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtTotalDailyCredits" class="form-control ttl1" runat="server" ReadOnly="true" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Settlements</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtSettlements" class="form-control ttl1" runat="server" ReadOnly="true" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Difference Settlements</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtDiffSettlements" class="form-control ttl1" runat="server" ReadOnly="true" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <span>Difference EFT Notification</span>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:TextBox ID="txtDiffEFTNotification" class="form-control ttl1" runat="server" ReadOnly="true" Text="0.000"></asp:TextBox>
                                                    </td>
                                                </tr>

                                            </table>
                                        </div>--%>
                                    </div>

                                </div>

                                <div class="col-md-7">
                                    <div class="row">
                                        <div class="col-md-10">
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;-----PDI ENTRY-----</i></span>
                                            </div>
                                           <%-- <div class="input-group">
                                                <span class="input-group-addon"><i>Total
                                            POS</i></span>
                                                <asp:TextBox ID="txtTotalPOS" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Coupons
                                                </i></span>
                                                <asp:TextBox ID="txtCoupons" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Total Fuel
                                            Sale</i></span>
                                                <asp:TextBox ID="txtTotalFuelSale" runat="server" class="form-control ttl" Text="0.000" ReadOnly="true" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Total Fuel
                                            Volume</i></span>
                                                <asp:TextBox ID="txtTotalFuelVolume" runat="server" class="form-control ttl" Text="0.000" ReadOnly="true" Style="text-align: right;"></asp:TextBox>
                                            </div>--%>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Total Non Cash-Fuel Sales from PDI</i></span>
                                                <asp:TextBox ID="txtTotalNonCash" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Diff PDI vs C Store Sale</i></span>
                                                <asp:TextBox ID="txtDiffPDIvsCStoreSale" runat="server" class="form-control ttl" Text="0.000" ReadOnly="true" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                        </div>
                                        <%--<div class="col-md-10">
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>-----PDI
                                            -----</i></span>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Total Fuel
                                            Volume</i></span>
                                                <asp:TextBox ID="txtTotalFuelVolumePDI" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Total Fuel
                                            Sale</i></span>
                                                <asp:TextBox ID="txtTotalFuelSalePDI" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Total Non Cash
                                            Transaction</i></span>
                                                <asp:TextBox ID="TextBox1" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Gift
                                            Cards</i></span>
                                                <asp:TextBox ID="txtGiftCardPDI" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Rentable Sales % GM Rent 
                                                </i></span>
                                                <asp:TextBox ID="txtRentableSalesGMRent" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Cig Sales % GM Rent</i></span>
                                                <asp:TextBox ID="txtCigaretteGMRent" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <%--<div class="input-group">
                                                <span class="input-group-addon"><i>Car Wash Rent </i></span>
                                                <asp:TextBox ID="txtCarWashRent" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>--%>
                                            <%--<div class="input-group">
                                                <span class="input-group-addon"><i>Total Gst paid on Rentable Sales</i></span>
                                                <asp:TextBox ID="txtTotalGstpaidonRentable" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtTotalGstpaidonRentable_TextChanged"></asp:TextBox>
                                            </div>--%>
                                            <%--<div class="input-group">
                                                <span class="input-group-addon"><i>Skip Rent   </i></span>
                                                <asp:TextBox ID="txtSkipRent" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Skip Rent Gst  </i></span>
                                                <asp:TextBox ID="txtSkipRentGst" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Uber Eats Rent    </i></span>
                                                <asp:TextBox ID="txtUberEatsRent" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Uber Eats Gst   </i></span>
                                                <asp:TextBox ID="txtUberEatsGst" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Doordash Rent    </i></span>
                                                <asp:TextBox ID="txtDoordashRent" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Doordash Rent Gst    </i></span>
                                                <asp:TextBox ID="txtDoordashRentGst" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Skip/Uber/Doordash Adjustments</i></span>
                                                <asp:TextBox ID="txtSkipUber" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>--%>
                                            <%--<div class="input-group">
                                                <span class="input-group-addon"><i>Grand Total GST Paid</i></span>
                                                <asp:TextBox ID="txtGrandTotalGSTPaid" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Fuel
                                           Commission</i></span>
                                                <asp:TextBox ID="txtFuelCommission" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Gst Received on Fuel Commission </i></span>
                                                <asp:TextBox ID="txtTotalGST" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>--%>

                                            <%--<div class="input-group">
                                                <span class="input-group-addon"><i>Skip Cstore sale and Gst Refund </i></span>
                                                <asp:TextBox ID="txtGSTFuelCommission" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Doordash Cstore sale and Gst Refund </i></span>
                                                <asp:TextBox ID="txtSkpiCstoreGSTRefund" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Uber Cstore sale and Gst Refund </i></span>
                                                <asp:TextBox ID="txTotalSettlement" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>--%>
                                            <%--<div class="input-group">
                                                <span class="input-group-addon"><i>Other
                                            Charges</i></span>
                                                <asp:TextBox ID="txtOtherCharges" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Other
                                            Credits</i></span>
                                                <asp:TextBox ID="txtOtherCredits" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Total Settlement from PDI </i></span>
                                                <asp:TextBox ID="txtTotalSettlement" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i> EFT Notification </i></span>
                                                <asp:TextBox ID="txtEFTNotification" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                            </div>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-5">
                                </div>
                                <div class="col-md-7">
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
</asp:Content>

