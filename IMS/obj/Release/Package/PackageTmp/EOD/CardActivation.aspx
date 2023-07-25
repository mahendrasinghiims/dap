<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="CardActivation.aspx.cs" Inherits="IMS.EOD.CardActivation" %>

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
        <a href="../Common/Dashboard.aspx"> Welcome To Retail ERP</a>
        <%--<small>Preview</small>--%>
      </h1>
      <ol class="breadcrumb">
        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
        <%--<li><a href="#">Forms</a></li>--%>
        <li class="active">Card Activation</li>
      </ol>
    </section>
        <section class="content">
      <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Card Activation</h3>
            </div>
            <!-- /.box-header -->
            <div class="box-body">            
            <div class="col-md-12">
                <div class="col-md-4">
            <asp:Label ID="lblItem" runat="server" Text="Items : "></asp:Label>
            <asp:DropDownList ID="ddlItem" runat="server" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged" 
                AutoPostBack="true" class="form-control"></asp:DropDownList>
            </div>
            <div class="col-md-4">
            <asp:Label ID="lblSite" runat="server" Text="Site : "></asp:Label>
            <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
            </div>
                <div class="col-md-">
              <div class="form-group">
            <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
            
              <div class="input-group date">
              <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
              <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" AutoPostBack="true"
                  OnTextChanged="txtDate_TextChanged"
                       ClientIDMode="Static"></asp:TextBox>

                  <asp:HiddenField  ID="pk_SalesDocId" runat="server" ></asp:HiddenField>
              </div>
              </div>
            </div>
                <div class="col-md-4">
            <asp:Label ID="lblItemName" runat="server" Text="Item Desc : "></asp:Label>
            <asp:TextBox ID="txtItemName" runat="server" class="form-control" ></asp:TextBox>
            </div>
                <div class="col-md-3">
            <asp:Label ID="lblActivationAmout" runat="server" Text="Activation Amount : "></asp:Label>
            <asp:TextBox ID="txtActivationAmout" runat="server" class="form-control"></asp:TextBox>
            </div>
                <div class="col-md-3">
            <asp:Label ID="lblActivationFee" runat="server" Text="Activation Fee : "></asp:Label>
            <asp:TextBox ID="txtActivationFee" runat="server" class="form-control"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <div class="form-group">
                    <asp:Label ID="Label1" runat="server" Text=""> &nbsp;</asp:Label>
            <div class="input-group">
                <asp:Button ID="btnAdd" runat="server" class="btn btn-primary" OnClick="btnAdd_Click"
                        Text="Add" style="width:120px;"></asp:Button>
            </div>
                
                    </div>
            </div>
            </div>
           
            <div class="clearfix"> &nbsp;</div>
            <div class="col-md-12">
            
            <div class="col-md-10">
            <div class="box-body table-responsive no-padding">
                                    <asp:GridView ID="gvPhoneCardActivation" runat="server" AutoGenerateColumns="false" 
                                       OnRowCommand="gvPhoneCardActivation_RowCommand" class="table table-hover">
                                        <Columns>
                                        <asp:TemplateField HeaderText="SNo.">
                                        <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                            
                                        <asp:TemplateField HeaderText="Item">
                                        <ItemTemplate>
                                        <asp:Label ID="lblItemDesc" runat="server" Text='<%# Eval("ItemName") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Activation Amount">
                                        <ItemTemplate>
                                        <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("ActivationAmount") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Activation Fee">
                                        <ItemTemplate>
                                        <asp:Label ID="lblActivationFee" runat="server" Text='<%# Eval("ActivationFee") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Site Name">
                                        <ItemTemplate>
                                        <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField>
                        <ItemTemplate>
                           <asp:Button ID="btnDelete" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>'  CommandName="DeleteRow"
                               OnClientClick = "return confirm('Are you sure! you want to delete this record?')"/>  
                        </ItemTemplate>
                    </asp:TemplateField>
                                        </Columns>
                                        </asp:GridView>
                                </div>
            </div>
            </div>

                
              
                </div>
                <div class="box-footer">
                 <asp:Button ID="btnSubmit" runat="server" Visible="false" class="btn btn-primary" OnClick="btnSubmit_Click"
                        Text="Save" style="width:200px;"></asp:Button>
                        <asp:Button ID="btnUpdate" runat="server" class="btn btn-info" 
                        Text="Update" style="display:none; width:200px;"></asp:Button>
                        <asp:Button ID="btnApproved" runat="server" class="btn btn-warning" 
                        Text="Approved" style="display:none; width:200px;"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger" 
                        Text="Return" style="display:none; width:200px;" ></asp:Button>&nbsp;&nbsp; <asp:Label ID="lblMsg" runat="server" style="font-weight:bold;color:Red;"></asp:Label>
              </div>
            <div class="box-body">
           <div class="col-md-12">
            
            <div class="col-md-12">
            <div class="box-body table-responsive no-padding">
                                    <asp:GridView ID="grdActivationDetails" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                        <Columns>
                                        <asp:TemplateField HeaderText="SNo.">
                                        <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Primary Item">
                                        <ItemTemplate>
                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("PkItemName") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item">
                                        <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Eval("ItemName") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Activation Amount">
                                        <ItemTemplate>
                                        <asp:Label ID="Label4" runat="server" Text='<%# Eval("ActivationAmount") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Site Name">
                                        <ItemTemplate>
                                        <asp:Label ID="Label5" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                               <asp:TemplateField HeaderText="Activation Date">
                                        <ItemTemplate>
                                        <asp:Label ID="lblActivationDate" runat="server" Text='<%# Eval("StrSessionDate") %>'></asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        </Columns>
                                        </asp:GridView>
                                </div>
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

