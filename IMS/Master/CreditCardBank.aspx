<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CreditCardBank.aspx.cs" Inherits="IMS.Master.CreditCardBank" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Credit Account Master</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <form class="form-horizontal">
                        <div class="box box-primary">
                            <div class="box-header with-border">
                                <h3 class="box-title">Credit Account Master</h3>
                            </div>

                            <div class="box-body">

                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Bank</span>
                                       <%-- <asp:TextBox ID="txtBank" runat="server" class="form-control"></asp:TextBox>--%>
                                        <asp:DropDownList ID="ddlBank" runat="server" class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtBankId" runat="server" class="form-control" ReadOnly="true" Style="display: none;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Credit Account Name</span>
                                        <asp:TextBox ID="txtBankName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="box-body">
                                <div class="col-sm-12">
                                    <div class="input-group">
                                        <span class="input-group-addon">Address</span>
                                        <asp:TextBox ID="txtAddress" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="box-body">
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Account No</span>
                                        <asp:TextBox ID="txtAccountNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Transit No</span>
                                        <asp:TextBox ID="txtTransitNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Branch No</span>
                                        <asp:TextBox ID="txtBranchNumber" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <br />
                        </div>
                        <div class="box-footer">
                            <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary pull-left"
                                OnClick="btnAdd_Click"></asp:Button>
                            <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"
                                Style="display: none;"></asp:Button>
                            <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" Style="display: none;" Visible="false"
                                OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                            &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                        </div>
                        <div class="box-body">
                            <div class="col-sm-6">
                                <asp:GridView ID="gvBank" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                    OnRowCommand="gvBank_RowCommand">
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
                                        <asp:TemplateField HeaderText="Bank Id" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBankId" runat="server" Text='<%# Eval("BankId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Bank">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBankNm" runat="server" Text='<%# Eval("Bank") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Bank Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBranch" runat="server" Text='<%# Eval("BankName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Address">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAddress" runat="server" Text='<%# Eval("Address") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Account No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAccountNo" runat="server" Text='<%# Eval("AcNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transit No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTransitNo" runat="server" Text='<%# Eval("TransitNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Branch No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBranchNo" runat="server" Text='<%# Eval("BranchNumber") %>'></asp:Label>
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
        </section>
    </div>

</asp:Content>
