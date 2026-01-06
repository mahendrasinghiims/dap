<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="PhyInvMilk.aspx.cs" Inherits="IMS.PhysInventory.PhyInvMilk" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <style>
        .table-responsive {
            overflow-x: auto;
            -webkit-overflow-scrolling: touch;
        }
        .gridview-table {
            font-size: 1.5rem;
            width: 100%;
            border-collapse: collapse;
        }
        .gridview-table th, .gridview-table td {
            padding: 0.5rem;
            white-space: nowrap;
            vertical-align: middle;
            text-align: right;
            border: 1px solid #dee2e6;
        }
        .gridview-table th {
            background-color: #f8f9fa;
            position: sticky;
            top: 0;
            z-index: 10;
            font-weight: 600;
        }
        .gridview-table td:first-child, .gridview-table td:nth-child(2),
        .gridview-table th:first-child, .gridview-table th:nth-child(2),
        .gridview-table td:nth-child(8), .gridview-table th:nth-child(8),
        .gridview-table td:nth-child(10), .gridview-table th:nth-child(10) {
            text-align: left; /* Align SNo, Item, Transfered To, Received From left */
        }
        .gridview-table .form-control {
            font-size: 1.5rem;
            height: calc(1.5em + 0.75rem);
            padding: 0.25rem;
            width: 100%;
            max-width: 100px;
            box-sizing: border-box;
        }
        /* Ensure headers align with zoom */
        .gridview-table th, .gridview-table td {
            min-width: 80px; /* Minimum width for alignment */
            box-sizing: border-box;
        }
        /* Hide non-essential columns on smaller screens */
        @media (max-width: 992px) {
            .gridview-table th:nth-child(3), .gridview-table td:nth-child(3), /* Last Day Physical Inventory */
            .gridview-table th:nth-child(4), .gridview-table td:nth-child(4), /* Addition */
            .gridview-table th:nth-child(7), .gridview-table td:nth-child(7), /* External Stock Transfer */
            .gridview-table th:nth-child(8), .gridview-table td:nth-child(8), /* Transfered To */
            .gridview-table th:nth-child(9), .gridview-table td:nth-child(9), /* External Stock Received */
            .gridview-table th:nth-child(10), .gridview-table td:nth-child(10) /* Received From */
            {
                display: none;
            }
            .gridview-table .form-control {
                max-width: 80px;
            }
        }
        @media (max-width: 768px) {
            .gridview-table {
                font-size: 0.8rem;
            }
            .gridview-table th, .gridview-table td {
                padding: 0.4rem;
                min-width: 60px;
            }
            .gridview-table .form-control {
                font-size: 0.8rem;
                max-width: 70px;
            }
        }
        @media (max-width: 576px) {
            .gridview-table {
                font-size: 0.75rem;
            }
            .gridview-table th, .gridview-table td {
                padding: 0.3rem;
                min-width: 50px;
            }
            .gridview-table .form-control {
                font-size: 0.75rem;
                max-width: 60px;
            }
            .gridview-table th:nth-child(5), .gridview-table td:nth-child(5), /* Sold Quantity */
            .gridview-table th:nth-child(6), .gridview-table td:nth-child(6) /* Expired & Damage */
            {
                display: none;
            }
        }
        /* Accessibility */
        .gridview-table th:focus, .gridview-table td:focus {
            outline: 2px solid #007bff;
            outline-offset: 2px;
        }
        /* Handle zoom scaling */
        @media (min-resolution: 2dppx) {
            .gridview-table th, .gridview-table td {
                padding: calc(0.5rem * 0.8);
            }
            .gridview-table .form-control {
                font-size: calc(0.9rem * 0.9);
            }
        }
        /* Footer textbox styles */
        .gridview-table tr:last-child .form-control {
            background-color: #f8f9fa;
            font-weight: bold;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            calculateTotal();
            $('.txtVolume').on('change', function (evt) {
                debugger;
                var balanceQty = 0.00;
                var Ftotal = 0.00; var physicalQty = 0.00; var differenceQty = 0.00;
                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                balanceQty = Number(currow.find('td:eq(10)').text());
                physicalQty = Number($(this).val());
                differenceQty = physicalQty - balanceQty;
                $('.txtFVolume').val(Ftotal.toFixed(3));
                $('#lblDifferenceQuantity').val(differenceQty.toFixed(3));
                $(currow.find('td:eq(12)').html(differenceQty));

                var sumOfColumn12 = 0;
                $('table.gridview-table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(12)').text());
                    if (!isNaN(value)) {
                        sumOfColumn12 += value;
                    }
                });
                $('.lblFTobaccoDifferenceQuantity').val(sumOfColumn12.toFixed(3));
            });
            $('.txtReturnQuantity').on('change', function (evt) {
                debugger;
                var Ftotal = 0.00;
                $('.txtReturnQuantity').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                $('.txtFReturnQuantity').val(Ftotal.toFixed(3));
            });

            // Align headers on load, resize, and zoom
            function alignGridHeaders() {
                var $table = $('.gridview-table');
                var $headers = $table.find('th');
                var $firstRowCells = $table.find('tbody tr:first td');
                $headers.each(function (index) {
                    var headerWidth = $(this).outerWidth();
                    var cellWidth = $firstRowCells.eq(index).outerWidth();
                    var maxWidth = Math.max(headerWidth, cellWidth);
                    $(this).css('width', maxWidth + 'px');
                    $firstRowCells.eq(index).css('width', maxWidth + 'px');
                });
            }

            alignGridHeaders();
            $(window).on('resize', alignGridHeaders);
            // Detect zoom changes via device pixel ratio
            window.addEventListener('resize', function () {
                if (window.devicePixelRatio !== window.initialPixelRatio) {
                    alignGridHeaders();
                    window.initialPixelRatio = window.devicePixelRatio;
                }
            });

            function calculateTotal() {
                var sumOfColumn12 = 0, sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0, sumOfColumn6 = 0, sumOfColumn8 = 0, sumOfColumn10 = 0, Ftotal = 0, sumOfColumn5 = 0;
                $('table.gridview-table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(12)').text());
                    if (!isNaN(value)) {
                        sumOfColumn12 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(2)').text());
                    if (!isNaN(value)) {
                        sumOfColumn2 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(3)').text());
                    if (!isNaN(value)) {
                        sumOfColumn3 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(4)').text());
                    if (!isNaN(value)) {
                        sumOfColumn4 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(6)').text());
                    if (!isNaN(value)) {
                        sumOfColumn6 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(8)').text());
                    if (!isNaN(value)) {
                        sumOfColumn8 += value;
                    }
                    var value = parseFloat($(this).find('td:eq(10)').text());
                    if (!isNaN(value)) {
                        sumOfColumn10 += value;
                    }
                });
                $('.lblFTobaccoDifferenceQuantity').val(sumOfColumn12.toFixed(3));
                $('.lblLastDayInventory').val(sumOfColumn2.toFixed(3));
                $('.lblPurchasedQuantity').val(sumOfColumn3.toFixed(3));
                $('.lblSoldQuantity').val(sumOfColumn4.toFixed(3));
                $('.lblExternalStockTransfer').val(sumOfColumn6.toFixed(3));
                $('.lblExternalstockReceived').val(sumOfColumn8.toFixed(3));
                $('.lblBalanceQuantity').val(sumOfColumn10.toFixed(3));

                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtFVolume').val(Ftotal.toFixed(3));

                $('.txtReturnQuantity').each(function () {
                    sumOfColumn5 = Number($(this).val()) + sumOfColumn5;
                });
                $('.txtFReturnQuantity').val(sumOfColumn5.toFixed(3));
            }
        });
    </script>
    <script type="text/javascript">
        function highlightRow(element) {
            var row = element.closest('tr');
            if (element.value.trim() !== "") {
                row.style.backgroundColor = "#ffcccc";
            } else {
                row.style.backgroundColor = "";
            }
        }
        function highlightRowReturn(element) {
            var row = element.closest('tr');
            if (element.value.trim() !== "") {
                row.style.backgroundColor = "#8bc992";
            } else {
                row.style.backgroundColor = "";
            }
        }
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Physical Inventory</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Physical Inventory</h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;">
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
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <asp:Label ID="lblDocNo" runat="server" Text="Physical Inventory Doc Id : "></asp:Label>
                                    <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" ReadOnly="true"
                                                runat="server" class="form-control pull-right" AutoPostBack="True" ClientIDMode="Static"></asp:TextBox>
                                            <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="boldCat" runat="server" style="color: red; font-size: 14px">*</b> Category</span>
                                        <asp:DropDownList ID="ddlCategoryId" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlCategoryId_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Category</span>
                                        <asp:DropDownList ID="ddlSubCat" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSubCat_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Sub Category</span>
                                        <asp:DropDownList ID="ddlSubSubCat" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSubSubCat_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <hr />
                            <div class="clearfix"> </div>
                            <div class="table-responsive" role="grid" aria-label="Physical Inventory Grid">
                                <asp:GridView ID="gvFuel" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered gridview-table table-hover" ShowFooter="true" OnRowCommand="gvFuel_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo" AccessibleHeaderText="Serial Number">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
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
                                        <asp:TemplateField HeaderText="Last Day Physical Inventory">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLastDayInventory" CssClass="lblLastDayInventory" runat="server" Text='<%# Eval("ItemQuantityForDayBefore") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTLastDayInventory" runat="server" CssClass="lblLastDayInventory form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Addition">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchasedQuantity" CssClass="lblPurchasedQuantity" runat="server" Text='<%# Eval("PurchasedQuantity") %>' Visible="false"></asp:Label>
                                                <asp:LinkButton ID="lnkInvoice" runat="server" CommandName="Invoice" CommandArgument="<%#((GridViewRow)Container).RowIndex%>" Text='<%# Eval("PurchasedQuantity") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTPurchasedQuantity" runat="server" CssClass="lblPurchasedQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sold Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Text='<%# Eval("SoldQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTSoldQuantity" runat="server" CssClass="lblSoldQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Expired & Damage">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtReturnQuantity" runat="server" oninput="highlightRowReturn(this)" CssClass="txtReturnQuantity form-control" Text='<%# Eval("ReturnQuantity") %>' type="number" step="0.001" aria-label="Expired and Damage Quantity"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="External Stock Transfer">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalStockTransfer" CssClass="lblExternalStockTransfer" runat="server" Text='<%# Eval("ExternalStockTransfered") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblExternalStockTransfer" runat="server" CssClass="lblExternalStockTransfer form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transfered To">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalStockTransferSIte" CssClass="lblExternalStockTransferSite" runat="server" Text='<%# Eval("ExternalStockTransferedSite") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="External Stock Received">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalstockReceived" CssClass="lblExternalstockReceived" runat="server" Text='<%# Eval("ExternalStockReceived") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTExternalstockReceived" runat="server" CssClass="lblExternalstockReceived form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Received From">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExternalstockReceivedSite" CssClass="lblExternalstockReceivedSite" runat="server" Text='<%# Eval("ExternalStockReceivedSite") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Balance Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceQuantity" runat="server" Text='<%# Eval("BalanceQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTBalanceQuantity" runat="server" CssClass="lblBalanceQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Quantity">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVolume" runat="server" oninput="highlightRow(this)" CssClass="txtVolume form-control" Text='<%# Eval("VoucherQuantity") %>' type="number" step="0.001" aria-label="Physical Quantity"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Difference Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDifferenceQuantity" CssClass="lblDifferenceQuantity" runat="server" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFTobaccoDifferenceQuantity" runat="server" CssClass="lblFTobaccoDifferenceQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Last Day Difference Quantity" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTobaccoDifferenceQuantityForFirstDat" CssClass="lblTobaccoDifferenceQuantityForFirstDat" runat="server" Text='<%# Eval("Difference1") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="The Day Before Difference Quantity" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTobaccoDifferenceQuantityTheDayBefore" CssClass="lblTobaccoDifferenceQuantityTheDayBefore" runat="server" Text='<%# Eval("Difference2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="box-body table-responsive no-padding">
                                        <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="File Name">
                                                    <ItemTemplate>
                                                        <a id="fulink" href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label></a>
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
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                Text="Save" OnClick="btnSubmit_Click" Style="display: none; width: 200px;"></asp:Button>
                            <asp:Button ID="btnUpdate" runat="server" class="btn btn-info"
                                Text="Update" OnClick="btnSubmit_Click" Style="display: none; width: 200px;"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                Text="Approved" Style="display: none; width: 200px;"></asp:Button>
                            <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                                Text="Return" Style="display: none; width: 200px;"></asp:Button>
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtDate').txtDate({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>

