<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="Physinventory_Tobacco_Backoff.aspx.cs" Inherits="IMS.PhysInventory.Physinventory_Tobacco_Backoff" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Ensure tables are responsive */
        .table-responsive {
            overflow-x: auto;
        }
        /* Style for GridView headers */
        .table th {
            white-space: normal; /* Allow text to wrap */
            word-wrap: break-word; /* Break long words */
            line-height: 1.2; /* Adjust line height for readability */
            padding: 8px 5px; /* Compact padding */
            font-size: 13px; /* Smaller font for headers */
            vertical-align: middle; /* Center-align text */
        }
        .table td {
            white-space: nowrap; /* Prevent wrapping in data cells */
            padding: 8px 5px;
            font-size: 14px;
        }
        /* Adjust input and textbox sizes */
        .form-control {
            width: 100%;
            box-sizing: border-box;
        }
        /* Footer textboxes */
        .footer-textbox {
            width: 100%;
            text-align: right;
        }
        /* Responsive panel for images */
        .image-panel {
            max-height: 150px;
            overflow-y: auto;
        }
        /* Highlight rows */
        .highlight-row {
            background-color: #ffcccc;
        }
        .highlight-return {
            background-color: #8bc992;
        }
        /* Media queries for smaller screens */
        @media (max-width: 768px) {
            .table th, .table td {
                font-size: 11px;
                padding: 5px;
            }
            .box-header h3 {
                font-size: 18px;
            }
            .form-group {
                margin-bottom: 10px;
            }
        }
        @media (max-width: 576px) {
            .table th {
                font-size: 9px; /* Smaller font for headers on mobile */
            }
            .table td {
                font-size: 10px;
            }
            .box-header h3 {
                font-size: 16px;
            }
            .breadcrumb {
                font-size: 12px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            CalculateDiff();
            $('.txtVolume').on('change', function () {
                var balanceQty = 0.00;
                var Ftotal = 0.00;
                var physicalQty = 0.00;
                var differenceQty = 0.00;
                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                balanceQty = Number(currow.find('td:eq(10)').text());
                physicalQty = Number($(this).val());
                differenceQty = physicalQty - balanceQty;
                $('.txtFVolume').val(Ftotal.toFixed(3));
                currow.find('td:eq(12)').html(differenceQty.toFixed(3));

                var sumOfColumn12 = 0;
                $('#<%= gvFuel.ClientID %> tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(12)').text());
                    if (!isNaN(value)) {
                        sumOfColumn12 += value;
                    }
                });
                $('.txtFVolumeDiff').val(sumOfColumn12.toFixed(3));
            });

            $('.txtReturnQuantity').on('change', function () {
                var Ftotal = 0.00;
                $('.txtReturnQuantity').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtFReturnQuantity').val(Ftotal.toFixed(3));
            });
        });

        function CalculateDiff() {
            var Ftotal = 0, totalReturn = 0;
            var sumOfColumn12 = 0, sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0,
                sumOfColumn5 = 0, sumOfColumn7 = 0, sumOfColumn10 = 0;
            var $table = $("#<%= gvFuel.ClientID %>");
            $table.find('tbody tr').each(function () {
                var value = parseFloat($(this).find('td:eq(12)').text());
                if (!isNaN(value)) sumOfColumn12 += value;
                value = parseFloat($(this).find('td:eq(2)').text());
                if (!isNaN(value)) sumOfColumn2 += value;
                value = parseFloat($(this).find('td:eq(3)').text());
                if (!isNaN(value)) sumOfColumn3 += value;
                value = parseFloat($(this).find('td:eq(4)').text());
                if (!isNaN(value)) sumOfColumn4 += value;
                value = parseFloat($(this).find('td:eq(5)').text());
                if (!isNaN(value)) sumOfColumn5 += value;
                value = parseFloat($(this).find('td:eq(7)').text());
                if (!isNaN(value)) sumOfColumn7 += value;
                value = parseFloat($(this).find('td:eq(10)').text());
                if (!isNaN(value)) sumOfColumn10 += value;
            });

            $('.txtFVolumeDiff').val(sumOfColumn12.toFixed(3));
            $('.lblLastDayInventory').val(sumOfColumn2.toFixed(3));
            $('.lblPurchasedQuantity').val(sumOfColumn3.toFixed(3));
            $('.lblSoldQuantity').val(sumOfColumn4.toFixed(3));
            $('.lblExternalStockTransfer').val(sumOfColumn5.toFixed(3));
            $('.lblExternalstockReceived').val(sumOfColumn7.toFixed(3));
            $('.lblBalanceQuantity').val(sumOfColumn10.toFixed(3));

            $('.txtVolume').each(function () {
                Ftotal = Number($(this).val()) + Ftotal;
            });
            $('.txtFVolume').val(Ftotal.toFixed(3));

            $('.txtReturnQuantity').each(function () {
                totalReturn = Number($(this).val()) + totalReturn;
            });
            $('.txtFReturnQuantity').val(totalReturn.toFixed(3));
        }

        function highlightRow(element) {
            var row = element.closest('tr');
            row.style.backgroundColor = element.value.trim() !== "" ? "#ffcccc" : "";
        }

        function highlightRowReturn(element) {
            var row = element.closest('tr');
            row.style.backgroundColor = element.value.trim() !== "" ? "#8bc992" : "";
        }
    </script>

    <div class="content-wrapper">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
                <li class="active">Tobacco Backend Physical Inventory</li>
            </ol>
        </section>

        <section class="content">
            <div class="row">
                <div class="col-xs-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Tobacco Backend Physical Inventory</h3>
                            <asp:Panel ID="pnlImg" runat="server" CssClass="image-panel">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table" CssClass="table">
                                    <ItemTemplate>
                                        <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                            <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                        </a>
                                    </ItemTemplate>
                                </asp:DataList>
                            </asp:Panel>
                        </div>

                        <div class="box-body">
                            <div class="row">
                                <div class="col-xs-12 col-sm-6">
                                    <asp:Label ID="lblDocNo" runat="server" Text="Physical Inventory Doc Id : "></asp:Label>
                                    <asp:TextBox ID="txtDocNo" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-xs-12 col-sm-6">
                                    <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                    <div class="input-group date">
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" ReadOnly="true" autocomplete="off" runat="server" CssClass="form-control" AutoPostBack="True" ClientIDMode="Static"></asp:TextBox>
                                        <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                    </div>
                                </div>
                            </div>

                            <div class="row" style="margin-top: 15px;">
                                <div class="col-xs-12 col-sm-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Category</span>
                                        <asp:DropDownList ID="ddlSubCat" runat="server" CssClass="select2 form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSubCat_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-xs-12 col-sm-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Sub Category</span>
                                        <asp:DropDownList ID="ddlSubSubCat" runat="server" CssClass="select2 form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSubSubCat_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <hr />

                            <div class="table-responsive">
                                <asp:GridView ID="gvFuel" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered gridview-table table-hover" ShowFooter="true" OnRowCommand="gvFuel_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("Pk_ItemId") %>'></asp:HiddenField>
                                                <asp:Label ID="lblFuelGrade" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblFT" runat="server" Text="RunningVariance"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Last Day Physical Inventory (Cartons)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLastDayInventory" CssClass="lblLastDayInventory" runat="server" Style="text-align: right;" Text='<%# Eval("ItemQuantityForDayBefore") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTLastDayInventory" runat="server" CssClass="lblLastDayInventory footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Addition (Purchased Qty Cartons)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchasedQuantity" CssClass="lblPurchasedQuantity" runat="server" Style="text-align: right;" Text='<%# Eval("PurchasedQuantity") %>' Visible="false"></asp:Label>
                                                <asp:LinkButton ID="lnkInvoice" runat="server" CommandName="Invoice" CommandArgument="<%#((GridViewRow)Container).RowIndex%>" Text='<%# Eval("PurchasedQuantity") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTPurchasedQuantity" runat="server" CssClass="lblPurchasedQuantity footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transferred Quantity (Cartons)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Style="text-align: right;" Text='<%# Eval("TransferredQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTSoldQuantity" runat="server" CssClass="lblSoldQuantity footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="External Stock Transfer">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalStockTransfer" CssClass="lblExternalStockTransfer" runat="server" Style="text-align: right;" Text='<%# Eval("ExternalStockTransfered") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTExternalStockTransfer" runat="server" CssClass="lblExternalStockTransfer footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transferred To">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalStockTransferSIte" CssClass="lblExternalStockTransferSite" runat="server" Style="text-align: right;" Text='<%# Eval("ExternalStockTransferedSite") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="External Stock Received">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalstockReceived" CssClass="lblExternalstockReceived" runat="server" Style="text-align: right;" Text='<%# Eval("ExternalStockReceived") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTExternalstockReceived" runat="server" CssClass="lblExternalstockReceived footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Received From">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalstockReceivedSite" CssClass="lblExternalstockReceivedSite" runat="server" Style="text-align: right;" Text='<%# Eval("ExternalStockReceivedSite") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Return Quantity (Cartons)">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtReturnQuantity" runat="server" oninput="highlightRowReturn(this)" CssClass="txtReturnQuantity form-control" Text='<%# Eval("ReturnQuantity") %>'></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Balance Quantity (Cartons)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceQuantity" runat="server" Style="text-align: right;" Text='<%# Eval("BalanceQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTBalanceQuantity" runat="server" CssClass="lblBalanceQuantity footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Quantity (Cartons)">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVolume" runat="server" oninput="highlightRow(this)" CssClass="txtVolume form-control" Text='<%# Eval("VoucherQuantity") %>'></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Difference Quantity (Cartons)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDifferenceQuantity" CssClass="lblDifferenceQuantity" runat="server" Style="text-align: right;" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFVolumeDiff" runat="server" CssClass="txtFVolumeDiff footer-textbox" Text="0.00" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="HiddenFields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCompoundValue" runat="server" Text='<%# Eval("UOMCompoundValue") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="HiddenFields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOMId" runat="server" Text='<%# Eval("UOMId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="row" style="margin-top: 15px;">
                                <div class="col-xs-12 col-sm-6">
                                    <div id="dvApp" runat="server">
                                        <div class="form-group">
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
                                            <asp:TextBox ID="txtApp1" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <asp:Label ID="lblApp2" runat="server" Text="Audit"></asp:Label>
                                            <asp:TextBox ID="txtApp2" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <asp:Label ID="lblApp3" runat="server" Text="Management"></asp:Label>
                                            <asp:TextBox ID="txtApp3" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-xs-12 col-sm-6">
                                    <div class="table-responsive">
                                        <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" CssClass="table table-hover">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label3" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="File Name">
                                                    <ItemTemplate>
                                                        <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                        </a>
                                                        <asp:HiddenField ID="hfUpload" runat="server" Value='<%# Eval("SaleLink") %>'></asp:HiddenField>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" Style="display: none;"></asp:Button>
                            <asp:Button ID="btnUpdate" runat="server" CssClass="btn btn-info" Text="Update" OnClick="btnSubmit_Click" Style="display: none;"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" CssClass="btn btn-warning" Text="Approved" Style="display: none;"></asp:Button>
                            <asp:Button ID="btnReturn" runat="server" CssClass="btn btn-danger" Text="Return" Style="display: none;"></asp:Button>
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript">
        $(function () {
            // Initialize Select2 Elements
            $(".select2").select2();

            // Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>
