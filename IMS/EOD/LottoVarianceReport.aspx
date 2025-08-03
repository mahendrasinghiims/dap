<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="LottoVarianceReport.aspx.cs" Inherits="IMS.EOD.LottoVarianceReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Lotto Variance Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Lotto Variance Report                                                             
                            </h3>
                            <br />

                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                                    <asp:TextBox ID="txtDateFrom" Width="200px" runat="server" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="Label1" runat="server" Text="To Date"></asp:Label>
                                    <asp:TextBox ID="txtToDate" Width="200px" runat="server" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary btnStyle"
                                        Text="Search" OnClick="btnSubmit_Click"></asp:Button>
                                </div>
                            </div>
                            <asp:GridView ID="gvFrontendTobaccoInventory" runat="server" AutoGenerateColumns="False" class="table table-bordered">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="SaleDocDate" HeaderText="Transaction Date" />
                                    <asp:BoundField DataField="ScratchQuantity" HeaderText="Scratch Quantity" />
                                    <asp:BoundField DataField="TotalLottoSold" HeaderText="Online Quantity" />
                                    <asp:BoundField DataField="ShiftDiffPayout" HeaderText="Payout Diff" />
                                    <asp:BoundField DataField="OverShort" HeaderText="Over/Short" />
                                </Columns>
                            </asp:GridView>

                        </div>

                    </div>
                </div>

            </div>
        </section>
    </div>
    <script type="text/javascript">
        $(function () {
            $('#txtDateFrom').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        })
    </script>
</asp:Content>


