<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="AccountGroup.aspx.cs" Inherits="IMS.Master.AccountGroup" EnableEventValidation="false" %>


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
            <li class="active">Account Group</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Account Group</h3>
                    </div>
                    <form class="form-horizontal">
                    <div class="box-body">
                        <div class="col-sm-4" >
                            <div class="input-group">
                                <asp:HiddenField ID="hdfPk_AccountGroupId" runat="server" ></asp:HiddenField>
                                <span class="input-group-addon">*Account Group Type:</span>
                                <asp:DropDownList ID="ddlAccountGroupType" CssClass="form-control" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                            <div class="col-sm-4" >
                            <div class="input-group">
                                <asp:HiddenField ID="hdfPk_ParentAccountGroupId" runat="server" ></asp:HiddenField>
                                <span class="input-group-addon">*Parent Account Group:</span>
                                <asp:DropDownList ID="ddlParentAccountGroup" CssClass="form-control" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-sm-4" >
                            <div class="input-group">
                            </div>
                        </div>
                        <div class="col-sm-4" >
                            <div class="input-group">
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">*Account Group Name:</span>
                                <asp:TextBox ID="txtAccountGroupName" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="col-sm-4">
                            <div class="input-group">
                            </div>
                        </div>
                        <br />
                    </div>
                    <div class="box-footer">
                        <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary pull-left" OnClick="btnAdd_Click"></asp:Button>
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" 
                            Style="display: none;"></asp:Button>
                        <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" OnClick="btnDel_Click">
                        </asp:Button>
                        &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                    </div>
                    <div class="box-body">
                        <hr />
                        <div class="row">
                             <div class="col-sm-4" style="float:right;">
                            <div class="input-group" >
                                   <span class="input-group-addon">Search:</span>
                                <asp:TextBox ID="txtSearch" runat="server" class="form-control" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                            </div>
                        </div>
                        </div>
                        <div>
                            <asp:GridView ID="gvAccountGroup" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                OnRowCommand="gvAccountGroup_RowCommand">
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
                                            <asp:Label ID="lblAccountGroupId" runat="server"  Text='<%# Eval("AccountGroupId") %>'></asp:Label>
                                            <asp:Label ID="lblAccountGroupTypeId" runat="server" Text='<%# Eval("AccountGroupTypeId") %>'></asp:Label>
                                            <asp:Label ID="lblParentGroupId" runat="server" Text='<%# Eval("ParentGroupId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Account Group Type Name" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblAccountGroupTypeName" runat="server" Text='<%# Eval("AccountGroupTypeName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Parent Account Group">
                                        <ItemTemplate>
                                            <asp:Label ID="lblParentGroupName" runat="server" Text='<%# Eval("ParentGroupName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Account Group">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAccountGroupName" runat="server" Text='<%# Eval("AccountGroupName") %>'></asp:Label>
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
