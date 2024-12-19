<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ChatDoc.aspx.cs" Inherits="IMS.EOD.ChatDoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Miscellaneous Documents </li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Miscellaneous Documents</h3>

                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group date">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="box box-warning">
                                    <div class="box-header with-border" style="color: #F39C12">
                                        <h3 class="box-title">
                                            <b>Miscellaneous Documents</b></h3>
                                        &nbsp;&nbsp;
                                    </div>
                                    <div class="box-header with-border">
                                        <ul>
                                            <li style="color: #DD4B39"></li>

                                        </ul>
                                    </div>
                                    <asp:GridView ID="gvMisc" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                        class="table table-bordered" ShowHeader="true"
                                        OnRowCommand="gvMisc_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMiscSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="EOD File Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMiscFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Physical File Name">
                                                <ItemTemplate>
                                                    <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                        <asp:Label ID="lblMiscPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                    </a>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:FileUpload ID="fuMisc" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Remarks">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMiscDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtMiscDesc" runat="server" class="form-control"></asp:TextBox>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnMiscDel" runat="server" Text="X" class="btn-danger" CommandName="MSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Button ID="btnMiscAttach" runat="server" Text="Attach" class="btn btn-warning"
                                                        OnClick="btnMiscAttach_Click" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <!-- /.box-header -->
                    </div>

                </div>

            </div>

        </section>
    </div>
</asp:Content>
