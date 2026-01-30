<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AccountMaster.aspx.cs" Inherits="IMS.Master.AccountMaster" %>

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
                <li class="active">Account Master</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Account Master</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <asp:HiddenField ID="hdfID" runat="server" />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site:</span>
                                        <asp:DropDownList ID="ddlSiteId" runat="server" CssClass="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Account No:</span>
                                        <asp:TextBox ID="txtAccountNo" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Opening Balance:</span>
                                        <asp:TextBox ID="txtAccountOpeningBalance" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Opening Date:</span>
                                        <asp:TextBox ID="txtAccountOpeningDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>


                            <div class="box-footer">
                                <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary pull-left" OnClick="btnAdd_Click"></asp:Button>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"
                                   ></asp:Button>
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
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lbSelect" runat="server" CommandName="SelectRow" CommandArgument='<%# Eval("ID") %>'>Select</asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="SiteId" HeaderText="Site ID" />
                                            <asp:BoundField DataField="SiteName" HeaderText="Site Name" />
                                            <asp:BoundField DataField="AccountNo" HeaderText="Account No" />
                                            <asp:BoundField DataField="AccountOpeningDate" HeaderText="Opening Date" DataFormatString="{0:yyyy-MM-dd}" />
                                            <asp:BoundField DataField="AccountOpeningBalance" HeaderText="Opening Balance" />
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
