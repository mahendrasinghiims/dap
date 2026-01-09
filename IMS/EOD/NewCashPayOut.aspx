<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="NewCashPayOut.aspx.cs" Inherits="IMS.EOD.NewCashPayOut" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
    <asp:UpdatePanel ID="pnl" runat="server">
        <ContentTemplate>
            <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
                <section class="content-header">
                    <h1>
                        <a href="#">Cash Payout</a>
                        <%--<small>Preview</small>--%>
                    </h1>
                    <ol class="breadcrumb">
                        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                        <%--<li><a href="#">Forms</a></li>--%>
                        <li class="active">Cash Payout</li>
                    </ol>
                </section>
                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box box-primary">
                                <div class="box-header with-border">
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
                                            <asp:TextBox ID="txtDocDate" AutoCompleteType="Disabled" Enabled="false" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <%--<div class="box-body">--%>
                                <div class="col-md-12"><span class="input-group-addon" style="text-align: left">Cash Payment</span></div>
                                <br />
                                <br />
                                <div class="box-body">
                                    <div class="col-md-5">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>To third parties/ employee</i></span>
                                            <asp:DropDownList ID="ddlThirdPartyEmp" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Payment Type</i></span>
                                            <asp:DropDownList ID="ddlpaymenttype" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Cash</i></span>
                                            <asp:TextBox ID="txtPaidtoEmployee" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ftePaidtoEmployee" runat="server" TargetControlID="txtPaidtoEmployee" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </div>
                                    </div>
                                    <div class="col-md-1" style="text-align: right;">
                                        <asp:Button ID="btnAddEmployee" runat="server" Text="Add" CssClass="btn btn-primary"
                                            OnClick="btnAddEmployee_Click"></asp:Button>
                                    </div>
                                </div>
                                <div class="col-md-12">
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
                                                <asp:BoundField DataField="PaymentType" HeaderText="PaymentType" HeaderStyle-ForeColor="Black" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px" />
                                                <asp:TemplateField HeaderStyle-BackColor="#DEB886">
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnDelete" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' CommandName="DeleteRow" HeaderStyle-Height="1px" ItemStyle-Height="1px"
                                                            OnClientClick="return confirm('Are you sure! you want to delete this record?')" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <br />
                                <div class="box-body">
                                    <div class="col-md-7">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>To Management</i></span>
                                            <asp:DropDownList ID="ddlToManagement" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Cash Paid</i></span>
                                            <asp:TextBox ID="txtCashPaidToManagement" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCashPaidToManagement" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </div>
                                    </div>
                                    <div class="col-md-2" style="text-align: right;">
                                        <asp:Button ID="btnAddCashToManagement" runat="server" Text="Add" CssClass="btn btn-primary"
                                            OnClick="btnAddCashToManagement_Click"></asp:Button>
                                    </div>
                                </div>
                                <div class="col-md-12">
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
                                </div>
                                <br />
                                <div class="col-md-12"><span class="input-group-addon" style="text-align: left">Cash Received</span></div>
                                <br />
                                <br />
                                <div class="box-body">
                                    <div class="col-md-5">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>To third parties/ employee</i></span>
                                            <asp:DropDownList ID="ddlCashreceived" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Payment Type</i></span>
                                            <asp:DropDownList ID="ddlCashReceivedType" runat="server" CssClass="select2 form-control custom-select">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Cash</i></span>
                                            <asp:TextBox ID="txtEmpCashreceived" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtEmpCashreceived" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </div>
                                    </div>
                                    <div class="col-md-1" style="text-align: right;">
                                        <asp:Button ID="btnCashReceived" runat="server" Text="Add" CssClass="btn btn-primary"
                                            OnClick="btnCashReceived_Click"></asp:Button>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="grid_scroll">
                                        <asp:GridView ID="gvCashReceived" runat="server" AutoGenerateColumns="false" CssClass="table" GridLines="Both" HeaderStyle-Height="1px" ItemStyle-Height="1px"
                                            ShowHeader="true" HeaderStyle-HorizontalAlign="Center" OnRowCommand="gvCashReceived_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo" HeaderStyle-BackColor="#DEB886" HeaderStyle-ForeColor="Black" HeaderStyle-Height="1px" ItemStyle-Height="1px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" ForeColor="Black" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" HeaderStyle-ForeColor="Black" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px" />
                                                <asp:BoundField DataField="CashPaidAmount" HeaderText="Amount" HeaderStyle-ForeColor="Black" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px" />
                                                <asp:BoundField DataField="PaymentType" HeaderText="PaymentType" HeaderStyle-ForeColor="Black" HeaderStyle-BackColor="#DEB886" HeaderStyle-Height="1px" ItemStyle-Height="1px" />
                                                <asp:TemplateField HeaderStyle-BackColor="#DEB886">
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnDelete" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' CommandName="DeleteRow" HeaderStyle-Height="1px" ItemStyle-Height="1px"
                                                            OnClientClick="return confirm('Are you sure! you want to delete this record?')" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <%--</div>--%>
                                <div class="box-body">
                                    <div class="col-md-6">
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
                                                <span class="input-group-addon"><i>Gift Certificate</i></span>
                                                <asp:TextBox ID="txtGiftCerti" runat="server" class="form-control" Style="text-align: right;" AutoPostBack="True"
                                                    OnTextChanged="txtGiftCerti_TextChanged"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte7" runat="server" TargetControlID="txtGiftCerti" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Cash Short/ added to Change</i></span>
                                                <asp:TextBox ID="txtCashShort" runat="server" class="form-control" Style="text-align: right;" AutoPostBack="True"
                                                    OnTextChanged="txtCashShort_TextChanged"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte6" runat="server" TargetControlID="txtCashShort" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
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
                                            <div style="border: solid; border-width: 1px; margin: 2px 2px 2px 2px">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i><b>Grand Total Cash Paid</b></span>
                                                    <asp:TextBox ID="txtTotCPGross" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" ReadOnly="true"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="fteTotCPGross" runat="server" TargetControlID="txtTotCPGross" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>USD Received</i></span>
                                            <asp:TextBox ID="txtusdreceived" runat="server" class="form-control" Style="text-align: right;" AutoPostBack="True"
                                                OnTextChanged="txtusdreceived_TextChanged" Text="0"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtusdreceived" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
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
                                                <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtCashLottoPayoutTill" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                            <div class="input-group" style="display: none;">
                                                <span class="input-group-addon"><i style="font-weight: 900">Cash Paid for Store Purchases (Office)</i></span>
                                                <asp:TextBox ID="txtCashPaidToSP" runat="server" class="form-control"
                                                    Style="text-align: right; font-weight: 900" AutoPostBack="True" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtCashPaidToSP" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>



                                            <div class="input-group" style="visibility: collapse">
                                                <span class="input-group-addon"><i>Total Internal Cash Paid</i></span>
                                                <asp:TextBox ID="txtCashPaid" runat="server" class="form-control" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteCashPaid" runat="server" TargetControlID="txtCashPaid" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i style="font-weight: 900">Total External Pay Out</i></span>
                                                <asp:TextBox ID="txtPayOut" runat="server" class="form-control" Style="text-align: right; font-size: 20px; font-weight: 900" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="ftePayOut" runat="server" TargetControlID="txtPayOut" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>
                                            <div class="input-group" style="visibility: collapse">
                                                <span class="input-group-addon"><i style="font-size: 22px; font-weight: 900">Grand Total Cash Paid</i></span>
                                                <asp:TextBox ID="txtTotCashPaid" runat="server" class="form-control" Style="text-align: right; font-size: 20px; font-weight: 900" ReadOnly="true"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteTotCashPaid" runat="server" TargetControlID="txtTotCashPaid" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </div>

                                            <div style="margin: 2px 2px 2px 2px">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i><b>(A)Cash Sale</b></i></span>
                                                    <asp:TextBox ID="txtCashReceived" runat="server" OnTextChanged="txtCashReceived_TextChanged" AutoPostBack="True" class="form-control" Style="text-align: right; font-weight: bold;" Text="0"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="fte8" runat="server" TargetControlID="txtEmpCashReceived" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div style="margin: 2px 2px 2px 2px">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i><b>(B)To Safe Drop</b></i></span>
                                                    <asp:TextBox ID="txtSafeDrop" runat="server" OnTextChanged="txtDrop_TextChanged" AutoPostBack="True" class="form-control" Style="text-align: right; font-weight: bold;" Text="0"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="ftetxtSafeDrop" runat="server" TargetControlID="txtSafeDrop" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div style="margin: 2px 2px 2px 2px">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i><b>(C)Cash On Hand </b></span>
                                                    <asp:TextBox ID="txtCashOnHand" OnTextChanged="txtCashOnHand_TextChanged" AutoPostBack="True" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" Text="0" ReadOnly="true"></asp:TextBox>
                                                    <%--<asp:FilteredTextBoxExtender ID="filtertxtCashOnHand" runat="server" TargetControlID="txtCashOnHand" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>--%>
                                                </div>
                                            </div>
                                            <div style="margin: 2px 2px 2px 2px">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i><b>(D)Cash Received Rent And Other</b></span>
                                                    <asp:TextBox ID="txtCashReceivedRent" OnTextChanged="txtCashReceivedRent_TextChanged" AutoPostBack="True" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" Text="0" ReadOnly="true"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="filtertxtCashReceivedRent" runat="server" TargetControlID="txtCashReceivedRent" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div style="margin: 2px 2px 2px 2px">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i><b>(E)Car Wash</b></span>
                                                    <asp:TextBox ID="txtCarWash" OnTextChanged="txtCarWash_TextChanged" AutoPostBack="True" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" Text="0"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCarWash" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div style="margin: 2px 2px 2px 2px">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i><b>(F)Actual Bank Deposit</b></span>
                                                    <asp:TextBox ID="txtCashInHand" OnTextChanged="txtCashInHand_TextChanged" AutoPostBack="True" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" Text="0"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="ftetxtCashInHand" runat="server" TargetControlID="txtCashInHand" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                            <div style="margin: 2px 2px 2px 2px">
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i><b>Difference(F-G)</b></i></span>
                                                    <asp:TextBox ID="txtDifference" runat="server" class="form-control" ReadOnly="true" Style="text-align: right; font-weight: bold;"></asp:TextBox>

                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="box-header with-border">
                                    <div class="col-md-4">
                                    </div>
                                    <div class="col-md-5">
                                        <div class="input-group">
                                            <span class="input-group-addon" style="font-size: large;"><i><b>Available Cash To Deposit In Bank(G)</b></i></span>
                                            <asp:TextBox ID="txtTotAvailDepositeBank" runat="server" class="form-control" Style="text-align: right; font-weight: bold; font-size: large;" OnTextChanged="txtTotAvailDepositeBank_TextChanged" ReadOnly="true"></asp:TextBox>

                                        </div>
                                        <div class="col-md-12">
                                            G =((Cash Sale + Cash Received) –(Total Internal Payout + USD Received))




                                        </div>
                                    </div>
                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <div class="col-md-12">
                                        <%-- <div class="input-group">--%>
                                        <%-- <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 60px; overflow: auto;">
                                            <asp:DataList ID="dlImg" runat="server" RepeatColumns="4">
                                                <ItemTemplate>
                                                    <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                        <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                    </a>
                                                </ItemTemplate>
                                            </asp:DataList>
                                        </asp:Panel>--%>
                                        <asp:Panel ID="Panel1" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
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
                                    <%-- </div>--%>
                                    <div class="col-md-1"></div>
                                    <div class="col-md-4" style="display: none;">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i><b>Actual Bank Deposit</b></i></span>
                                            <asp:TextBox ID="txtActualBankDeposite" AutoPostBack="true" runat="server" class="form-control" Style="text-align: right; font-weight: bold;" ReadOnly="true"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteABD" runat="server" TargetControlID="txtActualBankDeposite" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </div>
                                    </div>
                                </div>
                                <div class="box-body">
                                    <%--<div class="col-md-12">
                                        <asp:Panel ID="pCSIn" runat="server" class="form-control" Style="min-height: 480px;" GroupingText="Internal Cash Pay Out">

                                            <hr />
                                            <div class="col-md-12">
                                            </div>
                                            
                                        </asp:Panel>
                                    </div>--%>
                                    <div class="col-md-12" style="display: none;">
                                        <asp:Panel ID="pCSEx" runat="server" class="form-control" Style="min-height: 230px;" GroupingText="External Cash Pay Out">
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
                                    <div class="box-body">
                                        <div class="col-md-4">
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Payment By</i></span>
                                                <asp:TextBox ID="txtPayBy" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="box-body" style="display: none;">
                                        <div class="col-md-12">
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
                                    <div class="box-body">
                                        <div class="col-md-6">
                                            <div id="dvApp" runat="server">
                                                <div>
                                                    <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                                    <asp:TextBox ID="txtInit" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="box-footer">
                                        <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                            Text="Save" OnClick="btnSubmit_Click"></asp:Button>
                                        <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                            Text="Approved" Visible="false" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" Visible="false" OnClick="btnReturn_Click"></asp:Button>&nbsp;&nbsp;
                                    <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </section>
            </div>
            </div>           
            </div>           
            </i></i></i></i>           
            </i>           
        </ContentTemplate>
    </asp:UpdatePanel>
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

</asp:Content>
