<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SkipSale.aspx.cs" Inherits="IMS.EOD.SkipSale" %>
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
                <li class="active">Skip Sale List</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Skip Sale List</h3>
                        </div>
                        <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;">
                            <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                <ItemTemplate>
                                    <table class="table">
                                        <tr>
                                            <td colspan="2">
                                                <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                    <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </asp:DataList>
                        </asp:Panel>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b8" runat="server" style="color: red; font-size: 14px">*</b> Skip Sale Form EOD Reconcillation</span>
                                        <asp:TextBox ID="txtSkipSaleReco" runat="server" Text="0" class="form-control" AutoPostBack="True" OnTextChanged="txtSkipSaleReco_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b9" runat="server" style="color: red; font-size: 14px">*</b>Skip Sale From Portal</span>
                                        <asp:TextBox ID="txtSkipSaleportal" Text="0" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txtSkipSaleportal_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">Difference
                                        </span>
                                        <asp:TextBox ID="txtDifference" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b5" runat="server" style="color: red; font-size: 14px">*</b>Skip Settlement</span>
                                        <asp:TextBox ID="txtSkipSettlement" runat="server" Text="0" class="form-control pull-right" AutoPostBack="True" OnTextChanged="txtSkipSettlement_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b6" runat="server" style="color: red; font-size: 14px">*</b> Difference In Settlement</span>
                                        <asp:TextBox ID="txtDiffInsettlement" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b1" runat="server" style="color: red; font-size: 14px">*</b> Entry Date</span>
                                        <asp:TextBox ID="txtEntryDate" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                
                            </div>
                            <div class="clearfix">&nbsp;</div>                           

                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                    Text="Save" OnClick="btnSubmit_Click" ValidationGroup="save"></asp:Button>                                
                            </div>

                            <div class="col-md-12">
                                <asp:GridView ID="grdSkipSalelist" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                    AllowPaging="True" OnPageIndexChanging="grdSkipSalelist_PageIndexChanging">
                                    <Columns>                                        
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Skip Sale Form EOD Reconcillation">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSkipSaleFormEODReconcillation" runat="server" Text='<%# Eval("SkipSalefromReconcillation") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Skip Sale From Portal">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSkipSaleFromPortal" runat="server" Text='<%# Eval("SkipSaleFromPortal") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Difference">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDifference" runat="server" Text='<%# Eval("SkipSaleDiff") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Skip Settlement" DataField="SkipSettlement" />                                        
                                        <asp:BoundField HeaderText=" Difference In Settlement" DataField="DiffSettlement" />                                       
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
