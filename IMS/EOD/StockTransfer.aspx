<%@ Page Language="C#" MaintainScrollPositionOnPostback="true" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="StockTransfer.aspx.cs" Inherits="IMS.EOD.StockTransfer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>    
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
                <%--<small>Preview</small>--%>
      </h1>
            <ol class="breadcrumb">
                <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Stock Transfer</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Stock Transfer</h3>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;Voucher No.</span>
                                        <asp:TextBox ID="txtStockVoucherNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">

                                        <div class="input-group date">
                                            <span class="input-group-addon">Date <i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static" AutoPostBack="true" OnTextChanged="txtDate_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;Category</span>
                                        <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"
                                            class="select2 form-control custom-select">
                                        </asp:DropDownList>

                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;Items</span>
                                        <asp:DropDownList ID="ddlItem" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged"
                                            class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;UOM</span>
                                        <%--<asp:DropDownList ID="ddlUOM" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUOM_SelectedIndexChanged"
                      class="select2 form-control custom-select"></asp:DropDownList>--%>
                                        <asp:TextBox ID="txtUOMName" runat="server" class="form-control"></asp:TextBox>

                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp; </div>
                            <div class="col-md-12">
                                <div class="col-md-4" style="pointer-events: none">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;Stock In Store</span>
                                        <asp:TextBox ID="txtStoreQuantity" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;Quantity<asp:Label ID="uomName" runat="server"></asp:Label></span>
                                        <asp:TextBox ID="txtQuantity" runat="server" class="form-control" TextMode="Number"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-2">
                                    <div class="input-group">
                                        <asp:Button ID="btnAdd" CssClass="btn btn-primary" Width="90" Text="Add" runat="server" OnClick="btnAdd_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-8">
                                    <asp:GridView ID="grdItems" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-responsive table-striped"
                                        OnRowCommand="grdItems_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo" ItemStyle-Width="60">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ItemName" HeaderText="Item" ItemStyle-Width="250" />
                                            <asp:BoundField DataField="UOM" HeaderText="Unit Of Measurement" ItemStyle-Width="250" />
                                            <asp:BoundField DataField="ItemQuantityForSplitValue" HeaderText="Quantity" ItemStyle-Width="200" ItemStyle-HorizontalAlign="Center" />
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Button ID="btnDelete" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' CommandName="DeleteRow"
                                                        OnClientClick="return confirm('Are you sure! you want to delete this record?')" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;From</span>
                                        <asp:DropDownList ID="ddlFrom" runat="server" AutoPostBack="true"
                                            class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;To</span>
                                        <asp:DropDownList ID="ddlTo" runat="server" AutoPostBack="true"
                                            class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <asp:Button ID="btnShift" runat="server" CssClass="btn btn-primary" Text="Shift Item" OnClick="btnShift_Click"></asp:Button>
                                </div>
                            </div>
                        </div>

                        <div class="box-body">
                            <div class="col-md-12">
                                <asp:GridView ID="grdStockTransferDetail" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    CssClass="table table-bordered">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Voucher No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVoucherNo" runat="server" Text='<%# Eval("StockTransferVoucherNumber") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Voucher Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVoucherDate" runat="server" Text='<%# Eval("StrStockTransferVoucherDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transferred Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTransferredQuantity" runat="server" Text='<%# Eval("ItemQuantity") %>'></asp:Label>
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
    <script type="text/javascript">
        $(function () {
            $(".select2").select2();
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>

