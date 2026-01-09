<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="OtherCreditInvoice.aspx.cs" Inherits="IMS.EOD.OtherCreditInvoice" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <asp:UpdatePanel ID="pnl" runat="server">
        <ContentTemplate>
            <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
                <section class="content-header">
                    <h1>
                        <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
                        <%--<small>Preview</small>--%>
                    </h1>
                    <ol class="breadcrumb">
                        <ol class="breadcrumb">
                            <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
                            <%--<li><a href="#">Forms</a></li>--%>
                            <li class="active">Invoice</li>
                        </ol>
                </section>
                <section class="content">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="box box-primary">
                                <div class="box-header with-border">
                                    <h3 class="box-title">Invoice</h3>
                                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 70px; width: 100%; overflow: auto;">
                                        <asp:DataList ID="dlImg" runat="server" RepeatColumns="8" CellSpacing="2" RepeatLayout="Table" Width="100%">
                                            <ItemTemplate>
                                                <table class="table" style="width: 100%">
                                                    <tr>
                                                        <td style="width: 100%">
                                                            <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                                <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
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
                                    <div class="col-md-6">
                                        <div class="input-group">
                                            <span class="input-group-addon">&nbsp;Receipt No</span>
                                            <asp:TextBox ID="txtReceiptNo" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="input-group date">
                                            <span class="input-group-addon">Receipt Date</span>
                                            <asp:TextBox ID="txtReceiptDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"
                                                ClientIDMode="Static" AutoPostBack="True"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="input-group">
                                            <span class="input-group-addon">&nbsp;&nbsp;Invoice No</span>
                                            <asp:TextBox ID="txtInvNo" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="input-group date">
                                            <span class="input-group-addon">&nbsp;Invoice Date</span>
                                            <asp:TextBox ID="txtInvDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"></asp:TextBox>
                                            <asp:CalendarExtender ID="ceReceiptDate" runat="server" TargetControlID="txtInvDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="input-group">
                                            <span class="input-group-addon">Delivery Document No</span>
                                            <asp:TextBox ID="txtDlvDocNo" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="input-group date">
                                            <span class="input-group-addon">Delivery Date</span>
                                            <asp:TextBox ID="txtDlvDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right">
                                            </asp:TextBox>
                                            <asp:CalendarExtender ID="cetxtDlvDate" runat="server" TargetControlID="txtDlvDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="input-group">
                                            <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Vendor</span>
                                            <asp:DropDownList ID="ddlVendor" runat="server" AutoPostBack="True" class="form-control"
                                                OnSelectedIndexChanged="ddlVendor_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="input-group">
                                            <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Invoices</span>
                                            <asp:DropDownList ID="ddlInvoices" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlInvoices_SelectedIndexChanged"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RFddlInvoices" runat="server" ErrorMessage="select invoice" Display="Dynamic" ForeColor="Red" ControlToValidate="ddlInvoices" InitialValue="<-Select->"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-12">
                                        <div class="input-group">
                                            <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Address</span>
                                            <asp:TextBox ID="txtAddress" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Invoice Amount</span>
                                            <asp:TextBox ID="txtInvAmt" runat="server" class="form-control"
                                                Style="text-align: right;" AutoPostBack="true"
                                                OnTextChanged="txtInvAmt_TextChanged" Enabled="false"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteInvAmt" runat="server" TargetControlID="txtInvAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Invioce GST Amount</span>
                                            <asp:TextBox ID="txtInvGSTAmt" runat="server" class="form-control"
                                                Style="text-align: right;" AutoPostBack="true"
                                                OnTextChanged="txtInvGSTAmt_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteGstAmt" runat="server" TargetControlID="txtInvGSTAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Total Invoice Amount</span>
                                            <asp:TextBox ID="txtTotalInvAmount" runat="server" AutoPostBack="true"
                                                OnTextChanged="txtTotalInvAmount_TextChanged" class="form-control" Style="text-align: right;"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteToTInvAmt" runat="server" TargetControlID="txtTotalInvAmount" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />                                    
                                    <div class="col-md-6">
                                        <div class="input-group">
                                            <span class="input-group-addon">&nbsp;&nbsp;Checked By</span>
                                            <asp:DropDownList ID="ddlCheckedBy" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="input-group date">
                                            <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Verified By</span>
                                            <asp:DropDownList ID="ddlVerifiedBy" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>

                                        </div>
                                    </div>                                   
                                    
                                    <div class="box-footer">
                                        <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                            Text="Save" OnClick="btnSubmit_Click" Style="display: none;"></asp:Button>
                                        <asp:Button ID="btnUpdate" runat="server" class="btn btn-info"
                                            Text="Update" OnClick="btnSubmit_Click" Style="display: none;" CausesValidation="false"></asp:Button>
                                        
                       
                       

                                       <asp:Button ID="btnDelete" runat="server" class="btn btn-danger"
                                           Text="Delete" Style="display: none;" OnClick="btnDelete_Click" CausesValidation="false"></asp:Button>&nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                                    </div>
                                    <div class="box-body">
                                        <div class="col-md-12">
                                            <asp:GridView ID="gvInvoice" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                                CssClass="table table-bordered" OnRowCommand="gvInvoice_RowCommand">
                                                <Columns>

                                                    <asp:TemplateField HeaderText="#">
                                                        <ItemTemplate>
                                                            <asp:LinkButton CssClass="UnderLink" ID="LinkButton1" Font-Bold="true" Font-Underline="true"
                                                                Text="Select" runat="server" CommandName="Select" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblTot" runat="server" Text="Total" Style="font-weight: bold;"></asp:Label>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Invoice No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInvNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>
                                                            <asp:HiddenField ID="hfIvoiceId" runat="server" Value='<%# Eval("InvoiceId") %>'></asp:HiddenField>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Invoice Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInvDate" runat="server" Text='<%# Eval("StrInvoiceDate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Vendor">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblVendor" runat="server" Text='<%# Eval("Vendor") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Invoice Amount">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInvAmt" runat="server" Text='<%# Eval("InvoiceAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblInvAmtF" runat="server" Style="font-weight: bold;"></asp:Label>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Invoice GST Amount">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInvGSTAmt" runat="server" Text='<%# Eval("InvoiceGstAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblInvGSTAmtF" runat="server" Style="font-weight: bold;"></asp:Label>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Total Invoice Amount">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotalInvAmt" runat="server" Text='<%# Eval("InvoiceTotalAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblTotalInvAmtF" runat="server" Style="font-weight: bold;"></asp:Label>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <%-- </div>--%>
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
                    $('#txtReceiptDate').datepicker({
                        autoclose: true,
                        format: 'd-M-yyyy'
                    });
                    $('#txtPODate').datepicker({
                        autoclose: true,
                        format: 'd-M-yyyy'
                    });
                    //$('#txtInvDate').datepicker({
                    //    autoclose: true,
                    //    format: 'd-M-yyyy'
                    //});
                    //$('#txtDlvDate').datepicker({
                    //    autoclose: true,
                    //    format: 'd-M-yyyy'
                    //});
                    $('#txtClaimDate').datepicker({
                        autoclose: true,
                        format: 'd-M-yyyy'
                    });

                });
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
