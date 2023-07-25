<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Incomm.aspx.cs" MasterPageFile="~/Controls/IMS.Master" Inherits="IMS.EOD.Incomm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Fuel Sale</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Incomm Invoice</h3>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="card-body">
                                    <button style="margin-bottom: 10px;" type="button" class="btn btn-primary" data-toggle="modal" data-target="#myModal">
                                        <i class="fa fa-plus-circle"></i>Import Excel  
                                    </button>
                                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                    <div class="form-group">
                                        <div class="col-md-6">
                                            <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
                                            <asp:DropDownList ID="ddlSite" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDelete_Click" />
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <div class="modal fade" id="myModal">
                                        <div class="modal-dialog">
                                            <div class="modal-content">
                                                <div class="modal-header">
                                                    <h4 class="modal-title">Import Excel File</h4>
                                                    <button type="button" class="close" data-dismiss="modal">×</button>

                                                </div>
                                                <div class="modal-body">
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="form-group">
                                                                <label>Choose excel file</label>
                                                                <div class="input-group">
                                                                    <div class="custom-file">
                                                                        <asp:FileUpload ID="FileUpload1" CssClass="custom-file-input" runat="server" />
                                                                        <label class="custom-file-label"></label>
                                                                    </div>
                                                                    <label id="filename"></label>
                                                                    <div class="input-group-append">
                                                                        <asp:Button ID="btnUpload" runat="server" CssClass="btn btn-outline-primary btn-danger" Text="Upload" OnClick="btnUpload_Click" />
                                                                    </div>
                                                                </div>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="modal-footer">
                                                    <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div style="width: 100%; overflow: scroll; max-height: 700px">
                                    <asp:GridView ID="GridView1" Width="600px" Height="300px" ShowHeader="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                        <EmptyDataTemplate>
                                            <div class="text-center">No record found</div>
                                        </EmptyDataTemplate>
                                        <Columns>
                                            <asp:BoundField HeaderText="ID" DataField="IncommInvoiceID" />
                                            <asp:BoundField HeaderText="InvouceNum" DataField="InvouceNum" />
                                            <asp:BoundField HeaderText="Location" DataField="Location" />
                                            <asp:BoundField HeaderText="Province" DataField="Province" />
                                            <asp:BoundField HeaderText="Terminal" DataField="Terminal" />
                                            <asp:BoundField HeaderText="ProductionDescription" DataField="ProductionDescription" />
                                            <asp:BoundField HeaderText="UPC" DataField="UPC" />
                                            <asp:BoundField HeaderText="SerialNumber" DataField="SerialNumber" />
                                            <asp:BoundField HeaderText="VAN16" DataField="VAN16" />
                                            <asp:BoundField HeaderText="TransDate" DataField="TransDate" />
                                            <asp:BoundField HeaderText="TransTime" DataField="TransTime" />
                                            <asp:BoundField HeaderText="PostDate" DataField="PostDate" />
                                            <asp:BoundField HeaderText="STAN" DataField="STAN" />
                                            <asp:BoundField HeaderText="IncomeRefNum" DataField="IncomeRefNum" />
                                            <asp:BoundField HeaderText="TransType" DataField="TransType" />
                                            <asp:BoundField HeaderText="TransCount" DataField="TransCount" />
                                            <asp:BoundField HeaderText="CardValue" DataField="CardValue" />
                                            <asp:BoundField HeaderText="ConsumerActivationFee" DataField="ConsumerActivationFee" />
                                            <asp:BoundField HeaderText="GrossCollection" DataField="GrossCollection" />
                                            <asp:BoundField HeaderText="CardCost" DataField="CardCost" />
                                            <asp:BoundField HeaderText="MerchantActivationFee" DataField="MerchantActivationFee" />
                                            <asp:BoundField HeaderText="OtherFee" DataField="OtherFee" />

                                            <asp:BoundField HeaderText="[GST/HST]" DataField="GST" />
                                            <asp:BoundField HeaderText="[PST/QST]" DataField="QST" />
                                            <asp:BoundField HeaderText="[GST/HSTCredit]" DataField="Credit" />
                                            <asp:BoundField HeaderText="TotalDue" DataField="TotalDue" />
                                            <asp:BoundField HeaderText="CurrentDate" DataField="CurrentDate" />
                                            <asp:TemplateField HeaderText="Delete">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkDelete" runat="server" />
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
</asp:Content>

