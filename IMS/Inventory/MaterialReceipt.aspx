<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="MaterialReceipt.aspx.cs" Inherits="IMS.Inventory.MaterialReceipt" %>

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
              <h3 class="box-title">Invoice Claim</h3>
            </div>
           <!-- /.box-header -->
           
            <div class="box-body">
            <div class="col-md-6">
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
            </div>
            <div class="col-md-6">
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
            </div>
            <div class="col-md-6">
            <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;Invoice No</span>
                <asp:DropDownList ID="ddlInvNo" runat="server" AutoPostBack="true" class="form-control"
                    onselectedindexchanged="ddlInvNo_SelectedIndexChanged"></asp:DropDownList>
              <%--<asp:TextBox ID="txtInvNo" runat="server" class="form-control"></asp:TextBox> --%>             
            </div>
            </div>
            <div class="col-md-6">
            <div class="input-group date">
                <span class="input-group-addon">&nbsp;Invoice Date</span>
              <asp:TextBox ID="txtInvDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static"></asp:TextBox>              
            </div>
            </div>
            
            <div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">Delivery Document No</span>
              <asp:TextBox ID="txtDlvDocNo" runat="server" class="form-control"></asp:TextBox>              
            </div>              
            </div>
            <div class="col-md-6">
            <div class="input-group date">
                <span class="input-group-addon">Delivery Date</span>
              <asp:TextBox ID="txtDlvDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static"></asp:TextBox>              
            </div>
            </div>
                        
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Invoice Amount</span>
              <asp:TextBox ID="txtInvAmt" runat="server" class="form-control" 
                      style="text-align:right;"></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="fteInvAmt" runat="server" TargetControlID="txtInvAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Invioce GST Amount</span>
              <asp:TextBox ID="txtInvGSTAmt" runat="server" class="form-control" 
                      style="text-align:right;" ></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="fteGstAmt" runat="server" TargetControlID="txtInvGSTAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Total Invoice Amount</span>
              <asp:TextBox ID="txtTotalInvAmount" runat="server" class="form-control" style="text-align:right;"></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="fteToTInvAmt" runat="server" TargetControlID="txtTotalInvAmount" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            </div>
            <br /><br /><br /><br /><br /><br /><br /><br /><br />
            <div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;Checked By</span>
              <asp:DropDownList ID="ddlCheckedBy" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
              
            </div>
            </div>
            <div class="col-md-6">
              <div class="input-group date">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Verified By</span>
              <asp:DropDownList ID="ddlVerifiedBy" runat="server" 
                      CssClass="select2 form-control custom-select"></asp:DropDownList>
              
            </div>
            </div>
            </div>
            <div class="col-md-12"><asp:CheckBox ID="cbInvShort" runat="server" 
                    Text="&nbsp;&nbsp;Invoice Shortage" AutoPostBack="True" Checked="True" 
                    oncheckedchanged="cbInvShort_CheckedChanged"></asp:CheckBox>
            </div>
            <div class="col-md-12" id="dvItem" runat="server">
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 140px;">
                            <table CssClass="table table-bordered">
                            
                            <tr><td colspan="2"><span>Category</span></td><td colspan="2"><span>Item</span></td><td colspan="2"><span>Brand</span></td><td></td><td></td><td></td></tr>
                            <tr><td colspan="2"><asp:DropDownList ID="ddlCategory" runat="server" CssClass="select2 form-control custom-select" 
                                    AutoPostBack="True" onselectedindexchanged="ddlCategory_SelectedIndexChanged"></asp:DropDownList></td>
                                    <td colspan="2"><asp:DropDownList ID="ddlItem" runat="server" CssClass="select2 form-control custom-select"
                                    AutoPostBack="True" onselectedindexchanged="ddlItem_SelectedIndexChanged"></asp:DropDownList></td>
                                    <td colspan="2"><asp:DropDownList ID="ddlBrand" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList></td>
                                    <td></td><td></td><td></td><td></td><td></td><td></td><td></td></tr>
                                    <tr>
                                    <td style="width:100px;"><span>Qty Order</span></td>
                                    <td style="width:100px;"><span>Rate</span></td>
                                    <td style="width:100px;"><span>Amount</span></td>
                                    <td style="width:100px;"><span>GST</span></td>
                                    <td style="width:100px;"><span>Tot Amt</span></td>
                                    <td style="width:100px;"><span>Qty Received</span></td>
                                    <td style="width:100px;"><span>Qty Diff.</span></td>
                                    <td style="width:100px;"><asp:Label ID="spClaimNo" runat="server" Text="Claim No" style="display:none;"></asp:Label></td>
                                    <td style="width:100px;"><asp:Label ID="spClaimDate" runat="server" Text="Claim Date" style="display:none;"></asp:Label></td>
                                    <td style="width:100px;"><asp:Label ID="spClaimAmt" runat="server" Text="Claim Amount" style="display:none;"></asp:Label></td>
                                    <td style="width:100px;"><asp:Label ID="spGST" runat="server" Text="GST" style="display:none;"></asp:Label></td>
                                    <td style="width:100px;"><asp:Label ID="spTotAmt" runat="server" Text="Tot Amt" style="display:none;"></asp:Label></td>
                                    <td style="width:100px;"><span></span></td>
                                    </tr>
                            <tr>
                            <td><asp:TextBox ID="txtQtyOrder" runat="server" CssClass="form-control" 
                                    style="text-align:right;" AutoPostBack="True" 
                                    ontextchanged="txtQtyOrder_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtQtyOrder" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtRate" runat="server" CssClass="form-control" style="text-align:right;" AutoPostBack="True" 
                                    ontextchanged="txtRate_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtRate" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" style="text-align:right;"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtGST" runat="server" CssClass="form-control" 
                                    style="text-align:right;" AutoPostBack="True" 
                                    ontextchanged="txtGST_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtGST" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtTotAmt" runat="server" CssClass="form-control" style="text-align:right;"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtTotAmt" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtQtyRec" runat="server" CssClass="form-control" style="text-align:right;" AutoPostBack="True" 
                                    ontextchanged="txtQtyRec_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fte4" runat="server" TargetControlID="txtQtyRec" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtDiff" runat="server" CssClass="form-control" style="text-align:right;" ReadOnly="true"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fte5" runat="server" TargetControlID="txtDiff" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td>
                            <asp:TextBox ID="txtClaimNo" runat="server" class="form-control" style="display:none;"></asp:TextBox>
                            </td>
                            <td>
                            <asp:TextBox ID="txtClaimDate" runat="server" class="form-control pull-right" ClientIDMode="Static" style="display:none;"></asp:TextBox>
                            </td>
                            <td>
                            <asp:TextBox ID="txtClaimAmount" runat="server" class="form-control" style="text-align:right;display:none;"></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="fte6" runat="server" TargetControlID="txtClaimAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                            </td>
                            <td><asp:TextBox ID="txtClaimGST" runat="server" CssClass="form-control" style="text-align:right;display:none;" AutoPostBack="True" 
                                    ontextchanged="txtClaimGST_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtClaimGST" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtClaimTotAmt" runat="server" CssClass="form-control" style="text-align:right;display:none;"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtClaimTotAmt" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-primary" 
                                    onclick="btnAdd_Click"></asp:Button></td>
                            
                            </tr>
                            </table>
                            </asp:Panel>
            </div><br /><br /><br /><br /><br /><br /><br />
            <div class="col-md-12">
            <asp:Panel ID="pnlPopUp" runat="server" class="col-md-12 form-control" Style="height: 50px;display:none;">
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Claim No</span>
              
              
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group date">
                <span class="input-group-addon">Claim Date</span>
              
              
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Claim Amount</span>
              
            </div>
            </div>
            </asp:Panel>
            </div>
            <br /><br /><br />
           
            <div class="col-md-12">
            <asp:GridView ID="gvReceipt" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" ShowFooter="true">
            <Columns>
            <asp:TemplateField HeaderText="SNo">
            <ItemTemplate>
            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item">
            <ItemTemplate>
            <asp:Label ID="lblItemg" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblItemgF" runat="server" Text="Total"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Brand">
            <ItemTemplate>
            <asp:Label ID="lblBrandg" runat="server" Text='<%# Eval("Brand") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty Order">
            <ItemTemplate>
            <asp:Label ID="lblQtyOrderg" runat="server" Text='<%# Eval("QtyOrder") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblQtyOrdergF" runat="server"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty Received">
            <ItemTemplate>
            <asp:Label ID="lblQtyReceiveg" runat="server" Text='<%# Eval("QtyReceive") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblQtyReceivegF" runat="server"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty Diff.">
            <ItemTemplate>
            <asp:Label ID="lblQtyDiffg" runat="server" Text='<%# Eval("QtyDiff") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblQtyDiffgF" runat="server"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            </Columns>
            
            </asp:GridView>
            </div>
                <div class="box-footer">
                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" 
                        Text="Save" onclick="btnSubmit_Click" style="display:none;"></asp:Button>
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
