<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ItemOpeningBalance.aspx.cs" Inherits="IMS.Master.ItemOpeningBalance" %>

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
            <li class="active">Item Opening Balance</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Item Opening Balance</h3>
                    </div>
                    <form class="form-horizontal">
                        <center>
                                <div style="width:30%;">
                                      <div class="input-group">
                                         <span class="input-group-addon">As On:</span>
                                          <asp:TextBox ID="txtAsOnDate" runat="server" class="form-control" ClientIDMode="Static"></asp:TextBox>
                                      </div>
                                  </div>
                            </center>
                        <hr />
                  
                    <div class="box-body">
                        <div class="col-sm-4" >
                            <div class="input-group">
                                <span class="input-group-addon">Category:</span>
                                <asp:DropDownList ID="ddlCategory" CssClass="form-control" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" ></asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4" >
                            <div class="input-group">
                            </div>
                        </div>
                        <div class="col-sm-4">
                               <div class="input-group">
                                <span class="input-group-addon">Sub Category:</span>
                                <asp:DropDownList ID="ddlSubCategory" CssClass="form-control" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlSubCategory_SelectedIndexChanged" ></asp:DropDownList>
                                
                            </div>
                        </div>
                       
                        <br />
                   
                    </div>
                             
                    <div class="box-footer">
                        <asp:Button ID="btnSave" runat="server" Text="Save" class="btn btn-primary pull-left" OnClick="btnSave_Click"></asp:Button>
                        &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: green; font-weight: bold;"></asp:Label>
                    </div>
                    <div class="box-body">
                        <hr />
                        <div class="row">
                             <div class="col-sm-4" style="float:right;">
                            <div class="input-group" >
                                   <span class="input-group-addon">Search:</span>
                                <asp:TextBox ID="txtSearch" runat="server" class="form-control" AutoPostBack="true"
                                  OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                            </div>
                        </div>
                        </div>
                        <div>
                            <asp:GridView ID="gvItems" OnRowDataBound="gvItems_RowDataBound" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItemId" runat="server"  Text='<%# Eval("Pk_ItemId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStockPointId" runat="server"  Text='<%# Eval("StockPointId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItemName" runat="server"  Text='<%# Eval("Item") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="UOM">
                                        <ItemTemplate>
                                             <%--<asp:DropDownList ID="ddlUOM" runat="server" AutoPostBack="true" OnSelectedIndexChanged="SelectedIndexChanged" CssClass="select2 form-control custom-select"></asp:DropDownList>--%>
                                            <asp:Label ID="lblUOMName" Text='<%# Eval("UOMName") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="UOM Value">
                                        <ItemTemplate>
                                            <asp:Label ID="txtInventoryUOM" Text='<%# Eval("UOMValue") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCompoundValue" runat="server"  Text='<%# Eval("UOMCompoundValue") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUOMId" runat="server"  Text='<%# Eval("UOMId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="StockPoint Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStockPointName" runat="server"  Text='<%# Eval("StockPointName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Opening Amount">
                                        <ItemTemplate>
                                            <asp:TextBox ID="lblItemQuantity" runat="server" class="form-control" Text='<%# Eval("ItemQuantity") %>'></asp:TextBox>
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
    <script>
        $(function () {
            //Date picker
            $('#txtAsOnDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>
