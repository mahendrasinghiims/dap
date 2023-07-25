<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditCashPayout.aspx.cs" Inherits="IMS.Audit.AuditCashPayout" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .grid_scroll {
            overflow: auto;
            max-height: 100px;
            border-color: dimgray;
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="SSRVAudit.aspx">Cash Payout</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active"></li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <%--<h3 class="box-title">
                            Cash Payout</h3>--%>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Cash Sale</b></i></span>
                                    <asp:TextBox ID="txtCashReceived" OnTextChanged="txtCashReceived_TextChanged" AutoPostBack="True" runat="server" class="form-control" Style="text-align: right; font-weight: bold;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fte8" runat="server" TargetControlID="txtCashReceived" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Grand Total Cash Paid</b></span>
                                    <asp:TextBox ID="txtTotCPGross" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" ReadOnly="true"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteTotCPGross" runat="server" TargetControlID="txtTotCPGross" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-md-5">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Available Cash To Deposit In Bank</b></i></span>
                                    <asp:TextBox ID="txtTotAvailDepositeBank" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" OnTextChanged="txtTotAvailDepositeBank_TextChanged" ReadOnly="true"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteTotAvailDBank" runat="server" TargetControlID="txtTotAvailDepositeBank" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <br />
                        </div>
                        <div class="box-header with-border">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>To Safe Drop</b></i></span>
                                    <asp:TextBox ID="txtSafeDrop" runat="server" class="form-control" Style="text-align: right; font-weight: bold;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftetxtSafeDrop" runat="server" TargetControlID="txtSafeDrop" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Cash In Hand</b></span>
                                    <asp:TextBox ID="txtCashInHand" OnTextChanged="txtCashInHand_TextChanged" AutoPostBack="True" runat="server" class="form-control" Style="text-align: right; font-weight: bold;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftetxtCashInHand" runat="server" TargetControlID="txtCashInHand" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-md-5">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Difference</b></i></span>
                                    <asp:TextBox ID="txtDifference" runat="server" class="form-control" ReadOnly="true" Style="text-align: right; font-weight: bold;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftetxtDifference" runat="server" TargetControlID="txtDifference" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-8">
                                <div class="input-group">
                                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow:auto;">
                                        <asp:DataList ID="dlImg" runat="server" RepeatColumns="4">
                                            <ItemTemplate>
                                                <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                    <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>--%>
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </asp:Panel>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Actual Bank Deposit</b></i></span>
                                    <asp:TextBox ID="txtActualBankDeposite" AutoPostBack="true" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" ReadOnly="true"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteABD" runat="server" TargetControlID="txtActualBankDeposite" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                        </div>
                        <div class="box-body">

                            <%--<br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br /><br />
                    <div class="col-md-12">
                            <div>
                                <div class="box-header with-border" style="color: #00C0EF">
                                    <h3 class="box-title">
                                        Cash Payout/Invoice File attachment</h3>
                                </div>
                                <asp:GridView ID="gvCashPayout" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true" 
                                    onrowcommand="gvCashPayout_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCPSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCPFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                    <asp:Label ID="lblCPPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuCP" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCPDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtCpDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnCPDel" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick = "return confirm('Are You Sure want to delete File?')" CommandName="DeleteRow"/>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnCPAttach" runat="server" Text="Attach" class="btn btn-info" OnClick="btnCPAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>--%>
                            <div class="col-md-12">
                                <asp:Panel ID="pCSIn" runat="server" class="form-control" Style="min-height: 480px;" GroupingText="Internal Cash Pay Out">
                                    <%--<asp:Panel ID="pCSInScroll" runat="server" class="form-control" Style="height: 490px;width:100%;overflow:scroll;">--%>

                                    <div class="col-md-12">
                                        <div class="col-md-3">
                                            <div class="input-group date">
                                                <span class="input-group-addon"><i>Date</i></span>
                                                <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" AutoPostBack="true"
                                                    class="form-control pull-right" ClientIDMode="Static"
                                                    OnTextChanged="txtDate_TextChanged" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-5">
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Document Id</i></span>
                                                <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="input-group date">
                                                <span class="input-group-addon"><i>Document Date</i></span>
                                                <asp:TextBox ID="txtDocDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                            </div>
                                        </div>


                                    </div>
                                    <hr />
                                    <div class="col-md-12">
                                        <div class="col-md-6">
                                            <div class="col-md-6">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>To third parties/ employee</i></span>
                                                    <asp:DropDownList ID="ddlThirdPartyEmp" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>Cash Paid</i></span>
                                                    <asp:TextBox ID="txtPaidtoEmployee" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="ftePaidtoEmployee" runat="server" TargetControlID="txtPaidtoEmployee" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <asp:Button ID="btnAddEmployee" runat="server" Text="Add" CssClass="btn btn-primary"
                                                    OnClick="btnAddEmployee_Click" Visible="false"></asp:Button>
                                            </div>
                                            <div class="grid_scroll">
                                                <asp:GridView ID="gvInternalPayment" runat="server" AutoGenerateColumns="false" CssClass="table" GridLines="Both" HeaderStyle-Height="1px" ItemStyle-Height="1px"
                                                    ShowHeader="true" HeaderStyle-HorizontalAlign="Center" OnRowCommand="gvInternalPayment_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SNo" HeaderStyle-BackColor="#DEB886" HeaderStyle-ForeColor="Black" HeaderStyle-Height="1px" ItemStyle-Height="1px">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSNo" ForeColor="Black" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" HeaderStyle-ForeColor="Black" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px" />
                                                        <asp:BoundField DataField="CashPaidAmount" HeaderText="Amount" HeaderStyle-ForeColor="Black" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px" />
                                                        <asp:TemplateField HeaderStyle-BackColor="#DEB886">
                                                            <ItemTemplate>
                                                                <asp:Button ID="btnDelete" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' CommandName="DeleteRow" HeaderStyle-Height="1px" ItemStyle-Height="1px"
                                                                    OnClientClick="return confirm('Are you sure! you want to delete this record?')" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>To Management</i></span>
                                                    <asp:DropDownList ID="ddlToManagement" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>Cash Paid</i></span>
                                                    <asp:TextBox ID="txtCashPaidToManagement" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCashPaidToManagement" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <asp:Button ID="btnAddCashToManagement" runat="server" Text="Add" CssClass="btn btn-primary"
                                                    OnClick="btnAddCashToManagement_Click" Visible="false"></asp:Button>
                                            </div>
                                            <div class="grid_scroll">
                                                <asp:GridView ID="grdCashPaidtoManagement" runat="server" AutoGenerateColumns="false" CssClass="table" GridLines="Both"
                                                    ShowHeader="true" HeaderStyle-HorizontalAlign="Center" OnRowCommand="grdCashPaidtoManagement_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SNo" HeaderStyle-ForeColor="Black" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="ManagementEmpName" HeaderStyle-ForeColor="Black" HeaderText="Management Employee Name" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px" />
                                                        <asp:BoundField DataField="ManagementEmpAmount" HeaderStyle-ForeColor="Black" HeaderText="Amount" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px" />
                                                        <asp:TemplateField HeaderStyle-BackColor="#DEB886" HeaderStyle-ForeColor="Black" HeaderStyle-Height="1px" ItemStyle-Height="1px">
                                                            <ItemTemplate>
                                                                <asp:Button ID="btnDelete" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' CommandName="DeleteManagementRow"
                                                                    OnClientClick="return confirm('Are you sure! you want to delete this record?')" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Gift Certificate/US dollar</i></span>
                                                <asp:TextBox ID="txtGiftCerti" runat="server" class="form-control" Style="text-align: right;" AutoPostBack="True"
                                                    OnTextChanged="txtGiftCerti_TextChanged"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte7" runat="server" TargetControlID="txtGiftCerti" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                            <%-- <div class="input-group">
                                                <span class="input-group-addon"><i>Cash Lotto Payout from Till</i></span>
                                                <asp:TextBox ID="txtCashLottoPayoutTill" runat="server" class="form-control"
                                                    Style="text-align: right;" AutoPostBack="True"
                                                    OnTextChanged="txtCashLottoPayoutTill_TextChanged"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtCashLottoPayoutTill" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>--%>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Cash Short/ added to Change</i></span>
                                                <asp:TextBox ID="txtCashShort" runat="server" class="form-control" Style="text-align: right;" AutoPostBack="True"
                                                    OnTextChanged="txtCashShort_TextChanged"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte6" runat="server" TargetControlID="txtCashShort" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div style="border: solid; border-width: 1px">
                                                <span style="font-weight: 900; margin-left: 5px">External Payout</span>
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>Cash Payout from Drawer</i></span>
                                                    <asp:TextBox ID="txtCashPayOutTill" runat="server" class="form-control"
                                                        Style="text-align: right;" AutoPostBack="True" ReadOnly="true"
                                                        OnTextChanged="txtCashPayOutTill_TextChanged"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtCashPayOutTill" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>Cash Lotto Payout from Till</i></span>
                                                    <asp:TextBox ID="txtCashLottoPayoutTill" runat="server" class="form-control"
                                                        Style="text-align: right;" AutoPostBack="True"
                                                        OnTextChanged="txtCashLottoPayoutTill_TextChanged"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCashLottoPayoutTill" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                                <%--<div class="input-group">
                                                    <span class="input-group-addon"><i>Cash Payout from Safe</i></span>
                                                    <asp:TextBox ID="txtPaidFromSafe" runat="server" class="form-control"
                                                        Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                                </div>--%>
                                                <div style="border: solid; border-width: 1px; margin: 2px 2px 2px 2px">
                                                    <div class="input-group">
                                                        <span class="input-group-addon"><i style="font-weight: 900">Cash Paid for Store Purchases (Office)</i></span>
                                                        <asp:TextBox ID="txtCashPaidToSP" runat="server" class="form-control"
                                                            Style="text-align: right; font-weight: 900" AutoPostBack="True" ReadOnly="true"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtCashPaidToSP" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                            </div>

                                            <div style="border: solid; border-width: 1px">
                                                <span style="font-weight: 900; margin-left: 5px">Internal Payout</span>
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>Cash Paid to third parties/ employee</i></span>
                                                    <asp:TextBox ID="txtCashPaidToEmp" runat="server" class="form-control"
                                                        Style="text-align: right;" AutoPostBack="True" ReadOnly="true"
                                                        OnTextChanged="txtCashPaidToEmp_TextChanged"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="fte4" runat="server" TargetControlID="txtCashPaidToEmp" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>Cash Paid to Management</i></span>
                                                    <asp:TextBox ID="txtCashPaidToMgt" runat="server" class="form-control" ReadOnly="true"
                                                        Style="text-align: right;" AutoPostBack="True"
                                                        OnTextChanged="txtCashPaidToMgt_TextChanged"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="fte5" runat="server" TargetControlID="txtCashPaidToMgt" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>Cash Payout from Safe</i></span>
                                                    <asp:TextBox ID="txtPaidFromSafe" runat="server" class="form-control"
                                                        Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div style="border: solid; border-width: 1px; margin: 2px 2px 2px 2px">
                                                    <div class="input-group">
                                                        <span class="input-group-addon"><i style="font-weight: 900">Total Internal Payout</i></span>
                                                        <asp:TextBox ID="txtInternalPayOut" runat="server" class="form-control"
                                                            Style="text-align: right; font-weight: 900" ReadOnly="true"></asp:TextBox>
                                                    </div>
                                                </div>

                                            </div>

                                            <div class="input-group" style="visibility: collapse">
                                                <span class="input-group-addon"><i>Total Internal Cash Paid</i></span>
                                                <asp:TextBox ID="txtCashPaid" runat="server" class="form-control" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteCashPaid" runat="server" TargetControlID="txtCashPaid" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i style="font-size: 22px; font-weight: 900">Total Pay Out</i></span>
                                                <asp:TextBox ID="txtPayOut" runat="server" class="form-control" Style="text-align: right; font-size: 20px; font-weight: 900" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="ftePayOut" runat="server" TargetControlID="txtPayOut" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                            <br />
                                            <br />
                                            <div class="input-group" style="visibility: collapse">
                                                <span class="input-group-addon"><i style="font-size: 22px; font-weight: 900">Grand Total Cash Paid</i></span>
                                                <asp:TextBox ID="txtTotCashPaid" runat="server" class="form-control" Style="text-align: right; font-size: 20px; font-weight: 900" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteTotCashPaid" runat="server" TargetControlID="txtTotCashPaid" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                        </div>
                                    </div>
                                    <%--</asp:Panel>--%>
                                </asp:Panel>
                                <div class="clearfix">&nbsp; </div>
                            </div>
                            <div class="clearfix">&nbsp; </div>
                            <div class="col-md-12">
                                <asp:Panel ID="pCSEx" runat="server" class="form-control" Style="min-height: 230px;" GroupingText="External Cash Pay Out">
                                    <%--<div class="col-md-6" style="display:none;">
                     <div class="input-group">
                                    <span class="input-group-addon"><i>&nbsp;&nbsp;Vendor</i></span>
                                    <asp:DropDownList ID="ddlVendor" runat="server" class="form-control" 
                                        AutoPostBack="True" onselectedindexchanged="ddlVendor_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Address</i></span>
                                    <asp:TextBox ID="txtaddress" runat="server" class="form-control" 
                                        ReadOnly="true" style="height:85px;" TextMode="MultiLine"></asp:TextBox>
                                </div>
                    </div>--%>
                                    <div class="col-md-12">
                                        <asp:Panel ID="pnlgv" runat="server" class="form-control" Style="height: 150px; width: 100%; overflow: scroll;">
                                            <asp:GridView ID="gvVendorItem" runat="server" AutoGenerateColumns="false"
                                                CssClass="table table-bordered" ShowHeader="true" ShowFooter="true"
                                                HeaderStyle-HorizontalAlign="Center">
                                                <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Vendor" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblVendorGv" runat="server" Text='<%# Eval("Vendor") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Invoice" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <%--<asp:Label ID="lblInvNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>--%>
                                                            <a href='../../FileUpload/<%# Eval("InvoiceFileName") %>' target="_blank">
                                                                <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("InvoiceFileName") %>'></asp:Label>
                                                            </a>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Invoice No" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInvNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAmt" runat="server" Text='<%# Eval("InvoiceAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="GST" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblGST" runat="server" Text='<%# Eval("InvoiceGstAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Total" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotal" runat="server" Text='<%# Eval("InvoiceTotalAmount") %>'></asp:Label>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Cash Payout from Till" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCashPO" runat="server" Text='<%# Eval("AmountPaidByDrawer") %>'></asp:Label>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Cash Payout from Safe" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAmountPaidBySafe" runat="server" Text='<%# Eval("AmountPaidBySafe") %>'></asp:Label>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Cash Paid for Store purchases" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblStorePurchPO" runat="server" Text='<%# Eval("StorePurchPO") %>'></asp:Label>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>

                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </asp:Panel>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Payment By</i></span>
                                        <asp:TextBox ID="txtPayBy" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-12">
                                <div>
                                    <div class="box-header with-border" style="color: #00C0EF">
                                        <h3 class="box-title">Invoice File Attachment</h3>
                                    </div>
                                    <asp:GridView ID="gvInv" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                        class="table table-bordered" ShowHeader="true">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInvSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="File Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInvFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Physical File Name">
                                                <ItemTemplate>
                                                    <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                        <asp:Label ID="lblInvPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <br />
                            <br />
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
                                        <h3 class="box-title">Conversation On Cash Payout</h3>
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
                                                <asp:BoundField HeaderText="ForwardedBy" DataField="ForwardedBy" />
                                                <asp:BoundField HeaderText="ForwardedTo" DataField="ForwardedTo" />
                                                <asp:BoundField HeaderText="Datetime" DataField="Datetime" />
                                                <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                                            </Columns>
                                        </asp:GridView>

                                    </div>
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
                            <div class="box-footer">
                                <asp:Button ID="btnUpdate" runat="server" class="btn btn-primary"
                                    Text="Re Submit" OnClick="btnUpdate_Click" Visible="false"></asp:Button>
                                <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                    Text="Approved" Visible="false" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" Visible="false" OnClick="btnReturn_Click"></asp:Button>

                                <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                                    Text="Forward To Management" Visible="false" OnClick="btnForwardToManagement_Click"></asp:Button>
                                &nbsp;&nbsp;
                                <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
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
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtDocDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>

    </i></i>
       
</asp:Content>
