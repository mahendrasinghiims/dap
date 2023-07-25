<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="DepositAndLevies.aspx.cs" Inherits="IMS.EOD.DepositAndLevies" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
<script>
    $(document).ready(function () {
        $('.txtQty').on('change', function (evt) {
            var $row = $(this).parents('tr');
            var rate = Number($row.find('.lblAvgPrice').text());
            var qty = Number($(this).val());
            var total = rate * qty;
            $row.find('.Total').text(total.toFixed(3));
        });
    });
</script>
<iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible;
        z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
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
        <li class="active">Deposits & Levies Sale</li>
      </ol>
    </section>
    <section class="content">
      <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Deposits & Levies Sales</h3>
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
              <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"
                                                AutoPostBack="True" 
                      ontextchanged="txtDate_TextChanged"></asp:TextBox>
              </div>
            </div>
            <div class="col-md-4">
            <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
            <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
            </div>
            </div>

            <div class="col-md-4">
            <asp:Label ID="lblDis" runat="server" Text="Discount : "></asp:Label>
            <asp:TextBox ID="txtDis" runat="server" class="form-control" style="text-align:right;"></asp:TextBox>
            <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtDis" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            <div class="col-md-4">
            <asp:Label ID="lblTax" runat="server" Text="Tax"></asp:Label>
            <asp:TextBox ID="txtTax" runat="server" class="form-control" style="text-align:right;"></asp:TextBox>
            <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtTax" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            <div class="col-md-4">
            <asp:Label ID="lblContDep" runat="server" Text="Container Deposite"></asp:Label>
            <asp:TextBox ID="txtContainer" runat="server" class="form-control" style="text-align:right;"></asp:TextBox>
            <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtContainer" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
              
            <div class="col-md-12">
            <div class="col-md-6">
            <div>
            <asp:FileUpload ID="flUploadImage" runat="server" class="form-control" style="padding:0px 0px 0px 0px;"></asp:FileUpload>
            <asp:Button ID="btnUpload" runat="server" Text="Upload" onclick="btnUpload_Click"></asp:Button>
            </div>
            <div id="dvApp" runat="server">
            <div>
            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
            <asp:TextBox ID="txtInit" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" style="width:450px"></asp:TextBox>
                </div>
                <div>
                  <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
            <asp:TextBox ID="txtApp1" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" style="width:450px"></asp:TextBox>
                </div>
                <div>
                  <asp:Label ID="lblApp2" runat="server" Text="Audit"></asp:Label>
            <asp:TextBox ID="txtApp2" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" style="width:450px"></asp:TextBox>
                </div>
                <div>
                  <asp:Label ID="lblApp3" runat="server" Text="Management"></asp:Label>
            <asp:TextBox ID="txtApp3" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" style="width:450px"></asp:TextBox>
                </div>
                </div>
            </div>
            <div class="col-md-6">
            <div class="box-body table-responsive no-padding">
                                    <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                        <Columns>
                                        <asp:TemplateField HeaderText="SNo.">
                                        <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="File Name">
                                        <ItemTemplate>
                                        <a id="fulink" href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                        <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                        <asp:HiddenField ID="hfUpload" runat="server" Value='<%# Eval("SaleLink") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                       <ItemTemplate>
                            <asp:LinkButton ID="lnkRemove" runat="server"
                               
                               OnClientClick = "return confirm('Do you want to delete?')"
                               Text = "Delete" OnClick = "DeleteCustomer" CommandName='<%# Eval("SaleLink")%>'></asp:LinkButton>
                       </ItemTemplate>
                     </asp:TemplateField>
                                        </Columns>
                                        </asp:GridView>
                                </div>
            </div>
            </div>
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
      </div>
      </section>
       
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
</script>
</asp:Content>
