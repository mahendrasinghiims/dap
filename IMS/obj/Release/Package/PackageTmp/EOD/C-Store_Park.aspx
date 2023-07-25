<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="C-Store_Park.aspx.cs" Inherits="IMS.EOD.C_Store_Park" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Consolidate Sale Park</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <br />
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 500px;">
                                <div class="col-md-5">
                                    <div class="col-md-6">
                                        <asp:Label ID="Label2" runat="server" Text="Sales Doc Id : "></asp:Label>
                                        <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6" style="pointer-events: none">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"
                                                OnTextChanged="txtDate_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>C-Store
                                            Sale</b></i></span>
                                            <asp:TextBox ID="txtCStore" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="font-weight: bold; text-align: right;"></asp:TextBox>
                                        </div>
										<div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>Cigarettes
                                            Sale</b></i></span>
                                            <asp:TextBox ID="txtCigarettes" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="font-weight: bold; text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Tobacco
                                            Sale</i></span>
                                            <asp:TextBox ID="txtTobacco" runat="server" class="form-control" ReadOnly="true"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>


                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Online Lotto
                                            Sale</i></span>
                                            <asp:TextBox ID="txtLotto" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>									
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Scratch & Win</i></span>
                                            <asp:TextBox ID="txtScratchandWin" runat="server" class="form-control" ReadOnly="true"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
										<div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Bottle Deposit Skip
                                            Sale</i></span>
                                            <asp:TextBox ID="txtbtlDepositSkipSale" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>	
										<div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Skip
                                            Dishes</i></span>
                                            <asp:TextBox ID="txtbtlSkipDishes" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
																				<div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Phonecard Sale Activation
                                            Fees</i></span>
                                            <asp:TextBox ID="txtPhonecardSaleActivationFees" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
										<div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Giftcard and Gift
                                            Certificates</i></span>
                                            <asp:TextBox ID="txtGiftCardandGiftCert" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;GiftCard
                                            Sale</i></span>
                                            <asp:TextBox ID="txtGiftCardSale" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Other
                                            Sale</i></span>
                                            <asp:TextBox ID="txtOther" runat="server" class="form-control" ReadOnly="true" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>

                                        <br />

                                    </div>
                                </div>
                                <div class="col-md-7">
                                   
                                    <table class="table">
                                        <tr>
                                            <th style="width: 200px; background-color: #DEB886;">Tender Type
                                            </th>
                                            <th style="width: 100px; text-align: right; background-color: #DEB886;">Payment
                                            </th>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span>Difference POS</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <asp:Label ID="lblDifferencePOS" runat="server" Text="0.000"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span>Total Daily Rent</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <asp:Label ID="lblTotalDailyRent" runat="server" Text="0.000"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span>Total Daily Charges</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <asp:Label ID="lblTotalDailyCharges" runat="server" Text="0.000"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span>Total Daily Credits</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <asp:Label ID="lblTotalDailyCredits" runat="server" Text="0.000"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span>Settlements</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <asp:Label ID="lblSettlements" runat="server" Text="0.000"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span>Difference Settlements</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <asp:Label ID="lblDiffSettlements" runat="server" Text="0.000"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span>Difference EFT Notification</span>
                                            </td>
                                            <td style="text-align: right;">
                                                <asp:Label ID="lblDiffEFTNotification" runat="server" Text="0.000"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </asp:Panel>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine"
                                                Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
                                            <asp:TextBox ID="txtApp1" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine"
                                                Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp2" runat="server" Text="Audit"></asp:Label>
                                            <asp:TextBox ID="txtApp2" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine"
                                                Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp3" runat="server" Text="Management"></asp:Label>
                                            <asp:TextBox ID="txtApp3" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine"
                                                Style="width: 450px"></asp:TextBox>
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
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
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
