<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditWetStockEntry.aspx.cs" Inherits="IMS.Audit.AuditWetStockEntry" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="SSRVAudit.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="SSRVAudit.aspx"><i class="fa fa-home"></i>Home</a></li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Wet Stock Management Record Sheet - Daily & Monthly</h3>
                        </div>
                        <div class="box-body">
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
                                            <ItemTemplate>
                                                <asp:Label ID="lblEntry" runat="server" Text='<%# Eval("EntryDate") %>' Width="100px" autocomplete="off"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtEntryDate" runat="server" class="form-control" ClientIDMode="Static"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Diesel">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiesel" runat="server" Text='<%# Eval("Diesel") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtDiesel" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Regular Gasoline">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRegularGasoline" runat="server" Text='<%# Eval("RegularGasoline") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtRegularGasoline" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="V Power Diesel">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVPowerDiesel" runat="server" Text='<%# Eval("VPowerDiesel") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtVPowerDiesel" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="V Power Gasoline">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVPowerGasoline" runat="server" Text='<%# Eval("VPowerGasoline") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtVPowerGasoline" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Mid Grade Gasoline">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMidGradeGasoline" runat="server" Text='<%# Eval("MidGradeGasoline") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtMidGradeGasoline" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="LossGain" HeaderText="A" />
                                        <%-- <asp:TemplateField HeaderText="A loss/gain in excess of 500 litres in any fuel system?">                                            
                                            <ItemTemplate>
                                                <asp:Label ID="lblLossGain" runat="server" Text='<%# Eval("LossGain") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>                                                
                                            </FooterTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="B">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConsecutive" runat="server" Text='<%# Eval("Consecutive") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtConsecutive" runat="server" class="form-control" MaxLength="1" Width="35px"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="C">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAccumulation" runat="server" Text='<%# Eval("Accumulation") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtAccumulation" runat="server" class="form-control" MaxLength="1" Width="35px"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemark" runat="server" Text='<%# Eval("Remark") %>' Width="200px"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtRemark" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnTDel" runat="server" Text="X" class="btn-danger" CommandName="TSSaleDelete" CommandArgument='<%#Eval("WetStockId") %>' OnClientClick="return confirm('Are You Sure want to delete record?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnAdd" runat="server" Text="ADD" class="btn btn-warning"
                                                    OnClick="btnAdd_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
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
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp1" runat="server" Text="Audit"></asp:Label><br />
                                            <asp:TextBox ID="txtApp1" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp2" runat="server" Text="Management"></asp:Label>
                                            <asp:TextBox ID="txtApp2" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="box-header with-border" style="color: #00C0EF">
                                        <h3 class="box-title">Conversation On Wet Stock Entry</h3>
                                    </div>
                                    <div style="height: 150px; width: 100%; overflow: scroll;">
                                        <asp:GridView ID="gvConversation" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                            class="table table-bordered" ShowHeader="true">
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
                            <asp:Button ID="btnResubmit" runat="server" class="btn btn-primary"
                                Text="Re Submit" Visible="false" OnClick="btnResubmit_Click"></asp:Button>&nbsp;&nbsp;
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                Text="Approved" OnClick="btnApproved_Click" Visible="false"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" OnClick="btnReturn_Click" Visible="false"></asp:Button>&nbsp;
                            &nbsp;
                    <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                        Text="Forward To Management" Visible="false" OnClick="btnForwardToManagement_Click"></asp:Button>


                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <!-- jQuery 2.2.3 -->
    <script type="text/javascript" src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtEntryDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>
