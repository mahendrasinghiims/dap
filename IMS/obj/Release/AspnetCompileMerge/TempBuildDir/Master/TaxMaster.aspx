<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="TaxMaster.aspx.cs" Inherits="IMS.Master.TaxMaster" %>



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
            <li class="active">Tax Master</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Tax Master</h3>
                    </div>
                    <form class="form-horizontal">
                    <div class="box-body">
                        <div class="col-sm-6" >
                            <div class="input-group">
                                <asp:HiddenField ID="hdfPk_TaxId" runat="server" ></asp:HiddenField>
                                <span class="input-group-addon">
                                    <span style="color:red;font-size:16px;font-weight:700">*</span>
                                    Tax Name :</span>
                                <asp:TextBox ID="txtTaxName" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="input-group">
                                <span class="input-group-addon"><span style="color:red;font-size:16px;font-weight:700">*</span>
                                    Value(%) :</span>
                                <asp:TextBox ID="txtValue" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                    </div>
                    <div class="box-footer">
                        <asp:Button ID="btnSave" runat="server" Text="Save" class="btn btn-primary pull-left" OnClick="btnSave_Click"></asp:Button>
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnSave_Click"
                            Style="display: none;"></asp:Button>
                        <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger">
                        </asp:Button>
                        &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                    </div>
                    <div class="box-body">
                        <hr />
                        
                        <div>
                            <asp:GridView ID="grdTax" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                OnRowCommand="grdTax_RowCommand">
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
                                    <asp:TemplateField HeaderText="Tax Info" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxId" runat="server"  Text='<%# Eval("TaxId") %>'></asp:Label>
                                            
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Tax Name" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxName" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Value(%)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValue" runat="server" Text='<%# Eval("StrValue") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                </Columns>
                            </asp:GridView>
                        </div>
              
                    </div>
                    </form>
                </div>
            </div>
        </div>
        </section>
    </div>
</asp:Content>
