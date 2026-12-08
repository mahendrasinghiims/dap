<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="UploadFormat.aspx.cs" Inherits="IMS.Master.UploadFormat" %>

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
                <li class="active">Upload Format</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Upload Format Master</h3>
                        </div>
                        <div class="box-body">
                            <div class="col-sm-4">
                                <div class="input-group">
                                    <span class="input-group-addon">Upload Format</span>
                                    <asp:TextBox ID="txtUploadFormat" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                    <asp:HiddenField ID="hfUploadID" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="box-footer">
                            <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
                            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-info" OnClick="btnUpdate_Click" Style="display: none;" />
                            <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click" Style="display: none;" OnClientClick="return confirm('Are you sure you want to delete?');" />
                        </div>
                        <div class="box-body">
                            <div class="col-sm-6">
                                <asp:GridView ID="gvUploadFormat" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped" OnRowCommand="gvUploadFormat_RowCommand">
                                    <EmptyDataTemplate>
                                        <div class="text-center">No record found</div>
                                    </EmptyDataTemplate>
                                    <Columns>
                                        <asp:TemplateField HeaderText="#">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbSelect" runat="server" CommandName="Select" CommandArgument='<%# Container.DataItemIndex %>'>Select</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Upload Id" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUploadID" runat="server" Text='<%# Eval("UploadID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Upload Format">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUploadFormat" runat="server" Text='<%# Eval("UploadFormat") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
