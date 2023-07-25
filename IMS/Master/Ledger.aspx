<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="Ledger.aspx.cs" Inherits="IMS.Master.Ledger" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Ledger Master</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Ledger Master</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <asp:HiddenField ID="hdfPk_LedgerId" runat="server"></asp:HiddenField>
                                        <span class="input-group-addon">Account Group:</span>
                                        <asp:DropDownList ID="ddlAccountGroup" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlAccountGroup_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Account Group:</span>
                                        <asp:DropDownList ID="ddlSubAccountGroup" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSubAccountGroup_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                         <span class="input-group-addon">Sub Sub Account Group:</span>
                                        <asp:DropDownList ID="ddlSubSubAccountGroup" CssClass="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSubSubAccountGroup_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <%--<span class="input-group-addon">Ledger Account No.:</span>
                                        <asp:TextBox ID="txtLedgerAccountNo" runat="server" class="form-control"></asp:TextBox>--%>
                                        <span class="input-group-addon">Ledger Account Name.:</span>
                                        <asp:DropDownList ID="ddlLedger" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlLedger_SelectedIndexChanged"></asp:DropDownList>

                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Ledger Account No:</span>
                                        <asp:TextBox ID="txtLedgerAccountNo" runat="server" class="form-control" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                    </div>
                                </div>
                                <br />

                            </div>
                            <div class="box-body">
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Ledger Opening Amount:</span>
                                        <asp:TextBox ID="txtLedgerOpeningAmount" runat="server" class="form-control" Text="0" TextMode="Number" Style="text-align: right;" MaxLength="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <table style="width: 100%;display:none;" >
                                            <tr>
                                                <td style="width: 80px;">
                                                    <asp:RadioButton ID="rdbDebit" runat="server" GroupName="ledgerCreditDebit" Text="Debit" CssClass="radio-inline" />
                                                </td>
                                                <td style="width: 50px;">
                                                    <asp:RadioButton ID="rdbCredit" runat="server" GroupName="ledgerCreditDebit" Text="Credit" CssClass="radio-inline" />
                                                </td>
                                            </tr>
                                        </table>


                                    </div>
                                </div>

                            </div>

                            <div class="box-footer">
                                <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary pull-left" OnClick="btnAdd_Click"></asp:Button>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info"
                                    Style="display: none;"></asp:Button>
                                <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" OnClick="btnDel_Click"></asp:Button>
                                &nbsp;&nbsp;
                       
                                <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                            </div>
                            <div class="box-body">
                                <hr />
                                <div class="row">
                                    <div class="col-sm-4" style="float: right;">
                                        <div class="input-group">
                                            <span class="input-group-addon">Search:</span>
                                            <asp:TextBox ID="txtSearch" runat="server" class="form-control" OnTextChanged="txtSearch_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div>
                                    <asp:GridView ID="gvLedger" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                        OnRowCommand="gvLedger_RowCommand">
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
                                            <asp:TemplateField HeaderText="Account Group Name" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAccountGroupName" runat="server" Text='<%# Eval("AccountGroupName") %>'></asp:Label>
                                                    <asp:Label ID="lblLedgerId" runat="server" Text='<%# Eval("LedgerId") %>'></asp:Label>
                                                    <%--<asp:HiddenField ID="lblLedgerId" runat="server" value='<%# Eval("LedgerId") %>'></asp:HiddenField>--%>
                                                    <asp:Label ID="hdfAccountGroupId" runat="server" Text='<%# Eval("AccountGroupId") %>'></asp:Label>
                                                    <asp:Label ID="hdnSubAccountId" runat="server" Text='<%# Eval("SubAccountGroupID") %>'></asp:Label>
                                                    <asp:Label ID="hdnSubSubAccountId" runat="server" Text='<%# Eval("SubSubAccountGroupID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Ledger Account No.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblLedgerAccountNo" runat="server" Text='<%# Eval("LedgerAccount") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Ledger Account Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblLedgerAccountName" runat="server" Text='<%# Eval("LedgerAccountName") %>'></asp:Label>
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
