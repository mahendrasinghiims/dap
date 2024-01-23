<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="ConsolidateFile.aspx.cs" Inherits="IMS.EOD.ConsolidateFile" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Consolidate Sale</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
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
                                    <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ReadOnly="true"
                                        ClientIDMode="Static" AutoPostBack="True" OnTextChanged="txtDate_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
                                <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <br />
                        <br />
                        <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 1100px;">
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Documents</b>&nbsp;&nbsp;(<asp:CheckBox ID="cb1" runat="server" Text="Pending" />)</span>
                                </div>

                                <div class="col-md-12">
                                    <asp:Panel ID="pCS1" runat="server" class="form-control" Style="height: 815px;">
                                        <asp:GridView ID="gvCS1" runat="server" AutoGenerateColumns="false" CssClass="table-bordered">
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm" runat="server" Text='<%# Eval("DocNm") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <div class="form-group has-success" id="dvOk" runat="server" style="display: none;">
                                                            <label class="control-label" for="inputSuccess"><i class="fa fa-check"></i></label>
                                                        </div>
                                                        <asp:HiddenField ID="hfOk" runat="server" Value='<%# Eval("DocFile") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>

                                        <br />
                                        <div class="col-md-6">
                                            <b>Fuel Sale</b>
                                        </div>
                                        <div class="col-md-6">
                                            <b>
                                                <asp:Label ID="lblFuelSaleAmount" runat="server"></asp:Label>
                                            </b>
                                        </div>
                                        <div class="col-md-6">
                                            <b>Merchandise</b>
                                        </div>
                                        <div class="col-md-6">
                                            <b>
                                                <asp:Label ID="lblMerchandise" runat="server"></asp:Label>
                                            </b>
                                        </div>
                                    </asp:Panel>
                                </div>
                                <br />
                                <%--<div class="col-md-12" style="text-align: center;">
                                    <span><b>Pending Invoice</b>&nbsp;&nbsp;(<asp:CheckBox ID="chkPendingInvoice" runat="server" Text="Pending" />)</span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlPendingInvoice" runat="server" class="form-control" Style="height: 220px;">
                                        <asp:GridView ID="grdPendingInvoices" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="File Name">
                                                    <ItemTemplate>
                                                        <a id="alink" href='../EOD/Invoice.aspx?date=<%# Eval("StrInitDate")%>&file=<%# Eval("PhysicalName")%>&EODFileID=<%# Eval("EODFileID")%>'>
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("StrInitDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Status" DataField="Status" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>--%>
                            </div>
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Cash Payout</b>&nbsp;&nbsp;(<asp:CheckBox ID="cb3" runat="server" Text="Pending" />)</span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS3" runat="server" class="form-control" Style="height: 330px;">
                                        <asp:GridView ID="gvCS3" runat="server" AutoGenerateColumns="false" CssClass="table-bordered">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("DocNmCash") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("DocFileCash") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Bank Drops Amount</b>&nbsp;&nbsp;(<asp:CheckBox ID="cb2" runat="server" Text="Pending" />)</span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS2" runat="server" class="form-control" Style="height: 259px;">
                                        <asp:GridView ID="gvCS2" runat="server" AutoGenerateColumns="false" CssClass="table-bordered">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm2" runat="server" Text='<%# Eval("DocNmSD") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocFile2" runat="server" Text='<%# Eval("DocFileSD") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />

                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Attendance</b>&nbsp;&nbsp;(<asp:CheckBox ID="cb4" runat="server" Text="Status" />)</span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS4" runat="server" class="form-control" Style="height: 220px; overflow:auto;">
                                        <asp:GridView ID="gvCS4" runat="server" AutoGenerateColumns="false" CssClass="table-bordered">
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Employee Name" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm4" runat="server" Text='<%# Eval("EmpName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <div class="form-group has-success" id="dvattendance" runat="server" style="display: none;">
                                                            <label class="control-label" for="inputSuccess"><i class="fa fa-check"></i></label>
                                                        </div>
                                                        <div class="form-group has-error" id="dvattendancew" runat="server" style="display: none;">
                                                            <label class="control-label" for="inputSuccess"><i class="fa fa-warning"></i></label>
                                                        </div>
                                                        <asp:HiddenField ID="hfEmpId" runat="server" Value='<%# Eval("EmpId") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                            <div class="clearfix"></div>

                        </asp:Panel>
                        <div class="col-md-12">
                            <br />
                            <%-- <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 660px;">    
                            </asp:Panel>--%>
                            <br />
                            <br />
                            <div align="center">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" Text="Submit" OnClick="btnSubmit_Click"></asp:Button>
                            </div>
                        </div>
                        <br />
                        <br />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>
