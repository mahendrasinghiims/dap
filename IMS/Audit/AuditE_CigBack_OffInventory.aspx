<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditE_CigBack_OffInventory.aspx.cs" Inherits="IMS.Audit.AuditE_CigBack_OffInventory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            CalculateDiff();
            if (window.applyAuditDiffQtyColors) window.applyAuditDiffQtyColors();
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
                currow.find('.lblDifferenceQuantity').text(differenceQty.toFixed(3));
                if (window.applyAuditDiffQtyColors) window.applyAuditDiffQtyColors(currow);

                var sumOfColumn12 = 0;
                $('table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(12)').text());
                    if (!isNaN(value)) {
                        sumOfColumn12 += value;
                    }
                });
                $('.txtFVolumeDiff').val(sumOfColumn12.toFixed(3));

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
        });
        function CalculateDiff1() {
            var Ftotal = 0; var totalReturn = 0;
            var sumOfColumn12 = 0, sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0, sumOfColumn6 = 0, sumOfColumn7 = 0, sumOfColumn10 = 0;
            var $table = $("#<%= gvFuel.ClientID %>");
            $table.find('tbody tr').each(function () {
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
                var value = parseFloat($(this).find('td:eq(7)').text());
                if (!isNaN(value)) {
                    sumOfColumn7 += value;
                }
                var value = parseFloat($(this).find('td:eq(10)').text());
                if (!isNaN(value)) {
                    sumOfColumn10 += value;
                }
            });
            $('.txtFVolumeDiff').val(sumOfColumn12.toFixed(3));

            //$('.lblLastDayInventory').val(sumOfColumn2.toFixed(3));
            $('.lblPurchasedQuantity').val(sumOfColumn3.toFixed(3));
            $('.lblSoldQuantity').val(sumOfColumn4.toFixed(3))
            $('.lblExternalStockTransfer').val(sumOfColumn6.toFixed(3))
            $('.lblExternalstockReceived').val(sumOfColumn7.toFixed(3))
            $('.lblBalanceQuantity').val(sumOfColumn10.toFixed(3))

            $('.lblLastDayInventory').each(function () {
                sumOfColumn2 = Number($(this).val()) + sumOfColumn2;
            });
            $('.lblFLastdayphyinv').val(sumOfColumn2.toFixed(3));

            $('.txtVolume').each(function () {
                Ftotal = Number($(this).val()) + Ftotal;
            });
            $('.txtFVolume').val(Ftotal.toFixed(3));


            $('.txtReturnQuantity').each(function () {
                totalReturn = Number($(this).val()) + totalReturn;
            });
            $('.txtFReturnQuantity').val(totalReturn.toFixed(3));
        }
        function CalculateDiff() {
            var Ftotal = 0, totalReturn = 0;
            var sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0,
                sumOfColumn6 = 0, sumOfColumn7 = 0, sumOfColumn10 = 0, sumOfColumn12 = 0;

            // Target only the GridView table
            var $table = $("#<%= gvFuel.ClientID %>");

            $table.find('tbody tr').each(function () {
                var value;

                value = parseFloat($(this).find('.lblLastDayInventory').text());
                if (!isNaN(value)) sumOfColumn2 += value;


                var value = parseFloat($(this).find('td:eq(3)').text());
                if (!isNaN(value)) {
                    sumOfColumn3 += value;
                }                

                value = parseFloat($(this).find('.lblSoldQuantity').text());
                if (!isNaN(value)) sumOfColumn4 += value;

                value = parseFloat($(this).find('.lblExternalStockTransfer').text());
                if (!isNaN(value)) sumOfColumn6 += value;

                value = parseFloat($(this).find('.lblExternalstockReceived').text());
                if (!isNaN(value)) sumOfColumn7 += value;

                value = parseFloat($(this).find('.lblBalanceQuantity').text());
                if (!isNaN(value)) sumOfColumn10 += value;

                value = parseFloat($(this).find('.lblDifferenceQuantity').text());
                if (!isNaN(value)) sumOfColumn12 += value;

               
            });

            // Set calculated totals in the footer row
            $table.find('.lblLastFDayInventory').val(sumOfColumn2.toFixed(3));
            $table.find('.lblFPurchasedQuantity').val(sumOfColumn3.toFixed(3));
            $table.find('.lblFSoldQuantity').val(sumOfColumn4.toFixed(3));
            $table.find('.lblFExternalStockTransfer').val(sumOfColumn6.toFixed(3));
            $table.find('.lblFExternalstockReceived').val(sumOfColumn7.toFixed(3));
            $table.find('.lblTBalanceQuantity').val(sumOfColumn10.toFixed(3));
            $table.find('.txtFVolumeDiff').val(sumOfColumn12.toFixed(3));

            // Calculate totals for editable fields in the table
            $table.find('.txtVolume').each(function () {
                Ftotal += Number($(this).val()) || 0;
            });
            $table.find('.txtFVolume').val(Ftotal.toFixed(3));

            $table.find('.txtReturnQuantity').each(function () {
                totalReturn += Number($(this).val()) || 0;
            });
            $table.find('.txtFReturnQuantity').val(totalReturn.toFixed(3));
        }
    </script>
    <script type="text/javascript">
        var GridId = "<%=gvFuel.ClientID %>";
        var ScrollHeight = 300;
        window.onload = function () {
            var grid = document.getElementById(GridId);
            var gridWidth = grid.offsetWidth;
            var gridHeight = grid.offsetHeight;
            var headerCellWidths = new Array();
            for (var i = 0; i < grid.getElementsByTagName("TH").length; i++) {
                headerCellWidths[i] = grid.getElementsByTagName("TH")[i].offsetWidth;
            }
            grid.parentNode.appendChild(document.createElement("div"));
            var parentDiv = grid.parentNode;

            var table = document.createElement("table");
            for (i = 0; i < grid.attributes.length; i++) {
                if (grid.attributes[i].specified && grid.attributes[i].name != "id") {
                    table.setAttribute(grid.attributes[i].name, grid.attributes[i].value);
                }
            }
            table.style.cssText = grid.style.cssText;
            table.style.width = gridWidth + "px";
            table.appendChild(document.createElement("tbody"));
            table.getElementsByTagName("tbody")[0].appendChild(grid.getElementsByTagName("TR")[0]);
            var cells = table.getElementsByTagName("TH");

            var gridRow = grid.getElementsByTagName("TR")[0];
            for (var i = 0; i < cells.length; i++) {
                var width;
                if (headerCellWidths[i] > gridRow.getElementsByTagName("TD")[i].offsetWidth) {
                    width = headerCellWidths[i];
                }
                else {
                    width = gridRow.getElementsByTagName("TD")[i].offsetWidth;
                }
                cells[i].style.width = parseInt(width - 3) + "px";
                gridRow.getElementsByTagName("TD")[i].style.width = parseInt(width - 3) + "px";
            }
            parentDiv.removeChild(grid);

            var dummyHeader = document.createElement("div");
            dummyHeader.appendChild(table);
            parentDiv.appendChild(dummyHeader);
            var scrollableDiv = document.createElement("div");
            if (parseInt(gridHeight) > ScrollHeight) {
                gridWidth = parseInt(gridWidth) + 17;
            }
            scrollableDiv.style.cssText = "overflow:auto;height:" + ScrollHeight + "px;width:" + gridWidth + "px";
            scrollableDiv.appendChild(grid);
            parentDiv.appendChild(scrollableDiv);
        }
    </script>

    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">e-Cigarette Back Office Physical Inventory</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title"><a href="SSRVAudit.aspx">e-Cigarette Back Office Physical Inventory</a></h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                    <ItemTemplate>
                                        <table class="table1">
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
                        <!-- /.box-header -->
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
                                                runat="server" class="form-control pull-right" AutoPostBack="True"
                                                ClientIDMode="Static"></asp:TextBox>

                                            <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                        </div>
                                    </div>
                                </div>

                            </div>

                            <div class="col-md-12">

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
                            <div class="clearfix">&nbsp; </div>
                            <asp:GridView ID="gvFuel" runat="server" AutoGenerateColumns="false" class="table table-bordered" ShowFooter="true"  OnRowCommand="gvFuel_RowCommand">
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
                                            <asp:Label ID="lblFT" runat="server" Text="Total"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Last Day Physical Inventory (Packs)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLastDayInventory" CssClass="lblLastDayInventory" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemQuantityForDayBefore") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFLastdayphyinv" runat="server" CssClass="lblLastFDayInventory" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Addition(Purchased Qty Packs)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPurchasedQuantity" CssClass="lblPurchasedQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("PurchasedQuantity") %>' Visible="false"></asp:Label>
                                            <asp:LinkButton ID="lnkInvoice" runat="server" CommandName="Invoice" CommandArgument="<%#((GridViewRow)Container).RowIndex%>" Text='<%# Eval("PurchasedQuantity") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFPurchaseQty" runat="server" CssClass="lblFPurchasedQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Transferred Quantity(Packs)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("TransferredQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFtransferdQty" runat="server" CssClass="lblFSoldQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Transfered To">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExternalStockTransferSIte" CssClass="lblExternalStockTransferSite" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockTransferedSite") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="External Stock Transfer">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExternalStockTransfer" CssClass="lblExternalStockTransfer" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockTransfered") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFExternalStockTransfer" runat="server" CssClass="lblExternalStockTransfer" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="External Stock Received">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExternalstockReceived" CssClass="lblExternalstockReceived" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockReceived") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFExternalstockReceived" runat="server" CssClass="lblExternalstockReceived" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Received From">
                                        <ItemTemplate>
                                            <asp:Label ID="lblExternalstockReceivedSite" CssClass="lblExternalstockReceivedSite" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ExternalStockReceivedSite") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Return Quantity (Packs)">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtReturnQuantity" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="txtReturnQuantity" Enabled='<%# Eval("IsEditEnabled") %>' Text='<%# Eval("ReturnQuantity") %>' Width="100px"></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Balance Quantity(Packs)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBalanceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("BalanceQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblTBalanceQuantity" runat="server" CssClass="lblBalanceQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Quantity (Packs)">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVolume" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="txtVolume" Enabled='<%# Eval("IsEditEnabled") %>' Text='<%# Eval("VoucherQuantity") %>'></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Difference Quantity(Packs)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDifferenceQuantity" CssClass="lblDifferenceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFVolumeDiff" runat="server" CssClass="txtFVolumeDiff" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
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
                            <div class="col-md-12">
                                <div class="col-md-6">

                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Remark"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="box-body table-responsive no-padding">
                                        <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" class="table1 table-hover">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label3" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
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
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Return/Forward To</span>
                                        <asp:DropDownList ID="ddlForwardTo" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="box-header with-border" style="color: #00C0EF">
                                        <h3 class="box-title">Conversation On Physical Inventory</h3>
                                    </div>
                                    <div style="height: 150px; width: 100%; overflow: scroll;">
                                        <asp:GridView ID="gvConversation" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                            class="table1 table-bordered" ShowHeader="true">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIconsno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Forwarded By" DataField="ForwardedBy" />
                                                <asp:BoundField HeaderText="Forwarded To" DataField="ForwardedTo" />
                                                <asp:BoundField HeaderText="Datetime" DataField="Datetime" />
                                                <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                Text="Save And Update" OnClick="btnSubmit_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                            Text="Approved" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;                       
              <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                  Text="Forward" OnClick="btnForwardToManagement_Click"></asp:Button>
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>
                    </div>
                </div>

            </div>
        </section>
    </div>
    <script type="text/javascript">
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
