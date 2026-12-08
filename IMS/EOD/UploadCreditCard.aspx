<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="UploadCreditCard.aspx.cs" Inherits="IMS.EOD.UploadCreditCard" %>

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
                <li class="active">Credit Card Statement</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Upload Credit Card Statement</h3>

                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <%--<div class="col-md-4">
                                    <div class="form-group">
                                        <div class="input-group">
                                            <span class="input-group-addon">Site</span>
                                            <asp:DropDownList ID="ddlSite" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>--%>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <div class="input-group">
                                            <span class="input-group-addon">Credit Card</span>
                                            <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlType_SelectedIndexChanged" AutoPostBack="true">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <div class="input-group">
                                            <span class="input-group-addon">Bank Account No</span>
                                            <asp:DropDownList ID="ddlBank" runat="server" CssClass="form-control">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Statement From Date</span>
                                        <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Statement To Date</span>
                                        <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static" AutoCompleteType="Disabled" autocomplete="off">
                                        </asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Credit Balance</span>
                                        <asp:TextBox ID="txtCreditBalance" runat="server" class="form-control pull-right"
                                            Text="0">
                                        </asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                    </div>
                                </div>
                                <div class="col-md-12" style="padding-top: 8px;">
                                    <div class="card-body">
                                        <button style="margin-bottom: 10px;" type="button" class="btn btn-primary" data-toggle="modal" data-target="#myModal">
                                            <i class="fa fa-upload"></i>Import CSV File  
                                        </button>
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button Style="margin-bottom: 10px;" ID="btnClear" runat="server" CssClass="btn btn-danger" Text="Clear Records" OnClick="btnClear_Click" OnClientClick="return confirm('Are You Sure Want To Remove The Records ?');" />
                                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                        <button style="margin-bottom: 10px;" type="button" class="btn btn-primary" data-toggle="modal" data-target="#myModalStatement">
                                            <i class="fa fa-upload"></i>Upload Statement File  
                                        </button>
                                        <div class="modal fade" id="myModal">
                                            <div class="modal-dialog">
                                                <div class="modal-content">
                                                    <div class="modal-header">
                                                        <h4 class="modal-title">Import CSV File</h4>
                                                        <button type="button" class="close" data-dismiss="modal">×</button>

                                                    </div>
                                                    <div class="modal-body">
                                                        <div class="row">
                                                            <div class="col-md-12">
                                                                <div class="form-group">
                                                                    <label>Choose CSV file</label>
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
                                        <div class="modal fade" id="myModalStatement">
                                            <div class="modal-dialog">
                                                <div class="modal-content">
                                                    <div class="modal-header">
                                                        <h4 class="modal-title">Upload Statement File</h4>
                                                        <button type="button" class="close" data-dismiss="modal">×</button>

                                                    </div>
                                                    <div class="modal-body">
                                                        <div class="row">
                                                            <div class="col-md-12">
                                                                <div class="form-group">
                                                                    <label>Choose pdf file</label>
                                                                    <div class="input-group">
                                                                        <div class="custom-file">
                                                                            <asp:FileUpload ID="fileUploadStatement" runat="server" />
                                                                        </div>
                                                                        <label id="filenames"></label>
                                                                        <div class="input-group-append">
                                                                            <asp:Button ID="btnUploadStatement" runat="server" CssClass="btn btn-outline-primary btn-danger" Text="Upload" OnClick="btnUploadStatement_Click" />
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
                                </div>
                                <div style="width: 100%; overflow: scroll; max-height: 700px">
                                    <asp:GridView ID="GridView1" Width="100%" Height="150px" ShowHeader="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                        <EmptyDataTemplate>
                                            <div class="text-center">No record found</div>
                                        </EmptyDataTemplate>
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Bank Name" DataField="Bank" />
                                            <asp:BoundField HeaderText="Transaction Date" DataField="TransactionDate" />
                                            <asp:BoundField HeaderText="Description" DataField="Description" />
                                            <asp:BoundField HeaderText="Vendor Name" DataField="VendorDesc" HeaderStyle-Wrap="false" FooterStyle-Wrap="false" ItemStyle-Wrap="false" />
                                            <asp:BoundField HeaderText="Debit" DataField="BDebit" />
                                            <asp:BoundField HeaderText="Credit" DataField="BCredit" />
                                            <asp:BoundField HeaderText="Cheque No" DataField="BCheque" />
                                            <asp:BoundField HeaderText="Account No" DataField="AccountNo" />
                                            <asp:BoundField HeaderText="Bank Ref No" DataField="BankRefNo" />
                                            <asp:BoundField HeaderText="USDReceive" DataField="USDReceive" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div>
                                    Uploded Data
                                </div>
                                <div style="width: 100%; overflow: scroll; max-height: 700px">
                                    <asp:GridView ID="gvLastUploded" Width="100%" Height="150px" ShowHeader="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                        <EmptyDataTemplate>
                                            <div class="text-center">No record found</div>
                                        </EmptyDataTemplate>
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Bank Name" DataField="Bank" />
                                            <asp:BoundField HeaderText="Transaction Date" DataField="TransactionDate" />
                                            <asp:BoundField HeaderText="Description" DataField="Description" />
                                            <asp:BoundField HeaderText="Vendor Name" DataField="VendorDesc" HeaderStyle-Wrap="false" FooterStyle-Wrap="false" ItemStyle-Wrap="false" />
                                            <asp:BoundField HeaderText="Debit" DataField="BDebit" />
                                            <asp:BoundField HeaderText="Credit" DataField="BCredit" />
                                            <asp:BoundField HeaderText="Cheque No" DataField="BCheque" />
                                            <asp:BoundField HeaderText="Account No" DataField="AccountNo" />
                                            <asp:BoundField HeaderText="Bank Ref No" DataField="BankRefNo" />
                                            <asp:BoundField HeaderText="USDReceive" DataField="USDReceive" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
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
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>
