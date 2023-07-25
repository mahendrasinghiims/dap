<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditReturnInventoryList.aspx.cs" Inherits="IMS.Audit.AuditReturnInventoryList" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="DEOAudit.aspx">Return Inventory List</a>
            </h1>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title"></h3>
                        </div>
                        <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                            <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                <ItemTemplate>
                                    <table class="table">
                                        <tr>
                                            <td colspan="2">
                                                <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                    <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </asp:DataList>
                        </asp:Panel>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <asp:GridView ID="gvReturnInventory" Width="100%" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3">
                                    <EmptyDataTemplate>
                                        <div class="text-center">No record found</div>
                                    </EmptyDataTemplate>
                                    <Columns>
                                        <asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMiscSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Store" DataField="StockPointName" />
                                        <asp:BoundField HeaderText="SiteName" DataField="SiteName" />
                                        <asp:BoundField HeaderText="Item Name" DataField="ItemDescript" />
                                        <asp:BoundField HeaderText="Return Quantity" DataField="ReturnQuantity" />
                                        <asp:TemplateField HeaderText="Settle Quantity">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtReturnSettleQty" runat="server" Width="80px" Text="0"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fttxtReturnSettleQty" runat="server" TargetControlID="txtReturnSettleQty" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Settele Qty" DataField="SetteleQty" />
                                        <asp:BoundField HeaderText="PhysicalInventoryDocDate" DataField="PhysicalInventoryDocDate" />
                                        <asp:BoundField HeaderText="PhysicalInventoryDetailID" DataField="PhysicalInventoryDetailID" />
                                        <asp:TemplateField HeaderText="ItemId" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItem" runat="server" Text='<%# Eval("Pk_ItemId") %>'></asp:Label>
                                                <asp:Label ID="lblComvalue" runat="server" Text='<%# Eval("UOMCompoundValue") %>'></asp:Label>
                                                <asp:Label ID="lblCategory" runat="server" Text='<%# Eval("Category") %>'></asp:Label>
                                                <asp:Label ID="lblStockPointID" runat="server" Text='<%# Eval("StockPointID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>
                            <div class="col-md-12">
                                <h4 class="box-title">Return Inventory Summary</h4>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Invoice No</span>
                                        <asp:TextBox ID="txtInvNo" runat="server" class="form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfInvoiceNo" runat="server" ControlToValidate="txtInvNo" ErrorMessage="required field !" Display="Dynamic" ForeColor="Red" ValidationGroup="save"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">&nbsp;Invoice Date</span>
                                        <asp:TextBox ID="txtInvDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rftxtInvDate" runat="server" ControlToValidate="txtInvDate" ErrorMessage="required field !" Display="Dynamic" ForeColor="Red" ValidationGroup="save"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Invoice Amount</span>
                                        <asp:TextBox ID="txtInvAmt" runat="server" class="form-control"
                                            Style="text-align: right;" AutoPostBack="true"
                                            OnTextChanged="txtInvAmt_TextChanged">
                                        </asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteInvAmt" runat="server" TargetControlID="txtInvAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789." ></asp:FilteredTextBoxExtender>
                                        <asp:RequiredFieldValidator ID="rftxtInvAmt" runat="server" ControlToValidate="txtInvAmt" ErrorMessage="required field !" Display="Dynamic" ForeColor="Red" ValidationGroup="save"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row"></div>
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Invioce GST Amount</span>
                                        <asp:TextBox ID="txtInvGSTAmt" runat="server" class="form-control"
                                            Style="text-align: right;" AutoPostBack="true"
                                            OnTextChanged="txtInvGSTAmt_TextChanged">
                                        </asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteGstAmt" runat="server" TargetControlID="txtInvGSTAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789." ></asp:FilteredTextBoxExtender>
                                        <asp:RequiredFieldValidator ID="rftxtInvGSTAmt" runat="server" ControlToValidate="txtInvGSTAmt" ErrorMessage="required field !" Display="Dynamic" ForeColor="Red" ValidationGroup="save"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Invioce Total Amount</span>
                                        <asp:TextBox ID="txtTotalInvAmount" runat="server" class="form-control"
                                            Style="text-align: right;" Enabled="false">
                                        </asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="filtxtTotalAmount" runat="server" TargetControlID="txtTotalInvAmount" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        <asp:RequiredFieldValidator ID="rftxtTotalInvAmount" runat="server" ControlToValidate="txtTotalInvAmount" ErrorMessage="required field !" Display="Dynamic" ForeColor="Red" ValidationGroup="save"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row"></div>
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <%--  <asp:FileUpload ID="fuInv" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />--%>
                                        <span class="input-group-addon"><b id="b3" runat="server" style="color: red; font-size: 14px">*</b>Invoice</span>
                                        <asp:DropDownList ID="ddlInvoiceList" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlInvoiceList_SelectedIndexChanged"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfddlInvoiceList" runat="server" ControlToValidate="ddlInvoiceList" ErrorMessage="required field !" Display="Dynamic" ForeColor="Red" InitialValue="0" ValidationGroup="save"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div id="dvApp" runat="server">
                                <div>
                                    <asp:Label ID="lblInit" runat="server" Text="DEO"></asp:Label><br />
                                    <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                </div>
                                <div>
                                    <asp:Label ID="lblApp1" runat="server" Text="Audit"></asp:Label><br />
                                    <asp:TextBox ID="txtApp1" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>

                                </div>
                                <div>
                                    <asp:Label ID="lblApp2" runat="server" Text="Management"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtApp2" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-6">
                                <div class="box-header with-border" style="color: #00C0EF">
                                    <h3 class="box-title">Conversation On Invoice Shortage Settlement</h3>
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

                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <asp:Button ID="btnInvAttach" runat="server" Text="Re Submit" class="btn btn-info" OnClick="btnInvAttach_Click" ValidationGroup="save" />
                                <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                    Text="Approved" OnClick="btnApproved_Click" Visible="false"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" OnClick="btnReturn_Click" Visible="false"></asp:Button>&nbsp;&nbsp;
                          <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                              Text="Forward To Management" OnClick="btnForwardToManagement_Click" Visible="false"></asp:Button>
                            </div>

                        </div>
                    </div>

                </div>
            </div>
        </section>
    </div>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtInvDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>
