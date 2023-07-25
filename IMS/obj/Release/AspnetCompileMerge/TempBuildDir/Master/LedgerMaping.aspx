<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="LedgerMaping.aspx.cs" Inherits="IMS.Master.LedgerMaping" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Account Group</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Account Group</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <asp:HiddenField ID="hdfPk_FormName" runat="server"></asp:HiddenField>
                                        <span class="input-group-addon">*Form Name:</span>
                                        <asp:DropDownList ID="ddlFormName" CssClass="form-control" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Debit Account Group Name</span>
                                        <asp:DropDownList ID="ddlAccountGroup" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlAccountGroup_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <asp:HiddenField ID="hdfPk_AccountGroupId" runat="server"></asp:HiddenField>
                                        <span class="input-group-addon">*Debit Account:</span>
                                        <asp:DropDownList ID="ddlDebitAccount" CssClass="form-control" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Credit Account Group Name</span>
                                        <asp:DropDownList ID="ddlCredit" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlCredit_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <asp:HiddenField ID="hdfPk_ParentAccountGroupId" runat="server"></asp:HiddenField>
                                        <span class="input-group-addon">*Credit Account:</span>
                                        <asp:DropDownList ID="ddlCreditAccount" CssClass="form-control" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <br />
                            </div>
                            <div class="box-footer">
                                <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary pull-left" OnClick="btnAdd_Click"></asp:Button>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info"
                                    OnClick="btnUpdate_Click"></asp:Button>
                                <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" OnClick="btnDel_Click"></asp:Button>

                            </div>
                            <div class="box-body">
                                <hr />
                                <div class="row">
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Search:</span>
                                            <asp:TextBox ID="txtSearch" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="input-group">
                                            <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn btn-primary pull-left" OnClick="btnSearch_Click"></asp:Button>
                                        </div>
                                    </div>
                                </div>
                                <div>
                                    <asp:GridView ID="gvLedgerMapingList" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                        OnRowCommand="gvLedgerMapingList_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="#">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%# Container.DataItemIndex %>'>Select</asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Account Group Info" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblLedgerMapingID" runat="server" Text='<%# Eval("LedgerMapingID") %>'></asp:Label>
                                                    <asp:Label ID="lblCrLedgerID" runat="server" Text='<%# Eval("CrLedgerID") %>'></asp:Label>
                                                    <asp:Label ID="lblDrLedgerID" runat="server" Text='<%# Eval("DrLedgerID") %>'></asp:Label>
                                                    <asp:Label ID="lblFormID" runat="server" Text='<%# Eval("FormID") %>'></asp:Label>
                                                    <asp:Label ID="lblCrGroupId" runat="server" Text='<%# Eval("CrAccountGroupId") %>'></asp:Label>
                                                    <asp:Label ID="lblDrGroupId" runat="server" Text='<%# Eval("DrAccountgroupId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Form Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFormName" runat="server" Text='<%# Eval("FormName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Debit Ledger">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDebitLedger" runat="server" Text='<%# Eval("DebitLedger") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Credit Ledger">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCreditLedger" runat="server" Text='<%# Eval("CreditLedger") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="col-sm-6">
                                </div>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
