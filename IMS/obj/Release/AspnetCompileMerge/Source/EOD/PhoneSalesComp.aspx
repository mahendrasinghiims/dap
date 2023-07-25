<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="PhoneSalesComp.aspx.cs" Inherits="IMS.EOD.PhoneSalesComp" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .table {
            border: 1px solid #ccc;
            border-collapse: collapse;
            width: 100px;
        }

            .table th {
                background-color: #F7F7F7;
                color: #333;
                font-weight: bold;
            }

            .table th, .table td {
                padding: 2px;
                border: 1px solid #ccc;
            }
    </style>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtfromDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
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
        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
        <%--<li><a href="#">Forms</a></li>--%>
        <li class="active">Other Sale</li>
      </ol>
    </section>
        <section class="content">
      <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Phone Card Sales Reconcile</h3>
                
            </div>

           <!-- /.box-header -->

            <div class="box-body">
            <div class="col-md-12">
            <div class="col-md-4">
            <asp:Label ID="lblDate" runat="server" Text="From Date : "></asp:Label>            
              <div class="input-group date">
                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                  <asp:TextBox ID="txtDate"  AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
              </div>
            </div>
           <div class="col-md-4">
            <asp:Label ID="Label1" runat="server" Text="To Date : "></asp:Label>            
              <div class="input-group date">
                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                  <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right"
                      ClientIDMode="Static" AutoCompleteType="Disabled" autocomplete="off">
                  </asp:TextBox>
              </div>
            </div>
                <div class="col-lg-4">
                         <asp:Button ID="btnSearch" runat="server" class="btn btn-primary" 
                        Text="Search" OnClick="btnSearch_Click" ></asp:Button>
                    </div>
            </div>
                <div class="col-lg-12">
                    <div class="col-lg-6" style="overflow:auto;height:350px">
                       <h4>Phone Cards Sales</h4>
                        <asp:GridView ID="gvPhoneSales" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                <Columns>                                    
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="Sales ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPhoneCard" runat="server" Text='<%# Eval("PhoneCardSaleVoucherID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:BoundField HeaderText="Phone/Gift Card" DataField="Item" />
                                    <asp:BoundField HeaderText="UPC" DataField="ItemId" />
                                    <asp:TemplateField HeaderText="Qty">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotQty" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="TotalAmount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalAmount" runat="server" Text='<%# Eval("Total") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Sales No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVoucherNo" runat="server" Text='<%# Eval("VoucherNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sales Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStrSessionDate" runat="server" Text='<%# Eval("voucherDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                    </div>
                    <div class="col-lg-6" style="overflow:auto;height:350px">
                        <h4>InComm Phone Cards Sales</h4>
                        <asp:GridView ID="gvIncommSales" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                             <asp:Label ID="lblSNo2" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   <%-- <asp:TemplateField HeaderText="InvoiceID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIncommInvoiceID" runat="server" Text='<%# Eval("IncommInvoiceID") %>'></asp:Label>
                                           <asp:HiddenField ID="hfIncommInvoiceID" runat="server" Value='<%# Eval("IncommInvoiceID") %>'>
                                            </asp:HiddenField>                                            
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:BoundField HeaderText="Phone/Gift Card" DataField="ProductionDescription" />
                                    <asp:BoundField HeaderText="UPC" DataField="UPC" />
                                     <%--<asp:BoundField HeaderText="Card Value" DataField="CardValue" />
                                    <asp:BoundField HeaderText="Activation Fee" DataField="ConsumerActivationFee" />
                                    <asp:BoundField HeaderText="GST/HST" DataField="GST/HST" />
                                    <asp:BoundField HeaderText="GST/HST Credit" DataField="GST/HSTCredit" />--%>
                                    <asp:TemplateField HeaderText="Qty">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotQty2" runat="server" Text='<%# Eval("TransCount") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GrossCollection">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGrossCollection" runat="server" Text='<%# Eval("GrossCollection") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField HeaderText="TotalDue" DataField="TotalDue" />--%>
                                    <asp:TemplateField HeaderText="Invoice No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransDate" runat="server" Text='<%# Eval("InvouceNum") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField> 
                                    <asp:TemplateField HeaderText="Trans. Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransDate" runat="server" Text='<%# Eval("TransDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>                                    
                                </Columns>
                            </asp:GridView>
                    </div>
                    
                </div>
                <div class="col-lg-12">
                    <div class="col-lg-6" style="overflow:auto;height:350px">
                       <h4>Phone Cards Sales But Not In Incomm</h4>
                        <asp:GridView ID="gvNotIncomm" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                <Columns>                                    
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="Sales ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPhoneCard" runat="server" Text='<%# Eval("PhoneCardSaleVoucherID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <%--<asp:BoundField HeaderText="Phone/Gift Card" DataField="Item" />--%>
                                    <asp:TemplateField HeaderText="Phone/Gift Card">
                                        <ItemTemplate>
                                            <a href="#" runat="server" id="aItem0"><asp:Label ID="lblTotItm0" runat="server" Text='<%# Eval("Item") %>'></asp:Label></a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="UPC" DataField="ItemId" />
                                    <asp:TemplateField HeaderText="Qty">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotQty" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="TotalAmount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalAmount" runat="server" Text='<%# Eval("Total") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Sales No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVoucherNo" runat="server" Text='<%# Eval("VoucherNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sales Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStrSessionDate" runat="server" Text='<%# Eval("voucherDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                    </div>
                    <div class="col-lg-6" style="overflow:auto;height:350px">
                        <h4>InComm Sales But Not In Phone Cards Sales</h4>
                        <asp:GridView ID="gvNotInPhoneCard" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                             <asp:Label ID="lblSNo2" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   <%-- <asp:TemplateField HeaderText="InvoiceID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIncommInvoiceID" runat="server" Text='<%# Eval("IncommInvoiceID") %>'></asp:Label>
                                           <asp:HiddenField ID="hfIncommInvoiceID" runat="server" Value='<%# Eval("IncommInvoiceID") %>'>
                                            </asp:HiddenField>                                            
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:BoundField HeaderText="Phone/Gift Card" DataField="ProductionDescription" />
                                    <asp:BoundField HeaderText="UPC" DataField="UPC" />
                                     <%--<asp:BoundField HeaderText="Card Value" DataField="CardValue" />
                                    <asp:BoundField HeaderText="Activation Fee" DataField="ConsumerActivationFee" />
                                    <asp:BoundField HeaderText="GST/HST" DataField="GST/HST" />
                                    <asp:BoundField HeaderText="GST/HST Credit" DataField="GST/HSTCredit" />--%>
                                    <asp:TemplateField HeaderText="Qty">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotQty2" runat="server" Text='<%# Eval("TransCount") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GrossCollection">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGrossCollection" runat="server" Text='<%# Eval("GrossCollection") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField HeaderText="TotalDue" DataField="TotalDue" />--%>
                                    <asp:TemplateField HeaderText="Invoice No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransDate" runat="server" Text='<%# Eval("InvouceNum") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField> 
                                    <asp:TemplateField HeaderText="Trans. Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransDate" runat="server" Text='<%# Eval("TransDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>                                    
                                </Columns>
                            </asp:GridView>
                    </div>
                    
                </div>


                <div class="col-lg-12">
                    <div class="col-lg-12" style="overflow:auto;height:350px">
                       <h4>Matched Records / Discrepancy </h4>
                        <span style="background-color:#F71376;color:#F71376">..</span>Difference in Qty &nbsp;&nbsp;
                <span style="background-color:#E31B1D;color:#E31B1D">..</span>Difference in Price &nbsp;&nbsp;
                <span style="background-color:#F1E27B;color:#F1E27B">..</span>Difference in Activation Fee &nbsp;&nbsp;
                <span style="background-color:#F69E20;color:#F69E20">..</span>Difference in GST 
                        <asp:GridView ID="gvMatch" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                <Columns>                                    
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="Sales ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPhoneCard" runat="server" Text='<%# Eval("PhoneCardSaleVoucherID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <%--<asp:BoundField HeaderText="Phone/Gift Card" DataField="Item" />--%>
                                    <asp:TemplateField HeaderText="Phone/Gift Card">
                                        <ItemTemplate>
                                            <a href="#" runat="server" id="aItem"><asp:Label ID="lblTotItm" runat="server" Text='<%# Eval("Item") %>'></asp:Label></a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="UPC" DataField="ItemId" />
                                    <asp:TemplateField HeaderText="Qty">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotQty" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Incomm Qty">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIncommTotQty" runat="server" Text='<%# Eval("TransCount") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Price">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("Price") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Incomm Price">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIncommPrice" runat="server" Text='<%# Eval("CardValue") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Activation Fee">
                                        <ItemTemplate>
                                            <asp:Label ID="lblActFee" runat="server" Text='<%# Eval("ActivationFee") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Incomm Activation Fee">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIncommActFee" runat="server" Text='<%# Eval("ConsumerActivationFee") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GST">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotGST" runat="server" Text='<%# Eval("GST") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Incomm GST">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIncommTotGST" runat="server" Text='<%# Eval("GST/HST") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="TotalAmount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalAmount" runat="server" Text='<%# Eval("Total") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                     <asp:TemplateField HeaderText="Sales No">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVoucherNo" runat="server" Text='<%# Eval("VoucherNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sales Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStrSessionDate" runat="server" Text='<%# Eval("voucherDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                    </div>
                    
                    
                </div>
           </div>
           <div class="box-footer">
           <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" 
                        Text="Save" OnClick="btnSubmit_Click"></asp:Button>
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
        $(function () {
            $(".select2").select2();
            //Date picker
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>

