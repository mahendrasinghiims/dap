<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master"
    CodeBehind="E_CigBack_OffInventory.aspx.cs" Inherits="IMS.PhysInventory.E_CigBack_OffInventory" EnableEventValidation="false" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Ensure table headers and cells are responsive */
        .table-responsive .table th, .table-responsive .table td {
            white-space: normal; /* Allow text wrapping for headers */
            padding: 8px; /* Default padding */
            text-align: right; /* Align numeric data */
        }

        .table-responsive .table th {
            text-align: center; /* Center-align headers */
            font-size: 13px; /* Default header font size */
            line-height: 1.2; /* Support multi-line headers */
            min-height: 60px; /* Ensure space for multi-line headers */
        }

        /* Highlighted row styles */
        .highlight-row {
            background-color: #ffcccc !important; /* Light red for txtVolume */
        }

        .highlight-row-return {
            background-color: #8bc992 !important; /* Light green for txtReturnQuantity */
        }

        /* Adjust input sizes */
        .form-control, .custom-select {
            width: 100%;
            box-sizing: border-box;
        }

        /* Responsive adjustments for GridView footer */
        .table .footer input {
            width: 100%;
            box-sizing: border-box;
        }

        /* Media Queries for responsiveness */
        @media (max-width: 768px) {
            .table-responsive .table th, .table-responsive .table td {
                font-size: 11px; /* Smaller font on tablets */
                padding: 5px;
            }

            /* Hide less critical columns on mobile */
            .table-responsive .table th:nth-child(6), /* Transfered To */
            .table-responsive .table td:nth-child(6),
            .table-responsive .table th:nth-child(9), /* Received From */
            .table-responsive .table td:nth-child(9) {
                display: none;
            }

            .content-wrapper {
                padding: 10px; /* Reduced padding */
            }

            .box-header h3 {
                font-size: 1.5rem; /* Smaller header */
            }

            .form-group {
                margin-bottom: 10px; /* Reduced spacing */
            }
        }

        @media (max-width: 576px) {
            .table-responsive .table th, .table-responsive .table td {
                font-size: 9px;
                padding: 3px;
            }

            .table-responsive .table th {
                min-height: 50px; /* Adjust for smaller screens */
            }

            /* Stack form elements vertically */
            .col-xs-12 {
                margin-bottom: 10px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script>
        $(document).ready(function () {
            CalculateDiff();

            // Handle txtVolume change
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
                $('#lblDifferenceQuantity').val(differenceQty.toFixed(3));
                currow.find('td:eq(12)').html(differenceQty.toFixed(3));

                var sumOfColumn8 = 0;
                $('table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(12)').text());
                    if (!isNaN(value)) {
                        sumOfColumn8 += value;
                    }
                });
                $('.txtFVolumeDiff').val(sumOfColumn8.toFixed(3));
            });

            // Handle txtReturnQuantity change
            $('.txtReturnQuantity').on('change', function () {
                var Ftotal = 0.00;
                $('.txtReturnQuantity').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtFReturnQuantity').val(Ftotal.toFixed(3));
            });
        });

        function CalculateDiff() {
            var Ftotal = 0;
            var totalReturn = 0;
            var sumOfColumn12 = 0, sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0, sumOfColumn6 = 0, sumOfColumn7 = 0, sumOfColumn10 = 0;

            $('table tr').each(function () {
                var value = parseFloat($(this).find('td:eq(12)').text());
                if (!isNaN(value)) sumOfColumn12 += value;

                value = parseFloat($(this).find('td:eq(2)').text());
                if (!isNaN(value)) sumOfColumn2 += value;

                value = parseFloat($(this).find('td:eq(3)').text());
                if (!isNaN(value)) sumOfColumn3 += value;

                value = parseFloat($(this).find('td:eq(4)').text());
                if (!isNaN(value)) sumOfColumn4 += value;

                value = parseFloat($(this).find('td:eq(6)').text());
                if (!isNaN(value)) sumOfColumn6 += value;

                value = parseFloat($(this).find('td:eq(7)').text());
                if (!isNaN(value)) sumOfColumn7 += value;

                value = parseFloat($(this).find('td:eq(10)').text());
                if (!isNaN(value)) sumOfColumn10 += value;
            });

            $('.txtFVolumeDiff').val(sumOfColumn12.toFixed(3));
            $('.lblLastDayInventory').val(sumOfColumn2.toFixed(3));
            $('.lblPurchasedQuantity').val(sumOfColumn3.toFixed(3));
            $('.lblSoldQuantity').val(sumOfColumn4.toFixed(3));
            $('.lblExternalStockTransfer').val(sumOfColumn6.toFixed(3));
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

        // Responsive fixed header for GridView
        function setupFixedHeader() {
            var GridId = "<%=gvFuel.ClientID %>";
            var grid = document.getElementById(GridId);
            if (!grid) return;

            var $grid = $(grid);
            var gridWidth = $grid.outerWidth();
            var $headers = $grid.find('th');
            var headerWidths = [];

            $headers.each(function () {
                headerWidths.push($(this).outerWidth());
            });

            var $parentDiv = $grid.parent();
            $parentDiv.css('position', 'relative');

            // Create fixed header
            var $tableClone = $('<table>').addClass($grid.attr('class')).css({
                'width': gridWidth,
                'position': 'absolute',
                'top': 0,
                'left': 0,
                'z-index': 10,
                'background': '#fff',
                'min-height': $grid.find('th').outerHeight() // Support multi-line headers
            });

            var $theadClone = $('<thead>').append($grid.find('tr:first').clone());
            $tableClone.append($theadClone);
            $parentDiv.prepend($tableClone);

            // Adjust column widths
            $theadClone.find('th').each(function (index) {
                $(this).css('width', headerWidths[index]);
            });

            // Handle responsive resizing
            $(window).resize(function () {
                gridWidth = $grid.outerWidth();
                $tableClone.css('width', gridWidth);
                $headers.each(function (index) {
                    var newWidth = $(this).outerWidth();
                    $theadClone.find('th').eq(index).css('width', newWidth);
                });
            });
        }

        // Highlight row functions
        function highlightRow(element) {
            var row = element.closest('tr');
            if (element.value.trim() !== "") {
                row.classList.add('highlight-row');
            } else {
                row.classList.remove('highlight-row');
            }
        }

        function highlightRowReturn(element) {
            var row = element.closest('tr');
            if (element.value.trim() !== "") {
                row.classList.add('highlight-row-return');
            } else {
                row.classList.remove('highlight-row-return');
            }
        }

        // Initialize on page load
        $(window).on('load', function () {
            setupFixedHeader();
        });
    </script>

    <div class="content-wrapper">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
                <li class="active">e-Cigarette Back Office Physical Inventory</li>
            </ol>
        </section>

        <section class="content">
            <div class="row">
                <div class="col-xs-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">e-Cigarette Back Office Physical Inventory</h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" style="overflow-x: auto;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table" CssClass="table table-bordered">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                        <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                    </a>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:DataList>
                            </asp:Panel>
                        </div>

                        <div class="box-body">
                            <div class="row">
                                <div class="col-xs-12 col-sm-6">
                                    <div class="form-group">
                                        <asp:Label ID="lblDocNo" runat="server" Text="Physical Inventory Doc Id : "></asp:Label>
                                        <asp:TextBox ID="txtDocNo" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-xs-12 col-sm-6">
                                    <div class="form-group">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" ReadOnly="true"
                                                runat="server" CssClass="form-control" AutoPostBack="True" ClientIDMode="Static"></asp:TextBox>
                                            <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-xs-12 col-sm-6">
                                    <div class="form-group">
                                        <label>Sub Category</label>
                                        <asp:DropDownList ID="ddlSubCat" runat="server" CssClass="form-control select2"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSubCat_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-xs-12 col-sm-6">
                                    <div class="form-group">
                                        <label>Sub Sub Category</label>
                                        <asp:DropDownList ID="ddlSubSubCat" runat="server" CssClass="form-control select2"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSubSubCat_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <hr />

                            <div class="table-responsive">
                                <asp:GridView ID="gvFuel" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-hover"
                                    ShowFooter="true" OnRowCommand="gvFuel_RowCommand">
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
                                                <asp:Label ID="lblFT" runat="server" Text="Running variance"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Last Day<br />Physical<br />Inventory<br />(Packs)" ItemStyle-CssClass="last-day-inventory" HeaderStyle-CssClass="last-day-inventory">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLastDayInventory" CssClass="lblLastDayInventory" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemQuantityForDayBefore") %>' aria-label="Last Day Physical Inventory Packs"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFLastdayphyinv" runat="server" CssClass="lblLastDayInventory form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="Last Day Physical Inventory Packs Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Addition<br />(Purchased<br />Qty Packs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchasedQuantity" CssClass="lblPurchasedQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("PurchasedQuantity") %>' Visible="false"></asp:Label>
                                                <asp:LinkButton ID="lnkInvoice" runat="server" CommandName="Invoice" CommandArgument="<%#((GridViewRow)Container).RowIndex%>" Text='<%# Eval("PurchasedQuantity") %>' aria-label="Purchased Quantity Packs"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFPurchaseQty" runat="server" CssClass="lblPurchasedQuantity form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="Purchased Quantity Packs Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transferred<br />Quantity<br />(Packs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("TransferredQuantity") %>' aria-label="Transferred Quantity Packs"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFtransferdQty" runat="server" CssClass="lblSoldQuantity form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="Transferred Quantity Packs Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transfered<br />To">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalStockTransferSIte" CssClass="lblExternalStockTransferSite" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockTransferedSite") %>' aria-label="Transferred To Site"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="External<br />Stock<br />Transfer">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalStockTransfer" CssClass="lblExternalStockTransfer" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockTransfered") %>' aria-label="External Stock Transferred"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFExternalStockTransfer" runat="server" CssClass="lblExternalStockTransfer form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="External Stock Transferred Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="External<br />Stock<br />Received">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalstockReceived" CssClass="lblExternalstockReceived" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockReceived") %>' aria-label="External Stock Received"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFExternalstockReceived" runat="server" CssClass="lblExternalstockReceived form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="External Stock Received Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Received<br />From">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalstockReceivedSite" CssClass="lblExternalstockReceivedSite" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockReceivedSite") %>' aria-label="Received From Site"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Return<br />Quantity<br />(Packs)">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtReturnQuantity" runat="server" oninput="highlightRowReturn(this)" CssClass="txtReturnQuantity form-control" Text='<%# Eval("ReturnQuantity") %>' Style="text-align: right;" aria-label="Return Quantity Packs"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="Return Quantity Packs Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Balance<br />Quantity<br />(Packs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("BalanceQuantity") %>' aria-label="Balance Quantity Packs"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTBalanceQuantity" runat="server" CssClass="lblBalanceQuantity form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="Balance Quantity Packs Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Quantity<br />(Packs)">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVolume" runat="server" oninput="highlightRow(this)" CssClass="txtVolume form-control" Text='<%# Eval("VoucherQuantity") %>' Style="text-align: right;" aria-label="Quantity Packs"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="Quantity Packs Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Difference<br />Quantity<br />(Packs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDifferenceQuantity" CssClass="lblDifferenceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>' aria-label="Difference Quantity Packs"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFVolumeDiff" runat="server" CssClass="txtFVolumeDiff form-control footer" Text="0.00" Style="text-align: right;" Enabled="false" aria-label="Difference Quantity Packs Total"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCompoundValue" runat="server" Text='<%# Eval("UOMCompoundValue") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOMId" runat="server" Text='<%# Eval("UOMId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="row">
                                <div class="col-xs-12 col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div class="form-group">
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" CssClass="form-control" TextMode="MultiLine" aria-label="Store Supervisor Comments"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
                                            <asp:TextBox ID="txtApp1" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine"  aria-label="DEO Comments"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <asp:Label ID="lblApp2" runat="server" Text="Audit"></asp:Label>
                                            <asp:TextBox ID="txtApp2" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine"  aria-label="Audit Comments"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <asp:Label ID="lblApp3" runat="server" Text="Management"></asp:Label>
                                            <asp:TextBox ID="txtApp3" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine" aria-label="Management Comments"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-xs-12 col-md-6">
                                    <div class="table-responsive">
                                        <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" CssClass="table table-hover">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label3" runat="server" Text='<%# Container.DataItemIndex+1 %>' aria-label="Serial Number"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="File Name">
                                                    <ItemTemplate>
                                                        <a id="fulink" href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("SaleLink") %>' aria-label="File Name"></asp:Label></a>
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
                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btnSubmit_Click" Style="display: none;" aria-label="Save Inventory"></asp:Button>
                            <asp:Button ID="btnUpdate" runat="server" CssClass="btn btn-info" Text="Update" OnClick="btnSubmit_Click" Style="display: none;" aria-label="Update Inventory"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" CssClass="btn btn-warning" Text="Approved" Style="display: none;" aria-label="Approve Inventory"></asp:Button>
                            <asp:Button ID="btnReturn" runat="server" CssClass="btn btn-danger" Text="Return" Style="display: none;" aria-label="Return Inventory"></asp:Button>
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;" aria-live="polite"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script>
        $(function () {
            // Initialize Select2
            $(".select2").select2({
                width: '100%' // Responsive width
            });

            // Initialize datepicker (assumes jQuery UI or similar)
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>
