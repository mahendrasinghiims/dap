<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master"
    CodeBehind="LottoFront_OffPhysicalInventory.aspx.cs" Inherits="IMS.PhysInventory.LottoFront_OffPhysicalInventory" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <%--<script type="text/javascript">
        $(document).ready(function () {
            CalculateDiff();
            $('.txtVolume').on('change', function (evt) {
                debugger;
                var balanceQty = 0.00;
                var Ftotal = 0.00; var physicalQty = 0.00; var differenceQty = 0.00;
                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                balanceQty = Number(currow.find('td:eq(6)').text());
                physicalQty = Number($(this).val());
                differenceQty = physicalQty - balanceQty;
                $('.txtFVolume').val(Ftotal.toFixed(3));
                $('#lblDifferenceQuantity').val(differenceQty.toFixed(3));
                $(currow.find('td:eq(8)').html(differenceQty));

                var sumOfColumn8 = 0;
                $('table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(8)').text());
                    if (!isNaN(value)) {
                        sumOfColumn8 += value;
                    }
                });
                $('.txtFVolumeDiff').val(sumOfColumn8.toFixed(3));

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
        function CalculateDiff() {
            var sumOfColumn8 = 0; sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0, sumOfColumn6 = 0; var Ftotal = 0; var totalReturn = 0;
            var $table = $("#<%= gvFuel.ClientID %>");
            $table.find('tbody tr').each(function () {
                var value = parseFloat($(this).find('td:eq(8)').text());
                if (!isNaN(value)) {
                    sumOfColumn8 += value;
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
            })
            $('.txtFVolumeDiff').val(sumOfColumn8.toFixed(3));

            //$('.lblLastDayInventory').val(sumOfColumn2.toFixed(3));
            //$('.lblTransferredQuantity').val(sumOfColumn3.toFixed(3));
            //$('.lblSoldQuantity').val(sumOfColumn4.toFixed(3));
            $('.lblBalanceQuantity').val(sumOfColumn6.toFixed(3));

            $('.txtVolume').each(function () {
                Ftotal = Number($(this).val()) + Ftotal;
            });
            $('.txtFVolume').val(Ftotal.toFixed(3));

            $('.txtReturnQuantity').each(function () {
                totalReturn = Number($(this).val()) + totalReturn;
            });
            $('.txtFReturnQuantity').val(totalReturn.toFixed(3));
        }
    </script>--%>
    <script type="text/javascript">
        $(document).ready(function () {
            CalculateDiff();

            $('.txtVolume').on('change', function (evt) {
                debugger;
                var balanceQty = 0.00;
                var Ftotal = 0.00;
                var physicalQty = 0.00;
                var differenceQty = 0.00;

                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });

                var currow = $(this).closest('tr');
                balanceQty = Number(currow.find('td:eq(7)').text().trim());
                physicalQty = Number($(this).val().trim());
                differenceQty = physicalQty - balanceQty;

                $('.txtFVolume').val(Ftotal.toFixed(3));
                currow.find('#lblDifferenceQuantity').text(differenceQty.toFixed(3)); // Use .text() instead of .val()
                currow.find('td:eq(9)').html(differenceQty.toFixed(3)); // Update cell

                var sumOfColumn8 = 0;
                $('table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(9)').text().trim());
                    if (!isNaN(value)) {
                        sumOfColumn8 += value;
                    }
                });

                $('.txtFVolumeDiff').val(sumOfColumn8.toFixed(3));
            });

            $('.txtReturnQuantity').on('change', function (evt) {
                debugger;
                var Ftotal = 0.00;

                $('.txtReturnQuantity').each(function () {
                    var value = parseFloat($(this).val().trim());
                    if (!isNaN(value)) {
                        Ftotal += value;
                    }
                });

                $('.txtFReturnQuantity').val(Ftotal.toFixed(3));
            });
        }); // <-- **Properly close document ready function**

        function CalculateDiff() {
            var sumOfColumn8 = 0, sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0, sumOfColumn6 = 0 ,sumOfColumn7 = 0;
            var Ftotal = 0, totalReturn = 0;

            var $table = $("#<%= gvFuel.ClientID %>");

            $table.find('tbody tr').each(function () {
                var value = parseFloat($(this).find('td:eq(9)').text().trim());
                if (!isNaN(value)) sumOfColumn8 += value;

                value = parseFloat($(this).find('td:eq(2)').text().trim());
                if (!isNaN(value)) sumOfColumn2 += value;

                value = parseFloat($(this).find('td:eq(3)').text().trim());
                if (!isNaN(value)) sumOfColumn3 += value;

                value = parseFloat($(this).find('td:eq(4)').text().trim());
                if (!isNaN(value)) sumOfColumn4 += value;

                value = parseFloat($(this).find('td:eq(6)').text().trim());
                if (!isNaN(value)) sumOfColumn6 += value;

                value = parseFloat($(this).find('td:eq(7)').text().trim());
                if (!isNaN(value)) sumOfColumn7 += value;
            });

            $('.txtFVolumeDiff').val(sumOfColumn8.toFixed(3));
            $('.lblBalanceQuantity').val(sumOfColumn7.toFixed(3));

            $('.txtVolume').each(function () {
                var value = parseFloat($(this).val().trim());
                if (!isNaN(value)) Ftotal += value;
            });

            $('.txtFVolume').val(Ftotal.toFixed(3));

            $('.txtReturnQuantity').each(function () {
                var value = parseFloat($(this).val().trim());
                if (!isNaN(value)) totalReturn += value;
            });

            $('.txtFReturnQuantity').val(totalReturn.toFixed(3));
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
    <script type="text/javascript">
        function highlightRow(element) {
            // Get the parent row of the textbox
            var row = element.closest('tr');
            // Check if the value is not empty
            if (element.value.trim() !== "") {
                // Change the background color of the row
                row.style.backgroundColor = "#ffcccc"; // Light red
            } else {
                // Reset the background color if empty
                row.style.backgroundColor = "";
            }
        }
        function highlightRowReturn(element) {
            // Get the parent row of the textbox
            var row = element.closest('tr');
            // Check if the value is not empty
            if (element.value.trim() !== "") {
                // Change the background color of the row
                row.style.backgroundColor = "#8bc992"; // Light red
            } else {
                // Reset the background color if empty
                row.style.backgroundColor = "";
            }
        }
</script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>


    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Lotto Front Office Physical Inventory</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Lotto Front Office Physical Inventory</h3>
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
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" AutoPostBack="True"
                                                AutoCompleteType="Disabled" autocomplete="off" ReadOnly="true" ClientIDMode="Static"></asp:TextBox>

                                            <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                        </div>
                                    </div>
                                </div>
                                <%--<div class="col-md-4">
            <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
            <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
            </div>--%>
                            </div>
                            <br />
                            <div class="clearfix">&nbsp; </div>


                            <asp:GridView ID="gvFuel" runat="server" AutoGenerateColumns="false" class="table table-bordered gridview-table table-hover" ShowFooter="true">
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
                                    <asp:TemplateField HeaderText="Last Day Physical Inventory">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLastDayInventory" CssClass="lblLastDayInventory" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemPhysicalQuantityForDayBefore") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblTLastDayInventory" runat="server" CssClass="lblLastDayInventory" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Received Quantity">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReceivedStock" CssClass="lblReceivedStock" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ReceivedStock") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblTReceivedStock" runat="server" CssClass="lblReceivedStock" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Transferred Quantity">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransferredQuantity" CssClass="lblTransferredQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("TransferredQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblTTransferredQuantity" runat="server" CssClass="lblTransferredQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sold Quantity">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdSoldQuantity" CssClass="lblSoldQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("SoldQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblTSoldQuantity" runat="server" CssClass="lblSoldQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Return Quantity">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtReturnQuantity" runat="server" oninput="highlightRowReturn(this)" Style="text-align: right; padding-right: 5px;" CssClass="txtReturnQuantity" Text='<%# Eval("ReturnQuantity") %>' Width="100px"></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Balance Quantity">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBalanceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("BalanceQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblTBalanceQuantity" runat="server" CssClass="lblBalanceQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Quantity">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVolume" runat="server" oninput="highlightRow(this)" Style="text-align: right; padding-right: 5px;" CssClass="txtVolume" Text='<%# Eval("VoucherQuantity") %>'></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Difference Quantity">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDifferenceQuantity" CssClass="lblDifferenceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFVolumeDiff" runat="server" CssClass="txtFVolumeDiff" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Last Day Difference Quantity" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTobaccoDifferenceQuantityForFirstDat" CssClass="lblTobaccoDifferenceQuantityForFirstDat" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("Difference1") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="The Day Before Difference Quantity" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTobaccoDifferenceQuantityTheDayBefore" CssClass="lblTobaccoDifferenceQuantityTheDayBefore" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("Difference2") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <div class="col-md-12">
                                <div class="col-md-6">

                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
                                            <asp:TextBox ID="txtApp1" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp2" runat="server" Text="Audit"></asp:Label>
                                            <asp:TextBox ID="txtApp2" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp3" runat="server" Text="Management"></asp:Label>
                                            <asp:TextBox ID="txtApp3" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <br />
                                    <div class="box-body table-responsive no-padding" style="float: right; width: 80%; border-top: solid; border-top-width: 1px">
                                        <asp:GridView ID="gvStockTransferredItemDetails" runat="server" AutoGenerateColumns="false" OnRowDataBound="OnRowDataBound"
                                            class="table table-hover">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label3" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Addition">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemName" runat="server" Text='<%# Eval("ItemName") %>'></asp:Label></a>
                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTransferredQty" runat="server" Text='<%# Eval("ItemQuantity") %>'></asp:Label></a>
                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Booklet Size">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPackSize" runat="server" Text='<%# Eval("CompundValue") %>'></asp:Label></a>
                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total (Pieces)">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total") %>'></asp:Label></a>
                                       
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
                                Text="Approved" Style="display: none; width: 200px;"></asp:Button>&nbsp;&nbsp;
                       
                            <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                                Text="Return" Style="display: none; width: 200px;"></asp:Button>&nbsp;&nbsp;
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


