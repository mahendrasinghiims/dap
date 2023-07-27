<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditShortageInvoice.aspx.cs" Inherits="IMS.Audit.AuditShortageInvoice" %>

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
            <li class="active">Invoice Shortage List</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                           Invoice Shortage List</h3>
                    </div>
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon"><b id="b8" runat="server" style="color:red;font-size:14px">*</b> Invoice No</span>
                                    <asp:TextBox ID="txtinvoiveNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>                            
                        </div>
                        <div class="clearfix">&nbsp;</div>
                        <div class="col-md-12">
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon"><b id="b4" runat="server" style="color:red;font-size:14px">*</b> Claim No</span>
                                    <asp:TextBox ID="txtClaimNo" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon"><b id="b5" runat="server" style="color:red;font-size:14px">*</b>Claim Date.</span>
                                   <asp:TextBox ID="txtClaimDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">&nbsp;</div>
                         <div class="col-md-12">
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon"><b id="b6" runat="server" style="color:red;font-size:14px">*</b> Ordered Qty</span>
                                    <asp:TextBox ID="txtOrderedQty" runat="server" CssClass="form-control"  ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon"><b id="b7" runat="server" style="color:red;font-size:14px">*</b>Received Qty</span>
                                    <asp:TextBox ID="txtReceivedQty" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">&nbsp;</div>
                        <div class="col-md-12">
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon"><b id="boldItem" runat="server" style="color:red;font-size:14px">*</b> Short Qty</span>
                                    <asp:TextBox ID="txtShortQty" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon"><b id="b1" runat="server" style="color:red;font-size:14px">*</b>Rate</span>
                                    <asp:TextBox ID="txtItemRate" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">&nbsp;</div>
                        <div class="col-md-12">
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b id="b3" runat="server" style="color:red;font-size:14px">*</b>GST

                                    </span>
                                    <asp:TextBox ID="txtGST" runat="server" CssClass="form-control" AutoPostBack="True" OnTextChanged="txtGST_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon"><b id="b2" runat="server" style="color:red;font-size:14px">*</b>Total Amount</span>
                                     <asp:TextBox ID="txtTotalAmt" runat="server" CssClass="form-control" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>
                            
                        </div>
                        
                         <div class="clearfix">&nbsp;</div>  
                        <div class="col-md-12">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" 
                        Text="Save" OnClick="btnSubmit_Click" ></asp:Button>
                            <asp:HiddenField ID="PK_InvoiceId" runat="server" />
                                <asp:HiddenField ID="pk_InvoiceDetailID" runat="server" />  
                        </div>
                       
                        <div class="col-md-12">
                            <asp:GridView ID="grdShortageItem" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                          OnRowCommand="grdShortageItem_RowCommand"    >
                                <Columns>
                                    <asp:TemplateField HeaderText="#">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%#Eval("InvoiceDetailID")+","+Eval("InvoiceId") %>' CommandName="select">Select</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Site Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>                                                                                   
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Receipt Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReceiptDate" runat="server" Text='<%# Eval("StrReceiptDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Invoice No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblInvoiceNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Invoice Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblInvoiceDate" runat="server" Text='<%# Eval("InvoiceDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Vendor Name" DataField="VendorName" />
                                    <asp:BoundField HeaderText="Ordered Qty" DataField="OrderedQty" />
                                    <asp:BoundField HeaderText="Recieved Qty" DataField="RecievedQty" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <%--<div class="col-md-12">
                <div class="box-header with-border" style="color: #00C0EF">
                 <h3 class="box-title">
                        Conversation On Invoice Shortage</h3>
                 </div>                 
                <div class="col-md-6">
                
                <asp:Button ID="Button1" runat="server" class="btn btn-primary" 
                        Text="Re Submit" onclick="btnSubmit_Click" ></asp:Button>                       
                        <asp:Button ID="btnApproved" runat="server" class="btn btn-warning" 
                        Text="Approved" onclick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger" 
                        Text="Return"  onclick="btnReturn_Click"></asp:Button>&nbsp;&nbsp;
                     <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger" 
                        Text="Forward To Management"  OnClick="btnForwardToManagement_Click"></asp:Button>
                    <asp:Label ID="lblMsg" runat="server" style="font-weight:bold;color:Red;"></asp:Label>              
                </div>
               <div class="col-md-6">
                <div style="height: 150px;width:100%;overflow:scroll;">
                     <asp:GridView ID="gvConversation" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                         class="table table-bordered" ShowHeader="true" >
                         <Columns>
                             <asp:TemplateField HeaderText="SNo">
                                 <ItemTemplate>
                                     <asp:Label ID="lblIconsno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                 </ItemTemplate>
                             </asp:TemplateField>
                             <asp:BoundField HeaderText="Forwarded By" DataField="ForwardedBy" />
                             <asp:BoundField HeaderText="Forwarded To" DataField="ForwardedTo" />
                             <asp:BoundField HeaderText="Datetime" DataField="Datetime" />
                             <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                         </Columns>
                     </asp:GridView>
                </div>
               </div> 
        </div>--%>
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
            $('#txtClaimDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>

