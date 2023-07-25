<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="BankDrops.aspx.cs" Inherits="IMS.EOD.BankDrops" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <asp:UpdatePanel ID="pnl" runat="server">
        <ContentTemplate>
            <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
                <section class="content-header">
                    <h1>
                        <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
                        <%--<small>Preview</small>--%>
                    </h1>
                    <ol class="breadcrumb">
                        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                        <%--<li><a href="#">Forms</a></li>--%>
                        <li class="active">Bank Drops</li>
                    </ol>

                </section>
                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box box-primary">
                                <div class="box-header with-border">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <h3 class="box-title">Bank Drops</h3>
                                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;">
                                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                                    <ItemTemplate>
                                                        <table class="table">
                                                            <tr>
                                                                <td colspan="2">
                                                                    <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                                        <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>--%>
                                                                        <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                                    </a>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </asp:Panel>
                                        </div>

                                        <div style="float: right; margin-right: 1%" class="col-md-3">
                                            <asp:TextBox ID="txtTotAvailDepositeBank" runat="server" class="form-control pull-right" AutoPostBack="true" OnTextChanged="txtTotAvailDepositeBank_TextChanged"
                                                ClientIDMode="Static" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>


                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Bank</i></span>
                                            <asp:DropDownList ID="ddlBank" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i>Date</i></span>
                                            <asp:TextBox ID="txtDocDate" runat="server" class="form-control pull-right"
                                                AutoPostBack="True" OnTextChanged="txtDocDate_TextChanged" ClientIDMode="Static"
                                                ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-5">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Document Id</i></span>
                                            <asp:TextBox ID="txtDocNo" runat="server" class="form-control"
                                                ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-md-12">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Particular</i></span>
                                            <asp:TextBox ID="txtParticular" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-md-12">
                                        <asp:GridView ID="gvCheque" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered"
                                            OnRowCommand="gvCheque_RowCommand" ShowFooter="true">
                                            <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Bank Name" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblChequeBankName" runat="server" Text='<%# Eval("BankName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtChequeBankName" runat="server" class="form-control"></asp:TextBox>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Invoice No" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInvoiceNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:DropDownList ID="ddlInvoiceNo" runat="server" class="form-control"
                                                            AutoPostBack="True">
                                                        </asp:DropDownList>
                                                    </FooterTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cheque No" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblChequeNo" runat="server" Text='<%# Eval("ChequeNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtChequeNo" runat="server" class="form-control" MaxLength="6"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftechkNo" runat="server" TargetControlID="txtChequeNo" FilterType="Numbers"></asp:FilteredTextBoxExtender>
                                                    </FooterTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Date" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblChequeDate" runat="server" Text='<%# Eval("StrChequeDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <div class="input-group date">
                                                            <asp:TextBox ID="txtChequeDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                                        </div>
                                                    </FooterTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblChequeAmt" runat="server" Text='<%# Eval("ChequeAmount") %>' Style="text-align: right;"></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtChequeAmt" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtChequeAmt" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                    </FooterTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnChequeDel" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" CommandName="DeleteRow" />
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Button ID="btnBankAdd" runat="server" Text="Add" OnClick="btnBankAdd_Click"></asp:Button>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-md-12"><span>Cash :</span></div>
                                    <div class="col-md-12">
                                        <asp:GridView ID="gvCash" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered"
                                            OnRowCommand="gvCash_RowCommand" ShowFooter="true">
                                            <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="CAD" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCAD" runat="server" Text='<%# Eval("CashCAD") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtCAD" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtCAD" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="USD" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUSD" runat="server" Text='<%# Eval("CashUSD") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtUSD" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtUSD" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Amount" Visible="false" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCashAmt" runat="server" Text='<%# Eval("CashAmount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtCashAmt" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="fte4" runat="server" TargetControlID="txtCashAmt" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnCashDel" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are you sure? You want to delete this record?')" CommandName="DeleteCash" />
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Button ID="btnCashAdd" runat="server" Text="Add" OnClick="btnCashAdd_Click"></asp:Button>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <%-- <div class="col-md-12"><span>Master Card :</span></div>
                    <div class="col-md-12">
                    <asp:GridView ID="gvMasterCard" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" ShowFooter="true">
                    <HeaderStyle BackColor="#DEB886" />
                    <Columns>
                    <asp:TemplateField HeaderText="Particular">
                    <ItemTemplate>
                    <asp:Label ID="lblParticular" runat="server" Text='<%# Eval("Particular") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:TextBox ID="txtParticular" runat="server" class="form-control"></asp:TextBox>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Amount">
                    <ItemTemplate>
                    <asp:Label ID="lblMCAmt" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:TextBox ID="txtMCAmt" runat="server" class="form-control"></asp:TextBox>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                    <asp:Label ID="lblMCTotal" runat="server" ></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:Button ID="btnMCAdd" runat="server" Text="Add"></asp:Button>
                    </FooterTemplate>
                    </asp:TemplateField>
                    </Columns>
                    </asp:GridView>
                    </div>--%>

                                    <%--<div class="col-md-12">
                    <div class="col-md-6">
                    <div class="input-group">
                                    <span class="input-group-addon"><i>Cash Paid to third parties/ employee</i></span>
                                    <asp:TextBox ID="txtCashPaidToEmp" runat="server" class="form-control" 
                                        style="text-align:right;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fte4" runat="server" TargetControlID="txtCashPaidToEmp" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                    </div>
                    <div class="col-md-6">
                    <div class="input-group">
                    <span class="input-group-addon"><i>To third parties/ employee</i></span>
                    <asp:DropDownList ID="ddlThirdPartyEmp" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                    </div>
                    </div>
                    </div>--%>
                                    <div class="col-md-12">
                                        <asp:GridView ID="gvInternalPayment" runat="server" AutoGenerateColumns="false" CssClass="table" GridLines="Both"
                                            ShowHeader="true" HeaderStyle-HorizontalAlign="Center">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="EmployeeName" HeaderText="Emmployee Name" />
                                                <asp:BoundField DataField="CashPaidAmount" HeaderText="Amount" />

                                            </Columns>
                                        </asp:GridView>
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
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    </br></br>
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

                        <%--     <div class="col-md-6">         
             <div class="box-body table-responsive no-padding">
                                    <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                        <Columns>
                                        <asp:TemplateField HeaderText="SNo.">
                                        <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="File Name">
                                        <ItemTemplate>
                                        <a id="fulink" href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                        <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label></a>
                                        <asp:HiddenField ID="hfUpload" runat="server" Value='<%# Eval("SaleLink") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                       <ItemTemplate>
                            <asp:LinkButton ID="lnkRemove" runat="server" OnClientClick = "return confirm('Do you want to delete?')" Text = "Delete" OnClick = "DeleteCustomer" CommandName='<%# Eval("SaleLink")%>'>
                            </asp:LinkButton>
                       </ItemTemplate>
                     </asp:TemplateField>
                                        </Columns>
                                        </asp:GridView>
                                </div>
            </div>--%>
                    </div>
                                    <div class="col-md-12">
                                        <div class="box-footer">
                                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                                Text="Save" OnClick="btnSubmit_Click"></asp:Button>
                                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                                Text="Approved" Style="display: none;" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" Style="display: none;" OnClick="btnReturn_Click"></asp:Button>&nbsp;&nbsp;
                                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </section>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtDocDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtChequeDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
    </script>
</asp:Content>
