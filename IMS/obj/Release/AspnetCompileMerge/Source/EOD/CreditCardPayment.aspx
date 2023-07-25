<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CreditCardPayment.aspx.cs" Inherits="IMS.EOD.CreditCardPayment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Credit Card Payment Through Bank</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Voucher No</b></i></span>
                                    <asp:TextBox ID="txtVNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group date">
                                    <span class="input-group-addon">Voucher Date</span>
                                    <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Bank</i></span>
                                    <asp:DropDownList ID="ddlBank" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlBank_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-12">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Credit Card</i></span>
                                    <asp:DropDownList ID="ddlVendor" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlVendor_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Cheque No</i></span>
                                    <asp:TextBox ID="txtCheque" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon">Cheque Date</span>
                                    <asp:TextBox ID="txtToDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                </div>
                            </div>
                                <div class="col-md-12">
                                <asp:DataList ID="dlforms" runat="server" RepeatColumns="4">
                                    <ItemTemplate>
                                        <table style="border-color:#63AA30;" border="1">
                                            <tr>
                                                <td width="100px" style="border:0px;padding-left:5px;">
                                                    <asp:CheckBox ID="chkRow" runat="server" Font-Bold="true" Text='<%#Eval("InvoiceNo")%>' AutoPostBack="true" OnCheckedChanged="chkRow_CheckedChanged"/>
                                                </td>
                                                <td width="120px" style="border:0px">
                                                    <asp:Label ID="lblCDate" runat="server" Text='<%#Eval("InvoiceDate")%>'></asp:Label>
                                                </td>
                                                <td width="80px" style="border:0px">
                                                    <asp:Label ID="lblCAmount" runat="server" Text='<%#Eval("InvoiceTotalAmount")%>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:DataList>
                            </div>
                                </div>
                                <div class="col-md-12">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Amount</i></span>
                                    <asp:TextBox ID="txtAmount" runat="server" class="form-control" Text="0.00" style="text-align:right;padding-right:10px;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-8">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Particular</i></span>
                                    <asp:TextBox ID="txtParticular" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>                            
                        </div>                        
                        <div class="col-md-12" style="padding-top:4px;">
                            <div class="col-md-12">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Upload File</i></span>
                                    <asp:FileUpload ID="flUploadImage" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;"></asp:FileUpload>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12">
                                <asp:HiddenField ID="hfSNo2" runat="server"></asp:HiddenField>
                            <asp:Button ID="btnCreate" runat="server" Text="Create Payment" OnClick="btnCreate_Click" CssClass="btn btn-primary"  />
                                <asp:Button ID="btnUpdate" runat="server" Text="Update Card" OnClick="btnUpdate_Click" CssClass="btn btn-success" style="display:none;"/>
                                <asp:Button ID="btnDelete" runat="server" Text="Delete Card" OnClick="btnDelete_Click" CssClass="btn btn-danger" style="display:none;" OnClientClick="return confirm('Are You Sure Want To Delete The Record...!');"/>
                        </div>
                        <br />
                        <br />
                    </div>
                    <div class="box-body">
                        <div class="col-md-12">
                            <asp:GridView ID="gvVendor" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered"
                                 ShowFooter="true" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gvVendor_SelectedIndexChanged">
                                <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Voucher No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVNo" runat="server" Text='<%# Eval("VoucherNo") %>'></asp:Label>
                                            <asp:HiddenField ID="hfSNo" runat="server" Value='<%# Eval("SNo") %>' />
                                            <asp:HiddenField ID="hfSite" runat="server" Value='<%# Eval("SiteId") %>' />
                                            <%--<asp:HiddenField ID="hfVendor" runat="server" Value='<%# Eval("Vendor") %>' />--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Voucher Date" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVDate" runat="server" Text='<%# Eval("VoucherDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Bank" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVBank" runat="server" Text='<%# Eval("Bank") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Credit Card" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVCard" runat="server" Text='<%# Eval("CrCard") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cheque No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblChequeNo" runat="server" Text='<%# Eval("ChequeNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cheque Date" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblChequeDate" runat="server" Text='<%# Eval("ChequeDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblChequeAmt" runat="server" Text='<%# Eval("Amount") %>' Style="text-align: right;"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Particular" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVParti" runat="server" Text='<%# Eval("Particular") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   <%-- <asp:TemplateField HeaderText="Invoice" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVInv" runat="server" Text='<%# Eval("InvNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Uploaded File" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <a id="fulink" href='../../FileUpload/<%# Eval("EXPLink") %>' target="_blank">
                                            <asp:Label ID="lblFileName" runat="server" Text="View File"></asp:Label></a>
                                            <asp:HiddenField ID="hfLink" runat="server" Value='<%# Eval("EXPLink") %>'/>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>


                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>
