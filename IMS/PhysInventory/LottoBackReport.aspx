<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="LottoBackReport.aspx.cs" Inherits="IMS.PhysInventory.LottoBackReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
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
                <li class="active">Lotto Backend Physical Inventory Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Lotto Back Varience Report</h3>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site</span>
                                        <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <asp:Label ID="lblDocNo" runat="server" Text="From Date"></asp:Label>
                                    <asp:TextBox ID="txtFromDate" runat="server" class="form-control pull-right"
                                        AutoCompleteType="Disabled" autocomplete="off" ClientIDMode="Static"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <asp:Label ID="lblDate" runat="server" Text="To Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right"
                                                AutoCompleteType="Disabled" autocomplete="off" ClientIDMode="Static"></asp:TextBox>

                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <br />
                                    <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary btnStyle"
                                        Text="Search" OnClick="btnSubmit_Click"></asp:Button>
                                </div>
                            </div>
                            <br />
                            <hr />
                            <div class="clearfix">&nbsp; </div>
                            <asp:GridView ID="gvFuel" runat="server" AutoGenerateColumns="false" class="table table-bordered" ShowFooter="true">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDate" runat="server" Text='<%# Eval("StrSaleDocVoucherDate") %>'></asp:Label>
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
                                            <asp:TextBox ID="lblFLastDayInventory" runat="server" CssClass="lblLastDayInventory" Text="0.00" Style="text-align: right;" Width="100px" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Activated Lottery Quantity">
                                        <ItemTemplate>
                                            <asp:Label ID="lblActivatedLotteryInventory" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ActivatedLotteryQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFActivatedLotteryInventory" runat="server" CssClass="lblActivatedLotteryInventory" Text="0.00" Style="text-align: right;" Width="100px" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Transferred Quantity">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("TransferredQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFSoldQuantity" runat="server" CssClass="lblSoldQuantity" Text="0.00" Style="text-align: right;" Width="100px" Enabled="false"></asp:TextBox>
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
                                            <asp:TextBox ID="lblFBalanceQuantity" runat="server" CssClass="lblBalanceQuantity" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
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
                                            <asp:TextBox ID="lblFTotalDiff" runat="server" CssClass="lblFDifferenceQuantity" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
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
                    </div>
                </div>

            </div>
        </section>
    </div>
    <script type="text/javascript">
        $(function () {
            $('#txtFromDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        })
    </script>
</asp:Content>
