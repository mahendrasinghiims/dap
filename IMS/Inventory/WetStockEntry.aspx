<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="WetStockEntry.aspx.cs" Inherits="IMS.Inventory.WetStockEntry" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="col-md-12">
                                <div class="col-md-8">
                                    <h3 class="box-title">Wet Stock Management Record Sheet - Daily & Monthly</h3>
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
                                <div class="col-md-4" style="pointer-events: none">
                                    <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                    <div class="input-group date">
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static"></asp:TextBox>

                                        <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    A= A loss/gain in excess of 200 litres in any fuel system?
                                </div>
                                <div class="col-md-4">
                                    B=5 consecutive days of losses over 200 L./day in any fuel system?
                                </div>
                                <div class="col-md-4">
                                    C=Any accumulation of water in any underground tank?
                                </div>
                            </div>
                            <div class="col-md-12">
                                <asp:GridView ID="gvWetStock" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvWetStock_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Entry Date">
                                            <HeaderTemplate>
                                                Entry Date<br /><br />
                                                <asp:TextBox ID="txtEntryDate" runat="server" class="form-control" ClientIDMode="Static"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblEntry" runat="server" Text='<%# Eval("TEntryDate") %>' Width="100px" autocomplete="off"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Regular Gasoline">
                                            <HeaderTemplate>
                                                Regular Gasoline
                                                <asp:TextBox ID="txtRegularGasoline" runat="server" class="form-control"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblRegularGasoline" runat="server" Text='<%# Eval("RegularGasoline") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Diesel">
                                            <HeaderTemplate>
                                                Diesel<br /><br />
                                                <asp:TextBox ID="txtDiesel" runat="server" class="form-control"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiesel" runat="server" Text='<%# Eval("Diesel") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="V Power Diesel">
                                            <HeaderTemplate>
                                                V Power Diesel<br />
                                                <asp:TextBox ID="txtVPowerDiesel" runat="server" class="form-control"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblVPowerDiesel" runat="server" Text='<%# Eval("VPowerDiesel") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="V Power Gasoline">
                                             <HeaderTemplate>
                                                 V Power Gasoline
                                                <asp:TextBox ID="txtVPowerGasoline" runat="server" class="form-control"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblVPowerGasoline" runat="server" Text='<%# Eval("VPowerGasoline") %>'></asp:Label>
                                            </ItemTemplate>                                           
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Mid Grade Gasoline">
                                            <HeaderTemplate>
                                                Mid Grade Gasoline
                                                <asp:TextBox ID="txtMidGradeGasoline" runat="server" class="form-control"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblMidGradeGasoline" runat="server" Text='<%# Eval("MidGradeGasoline") %>'></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="LossGain" HeaderText="A" />
                                        <asp:TemplateField HeaderText="B">                                            
                                             <HeaderTemplate>
                                                 B<br /><br />
                                                <asp:TextBox ID="txtConsecutive" runat="server" class="form-control" MaxLength="1" Width="35px"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblConsecutive" runat="server" Text='<%# Eval("Consecutive") %>'></asp:Label>
                                            </ItemTemplate>                                           
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="C">
                                             <HeaderTemplate>
                                                 C<br /><br />
                                                <asp:TextBox ID="txtAccumulation" runat="server" class="form-control" MaxLength="1" Width="35px"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblAccumulation" runat="server" Text='<%# Eval("Accumulation") %>'></asp:Label>
                                            </ItemTemplate>                                           
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <HeaderTemplate>
                                                Remark<br /><br />
                                                <asp:TextBox ID="txtRemark" runat="server" class="form-control"></asp:TextBox>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemark" runat="server" Text='<%# Eval("Remark") %>' Width="200px"></asp:Label>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <HeaderTemplate>
                                                <br /><br />
                                                <asp:Button ID="btnAdd" runat="server" Text="ADD" class="btn btn-warning"
                                                    OnClick="btnAdd_Click" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Button ID="btnTDel" runat="server" Text="X" class="btn-danger" CommandName="TSSaleDelete" CommandArgument='<%#Eval("WetStockId") %>' OnClientClick="return confirm('Are You Sure want to delete record?')" />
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
    <!-- jQuery 2.2.3 -->
    <script src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <script>
        $(function () {
            //Date picker
            $('#txtEntryDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>
