<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditClaimSettle.aspx.cs" Inherits="IMS.Audit.AuditClaimSettle" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="DEOAudit.aspx">Invoice Shortage Settlement</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active"></li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Invoice Shortage Settlement</h3>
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
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b8" runat="server" style="color: red; font-size: 14px">*</b> Invoice No</span>
                                        <asp:TextBox ID="txtinvoiveNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b9" runat="server" style="color: red; font-size: 14px">*</b>Item</span>
                                        <asp:TextBox ID="txtItemName" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b4" runat="server" style="color: red; font-size: 14px">*</b> Claim No</span>
                                        <asp:TextBox ID="txtClaimNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b5" runat="server" style="color: red; font-size: 14px">*</b>Claim Date.</span>
                                        <asp:TextBox ID="txtClaimDate" runat="server" class="form-control pull-right" ClientIDMode="Static" autocomplete="off" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b6" runat="server" style="color: red; font-size: 14px">*</b>Shortage Amount</span>
                                        <asp:TextBox ID="txtShortageAmount" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b7" runat="server" style="color: red; font-size: 14px">*</b>Paid Claim Amount</span>
                                        <asp:TextBox ID="txtPaidClaimAmt" runat="server" CssClass="form-control"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftetxtPaidClaimAmt" runat="server" TargetControlID="txtPaidClaimAmt" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="boldItem" runat="server" style="color: red; font-size: 14px">*</b> Claim Invoice No</span>
                                        <asp:TextBox ID="txtClaimInvoiceNo" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b1" runat="server" style="color: red; font-size: 14px">*</b>Claim Invoice date</span>
                                        <asp:TextBox ID="txtClaimInvoiceDate" runat="server" CssClass="form-control" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b2" runat="server" style="color: red; font-size: 14px">*</b>Status</span>
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">Open</asp:ListItem>
                                            <asp:ListItem Value="2">Close</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b3" runat="server" style="color: red; font-size: 14px">*</b>Invoice</span>
                                        <asp:DropDownList ID="ddlInvoice" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlInvoice_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="box box-primary">
                                        <div class="box-header with-border">
                                            <h3 class="box-title">Invoice Shortage Claimed Settlement List</h3>
                                        </div>
                                        <div class="box-body">
                                            <div class="col-md-12">
                                                <asp:GridView ID="grdShortageItem" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SNo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Site Name">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Receipt Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblReceiptDate" runat="server" Text='<%# Eval("StrReceiptDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%# Eval("InvoiceDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Shortage Amount" DataField="ShortageAmount" />
                                                        <asp:BoundField HeaderText="Item Name" DataField="Item" />
                                                        <asp:BoundField HeaderText="Recieved Qty" DataField="RecievedQty" />
                                                        <asp:BoundField HeaderText="Claim No" DataField="ClaimNo" />
                                                        <asp:BoundField HeaderText="Claim Date" DataField="ClaimDate" />
                                                        <asp:BoundField HeaderText="Paid Claim Amount" DataField="PaidClaimAmount" />
                                                        <asp:BoundField HeaderText="Claim InvoiceNo" DataField="ClaimInvoiceNo" />
                                                        <asp:BoundField HeaderText="Claim InvoiceDate" DataField="ClaimInvoiceDate" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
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
                                    <asp:Label ID="lblApp2" runat="server" Text="Management"></asp:Label> <br />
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
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                    Text="Re Submit" OnClick="btnSubmit_Click"></asp:Button>
                                <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                    Text="Approved" OnClick="btnApproved_Click" Visible="false"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" OnClick="btnReturn_Click" Visible="false"></asp:Button>&nbsp;&nbsp;
                          <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                              Text="Forward To Management" OnClick="btnForwardToManagement_Click" Visible="false"></asp:Button>
                                <asp:HiddenField ID="PK_InvoiceId" runat="server" />
                                <asp:HiddenField ID="pk_InvoiceDetailID" runat="server" />
                            </div>


                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <!-- jQuery 2.2.3 -->
    <script src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
            $('#txtClaimInvoiceDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>
