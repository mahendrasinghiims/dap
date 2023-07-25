<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="FormMaster.aspx.cs" Inherits="IMS.Master.FormMaster" EnableEventValidation="false" %>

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
                <li class="active">Brand</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Form Master</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div class="col-sm-4" style="display: none;">
                                    <div class="input-group">
                                        <span class="input-group-addon">Form Id</span>
                                        <asp:TextBox ID="txtFormId" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Form Name</span>
                                        <asp:TextBox ID="txtFormName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                    </div>
                                </div>
                                <br />
                                <br />


                                <div class="col-sm-12">
                                    <asp:Button ID="btnAdd" runat="server" Text="Add"
                                        class="btn btn-primary pull-left" OnClick="btnAdd_Click"></asp:Button>
                                    <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info"
                                        OnClick="btnUpdate_Click" Style="display: none;"></asp:Button>
                                    <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" Style="display: none;"
                                        OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                                    &nbsp;&nbsp;
                                    <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;" Visible="false"></asp:Label>
                                </div>

                                <div class="col-sm-6">
                                    <asp:GridView ID="gvForm" runat="server" AutoGenerateColumns="false"
                                        class="table table-bordered table-striped" OnRowCommand="gvForm_RowCommand">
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
                                            <asp:TemplateField HeaderText="Form Id" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFormId" runat="server" Text='<%# Eval("FormId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Form Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFormName" runat="server" Text='<%# Eval("FormName") %>'></asp:Label>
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
