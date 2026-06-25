<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ElectronicSettlement_PDI.aspx.cs" MasterPageFile="~/Controls/IMS.Master"
    Inherits="IMS.EOD.ElectronicSettlement_PDI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .es-table th {
            background-color: #DEB887;
            font-weight: 600;
        }

        .es-table td.label-col {
            width: 55%;
        }

        .es-table td.value-col {
            width: 45%;
            text-align: right;
        }

        .es-table .form-control {
            text-align: right;
        }

        .es-section-title {
            background-color: #DEB887;
            font-weight: 700;
            padding: 8px 10px;
            margin-top: 12px;
        }

        .es-num {
            display: inline-block;
            width: 24px;
            font-weight: 600;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Electronic Settlement (PDI)</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height:50px;width:100%;overflow:auto;">
                        <asp:DataList ID="dlImg" runat="server" RepeatColumns="8" CellSpacing="2" RepeatLayout="Table" Height="20px" Width="100%">
                            <ItemTemplate>
                                <table class="table">
                                    <tr>
                                        <td colspan="2">
                                            <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-3">
                                <asp:Label ID="Label2" runat="server" Text="Sales Doc Id : "></asp:Label>
                                <asp:TextBox ID="txtDocNo" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-3" style="pointer-events: none">
                                <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                <div class="input-group date">
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                    <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix"></div>
                        <br />
                        <asp:Panel ID="pCS" runat="server" class="form-control" Style="min-height: 900px; overflow: auto;">
                            <div class="col-md-5">
                                <div class="es-section-title">Section 1</div>

                                <table class="table table-bordered es-table">
                                    <tr>
                                        <th colspan="2">EOD Report</th>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">1.</span> Fuel Sales</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtFuelSale" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">2.</span> Total POS</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtTotalPos" runat="server" CssClass="form-control" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">3.</span> Fuel Volume Liters</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtFuelVolumeLiters" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">4.</span> Journie Fuel/Merch Reimbursement</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtJournieFuelMerchEod" runat="server" CssClass="form-control" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>

                                <table class="table table-bordered es-table">
                                    <tr>
                                        <th colspan="2">Calculations</th>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">1.</span> Difference POS</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtDiffPOS" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">2.</span> Total Daily Rent</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtTotalDailyRent" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">3.</span> Total Daily Charges</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtTotalDailyCharges" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">4.</span> Total Daily Credits</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtTotalDailyCredits" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">5.</span> Settlements</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtSettlements" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">6.</span> Difference Settlements</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtDiffSettlements" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">7.</span> Difference EFT Notification vs Total Settlement PDI</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtDiffEFTNotification" runat="server" CssClass="form-control" ReadOnly="true" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>

                                <table class="table table-bordered es-table">
                                    <tr>
                                        <th colspan="2">EFT Notification</th>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">1.</span> EFT Notification</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtEFTNotification" runat="server" CssClass="form-control" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </div>

                            <div class="col-md-7">
                                <div class="es-section-title">Section 2</div>

                                <table class="table table-bordered es-table">
                                    <tr>
                                        <th colspan="2">PDI - Calculations - Charges</th>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">1.</span> POS Fuel Sale</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtPosFuelSale" runat="server" CssClass="form-control charge-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">2.</span> Fixed Rent</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtFixedRent" runat="server" CssClass="form-control charge-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">3.</span> Gift Card Sales</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtGiftCardSales" runat="server" CssClass="form-control charge-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">4.</span> Skip/Uber/Doordash adjustments</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtSkipUberDoordashAdjustments" runat="server" CssClass="form-control charge-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">5.</span> Adjustment charges</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtAdjustmentCharges" runat="server" CssClass="form-control charge-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">6.</span> Other charges not listed here</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtOtherCharges" runat="server" CssClass="form-control charge-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">7.</span> Total Gst Paid</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtTotalGstPaid" runat="server" CssClass="form-control charge-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>

                                <table class="table table-bordered es-table">
                                    <tr>
                                        <th colspan="2">PDI - Calculations - Credits</th>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">1.</span> Non Cash Tenders</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtNonCashTenders" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">2.</span> Daily Fuel Commission</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtDailyFuelCommission" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">3.</span> CPL Fuel Commission</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtCplFuelCommission" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">4.</span> Promo Driven Discounts</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtPromoDrivenDiscounts" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">5.</span> Skip Cstore sales and Gst refund</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtSkipCstoreSaleandGstRefund" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">6.</span> Uber Cstore sales and Gst refund</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtUberCstoreSaleandGstRefund" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">7.</span> Doordash Cstore sales and Gst refund</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtDoordashCstoreSaleandGstRefund" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">8.</span> Aeroplan Merch reimbursement</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtAeroplanMerchReimbursement" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">9.</span> Aeroplan Fuel reimbursement</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtAeroplanFuelReimbursement" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">10.</span> Journie Fuel Reimbursement</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtJournieFuelReimbursement" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">11.</span> Journie Merch Reimbursement</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtJournieMerchReimbursement" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">12.</span> Adjustment credits</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtAdjustmentCredits" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">13.</span> Other credits not listed here</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtOtherCredits" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">14.</span> Total Gst Collected/Received</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtTotalGstCollected" runat="server" CssClass="form-control credit-field" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="label-col"><span class="es-num">15.</span> Total Settlement</td>
                                        <td class="value-col">
                                            <asp:TextBox ID="txtTotalSettlement" runat="server" CssClass="form-control" Text="0.000"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>

                                <div class="col-md-12" style="margin-top: 15px;">
                                    <asp:Button ID="btnCalculate" runat="server" CssClass="btn btn-primary" OnClick="btnCalculate_Click" Text="Calculate" />
                                </div>
                            </div>
                        </asp:Panel>

                        <div class="col-md-12" style="margin-top: 15px;">
                            <div class="col-md-6">
                                <div id="dvApp" runat="server">
                                    <asp:Label ID="lblInit" runat="server" Text="Comment"></asp:Label>
                                    <asp:TextBox ID="txtInit" runat="server" CssClass="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix"></div>
                        <br />
                        <div class="col-md-4">
                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" OnClick="btnSubmit_Click" Text="Submit" />
                        </div>
                        <div class="col-md-4">
                            <asp:Label ID="lblMsg" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(function () {
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>
