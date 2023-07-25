<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="FuelConsolidation.aspx.cs" Inherits="IMS.Report.FuelConsolidation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible;
        z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
        <h1>
            <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            <%--<small>Preview</small>--%>
        </h1>
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <%--<li><a href="#">Forms</a></li>--%>
            <li class="active">Reconcillation Report</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Reconcillation Report</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                    <div class="col-md-3">
              <div class="input-group">
                <span class="input-group-addon">Site</span>
                <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>              
            </div>
            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Year</i></span>
                                    <asp:DropDownList ID="ddlYear" runat="server" class="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Month</i></span>
                                    <asp:DropDownList ID="ddlMonth" runat="server" class="form-control">
                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                                        <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                                        <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                                        <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                        <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                                        <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                                        <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                                        <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                                        <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                        <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                        <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        <div class="col-md-3">
                        <asp:Button ID="btnView" runat="server" Text="Consolidate" OnClick="btnView_Click" CssClass="btn btn-primary">
                                </asp:Button>
                        </div>
                        <br />
                        <br /><br />
                        <div id="dvPrint">
                        <div class="col-md-2">
                        <img src="../dist/img/DAP_Group_Ltd.png" alt="Site Logo" style="width:230px;height:40px;">
                        </div>
                        <div class="col-md-9" style="text-align:center">
                        <div class="col-md-12">
                        <span style="font-size:18px;"><b>RECONCILLATION REPORT</b></span>
                        </div>
                        <div class="col-md-12" style="text-align:center">
                        <asp:Label ID="lblSite" runat="server" Text="Site : "></asp:Label>
                        </div>
                        </div>
                        <div class="col-md-1" style="text-align:center">
                        <img src="../dist/img/logosl.png" class="img-circle" alt="Site Logo" style="width:40px;height:40px;">
                        </div>
                        
                        
                        <div class="col-md-6">
                        <asp:Label ID="lblMonth" runat="server" Text="Month : "></asp:Label>
                        </div>
                        <div class="col-md-6" style="text-align:right">
                        <asp:Label ID="lblDate" runat="server" Text="Date : " ></asp:Label>
                        </div>
                        <div class="col-md-12">
                        <div style="width:1000px;height:400px;overflow:scroll;">
                            <asp:GridView ID="gvConsolidate" runat="server" CssClass="table table-bordered" ShowFooter="true">
                            <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center"/>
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
</asp:Content>
