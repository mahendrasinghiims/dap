<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditTenderDetails.aspx.cs" Inherits="IMS.Audit.AuditTenderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        <%--function calculation() {
            var screenTotal = 0;
            var salesandtaxTotal = 0;
            var tenderTotal = 0;
            var cstoresale = 0, differenceSale = 0, shortage = 0;

            $(".ttl").each(function () {
                screenTotal += parseFloat(this.value);
                //$("#ContentPlaceHolder1_txtTotAllCat").val(screenTotal);
                $('#<%=txtTotAllCat.ClientID %>').val(screenTotal);
                cstoresale = $("#ContentPlaceHolder1_txtCStoreSale").val();
                if (cstoresale > 0) {
                    var otherSale = (cstoresale - screenTotal).toFixed(3);
                    $("#ContentPlaceHolder1_TextOtherSale").val(otherSale);
                }
                if (cstoresale > 0 && screenTotal > 0) {
                    differenceSale = (cstoresale - screenTotal).toFixed(3);
                    $("#ContentPlaceHolder1_txtDifference").val(differenceSale);
                }
            });

            $(".ttl1").each(function () {
                salesandtaxTotal += parseFloat(this.value);
                $("#ContentPlaceHolder1_txtSalesTaxTotal").val(salesandtaxTotal);
                //shortage = Math.abs(salesandtaxTotal - tenderTotal);
                shortage = (tenderTotal - salesandtaxTotal).toFixed(2);
                $("#ContentPlaceHolder1_txtOverShort").val(shortage);
            });
            $(".ttltender").each(function () {
                tenderTotal += parseFloat(this.value);
                $("#ContentPlaceHolder1_txttotalTender").val(tenderTotal);
                shortage = (tenderTotal - salesandtaxTotal).toFixed(2);
                $("#ContentPlaceHolder1_txtOverShort").val(shortage);
            });
        };
        $(document).ready(function () {
            calculation();
            $('.ttl').on('change', function (evt) {
                calculation();
            });
            $('.ttl1').on('change', function (evt) {
                calculation();
            });
            $('.ttl2').on('change', function (evt) {
                calculation();
            });
            $('.ttltender').on('change', function (evt) {
                calculation();
            });

        });--%>
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="#"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Consolidate Sale</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <h3>
                    <a href="DEOAudit.aspx">Tender Detail</a>
                </h3>
                <div class="box box-primary">
                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                        <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                            <ItemTemplate>
                                <table class="table">
                                    <tr>
                                        <td colspan="2">
                                            <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>--%>
                                                <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <br />
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 800px;">
                                <div class="col-md-7">
                                    <div class="col-md-6">
                                        <asp:Label ID="Label2" runat="server" Text="Sales Doc Id : "></asp:Label>
                                        <asp:TextBox ID="txtDocNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6" style="pointer-events: none">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i><b>C-Store Sale (Item Sales) excluding Gst</b></i></span>
                                            <asp:TextBox ID="txtCStoreSale" runat="server" class="form-control ttl2"
                                                Text="0.000" ReadOnly="true" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i><b>Cigarettes
                                            Sale</b></i></span>
                                            <asp:TextBox ID="txtCigarettes" runat="server" class="form-control ttl2"
                                                Text="0.000" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Tobacco + Cigars</i></span>
                                            <asp:TextBox ID="txtTobaccoSale" runat="server" class="form-control ttl "
                                                Text="0.000" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Online Lotto 
                                            Sale</i></span>
                                            <asp:TextBox ID="txtOnlineLottoSale" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Lotto Scratch</i></span>
                                            <asp:TextBox ID="txtScratchandWin" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;" ReadOnly="true"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Btle Deposit Skip/Uber/Doordash  </i></span>
                                            <asp:TextBox ID="txtBtlDepositSkipDish" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtBtlDepositSkipDish_TextChanged"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Skip/Uber/Doordesh Sale</i></span>
                                            <asp:TextBox ID="txtSkipDishes" runat="server" ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Total online Sale</i></span>
                                            <asp:TextBox ID="txtTotalonlineSale" runat="server" ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>                                        
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Phone Cards/Gift Cards (Prepaid Cards+Act. Fee's) </i></span>
                                            <asp:TextBox ID="txtPhoneCardSaleAndActFees" runat="server" ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                          <div class="input-group">
                                            <span class="input-group-addon"><i>Zero Rated gift cards/other gift cards and certificates </i></span>
                                            <asp:TextBox ID="txtGiftCard" runat="server" ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Misc Charges and Dep </i></span>
                                            <asp:TextBox ID="txtMiscChargesandDep" runat="server"   class="form-control ttl" Text="0.000" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtMiscChargesandDep_TextChanged"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Tot C-Store Sale Gift Card&Gift Cert&Deposit </i></span>
                                            <asp:TextBox ID="txtActivationFee" runat="server" ReadOnly="true" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                         <div class="input-group">
                                            <span class="input-group-addon"><i>Milk Sale </i></span>
                                            <asp:TextBox ID="txtMilkSale" runat="server"  ReadOnly="true"  class="form-control" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div> 
                                         <div class="input-group">
                                            <span class="input-group-addon"><i>WWF Sale </i></span>
                                            <asp:TextBox ID="txtWWFSale" runat="server"  ReadOnly="true"  class="form-control" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div> 
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>GST Collected </i></span>
                                            <asp:TextBox ID="txtGSTCollected" runat="server" class="form-control" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>PST Collected </i></span>
                                            <asp:TextBox ID="txtPSTCollected" runat="server" class="form-control" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>    
                                         <div class="input-group">
                                            <span class="input-group-addon"><i>Other Sales </i></span>
                                            <asp:TextBox ID="txtOthersale" runat="server" ReadOnly="true"  class="form-control" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>    
                                    </div>

                                </div>

                                <div class="col-md-5">
                                    <div class="row">
                                        <div class="col-md-10">
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;-----PDI ENTRY-----</i></span>
                                            </div>                                            
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Total Non Cash-Fuel Sales from PDI</i></span>
                                                <asp:TextBox ID="txtTotalNonCash" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;" AutoPostBack="True" OnTextChanged="txtTotalNonCash_TextChanged"></asp:TextBox>
                                            </div>
                                            <div class="input-group">
                                                <span class="input-group-addon"><i>Diff PDI vs C Store Sale</i></span>
                                                <asp:TextBox ID="txtDiffPDIvsCStoreSale" runat="server" class="form-control ttl" Text="0.000" ReadOnly="true" Style="text-align: right;"></asp:TextBox>
                                            </div>
                                        </div>
                                        
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Return/Forward To</span>
                                        <asp:DropDownList ID="ddlForwardTo" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Comment"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine"
                                                Style="width: 450px"></asp:TextBox>
                                        </div>

                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div style="height: 150px; width: 100%; overflow: scroll;">
                                        <div class="box-header with-border" style="color: #00C0EF;">
                                            <h3 class="box-title">Conversation On Tender Detail</h3>
                                        </div>
                                        <asp:GridView ID="gvConversation" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                            class="table table-bordered" ShowHeader="true">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIconsno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Forwarded By" DataField="ForwardedBy" />
                                                <asp:BoundField HeaderText="Forwarded To" DataField="ForwardedTo" />
                                                <asp:BoundField HeaderText="Datetime" DataField="Datetime" />
                                                <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix"></div>
                            <div class="clearfix"></div>
                            <div class="box-footer">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" OnClick="btnSubmit_Click" Text="Save And Update"></asp:Button>
                                <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                    Text="Approved" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                               <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                                   Text="Forward" OnClick="btnForwardToManagement_Click"></asp:Button>
                                <asp:Label ID="lblMsg" runat="server"></asp:Label>
                            </div>
                        </div>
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

