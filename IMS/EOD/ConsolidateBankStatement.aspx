<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="ConsolidateBankStatement.aspx.cs" Inherits="IMS.EOD.ConsolidateBankStatement"
    MaintainScrollPositionOnPostback="true" %>

    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
        <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
            <link href="../dist/css/jquery-ui.css" rel="stylesheet" />
            <style type="text/css">
                .gridview th {
                    position: sticky;
                    top: 0;
                    background-color: #006699 !important;
                    color: white !important;
                    z-index: 10;
                    border-right: 1px solid #ccc !important;
                    border-bottom: 1px solid #ccc !important;
                    background-clip: padding-box;
                    text-align: center;
                    white-space: nowrap;
                    box-sizing: border-box !important;
                    padding: 8px !important;
                }

                .gridview td {
                    border-right: 1px solid #ccc !important;
                    border-bottom: 1px solid #ccc !important;
                    box-sizing: border-box !important;
                    padding: 8px !important;
                    vertical-align: middle;
                }

                .gridview {
                    border-collapse: separate !important;
                    border-spacing: 0;
                    width: 2020px !important;
                    table-layout: fixed;
                    border-top: 1px solid #ccc !important;
                    border-left: 1px solid #ccc !important;
                }

                .grid-container {
                    width: 100%;
                    max-height: 700px;
                    overflow: auto;
                    position: relative;
                }
            </style>
        </asp:Content>
        <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
            <div class="content-wrapper" style="min-height: 560px;">
                <section class="content-header">
                    <h1>
                        <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
                    </h1>
                    <ol class="breadcrumb">
                        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                        <li class="active">Reconcile Bankstatement</li>
                    </ol>
                </section>
                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box box-primary">
                                <div class="box-header with-border">
                                    <h3 class="box-title">Consolidate Bank Statement</h3>

                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <div class="col-md-12">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <div class="input-group" style="z-index: 1;">
                                                    <span class="input-group-addon">Site</span>
                                                    <asp:DropDownList ID="ddlSite" runat="server" Enabled="false"
                                                        CssClass="form-control" AutoPostBack="true"
                                                        OnSelectedIndexChanged="ddlSite_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <div class="input-group" style="z-index: 1;">
                                                    <span class="input-group-addon">Bank</span>
                                                    <asp:DropDownList ID="ddlbank" runat="server"
                                                        CssClass="form-control">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <%--<div class="col-md-2">
                                            <div class="form-group" style="z-index: 1;">
                                                <div class="input-group">
                                                    <span class="input-group-addon">Type</span>
                                                    <asp:DropDownList ID="ddlType" runat="server"
                                                        CssClass="form-control">
                                                        <asp:ListItem Selected="True">CSV Format</asp:ListItem>
                                                        <asp:ListItem>Excel Format</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                    </div>--%>


                                    <div class="col-md-3">
                                        <div class="input-group date" style="z-index: 1;">
                                            <span class="input-group-addon">From Date</span>
                                            <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off"
                                                runat="server" class="form-control pull-right" ClientIDMode="Static">
                                            </asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="input-group date" style="z-index: 1;">
                                            <span class="input-group-addon">To Date</span>
                                            <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right"
                                                ClientIDMode="Static" AutoCompleteType="Disabled" autocomplete="off">
                                            </asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        </div>
                                    </div>
                                    <div class="col-md-1">
                                        <asp:Button ID="btnView" runat="server" class="btn btn-primary" Text="View"
                                            OnClick="btnView_Click"></asp:Button>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-3">
                                            <div class="input-group date" style="z-index: 1;">
                                                <span class="input-group-addon">Amount</span>
                                                <asp:TextBox ID="txtAmount" runat="server"
                                                    class="form-control pull-right"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Button ID="btnSearch" runat="server" class="btn btn-primary"
                                                Text="Search" OnClick="btnSearch_Click"></asp:Button>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="col-sm-10">
                                                <a href="../Report/InvoiceRecReport.aspx" target="_blank">Invoice
                                                    Recancilation Report</a>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="grid-container">
                                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                                            CssClass="gridview table table-bordered table-striped" BackColor="White"
                                            BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3"
                                            UseAccessibleHeader="true" OnPreRender="GridView1_PreRender">

                                            <EmptyDataTemplate>
                                                <div class="text-center">No record found</div>
                                            </EmptyDataTemplate>

                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo" ItemStyle-HorizontalAlign="Center"
                                                    HeaderStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="50px" />
                                                    <ItemStyle Width="50px" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server"
                                                            Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField HeaderText="Bank Name" DataField="Bank"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Left">
                                                    <HeaderStyle Width="150px" />
                                                    <ItemStyle Width="150px" />
                                                </asp:BoundField>

                                                <asp:TemplateField HeaderText="Transaction Date"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="120px" />
                                                    <ItemStyle Width="120px" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTrnDate" runat="server"
                                                            Text='<%# Eval("TransactionDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Description"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Left">
                                                    <HeaderStyle Width="300px" />
                                                    <ItemStyle Width="300px" />
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtDescript" runat="server"
                                                            CssClass="form-control" Text='<%# Eval("Description") %>'
                                                            Width="290px" Height="50px" TextMode="MultiLine"
                                                            Style="overflow-y: auto;"></asp:TextBox>
                                                        <i class="fa fa-edit" id="iDescp"
                                                            style="cursor: default; color: green;">Update</i>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField HeaderText="Vendor Name" DataField="VendorDesc"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Left">
                                                    <HeaderStyle Width="150px" />
                                                    <ItemStyle Width="150px" Wrap="true" />
                                                </asp:BoundField>

                                                <asp:BoundField HeaderText="Debit" DataField="BDebit"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Right">
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="100px" />
                                                </asp:BoundField>

                                                <asp:BoundField HeaderText="Credit" DataField="BCredit"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Right">
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="100px" />
                                                </asp:BoundField>

                                                <asp:BoundField HeaderText="Cheque No" DataField="BCheque"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="100px" />
                                                </asp:BoundField>

                                                <asp:TemplateField HeaderText="BankDrops"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="120px" />
                                                    <ItemStyle Width="120px" />
                                                    <ItemTemplate>
                                                        <i class="fa fa-edit" style="margin-right: 5px;"
                                                            id="iBankDrop"></i>
                                                        <asp:Label ID="lblBDrop" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Vendor Payment"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="120px" />
                                                    <ItemStyle Width="120px" />
                                                    <ItemTemplate>
                                                        <i class="fa fa-edit" style="margin-right: 5px;"
                                                            id="iBankPay"></i>
                                                        <asp:Label ID="lblVPayment" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="CC(Bank Payment)"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="140px" />
                                                    <ItemStyle Width="140px" />
                                                    <ItemTemplate>
                                                        <i class="fa fa-edit" style="margin-right: 5px;"
                                                            id="iCreditPay"></i>
                                                        <asp:Label ID="lblCrPayment" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="FromBank"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="100px" />
                                                    <ItemTemplate>
                                                        <i class="fa fa-edit" style="margin-right: 5px;"
                                                            id="iFrBank"></i>
                                                        <asp:Label ID="lblFrBank" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ToBank"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="100px" />
                                                    <ItemTemplate>
                                                        <i class="fa fa-edit" style="margin-right: 5px;"
                                                            id="iToBank"></i>
                                                        <asp:Label ID="lblToBank" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Settlement"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="100px" />
                                                    <ItemStyle Width="100px" />
                                                    <ItemTemplate>
                                                        <i class="fa fa-edit" style="margin-right: 5px;"
                                                            id="iSattlement"></i>
                                                        <asp:Label ID="lblSattlement" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Direct Reconcile"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="120px" />
                                                    <ItemStyle Width="120px" />
                                                    <ItemTemplate>
                                                        <i class="fa fa-edit" style="margin-right: 5px;"
                                                            id="iDiReconcile"></i>
                                                        <asp:Label ID="lblDiReconcile" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Reconcile Amount"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Right">
                                                    <HeaderStyle Width="130px" />
                                                    <ItemStyle Width="130px" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReConcAmt" runat="server"
                                                            Text='<%# Eval("TotalAmt") %>'></asp:Label>
                                                        <i class="fa fa-edit" style="margin-left: 5px;">Clear</i>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="&nbsp;"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="50px" />
                                                    <ItemStyle Width="50px" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="hfSNo" runat="server" Text='<%# Eval("SNo") %>'
                                                            ForeColor="White"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Disputed Transaction"
                                                    HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Width="120px" />
                                                    <ItemStyle Width="120px" />
                                                    <ItemTemplate>
                                                        <i class="fa fa-edit" style="margin-right: 5px;"
                                                            id="iDisputedTrans"></i>
                                                        <asp:Label ID="lblDisputedTrans" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>

                                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                            <RowStyle ForeColor="#000066" HorizontalAlign="Center" />
                                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                            <FooterStyle BackColor="White" ForeColor="#000066" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        </asp:GridView>
                                    </div>
                                    <div style="height: 20px;">
                                        <asp:Button ID="btnReconsile" runat="server" CssClass="btn btn-primary"
                                            Text="Reconcile" OnClick="btnReconsile_Click"></asp:Button>
                                        &nbsp;&nbsp;<asp:Button ID="btnupdate" runat="server" CssClass="btn btn-primary"
                                            Text="Update Desc" OnClick="btnupdate_Click"></asp:Button>
                                        <asp:Button ID="btnCreate" runat="server" CssClass="btn btn-success"
                                            Text="Create Reconcile No" OnClick="btnCreate_Click" Style="display: none">
                                        </asp:Button>
                                    </div>
                                    <div>
                                        <asp:Label ID="lblReConcile" runat="server" Text=":: Reconciled Records ::"
                                            Style="font-size: 18px; color: #367FA9; font-weight: bold;"></asp:Label>
                                    </div>
                                    <div>
                                        <div style="width: 100%; overflow: auto; max-height: 700px">
                                            <asp:GridView ID="gvRecon2" Width="600px" Height="150px" ShowHeader="true"
                                                runat="server" AutoGenerateColumns="false"
                                                CssClass="table table-bordered" OnRowDataBound="gvRecon2_RowDataBound">
                                                <EmptyDataTemplate>
                                                    <div class="text-center">No record found</div>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Width="50px"
                                                                Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Bank Name" DataField="Bank" />
                                                    <asp:BoundField HeaderText="Transaction Date"
                                                        DataField="TransactionDate" />
                                                    <asp:TemplateField HeaderText="Description"
                                                        HeaderStyle-Width="200px">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtDesc" runat="server"
                                                                Text='<%#Eval("Description")%>' TextMode="MultiLine"
                                                                Width="200px"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Vendor Name" DataField="VendorDesc"
                                                        HeaderStyle-Wrap="false" FooterStyle-Wrap="false"
                                                        ItemStyle-Wrap="false" />
                                                    <asp:BoundField HeaderText="Debit" DataField="BDebit" />
                                                    <asp:BoundField HeaderText="Credit" DataField="BCredit" />
                                                    <asp:BoundField HeaderText="Cheque No" DataField="BCheque" />
                                                    <asp:TemplateField HeaderText="Bank Drop Id">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReConBankDropId" runat="server"
                                                                Text='<%# Eval("BankDropId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Invoice Id">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReConInvId" runat="server"
                                                                Text='<%# Eval("InvoiceId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Invoice Return Id">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReConInvReturnId" runat="server"
                                                                Text='<%# Eval("InvoiceReturnId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="CC(Bank Payment)">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReConCrCard" runat="server"
                                                                Text='<%# Eval("CreditCardSNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="From Bank">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReFrBank" runat="server"
                                                                Text='<%# Eval("FrBank") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="To Bank">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReToBank" runat="server"
                                                                Text='<%# Eval("ToBank") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Settlement">
                                                        <ItemTemplate>
                                                            <asp:PlaceHolder ID="phSettlementLinks" runat="server">
                                                            </asp:PlaceHolder>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Direct Reconcile">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReconcile" runat="server"
                                                                Text='<%# Eval("DirConcile") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Reconcile Amount"
                                                        DataField="TotalAmt" />
                                                    <asp:TemplateField HeaderText="Action">
                                                        <ItemTemplate>
                                                            <i class="fa fa-remove" id="iClearBank"></i>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="hfSNoRe" runat="server" CssClass="hfSNo"
                                                                Text='<%# Eval("SNo") %>' ForeColor="White"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div style="margin-top: 20px;">
                                        <asp:Label ID="lblDisputed" runat="server" Text=":: Disputed Records ::"
                                            Style="font-size: 18px; color: #d9534f; font-weight: bold;"></asp:Label>
                                    </div>
                                    <div>
                                        <div style="width: 100%; overflow: auto; max-height: 700px">
                                            <asp:GridView ID="gvDisputed" Width="600px" Height="150px" ShowHeader="true"
                                                runat="server" AutoGenerateColumns="false"
                                                CssClass="table table-bordered">
                                                <EmptyDataTemplate>
                                                    <div class="text-center">No record found</div>
                                                </EmptyDataTemplate>
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Width="50px"
                                                                Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Bank Name" DataField="Bank" />
                                                    <asp:BoundField HeaderText="Transaction Date"
                                                        DataField="TransactionDate" />
                                                    <asp:TemplateField HeaderText="Description"
                                                        HeaderStyle-Width="200px">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesc" runat="server"
                                                                Text='<%#Eval("Description")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Vendor Name" DataField="VendorDesc"
                                                        HeaderStyle-Wrap="false" FooterStyle-Wrap="false"
                                                        ItemStyle-Wrap="false" />
                                                    <asp:BoundField HeaderText="Debit" DataField="BDebit" />
                                                    <asp:BoundField HeaderText="Credit" DataField="BCredit" />
                                                    <asp:BoundField HeaderText="Cheque No" DataField="BCheque" />
                                                    <asp:TemplateField HeaderText="Direct Reconcile">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReconcile" runat="server"
                                                                Text='<%# Eval("DirConcile") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Reconcile Amount"
                                                        DataField="TotalAmt" />
                                                    <asp:TemplateField HeaderText="Action">
                                                        <ItemTemplate>
                                                            <i class="fa fa-remove" id="iClearDisputed"></i>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:Label ID="hfSNoRe" runat="server" CssClass="hfSNo"
                                                                Text='<%# Eval("SNo") %>' ForeColor="White"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div style="width: 100%; max-height: 700px">
                                        <asp:Button ID="tblUpdate" runat="server" CssClass="btn btn-primary"
                                            Text="Update Records" OnClick="tblUpdate_Click"></asp:Button>
                                    </div>
                                </div>
                                <div id="dialog"
                                    style="display: none; z-index: 2; background-color: lightblue; padding: 10px; overflow: auto;">
                                    <div id="divSearch" style="margin-bottom: 15px; display: none;">
                                        <label style="font-size: 16px; font-weight: bold;">Search:</label>
                                        <input type="text" id="searchInput" class="form-control"
                                            placeholder="Search for Particular..."
                                            style="display: inline-block; width: 300px; margin-left: 10px;" />
                                    </div>
                                    <table id="tbl_rpt" class="table scrolltable">
                                        <thead>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                    </table>
                                    <br />
                                    <h4>Bank Transactions</h4>
                                    <table id="tbl_trans" class="table table-bordered">
                                        <thead></thead>
                                        <tbody></tbody>
                                    </table>

                                </div>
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
                    $('#txtToDate').datepicker({
                        autoclose: true,
                        format: 'dd-M-yyyy'
                    });
                    $('#txtDate').datepicker({
                        autoclose: true,
                        format: 'dd-M-yyyy'
                    });
                });
            </script>
            <script type="text/javascript">
                $(document).on("click", "[id*=iBankDrop]", function (ele) {
                    var sid = '<%= Session["SId"] %>';
                    var ddlSite = $("[id*=ddlSite]");
                    var siteid = ddlSite.val();
                    if (sid == "0") {
                        sid = siteid;
                    }
                    if ($("#divSearch").length) { $('#divSearch').hide(); }
                    if ($("#divamt").length) {
                        $("#divamt").hide();
                    }

                    var row = $(this).closest("tr");
                    var eids = row.find("td").eq(16).find("span").eq(0).html();
                    var frdt = $("#txtDate").val();
                    var todt = row.find("td").eq(2).find("span").eq(0).html();
                    var eid = eids + "|" + frdt + "|" + todt + "|" + siteid;
                    $.ajax({
                        type: "POST",
                        url: "/Park/EOD/ConsolidateBankStatement.aspx/GetBankDrop",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            $('#tbl_rpt thead').empty();
                            $('#tbl_rpt tbody').empty();
                            var data = JSON.parse(response.d);
                            $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Bank Drop Date</label></th><th><label style="font-size:16px;">Bank</label></th><th><label style="font-size:16px;">Particular</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">BankDropId</label></th></tr>');
                            var row1 = "";
                            for (var key in data) {
                                var isReconciled = data[key]["ReconcileStatus"] == "1";
                                if (isReconciled) {
                                    row1 = "<tr><td><span class='label label-success'>Reconciled</span></td>";
                                } else {
                                    row1 = "<tr><td><input type=checkbox id=chk1 onclick='calculatebankAmount()'></td>";
                                }

                                var date = data[key]["SaleDocDate"];
                                var bankDropId = data[key]["BankDropID"];

                                // Create a hyperlink that opens in a new tab with both date and BankDropId
                                var url = "../EOD/BankDrops.aspx?SId=" + sid + "&vid=" + encodeURIComponent(bankDropId);
                                row1 += '<td><a href="' + url + '" target="_blank">' + date + '</a></td>';
                                row1 += '<td>' + data[key]["Bank"] + '</td>';
                                row1 += '<td>' + data[key]["Particular"] + '</td>';
                                row1 += '<td>' + data[key]["ActualBankDropAmount"] + '</td>';
                                row1 += '<td>' + bankDropId + '</td>';

                                $('#tbl_rpt tbody').append(row1 + '</tr>');
                            }
                            // Show and setup Search Box
                            $('#divSearch').show();
                            $('#searchInput').val('').off("keyup").on("keyup", function () {
                                var value = $(this).val().toLowerCase();
                                $("#tbl_rpt tbody tr").filter(function () {
                                    $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
                                });
                            });

                            $("#dialog").dialog({
                                title: "Bank Drop Details",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                create: function () {
                                    $(this).closest(".ui-dialog").find(".ui-dialog-buttonpane")
                                        .prepend('<div style="float:left; padding: 10px;" id=divbank>Total Amount: $<span id="lblBanktotalamount">0.00</span></div>');
                                },
                                buttons: {
                                    "Save": {
                                        text: 'Match',
                                        class: 'btn btn-primary',
                                        click: function () {
                                            var amt = 0.00;
                                            var bdid = "";
                                            $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                                                var this_row = $(this).closest("tr")[0];
                                                var _TrnDate = this_row.cells[1].innerHTML;
                                                var _Bank = this_row.cells[2].innerHTML;
                                                var _Partic = this_row.cells[3].innerHTML;
                                                var _Amt = this_row.cells[4].innerHTML;
                                                var _bid = this_row.cells[5].innerHTML;
                                                amt = parseFloat(amt) + parseFloat(_Amt);
                                                if (bdid == "") {
                                                    bdid = _bid;
                                                } else {
                                                    bdid = bdid + "," + _bid;
                                                }
                                            });
                                            eids = eids + "|" + amt + "|" + bdid,
                                                $.ajax({
                                                    type: "POST",
                                                    url: "/Park/EOD/ConsolidateBankStatement.aspx/ConsoBankDrop",
                                                    data: '{eid: "' + eids + '" }',
                                                    contentType: "application/json; charset=utf-8",
                                                    dataType: "Json",
                                                    success: function (response) {
                                                        window.location.reload();
                                                        alert('This Record Successfully Reconciled');
                                                    },
                                                    failure: function (response) {
                                                        alert(response.responseText);
                                                    },
                                                    error: function (response) {
                                                        alert(response.responseText);
                                                    }
                                                });
                                        }
                                    },
                                    "Cancel": {
                                        text: 'Cancel',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                },
                                modal: true
                            });
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });
                });

                function calculatebankAmount() {
                    var amt = 0.00;
                    $("#divbank").show();
                    $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                        var this_row = $(this).closest("tr")[0];
                        var _Amt = this_row.cells[4].innerHTML;
                        amt = parseFloat(amt) + parseFloat(_Amt);
                    });
                    $('#lblBanktotalamount').text(amt.toFixed(2));
                }

                // Add a function to handle the date click event
                function handleDateClick(date) {
                    // Add your logic here for what should happen when the date is clicked
                    alert("You clicked the date: " + date);
                    // Example: You could open a new page, show details, etc.
                    // window.location.href = "/somepage?date=" + date;
                }

                $(document).on("click", "[id*=iBankPay]", function (ele) {
                    if ($("#divSearch").length) { $('#divSearch').hide(); }
                    var sid = '<%= Session["SId"] %>';
                    var ddlSite = $("[id*=ddlSite]");
                    var siteid = ddlSite.val();
                    if (sid == "0") {
                        sid = siteid;
                    }
                    var row = $(this).closest("tr");
                    var ddlSite = $("[id*=ddlSite]");
                    var selectedText = ddlSite.find("option:selected").text();
                    var siteid = ddlSite.val();
                    var eids = row.find("td").eq(16).find("span").eq(0).html();
                    var frdt = $("#txtDate").val();
                    var todt = row.find("td").eq(2).find("span").eq(0).html();
                    var eid = eids + "|" + frdt + "|" + todt + "|" + siteid;
                    $.ajax({
                        type: "POST",
                        url: "/Park/EOD/ConsolidateBankStatement.aspx/GetVendorPay",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            $('#tbl_rpt thead').empty();
                            $('#tbl_rpt tbody').empty();
                            var data = JSON.parse(response.d);
                            $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Invoice No</label></th><th><label style="font-size:16px;">Invoice Date</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">Invoice Id</label></th></tr>');
                            row = "";
                            row1 = "";
                            for (var key in data) {
                                var isReconciled = data[key]["ReconcileStatus"] == "1";
                                if (isReconciled) {
                                    row1 = "<tr><td><span class='label label-success'>Reconciled</span></td>";
                                } else {
                                    row1 = "<tr><td><input type=checkbox id=chk1 onclick='calculateVendorAmount()' ></td>";
                                }

                                var invoiceNo = data[key]["InvoiceNo"];
                                var invoiceId = data[key]["InvoiceID"];
                                var url = "../EOD/Invoice.aspx?SId=" + sid + "&VId=" + encodeURIComponent(invoiceId);

                                row1 += '<td><a href="' + url + '" target="_blank">' + invoiceNo + '</a></td>';
                                row1 += '<td>' + data[key]["InvoiceDate"] + '</td>';
                                row1 += '<td>' + data[key]["VendorID"] + '</td>';
                                row1 += '<td>' + data[key]["InvoiceTotalAmount"] + '</td>';
                                row1 += '<td>' + invoiceId + '</td>';

                                $('#tbl_rpt tbody').append(row1 + '</tr>');
                            }
                            $('#divSearch').show();
                            $('#searchInput').val('').off("keyup").on("keyup", function () {
                                var value = $(this).val().toLowerCase();
                                $("#tbl_rpt tbody tr").filter(function () {
                                    $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
                                });
                            });
                            $("#dialog").dialog({
                                title: "Invoice Details",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                create: function () {
                                    $(this).closest(".ui-dialog").find(".ui-dialog-buttonpane")
                                        .prepend('<div style="float:left; padding: 10px;" id=vdivamt>Total Amount: $<span id="lblvtotalamount">0.00</span></div>');
                                },
                                buttons: {
                                    "Save": {
                                        text: 'Match',
                                        class: 'btn btn-primary',
                                        click: function () {
                                            var amt = 0.00;
                                            var bdid = "";
                                            var bdid_Ret = "";
                                            $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                                                var this_row = $(this).closest("tr")[0];
                                                var _TrnDate = this_row.cells[1].innerHTML;
                                                var _Bank = this_row.cells[2].innerHTML;
                                                var _Partic = this_row.cells[3].innerHTML;
                                                var _Amt = this_row.cells[4].innerHTML;
                                                var _bid = this_row.cells[5].innerHTML;
                                                amt = parseFloat(amt) + parseFloat(_Amt);
                                                if (parseFloat(_Amt) >= 0) {
                                                    if (bdid == "") {
                                                        bdid = _bid;
                                                    }
                                                    else {
                                                        bdid = bdid + "," + _bid;
                                                    }
                                                }
                                                else {
                                                    if (bdid_Ret == "") {
                                                        bdid_Ret = _bid;
                                                    }
                                                    else {
                                                        bdid_Ret = bdid_Ret + "," + _bid;
                                                    }
                                                }
                                            });
                                            eids = eids + "|" + amt + "|" + bdid + "|" + bdid_Ret,
                                                $.ajax({
                                                    type: "POST",
                                                    url: "/Park/EOD/ConsolidateBankStatement.aspx/ConsoVendorPay",
                                                    data: '{eid: "' + eids + '" }',
                                                    contentType: "application/json; charset=utf-8",
                                                    dataType: "Json",
                                                    success: function (response) {
                                                        $("#dialog").dialog("close");
                                                        alert('This Record Successfully Reconciled');
                                                        location.reload();
                                                    },
                                                    failure: function (response) {
                                                        alert(response.responseText);
                                                    },
                                                    error: function (response) {
                                                        alert(response.responseText);
                                                    }
                                                });
                                        }
                                    },
                                    "Cancel": {
                                        text: 'Cancel',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                },
                                modal: true
                            });
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });
                
                $(document).on("click", "[id*=iCreditPay]", function (ele) {
                    var row = $(this).closest("tr");
                    var eid = row.find("td").eq(16).find("span").eq(0).html();
                    $.ajax({
                        type: "POST",
                        url: "/Park/EOD/ConsolidateBankStatement.aspx/GetCreditCardList",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            $('#tbl_rpt thead').empty();
                            $('#tbl_rpt tbody').empty();
                            var data = JSON.parse(response.d);
                            $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Credit Card No</label></th><th><label style="font-size:16px;">Credit Card Name</label></th></tr>');
                            row = "";
                            row1 = "";
                            var flag = 1;
                            for (var key in data) {
                                row1 = "<tr><td><input type=radio id=chk1 name=ccBP ></td>";
                                for (var k in data[key]) {
                                    row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                                }
                                $('#tbl_rpt tbody').append(row1 + '</tr>');
                            }
                            $("#dialog").dialog({
                                title: "Credit Card Details",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                buttons: {
                                    "Save": {
                                        text: 'Match',
                                        class: 'btn btn-primary',
                                        click: function () {
                                            var bdid = "";
                                            $("#tbl_rpt input[type=radio]:checked").each(function () {
                                                var this_row = $(this).closest("tr")[0];
                                                bdid = this_row.cells[1].innerHTML;
                                                bdid += "|" + this_row.cells[2].innerHTML;
                                            });
                                            eids = eid + "|" + bdid,
                                                $.ajax({
                                                    type: "POST",
                                                    url: "/Park/EOD/ConsolidateBankStatement.aspx/ConsoCreditCard",
                                                    data: '{eid: "' + eids + '" }',
                                                    contentType: "application/json; charset=utf-8",
                                                    dataType: "Json",
                                                    success: function (response) {
                                                        $("#dialog").dialog("close");
                                                        alert('This Record Successfully Reconciled');
                                                        location.reload();
                                                    },
                                                    failure: function (response) {
                                                        alert(response.responseText);
                                                    },
                                                    error: function (response) {
                                                        alert(response.responseText);
                                                    }
                                                });
                                        }
                                    },
                                    "Cancel": {
                                        text: 'Cancel',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                },
                                modal: true
                            });
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });
                
                $(document).on("click", "[id*=iReAmount]", function (ele) {
                    var row = $(this).closest("tr");
                    var eid = row.find("td").eq(16).find("span").eq(0).html();
                    //eid = eid + "|" + bdid + "|" + invid + "|" + invretid;
                    $.ajax({
                        type: "POST",
                        url: "/park/EOD/ConsolidateBankStatement.aspx/DelUnRecon",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            alert('This Record Successfully Unreconciled');
                            location.reload();
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });
                $(document).on("click", "[id*=iClearBank]", function (ele) {
                    var row = $(this).closest("tr");
                    var grid = $(this).closest("table");
                    var eid = row.find(".hfSNo").text().trim();
                    var bdid = "";
                    var invid = "";
                    var invretid = "";
                    var settlementId = "";

                    if (grid.attr('id').indexOf('gvRecon2') !== -1) {
                        bdid = row.find("td").eq(8).find("span").eq(0).html() || "";
                        invid = row.find("td").eq(9).find("span").eq(0).html() || "";
                        invretid = row.find("td").eq(10).find("span").eq(0).html() || "";
                        settlementId = row.find("td").eq(14).find("a").map((i, a) => $(a).text()).get().join(", ");
                    }

                    var fullEid = eid + "|" + bdid + "|" + invid + "|" + invretid + "|" + settlementId;
                    $.ajax({
                        type: "POST",
                        url: "/Park/EOD/ConsolidateBankStatement.aspx/DelBankDrop",
                        data: '{eid: "' + fullEid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            alert('This Record Successfully Unreconciled');
                            location.reload();
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });
                $(document).on("click", "[id*=iDescp]", function (ele) {
                    var row = $(this).closest("tr");
                    var eid = row.find("td").eq(16).find("span").eq(0).html();
                    //var toDesc = row.find("td").eq(3).find("input").eq(0).val();
                    //var toDesc = row.find("input[id*=txtDescript]").val();
                    var toDesc = row.find("textarea[id*=txtDescript]").val();
                    var eid = eid + "|" + toDesc;
                    $.ajax({
                        type: "POST",
                        url: "/park/EOD/ConsolidateBankStatement.aspx/GetDesc",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            alert('Update Description Successfully.');
                            //location.reload();
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });
                $(document).on("click", "[id*=lblReConBankDropId]", function (ele) {
                    var sid = '<%= Session["SId"] %>';
                    var ddlSite = $("[id*=ddlSite]");
                    var siteid = ddlSite.val();
                    if (sid == "0") {
                        sid = siteid;
                    }
                    var row = $(this).closest("tr");
                    var eid = row.find("td").eq(8).find("span").eq(0).html();
                    $.ajax({
                        type: "POST",
                        url: "/park/EOD/ConsolidateBankStatement.aspx/GetBDropDetail",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            $('#tbl_rpt thead').empty();
                            $('#tbl_rpt tbody').empty();
                            var data = JSON.parse(response.d);
                            $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Bank Drop Date</label></th><th><label style="font-size:16px;">Bank</label></th><th><label style="font-size:16px;">Particular</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">BankDropId</label></th></tr>');
                            row = "";
                            row1 = "";
                            var flag = 1;
                            for (var key in data) {
                                row1 = "<tr>";
                                var date = "";
                                var bankDropId = "";
                                for (var k in data[key]) {
                                    if (k == "SaleDocDate") {
                                        // Store the date value
                                        date = data[key][k];
                                    } else if (k == "BankDropID") { // Adjust the key name based on your JSON structure
                                        // Store the BankDropId value
                                        bankDropId = data[key][k];
                                    }
                                    if (k == "SaleDocDate") {
                                        // Create a hyperlink that opens in a new tab with both date and BankDropId
                                        var url = "/park/EOD/BankDrops.aspx?SId=" + sid + "&vid=" + encodeURIComponent(data[key]["BankDropID"]); // Replace with your actual URL
                                        row1 = row1 + '<td><a href="' + url + '" target="_blank">' + date + '</a></td>';
                                    } else {
                                        row1 = row1 + '<td>' + data[key][k] + '</td>';
                                    }
                                }
                                $('#tbl_rpt tbody').append(row1 + '</tr>');
                            }
                            $("#dialog").dialog({
                                title: "Bank Drop Details",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                buttons: {
                                    "Ok": {
                                        text: 'Ok',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                },
                                modal: true
                            });
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });
                $(document).on("click", "[id*=lblReConInvId]", function (ele) {
                    var sid = '<%= Session["SId"] %>';
                    var ddlSite = $("[id*=ddlSite]");
                    var siteid = ddlSite.val();
                    if (sid == "0") {
                        sid = siteid;
                    }
                    var row = $(this).closest("tr");
                    var eid = row.find("td").eq(9).find("span").eq(0).html();
                    $.ajax({
                        type: "POST",
                        url: "/park/EOD/ConsolidateBankStatement.aspx/GetBDropInvDetail",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            $('#tbl_rpt thead').empty();
                            $('#tbl_rpt tbody').empty();
                            var data = JSON.parse(response.d);
                            $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Invoice No</label></th><th><label style="font-size:16px;">Invoice Date</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">Invoice Id</label></th></tr>');
                            row = "";
                            row1 = "";
                            var flag = 1;
                            for (var key in data) {
                                row1 = "<tr>";
                                for (var k in data[key]) {
                                    //row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                                    if (k === "InvoiceNo") {
                                        invoiceNo = data[key][k];
                                        var url = "/park/EOD/Invoice.aspx?SId=" + sid + "&VId=" + encodeURIComponent(data[key]["InvoiceID"]);
                                        row1 = row1 + '<td><a href="' + url + '" target="_blank">' + invoiceNo + '</a></td>';
                                    } else if (k === "InvoiceId") {
                                        invoiceId = data[key][k];
                                    } else {
                                        row1 = row1 + '<td>' + data[key][k] + '</td>';
                                    }
                                }
                                $('#tbl_rpt tbody').append(row1 + '</tr>');
                            }
                            $("#dialog").dialog({
                                title: "Invoice Details",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                buttons: {
                                    "Ok": {
                                        text: 'Ok',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                },
                                modal: true
                            });
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });
                $(document).on("click", "[id*=lblReConInvReturnId]", function (ele) {
                    var row = $(this).closest("tr");
                    var eid = row.find("td").eq(10).find("span").eq(0).html();
                    $.ajax({
                        type: "POST",
                        url: "/park/EOD/ConsolidateBankStatement.aspx/GetBDropInvRetDetail",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            $('#tbl_rpt thead').empty();
                            $('#tbl_rpt tbody').empty();
                            var data = JSON.parse(response.d);
                            $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Invoice No</label></th><th><label style="font-size:16px;">Invoice Date</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">Invoice Id</label></th></tr>');
                            row = "";
                            row1 = "";
                            var flag = 1;
                            for (var key in data) {
                                row1 = "<tr>";
                                for (var k in data[key]) {
                                    row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                                }
                                $('#tbl_rpt tbody').append(row1 + '</tr>');
                            }
                            $("#dialog").dialog({
                                title: "Return Invoice Details",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                buttons: {
                                    "Ok": {
                                        text: 'Ok',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                },
                                modal: true
                            });
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });

                $(document).on("click", "[id*=iToBank]", function (ele) {
                    if ($("#divSearch").length) { $('#divSearch').hide(); }
                    var sid = '<%= Session["SId"] %>';
                    var ddlSite = $("[id*=ddlSite]");
                    var siteid = ddlSite.val();
                    if (sid == "0") {
                        sid = siteid;
                    }
                    var row = $(this).closest("tr");
                    var date = $(row[0].cells[2]).find("span").text().trim(); // e.g., "02-Apr-2025"
                    var eid = row.find("td").eq(16).find("span").eq(0).html() + "|" + date + "|" + sid;

                    $.ajax({
                        type: "POST",
                        url: "/park/EOD/ConsolidateBankStatement.aspx/GetToBank",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            var result = JSON.parse(response.d);
                            var banks = result.Banks;
                            var transactions = result.Transactions;

                            // Clear old data
                            $('#tbl_rpt thead, #tbl_rpt tbody, #tbl_trans thead, #tbl_trans tbody').empty();

                            // Render Bank Table
                            $('#tbl_rpt thead').append('<tr><th>Select</th><th>Site Name</th><th>Bank Name</th><th>Account No</th><th>SiteId</th></tr>');
                            banks.forEach(function (bank) {
                                var row = '<tr><td><input type="radio" name="bankinfo"></td>';
                                row += `<td>${bank.SiteName}</td><td>${bank.BankName}</td><td>${bank.AcNo}</td><td>${bank.SiteId}</td></tr>`;
                                $('#tbl_rpt tbody').append(row);
                            });

                            // Render Transaction Table
                            $('#tbl_trans thead').append('<tr><th>Select</th><th>Transaction Date</th><th>Description</th><th>Total Amount</th><th>To Bank</th></tr>');
                            transactions.forEach(function (txn) {
                                var row = `<tr><td><input type="radio" name="Transinfo"></td><td>${txn.TransactionDate}</td><td>${txn.Description}</td><td>${txn.TotalAmt}</td><td>${txn.ToBank}</td></tr>`;
                                $('#tbl_trans tbody').append(row);
                            });

                            // Show and setup Search Box (standardized)
                            $('#divSearch').show();
                            $('#searchInput').val('').off("keyup").on("keyup", function () {
                                var value = $(this).val().toLowerCase();
                                $("#tbl_rpt tbody tr, #tbl_trans tbody tr").filter(function () {
                                    $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
                                });
                            });

                            // Open dialog for selection
                            $("#dialog").dialog({
                                title: "Bank Name",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                buttons: {
                                    "Match": {
                                        text: 'Match',
                                        class: 'btn btn-primary',
                                        click: function () {
                                            var bdid = "";
                                            $("#tbl_rpt input[type=radio]:checked").each(function () {
                                                var this_row = $(this).closest("tr")[0];
                                                bdid = this_row.cells[4].innerHTML;
                                                bdid += "|" + this_row.cells[2].innerHTML;
                                            });
                                            $("#tbl_trans input[type=radio]:checked").each(function () {
                                                var this_row = $(this).closest("tr")[0];
                                                bdid = this_row.cells[4].innerHTML;
                                                bdid += "|" + this_row.cells[2].innerHTML;
                                            });
                                            var eids = eid + "|" + bdid;
                                            $.ajax({
                                                type: "POST",
                                                url: "/park/EOD/ConsolidateBankStatement.aspx/ConsoToBank",
                                                data: '{eid: "' + eids + '" }',
                                                contentType: "application/json; charset=utf-8",
                                                dataType: "json",
                                                success: function (response) {
                                                    $("#dialog").dialog("close");
                                                    alert('This Record Successfully Reconciled');
                                                    location.reload();
                                                },
                                                error: function (response) {
                                                    alert(response.responseText);
                                                }
                                            });
                                        }
                                    },
                                    "Cancel": {
                                        text: 'Cancel',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                },
                                modal: true
                            });
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });
                });

                $(document).on("click", "[id*=iFrBank]", function (ele) {
                    if ($("#divSearch").length) { $('#divSearch').hide(); }
                    var sid = '<%= Session["SId"] %>';
                    var ddlSite = $("[id*=ddlSite]");
                    var siteid = ddlSite.val();
                    if (sid == "0") {
                        sid = siteid;
                    }
                    var row = $(this).closest("tr");
                    var date = $(row[0].cells[2]).find("span").text().trim(); // e.g., "02-Apr-2025"
                    var eid = row.find("td").eq(16).find("span").eq(0).html() + "|" + date + "|" + sid;

                    $.ajax({
                        type: "POST",
                        url: "/park/EOD/ConsolidateBankStatement.aspx/GetFrBank",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            var result = JSON.parse(response.d);
                            var banks = result.Banks;
                            var transactions = result.Transactions;

                            // Clear old data
                            $('#tbl_rpt thead, #tbl_rpt tbody, #tbl_trans thead, #tbl_trans tbody').empty();

                            // Render Bank Table
                            $('#tbl_rpt thead').append('<tr><th>Select</th><th>Site Name</th><th>Bank Name</th><th>Account No</th><th>SiteId</th></tr>');
                            banks.forEach(function (bank) {
                                var row = '<tr><td><input type="radio" name="bankinfo"></td>';
                                row += `<td>${bank.SiteName}</td><td>${bank.BankName}</td><td>${bank.AcNo}</td><td>${bank.SiteId}</td></tr>`;
                                $('#tbl_rpt tbody').append(row);
                            });

                            // Render Transaction Table
                            $('#tbl_trans thead').append('<tr><th>Select</th><th>Transaction Date</th><th>Description</th><th>Total Amount</th><th>To Bank</th></tr>');
                            transactions.forEach(function (txn) {
                                var row = `<tr><td><input type="radio" name="Transinfo"></td><td>${txn.TransactionDate}</td><td>${txn.Description}</td><td>${txn.TotalAmt}</td><td>${txn.ToBank}</td></tr>`;
                                $('#tbl_trans tbody').append(row);
                            });

                            // Show and setup Search Box (standardized)
                            $('#divSearch').show();
                            $('#searchInput').val('').off("keyup").on("keyup", function () {
                                var value = $(this).val().toLowerCase();
                                $("#tbl_rpt tbody tr, #tbl_trans tbody tr").filter(function () {
                                    $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
                                });
                            });

                            // Open dialog for selection
                            $("#dialog").dialog({
                                title: "Bank Name",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                buttons: {
                                    "Match": {
                                        text: 'Match',
                                        class: 'btn btn-primary',
                                        click: function () {
                                            var bdid = "";
                                            $("#tbl_rpt input[type=radio]:checked").each(function () {
                                                var this_row = $(this).closest("tr")[0];
                                                bdid = this_row.cells[4].innerHTML;
                                                bdid += "|" + this_row.cells[2].innerHTML;
                                            });
                                            $("#tbl_trans input[type=radio]:checked").each(function () {
                                                var this_row = $(this).closest("tr")[0];
                                                bdid = this_row.cells[4].innerHTML;
                                                bdid += "|" + this_row.cells[2].innerHTML;
                                            });
                                            var eids = eid + "|" + bdid;
                                            $.ajax({
                                                type: "POST",
                                                url: "/park/EOD/ConsolidateBankStatement.aspx/ConsofrBank",
                                                data: '{eid: "' + eids + '" }',
                                                contentType: "application/json; charset=utf-8",
                                                dataType: "json",
                                                success: function (response) {
                                                    $("#dialog").dialog("close");
                                                    alert('This Record Successfully Reconciled');
                                                    location.reload();
                                                },
                                                error: function (response) {
                                                    alert(response.responseText);
                                                }
                                            });
                                        }
                                    },
                                    "Cancel": {
                                        text: 'Cancel',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                },
                                modal: true
                            });
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });
                });

                $(document).on("click", "[id*=iDiReconcile]", function (ele) {
                    var row = $(this).closest("tr");
                    if ($("#divamt").length) {
                        $("#divamt").hide();
                    }
                    var eid = row.find("td").eq(16).find("span").eq(0).html();
                    $.ajax({
                        type: "POST",
                        url: "/park/EOD/ConsolidateBankStatement.aspx/DiReconcile",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            //$("#dialog").dialog("close");
                            alert('This Record Successfully Reconciled');
                            location.reload();
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });
                });
                $(document).on("click", "[id*=iDisputedTrans]", function (ele) {
                    var row = $(this).closest("tr");
                    if ($("#divamt").length) {
                        $("#divamt").hide();
                    }
                    var eid = row.find("td").eq(16).find("span").eq(0).html();
                    $.ajax({
                        type: "POST",
                        url: "/Park/EOD/ConsolidateBankStatement.aspx/DisputedTrans",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            //$("#dialog").dialog("close");
                            alert('This Record Successfully Reconciled');
                            location.reload();
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });
                });
                $(document).on("click", "[id*=iSattlement]", function (ele) {
                    if ($("#divSearch").length) { $('#divSearch').hide(); }
                    var sid = '<%= Session["SId"] %>';
                    var ddlSite = $("[id*=ddlSite]");
                    var siteid = ddlSite.val();
                    if (sid == "0") {
                        sid = siteid;
                    }
                    $("#divamt").hide();
                    var row = $(this).closest("tr");
                    var eids = row.find("td").eq(16).find("span").eq(0).html();
                    var todt = row.find("td").eq(2).find("span").eq(0).html();
                    var eid = eids + "|" + todt + "|" + sid;
                    $.ajax({
                        type: "POST",
                        url: "/Park/EOD/ConsolidateBankStatement.aspx/GetSattlement",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            $('#tbl_rpt thead').empty();
                            $('#tbl_rpt tbody').empty();
                            var data = JSON.parse(response.d);
                            $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Settlement Date</label></th><th><label style="font-size:16px;">Settlement Amount</label></th><th><label style="font-size:16px;">Site</label></th><th><label style="font-size:16px;">Settlement Id</label></th></tr>');
                            var row = "";
                            var row1 = "";
                            var tid = 0;
                            for (var key in data) {
                                var isReconciled = data[key]["ReconcileStatus"] == "1";
                                if (isReconciled) {
                                    row1 = "<tr><td><span class='label label-success'>Reconciled</span></td>";
                                } else {
                                    row1 = "<tr><td><input type='checkbox' id='chk1' onclick='calculateAmount()'></td>";
                                }

                                var settlementId = data[key]["ParkTenderID"];
                                var url = "../EOD/ElectronicSettlement_PDI.aspx?sid=" + sid + "&tid=" + encodeURIComponent(settlementId);

                                row1 += '<td>' + data[key]["SaleDocDate"] + '</td>';
                                row1 += '<td>' + data[key]["FInalSettlement"] + '</td>';
                                row1 += '<td>' + data[key]["SiteName"] + '</td>';
                                row1 += '<td><a href="' + url + '" target="_blank">' + settlementId + '</a></td>';

                                $('#tbl_rpt tbody').append(row1 + '</tr>');
                            }
                            $('#divSearch').show();
                            $('#searchInput').val('').off("keyup").on("keyup", function () {
                                var value = $(this).val().toLowerCase();
                                $("#tbl_rpt tbody tr").filter(function () {
                                    $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
                                });
                            });
                            $("#dialog").dialog({
                                title: "Settlement Details",
                                maxWidth: 720,
                                maxHeight: 400,
                                width: 720,
                                height: 400,
                                create: function () {
                                    $(this).closest(".ui-dialog").find(".ui-dialog-buttonpane")
                                        .prepend('<div style="float:left; padding: 10px;" id=divamt>Total Amount: $<span id="lbltotalamount">0.00</span></div>');
                                },
                                buttons: [
                                    {
                                        text: 'Match',
                                        class: 'btn btn-primary',
                                        click: function () {
                                            var amt = 0.00;
                                            var bdid = "";
                                            $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                                                var this_row = $(this).closest("tr")[0];
                                                var _Site = this_row.cells[1].innerHTML;
                                                var _VNo = this_row.cells[2].innerHTML;
                                                var _Amt = this_row.cells[2].innerHTML;
                                                var _bid = this_row.cells[4].textContent;
                                                amt = parseFloat(amt) + parseFloat(_Amt);
                                                if (bdid == "") {
                                                    bdid = _bid;
                                                } else {
                                                    bdid = bdid + "," + _bid;
                                                }
                                            });
                                            eids = eids + "|" + amt + "|" + bdid,
                                                $.ajax({
                                                    type: "POST",
                                                    url: "/park/EOD/ConsolidateBankStatement.aspx/ConsoSattlement",
                                                    data: JSON.stringify({ eid: eids }),
                                                    contentType: "application/json; charset=utf-8",
                                                    dataType: "Json",
                                                    success: function (response) {
                                                        $("#dialog").dialog("close");
                                                        alert('This Record Successfully Reconciled');
                                                        location.reload();
                                                    },
                                                    failure: function (response) {
                                                        alert(response.responseText);
                                                    },
                                                    error: function (response) {
                                                        alert(response.responseText);
                                                    }
                                                });
                                        }
                                    },
                                    {
                                        text: 'Cancel',
                                        class: 'btn btn-default',
                                        click: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                ],
                                modal: true
                            });
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });
                });

                function calculateAmount() {
                    var amt = 0.00;
                    $("#divamt").show();
                    $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                        var this_row = $(this).closest("tr")[0];
                        var _Amt = this_row.cells[2].innerHTML;
                        amt = parseFloat(amt) + parseFloat(_Amt);
                    });
                    $('#lbltotalamount').text(amt.toFixed(2));
                }
                function calculateVendorAmount() {
                    var amt = 0.00;
                    $("#vdivamt").show();
                    $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                        var this_row = $(this).closest("tr")[0];
                        var _Amt = this_row.cells[4].innerHTML;
                        amt = parseFloat(amt) + parseFloat(_Amt);
                    });
                    $('#lblvtotalamount').text(amt.toFixed(2));
                }
                $(document).on("click", "[id*=iClearDisputed]", function (ele) {
                    var row = $(this).closest("tr");
                    var eid = row.find(".hfSNo").html();

                    eid = eid;// + "|" + Crretid;
                    $.ajax({
                        type: "POST",
                        url: "/Park/EOD/ConsolidateBankStatement.aspx/ClearDisputed",
                        data: '{eid: "' + eid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "Json",
                        success: function (response) {
                            alert('This Record Successfully Unreconciled');
                            location.reload();
                        },
                        failure: function (response) {
                            alert(response.responseText);
                        },
                        error: function (response) {
                            alert(response.responseText);
                        }
                    });

                });
            </script>
        </asp:Content>