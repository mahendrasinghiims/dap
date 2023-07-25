<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master"
    CodeBehind="LotteryActivation.aspx.cs" Inherits="IMS.EOD.LotteryActivation" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Lotto Activation</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Lotto Activation</h3>
                        </div>
                        <div class="box-header with-border">                            
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                    <ItemTemplate>
                                        <table class="table">
                                            <tr>
                                                <td colspan="2">
                                                    <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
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

                                <div class="col-md-4">
                                    <div class="input-group">

                                        <div class="input-group date">
                                            <span class="input-group-addon">Date <i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                            </div>

                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <asp:Button ID="btnActivate" runat="server" CssClass="btn btn-primary" Text="Activate" OnClick="btnActivate_Click"></asp:Button>
                                </div>
                                &nbsp;&nbsp;
                                <div class="col-md-4">
                                    <asp:Button ID="btnReturn" runat="server" CssClass="btn btn-primary" Text="Return" OnClick="btnReturn_Click"></asp:Button>
                                </div>
                       
                                <asp:Label ID="lblMsg" runat="server" Style="color: green; font-weight: bold;"></asp:Label>
                            </div>
                            <div class="clearfix">&nbsp; </div>
                            <div class="col-md-12">
                                <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemId" runat="server" Text='<%# Eval("Pk_ItemId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item Name" ItemStyle-Width="380">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemName" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="UOM" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <%--<asp:DropDownList ID="ddlUOM" runat="server" AutoPostBack="true" OnSelectedIndexChanged="SelectedIndexChanged" CssClass="select2 form-control custom-select"></asp:DropDownList>--%>
                                                <asp:Label ID="lblUOMName" Text='<%# Eval("UOMName") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM Conversion" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="txtInventoryUOM" Text='<%# Eval("UOMValue") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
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
                                        <asp:TemplateField HeaderText="Today (Activated Qty)" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTodayActivated" runat="server" Text='<%# Eval("CurrentQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stock In Hand(non activated)" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStockInHand" runat="server" Text='<%# Eval("ItemQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Purchased Quantity" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchasedQty" runat="server" Text='<%# Eval("PurchasedQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Return Quantity(non activated)" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblReturnQuantity" runat="server" class="form-control" Text='<%# Eval("ReturnQuantity") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Converted Stock In Hand(non activated)" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConvertedStockInHand" runat="server" Text='<%# Eval("StrStockInHand") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Quantity( to be activated in booklet)" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblActivatedQuantity" runat="server" class="form-control" Text='<%# Eval("ActivatedTicketQuantity") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>

    </div>
    <script type="text/javascript">
        $(function () {
            $(".select2").select2();
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>