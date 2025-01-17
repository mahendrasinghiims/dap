<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="InternalStockTransfer.aspx.cs" Inherits="IMS.EOD.InternalStockTransfer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>   
    <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">        
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>                
            </h1>
            <ol class="breadcrumb">
                <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>               
                <li class="active">External Stock Transfer</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">External Stock Transfer</h3>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;Voucher No.</span>
                                        <asp:TextBox ID="txtStockVoucherNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">

                                        <div class="input-group date">
                                            <span class="input-group-addon">Date <i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;From</span>
                                        <asp:DropDownList ID="ddlSitefrom" runat="server"
                                            class="select2 form-control custom-select" Enabled="false">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;To</span>
                                        <asp:DropDownList ID="ddlSiteTo" runat="server"
                                            class="select2 form-control custom-select">
                                        </asp:DropDownList>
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
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Category:</span>
                                        <asp:DropDownList ID="ddlSubCategory" CssClass="form-control" runat="server" AutoPostBack="true"
                                            OnSelectedIndexChanged="ddlSubCategory_SelectedIndexChanged">
                                        </asp:DropDownList>

                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <asp:Button ID="btnShift" runat="server" CssClass="btn btn-primary" Text="Shift Item" OnClick="btnShift_Click"></asp:Button>
                                </div>
                                &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: green; font-weight: bold;"></asp:Label>
                            </div>
                            <div style="text-align: right;">
                                <asp:Label ID="lblhmsg" runat="server" Text="Lotto - (Pieces) ,Tobacco -(Cartons),E-Cigratte -(Cartons)"></asp:Label>
                            </div>
                            <div class="col-md-12">
                                <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemId" runat="server" Text='<%# Eval("Pk_ItemId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item Name" ItemStyle-Width="380">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemName" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="UOM" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <%--<asp:DropDownList ID="ddlUOM" runat="server" AutoPostBack="true" OnSelectedIndexChanged="SelectedIndexChanged" CssClass="select2 form-control custom-select"></asp:DropDownList>--%>
                                                <asp:Label ID="lblUOMName" Text='<%# Eval("UOMName") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM Conversion" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="txtInventoryUOM" Text='<%# Eval("UOMValue") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCompoundValue" runat="server" Text='<%# Eval("UOMCompoundValue") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOMId" runat="server" Text='<%# Eval("UOMId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Today(Stock Transferred)" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVoucherQuantity" runat="server" Text='<%# Eval("VoucherQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stock In Hand" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStockInHand" runat="server" Text='<%# Eval("ItemQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Converted Stock In Hand" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConvertedStockInHand" runat="server" Text='<%# Eval("StrStockInHand") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Quantity" ItemStyle-Width="280">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblTransferredQuantity" oninput="highlightRow(this)" runat="server" class="form-control" Text='<%# Eval("TransferredQuantity") %>'></asp:TextBox>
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
    <script type="text/javascript">
        function highlightRow(element) {
            // Get the parent row of the textbox
            var row = element.closest('tr');
            // Check if the value is not empty
            if (element.value.trim() !== "") {
                // Change the background color of the row
                row.style.backgroundColor = "#ffcccc"; // Light red
            } else {
                // Reset the background color if empty
                row.style.backgroundColor = "";
            }
        }
</script>
</asp:Content>
