<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Sales_Report.aspx.cs" Inherits="IMS.Report.Sales_Report" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Sales Report</li>
        </ol>
       <div class="box box-primary">
         <div class="box-body">
        <div class="row">
            <div class="col-md-12">
                    <!-- /.box-header -->
                   <%-- <div class="col-md-9">--%>
                     <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Site</span>
                <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>              
            </div>
            </div>
                        <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Sales Category</span>
                <asp:DropDownList ID="ddlSaleCat" runat="server" CssClass="select2 form-control custom-select">
                    <asp:ListItem Text="---Select---" Value="0"></asp:ListItem>
                <asp:ListItem Text="Fuel" Value="1"></asp:ListItem>
                <asp:ListItem Text="Lotto" Value="2"></asp:ListItem>
                <asp:ListItem Text="Milk" Value="3"></asp:ListItem>
                <asp:ListItem Text="Tobacco" Value="4"></asp:ListItem>
                <%--<asp:ListItem Text="Tender" Value="5"></asp:ListItem>
                <asp:ListItem Text="Other" Value="6"></asp:ListItem>--%>
                <asp:ListItem Text="ECigarette" Value="7"></asp:ListItem>
                </asp:DropDownList>              
            </div>
            </div>
                </div>
            </div>
             <div class="row">
            <div class="col-md-12">
            <div class="col-md-4">
            <div class="input-group">
                <span class="input-group-addon">From</span>
                <asp:TextBox ID="txtStartDate" runat="server" class="form-control pull-right" ClientIDMode="Static"
                                     Height="35px" autocomplete="off"></asp:TextBox>
              </div>
            </div>
            <div class="col-md-4">
            <div class="input-group">
                <span class="input-group-addon">To</span>
                <asp:TextBox ID="txtEndDate" runat="server" class="form-control pull-right"
                                    ClientIDMode="Static" Height="35px" autocomplete="off"></asp:TextBox>
              </div>
            </div>
            <div class="col-md-4">
                <asp:Button ID="btnView" runat="server" Text="View" CssClass="btn btn-primary" 
                    onclick="btnView_Click"/>
            </div>
           <%-- </div>--%>
            <br /><br />
                        <div id="dvPrint">
                        <div class="col-md-2">
                        <img src="../dist/img/DAP_Group_Ltd.png" alt="Site Logo" style="width:230px;height:40px;">
                        </div>
                        <div class="col-md-9" style="text-align:center">
                        <div class="col-md-12">
                        <span style="font-size:18px;"><b>SALES REPORT</b></span>
                        </div>
                        <div class="col-md-12" style="text-align:center">
                        <asp:Label ID="lblSale" runat="server" Text=""></asp:Label>
                        </div>
                        </div>
                        <div class="col-md-1" style="text-align:center">
                        <img src="../dist/img/logosl.png" class="img-circle" alt="Site Logo" style="width:40px;height:40px;">
                        </div>
                        
                        
                        <div class="col-md-6">
                            <asp:Label ID="lblSite" runat="server" Text="Site : "></asp:Label>
                        <%--<asp:Label ID="lblMonth" runat="server" Text="Month : "></asp:Label>--%>
                        </div>
                        <div class="col-md-6" style="text-align:right">
                        <asp:Label ID="lblDate" runat="server" Text="Date : " ></asp:Label>
                        </div>
                    <div class="col-md-12" style="overflow:scroll;height:400px;">

                        <asp:GridView ID="gvDetails" runat="server" CssClass="table table-bordered" OnDataBound="gvDetails_DataBound" ShowFooter="true">
                            </asp:GridView>


                        </div>
                    </div>
                        </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtStartDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
             $('#txtEndDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
</script>
</asp:Content>
