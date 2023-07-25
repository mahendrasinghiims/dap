<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="CardSale.aspx.cs"
    Inherits="IMS.EOD.CardSale" %>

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

    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $('.lblValueSold').on('change', function (evt) {
                var $row = $(this).parents('tr');
                var Ftotal2 = 0;
                $('.lblValueSold').each(function () {
                    Ftotal2 = Number($(this).val()) + Ftotal2;
                });
                $('.lblFValueSold').val(Ftotal2.toFixed(3));
            });


        });
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
       
        <section class="content-header">
      <h1>
        <a href="../Common/Dashboard.aspx"> Welcome To Retail ERP</a>

      </h1>
      <ol class="breadcrumb">
        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
        <li class="active">Card Sale</li>
      </ol>
    </section>
        <section class="content">
      <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Card Sales</h3>
                <%--<asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;" >
                    <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                        <ItemTemplate>
                        <table class="table">  
                <tr>  
                    <td colspan="2">  
                      <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                    <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                    </a>
                    </td>  
                </tr>  
            </table>  
                    </ItemTemplate>
                    </asp:DataList>
                    </asp:Panel>--%>
            </div>
           <!-- /.box-header -->

            <div class="box-body">
            <div class="col-md-12">
            <div class="col-md-4">
            <asp:Label ID="lblDocNo" runat="server" Text="Sales Doc Id : "></asp:Label>
            <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
            </div>
            <div class="col-md-4">
            <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
            
              <div class="input-group date">
                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
              <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" AutoPostBack="true" 
                      ClientIDMode="Static" ontextchanged="txtDate_TextChanged"></asp:TextBox>

                  <asp:HiddenField  ID="pk_SalesDocId" runat="server" ></asp:HiddenField>
              </div>
            </div>
            <div class="col-md-4">
            <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
            <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
            </div>
            </div>
             <div class="col-md-12">
    <div class="col-md-4">
                <asp:Label ID="lblItem" runat="server" Text="Primary Item : "></asp:Label>
            <asp:DropDownList ID="ddlItem" runat="server" class="select2 form-control custom-select"
                AutoPostBack="true"  OnSelectedIndexChanged="ddlItem_SelectedIndexChanged"></asp:DropDownList>

              
            
                </div>
</div>
            
                <div class="box-body">
                    <div class="col-md-12">
                        <asp:GridView ID="gvCardItems" runat="server" AutoGenerateColumns="false" class="table table-bordered"
                  ShowFooter="true">
            <Columns>
            <asp:TemplateField HeaderText="SNo">
            <ItemTemplate>
            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item">
            <ItemTemplate>
                <asp:HiddenField  ID="hdfItemId" runat="server" value='<%# Eval("CardActivationId") %>'></asp:HiddenField>
            <asp:Label ID="lblItemName" CssClass="form-control" runat="server" Text='<%# Eval("ItemName") %>'></asp:Label>
            </ItemTemplate>
                <FooterTemplate>
            <asp:Label ID="lblTotals" runat="server" Text="Total :" style="text-align:right;"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
             <asp:TemplateField HeaderText="Activation Amount">
            <ItemTemplate>
            <asp:TextBox ID="txtActivationAmount" runat="server" CssClass="form-control" style="text-align:right;" Text='<%# Eval("ActivationAmount") %>' ReadOnly="true"></asp:TextBox>
            <asp:FilteredTextBoxExtender ID="fteActivationAmount" runat="server" TargetControlID="txtActivationAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </ItemTemplate>
            <FooterTemplate>
            <asp:TextBox ID="lblTotalActivation" runat="server" CssClass="form-control" Text="0.00" style="text-align:right;" Enabled="false"></asp:TextBox>
            </FooterTemplate>
            </asp:TemplateField>
             <asp:TemplateField HeaderText="Activation Fee" >
            <ItemTemplate>
            <asp:TextBox ID="txtActivationFee" runat="server" CssClass="form-control" style="text-align:right;"  Text='<%# Eval("ActivationFee") %>' ReadOnly="true"></asp:TextBox>
            <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtActivationFee" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </ItemTemplate>
            <FooterTemplate>
            <asp:TextBox ID="lblTotalActivationFee" runat="server" CssClass="form-control" Text="0.00" style="text-align:right;" Enabled="false"></asp:TextBox>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Sold Amount" >
            <ItemTemplate>
            <asp:TextBox ID="txtSoldAmount" runat="server" CssClass="form-control lblValueSold" style="text-align:right;"  Text='<%# Eval("SoldAmount") %>'></asp:TextBox>
            <asp:FilteredTextBoxExtender ID="fte1SoldAmount" runat="server" TargetControlID="txtSoldAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </ItemTemplate>
            <FooterTemplate>
            <asp:TextBox ID="lblFValueSold"  runat="server" CssClass="form-control lblFValueSold" Text="0.00" style="text-align:right;" Enabled="false"></asp:TextBox>
            </FooterTemplate>
            </asp:TemplateField>
            </Columns> 
            </asp:GridView>
                    </div>
                    
                    <div class="clearfix">&nbsp;</div>
                    <div class="col-md-12">
                        <div class="col-md-9">
                            <div id="dvGrandTotal" runat="server" visible="false">
                            <label style="font-size:18px;font-weight:500">Grand Total(Activation Amount) : </label>
                                &nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblTotalActivation" runat="server" style="font-size:24px;font-weight:700" Text="0.00"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="box-footer">
                    <div class="col-md-12">
                         <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" 
                        Text="Save" Visible="false" OnClick="btnSubmit_Click"></asp:Button>
                    <asp:Label ID="lblMsg" runat="server" style="font-weight:bold;color:Red;"></asp:Label>
                    </div>
               
                    
              </div>
                </div>

                 </div>

      </div>
    </div>
    </section>

    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>


