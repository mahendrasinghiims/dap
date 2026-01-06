<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="InvoiceReceipt.aspx.cs" Inherits="IMS.Inventory.InvoiceReceipt" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
        <a href="Dashboard.aspx"> Welcome To Retail ERP</a>
        <%--<small>Preview</small>--%>
      </h1>
      <ol class="breadcrumb">
        <li><a href="#"><i class="fa fa-dashboard"></i> Home</a></li>
        <%--<li><a href="#">Forms</a></li>--%>
        <li class="active">Invoice</li>
      </ol>
    </section>
    <section class="content">
    <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Invoice</h3>
            </div>
           <!-- /.box-header -->
           
            <div class="box-body">
            <%--<div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;Receipt No</span>
              <asp:TextBox ID="txtReceiptNo" runat="server" class="form-control"></asp:TextBox>
              
            </div>
            </div>
            <div class="col-md-6">
              <div class="input-group date">
                <span class="input-group-addon">Receipt Date</span>
              <asp:TextBox ID="txtReceiptDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static" AutoPostBack="True" 
                      ontextchanged="txtDate_TextChanged"></asp:TextBox>
              
            </div>
            </div>--%>
            <%--<div class="col-md-6">
            <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;Invoice No</span>
              <asp:TextBox ID="txtInvNo" runat="server" class="form-control"></asp:TextBox>              
            </div>
            </div>
            <div class="col-md-6">
            <div class="input-group date">
                <span class="input-group-addon">&nbsp;Invoice Date</span>
              <asp:TextBox ID="txtInvDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static"></asp:TextBox>              
            </div>
            </div>--%>
            <div class="col-md-4">
                    <div class="input-group date">
                    <span class="input-group-addon"><i>Date</i></span>
                                    <asp:TextBox ID="txtDate" runat="server"  
                            class="form-control pull-right" ClientIDMode="Static" ></asp:TextBox>
                                </div>
                    </div>
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Delivery Document No</span>
              <asp:TextBox ID="txtDlvDocNo" runat="server" class="form-control"></asp:TextBox>              
            </div>              
            </div>
            <div class="col-md-4">
            <div class="input-group date">
                <span class="input-group-addon">Delivery Date</span>
              <asp:TextBox ID="txtDlvDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static"></asp:TextBox>              
            </div>
            </div>
            
                    </div>
            <div class="box-body">
            <%--<div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Vendor</span>
              <asp:DropDownList ID="ddlVendor" runat="server" AutoPostBack="True" class="form-control"
                      onselectedindexchanged="ddlVendor_SelectedIndexChanged"></asp:DropDownList>
            </div>
            </div>            
            <div class="col-md-12">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Address</span>
              <asp:TextBox ID="txtAddress" runat="server" class="form-control" ></asp:TextBox>              
            </div>
            </div>--%>
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;Checked By</span>
              <asp:DropDownList ID="ddlCheckedBy" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
              
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group date">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Verified By</span>
              <asp:DropDownList ID="ddlVerifiedBy" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
              
            </div>
            </div>
            
            <div class="col-md-4">
            </div>
            </div>
            
            <div class="box-body">
            <div class="col-md-12">
                            <asp:Panel ID="pnlgv" runat="server" class="form-control" Style="height: 200px;width:100%;overflow:scroll;">
                    <asp:GridView ID="gvVendorItem" runat="server" AutoGenerateColumns="false" 
                            CssClass="table table-bordered" ShowHeader="true" ShowFooter="true" 
                            HeaderStyle-HorizontalAlign="Center" 
                            onrowcommand="gvVendorItem_RowCommand" 
                            onrowdatabound="gvVendorItem_RowDataBound">
                    <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center"/>
                    <Columns>
                    <asp:TemplateField HeaderText="Vendor" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblVendorGv" runat="server" Text='<%# Eval("Vendor") %>'></asp:Label>
                    <asp:HiddenField ID="hfVendorGv" runat="server" Value='<%# Eval("InvNo") %>'></asp:HiddenField>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:DropDownList ID="ddlVendorGv" runat="server" CssClass="select2 form-control custom-select" style="Width:200px;"></asp:DropDownList>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Invoice No" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblInvNo" runat="server" Text='<%# Eval("InvNo") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:TextBox ID="txtInvNo" runat="server" class="form-control" style="Width:100px;"></asp:TextBox>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Invoice Date" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblInvDate" runat="server" Text='<%# Eval("InvDate") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
              <div class="input-group date">
                    <asp:TextBox ID="txtInvDate" runat="server" style="Width:100px;" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                    </div>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Invoice Type" HeaderStyle-HorizontalAlign="Center" Visible="false">
                    <ItemTemplate>
                    <asp:Label ID="lblInvType" runat="server" Text='<%# Eval("InvNo") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:DropDownList ID="ddlInvType" runat="server" CssClass="form-control" style="Width:120px;">
                    <asp:ListItem>Purchase Store</asp:ListItem>
                    <asp:ListItem>Cash Payout</asp:ListItem>
                    </asp:DropDownList>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Category" HeaderStyle-HorizontalAlign="Center" Visible="false">
                    <ItemTemplate>
                    <asp:Label ID="lblItem" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:TextBox ID="txtItem" runat="server" class="form-control" style="Width:80px;"></asp:TextBox>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblQty" runat="server" Text='<%# Eval("Qty") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:TextBox ID="txtQty" runat="server" class="form-control" style="text-align:right;width:80px;" AutoPostBack="true" ontextchanged="txtQty_TextChanged"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtQty" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblAmt" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:TextBox ID="txtAmt" runat="server" class="form-control" style="text-align:right;width:80px;" AutoPostBack="true" ontextchanged="txtAmt_TextChanged"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="GST" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblGST" runat="server" Text='<%# Eval("GST") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:TextBox ID="txtGST" runat="server" class="form-control" style="text-align:right;width:80px;" AutoPostBack="true" ontextchanged="txtGST_TextChanged"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtGST" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblTotal" runat="server" Text='<%# Eval("TotalAmt") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:Label ID="lblGTotal" runat="server"></asp:Label>
                    </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Short Qty" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Label ID="lblShortQty" runat="server" Text='<%# Eval("ShortQty") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:TextBox ID="txtFShortQty" runat="server" class="form-control" style="text-align:right;width:80px;"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="fteFSQ" runat="server" TargetControlID="txtFShortQty" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                    
                    </FooterTemplate>
                    </asp:TemplateField>
                    
                    
                    <asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                    <asp:Button ID="btnSaleDel" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick = "return confirm('Are You Sure want to delete File?')"/>
                    </ItemTemplate>
                    <FooterTemplate>
                    <asp:Button ID="btnAdd" runat="server" class="form-control" Text="Add" onclick="btnAdd_Click"></asp:Button>
                    </FooterTemplate>
                    </asp:TemplateField>
                    </Columns>
                    </asp:GridView>
                    </asp:Panel>
            </div><br /><br /><br />
            </div>
            <div class="box-body">
            <div class="col-md-12">
            <asp:Panel ID="pnlPopUp" runat="server" class="col-md-12 form-control" Style="height: 50px;display:none;">
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Claim No</span>
              <asp:TextBox ID="txtClaimNo" runat="server" class="form-control"></asp:TextBox>
              
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group date">
                <span class="input-group-addon">Claim Date</span>
              <asp:TextBox ID="txtClaimDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
              
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Claim Amount</span>
              <asp:TextBox ID="txtClaimAmount" runat="server" class="form-control" style="text-align:right;"></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="fte6" runat="server" TargetControlID="txtClaimAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            </div>
            </asp:Panel>
            </div>
            </div>
            <div class="box-body">
           <div class="col-md-12">
                            <div>
                                <div class="box-header with-border" style="color: #00C0EF">
                                    <h3 class="box-title">
                                        Invoice File Attachment</h3>
                                </div>
                                <asp:GridView ID="gvInv" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true" 
                                    onrowcommand="gvInv_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblInvPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuInv" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtInvDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnInvDel" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick = "return confirm('Are You Sure want to delete File?')"/>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnInvAttach" runat="server" Text="Attach" class="btn btn-info" OnClick="btnInvAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        </div>
            
                <div class="box-footer">
                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" 
                        Text="Submit" onclick="btnSubmit_Click"></asp:Button>
                        <asp:Button ID="btnUpdate" runat="server" class="btn btn-info" 
                        Text="Update" onclick="btnUpdate_Click" style="display:none;"></asp:Button>
                        <asp:Button ID="btnApproved" runat="server" class="btn btn-warning" 
                        Text="Approved" style="display:none;" onclick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger" 
                        Text="Return" style="display:none;" onclick="btnReturn_Click"></asp:Button>&nbsp;&nbsp; <asp:Label ID="lblMsg" runat="server" style="font-weight:bold;color:Red;"></asp:Label>
              </div>
                </div>
            </div>
      </div>
    </section>
       
    </div>
    <script>
        $(function () {
            $(".select2").select2();
            //Date picker
            $('#txtReceiptDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtPODate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtInvDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtDlvDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtClaimDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
</script>
</asp:Content>
