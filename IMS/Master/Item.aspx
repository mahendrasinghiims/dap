<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="Item.aspx.cs" Inherits="IMS.Master.Item" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Item Master</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Item Master</h3>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12" style="display: none;">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Vendor</span>
                                        <asp:DropDownList ID="ddlVendorId" runat="server" class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site</span>
                                        <asp:DropDownList ID="ddlSite" runat="server" class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <%--<div class="form-group">
                  <label for="inputCatId" class="col-sm-2 control-label">Sub Sub Category</label>

                  <div class="col-sm-4">
                  <asp:DropDownList ID="DropDownList9" runat="server" 
                          class="select2 form-control custom-select" AutoPostBack="true"
                          onselectedindexchanged="ddlCategoryId_SelectedIndexChanged"></asp:DropDownList>
                  </div>
                </div>--%>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="boldCat" runat="server" style="color: red; font-size: 14px">*</b> Category</span>
                                        <asp:DropDownList ID="ddlCategoryId" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlCategoryId_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Category</span>
                                        <asp:DropDownList ID="ddlSubCategory" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSubCategory_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sub Sub Category</span>
                                        <asp:DropDownList ID="ddlSubSubCategory" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSubSubCategory_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Item Id</span>
                                        <asp:TextBox ID="txtItemId" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-8">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="boldItem" runat="server" style="color: red; font-size: 14px">*</b> Item Name</span>
                                        <asp:TextBox ID="txtItemName" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-12">
                                    <div class="input-group">
                                        <span class="input-group-addon">Item Description</span>
                                        <asp:TextBox ID="txtItemDesc" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">UOM</span>
                                        <asp:DropDownList ID="ddlUOM" runat="server" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Pack Size</span>
                                        <asp:TextBox ID="txtPackSize" runat="server" CssClass="form-control"></asp:TextBox>
                                         <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtPackSize"
                                            FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Brand</span>
                                        <asp:TextBox ID="txtBrand" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Purchase Price </span>
                                        <asp:TextBox ID="txtPurchasePricePerPackSize" runat="server" CssClass="form-control"
                                            AutoPostBack="true" Style="text-align: right;" OnTextChanged="txtPurchasePricePerPackSize_TextChanged"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtPurchasePricePerPackSize"
                                            FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789.">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Discount</span>
                                        <asp:TextBox ID="txtDiscount" runat="server" CssClass="form-control" Style="text-align: right;"
                                            AutoPostBack="true" OnTextChanged="txtDiscount_TextChanged"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtDiscount"
                                            FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789.">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Net Purchase Price</span>
                                        <asp:TextBox ID="txtPurchasePriceUOM" runat="server" CssClass="form-control" Style="text-align: right;"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtPurchasePriceUOM"
                                            FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789.">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sale Price </span>
                                        <asp:TextBox ID="txtSalePriceUOM" runat="server" CssClass="form-control" Style="text-align: right;"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fte4" runat="server" TargetControlID="txtSalePriceUOM"
                                            FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789.">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>


                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Item Quantity</span>
                                        <asp:TextBox ID="txtItemQuantity" runat="server" CssClass="form-control"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteQty" runat="server" TargetControlID="txtItemQuantity"
                                            FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789.">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Item Parent</span>
                                        <asp:DropDownList ID="ddlParent" runat="server" class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div id="dvCommission" runat="server" visible="false" class="input-group">
                                        <span class="input-group-addon">Commission</span>
                                        <asp:TextBox ID="txtCommission" runat="server" CssClass="form-control"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteCommission" runat="server" TargetControlID="txtCommission"
                                            FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789.">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <asp:RadioButtonList ID="rbactive" runat="server" RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="rbactive_SelectedIndexChanged">
                                       <asp:ListItem Text="Active" Value="0" Selected="True"></asp:ListItem>
                                         <asp:ListItem Text="InActive" Value="1"></asp:ListItem>
                                    </asp:RadioButtonList> 
                                </div>
                            </div>
                            <div class="col-md-12" id="phonecard" runat="server">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b2" runat="server" style="color: red; font-size: 14px">*</b>Activation Fee</span>
                                        <asp:TextBox ID="txtActivationFee" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b id="b3" runat="server" style="color: red; font-size: 14px">*</b>GST

                                        </span>
                                        <asp:TextBox ID="txtGST" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>                                
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <asp:CheckBox ID="cbInventoryManaged" runat="server"
                                            Text="&nbsp;&nbsp;Manage In Inventory" Checked="True"></asp:CheckBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <asp:Button ID="btnAdd" runat="server" class="btn btn-primary" Text="Add" OnClick="btnAdd_Click"></asp:Button>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"
                                    Style="display: none;"></asp:Button>
                                <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" Style="display: none;"
                                    OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                            </div>
                            <div class="col-md-12">
                                <asp:GridView ID="gvItem" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                    OnRowCommand="gvItem_RowCommand">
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
                                        <asp:TemplateField HeaderText="Category">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCat" runat="server" Text='<%# Eval("Category") %>'></asp:Label>
                                                <asp:HiddenField ID="hfCat" runat="server" Value='<%# Eval("Category") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sub Categgory">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSubCat" runat="server" Text='<%# Eval("SubCategory") %>'></asp:Label>
                                                <asp:HiddenField ID="hfSubCat" runat="server" Value='<%# Eval("SubCategory") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sub Sub Categgory">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSubSubCat" runat="server" Text='<%# Eval("SubSubCategory") %>'></asp:Label>
                                                <asp:HiddenField ID="hfSubSubCat" runat="server" Value='<%# Eval("SubSubCategory") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item Code">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemCode" runat="server" Text='<%# Eval("ItemId") %>'></asp:Label>
                                                <asp:HiddenField ID="pkItemId" runat="server" Value='<%# Eval("Pk_ItemId") %>'></asp:HiddenField>
                                                <asp:HiddenField ID="pricemasterId" runat="server" Value='<%# Eval("PriceMasterId") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemNm" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesc" runat="server" Text='<%# Eval("ItemDescript") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOM" runat="server" Text='<%# Eval("UOMName") %>'></asp:Label>
                                                <asp:HiddenField ID="hfUOM" runat="server" Value='<%# Eval("UOMId") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Pack Size">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPackSize" runat="server" Text='<%# Eval("PackSize") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Brand">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBrand" runat="server" Text='<%# Eval("Brand") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Purchase Price Per Pack Size">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchasePricePerPS" runat="server" Text='<%# Eval("PurchasePricePerPack") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Purchase Price Per UOM">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchasePricePerUOM" runat="server" Text='<%# Eval("PurchasePricePerUOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sale Price Per UOM">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSPUOM" runat="server" Text='<%# Eval("SalePricePerUOM") %>'></asp:Label>
                                                <%--<asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="lblSPUOM" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status" Visible="false">
                                            <ItemTemplate>
                                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CommandArgument='<%# ((GridViewRow) Container).RowIndex %>'
                                                    CommandName="_Update"></asp:Button>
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
    <!-- jQuery 2.2.3 -->
    <script src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
        });
    </script>
</asp:Content>

