<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="CreditCardExp.aspx.cs" Inherits="IMS.EOD.CreditCardExp" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="content-wrapper">
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Vendor Payment</li>
            </ol>
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i><b>Voucher No</b></i></span>
                                        <asp:TextBox ID="txtVNo" runat="server" class="form-control" ReadOnly="true">
                                        </asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Voucher Date</span>
                                        <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off"
                                            runat="server" class="form-control pull-right" ClientIDMode="Static">
                                        </asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Trans. Date</span>
                                        <asp:TextBox ID="txtTransDate" AutoCompleteType="Disabled" autocomplete="off"
                                            runat="server" class="form-control pull-right" ClientIDMode="Static">
                                        </asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12" style="padding-top: 4px;">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Credit Card</i></span>
                                        <asp:DropDownList ID="ddlCrCard" runat="server" class="form-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlCrCard_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <%-- <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Site</i></span>
                                        <asp:DropDownList ID="ddlSite" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                            </div>--%>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Credit Card No</i></span>
                                    <asp:TextBox ID="txtCrCardNo" runat="server" class="form-control" ReadOnly="true">
                                    </asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="padding-top: 4px;">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Local Vendor</i></span>
                                    <asp:DropDownList ID="ddlVendor" runat="server" class="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Vendor Doc. No</i></span>
                                    <asp:TextBox ID="txtVDocNo" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Gross Amount</i></span>
                                    <asp:TextBox ID="txtTransAmount" runat="server" class="form-control" Text="0.00"
                                        Style="text-align: right; padding-right: 10px;" AutoPostBack="true"
                                        OnTextChanged="txtTransAmount_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="padding-top: 4px;">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>GST</i></span>
                                    <asp:TextBox ID="txtGST" runat="server" class="form-control" Text="0.00"
                                        Style="text-align: right; padding-right: 10px;" AutoPostBack="true"
                                        OnTextChanged="txtTransAmount_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>PST</i></span>
                                    <asp:TextBox ID="txtPST" runat="server" class="form-control" Text="0.00"
                                        Style="text-align: right; padding-right: 10px;" AutoPostBack="true"
                                        OnTextChanged="txtTransAmount_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Tips</i></span>
                                    <asp:TextBox ID="txtTips" runat="server" class="form-control" Text="0.00"
                                        Style="text-align: right; padding-right: 10px;" AutoPostBack="true"
                                        OnTextChanged="txtTransAmount_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="padding-top: 4px;">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Net Amount</i></span>
                                    <asp:TextBox ID="txtNetAmt" runat="server" class="form-control" Text="0.00"
                                        Style="text-align: right; padding-right: 10px;" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="padding-top: 4px;">
                            <div class="col-md-12">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Particular</i></span>
                                    <asp:TextBox ID="txtParticular" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="padding-top: 4px;">
                            <div class="col-md-12">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Upload File</i></span>
                                    <asp:FileUpload ID="flUploadImage" runat="server" class="form-control"
                                        Style="padding: 0px 0px 0px 0px;"></asp:FileUpload>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="padding-top: 8px;">
                            <div class="col-md-12">
                                <asp:HiddenField ID="hfSNo" runat="server"></asp:HiddenField>
                                <asp:Button ID="btnCreate" runat="server" Text="Create Expense"
                                    OnClick="btnCreate_Click" CssClass="btn btn-primary" />
                                <asp:Button ID="btnUpdate" runat="server" Text="Update Card" OnClick="btnUpdate_Click"
                                    CssClass="btn btn-success" Style="display: none;" />
                                <asp:Button ID="btnDelete" runat="server" Text="Delete Card" OnClick="btnDelete_Click"
                                    CssClass="btn btn-danger" Style="display: none;"
                                    OnClientClick="return confirm('Are You Sure Want To Delete The Record...!');" />
                            </div>
                        </div>
                        <br />
                        <br />
                    </div>
                    <div class="box-body">
                        <div class="col-md-12">
                            <asp:GridView ID="gvCrCard" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-bordered" ShowFooter="true" AutoGenerateSelectButton="True"
                                OnSelectedIndexChanged="gvCrCard_SelectedIndexChanged"
                                OnRowDataBound="gvVendor_RowDataBound">
                                <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Site" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgSite" runat="server" Text='<%# Eval("SiteId") %>'>
                                            </asp:Label>
                                            <asp:HiddenField ID="hfgSite" runat="server" Value='<%# Eval("SiteIds") %>'>
                                            </asp:HiddenField>
                                            <asp:HiddenField ID="hfgVendor" runat="server"
                                                Value='<%# Eval("Vendors") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="hfgSNo" runat="server" Value='<%# Eval("SNo") %>'>
                                            </asp:HiddenField>
                                            <asp:HiddenField ID="hfgVNo" runat="server"
                                                Value='<%# Eval("VoucherNo") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="hfgVDate" runat="server"
                                                Value='<%# Eval("VoucherDate") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="hfglink" runat="server" Value='<%# Eval("EXPLink") %>'>
                                            </asp:HiddenField>
                                            <asp:HiddenField ID="hfgTips" runat="server" Value='<%# Eval("Tips") %>'>
                                            </asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Transaction Date"
                                        HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgTransDate" runat="server"
                                                Text='<%# Eval("TransDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Credit Card " HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgCrCard" runat="server" Text='<%# Eval("CrCardNm") %>'>
                                            </asp:Label>
                                            <asp:HiddenField ID="hfgcrCard" runat="server"
                                                Value='<%# Eval("CrCardNm") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Card No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgCrCardNo" runat="server" Text='<%# Eval("CrCardNo") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Card Name" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgCrCardName" runat="server"
                                                Text='<%# Eval("CreditCardName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Vendor" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgVendor" runat="server" Text='<%# Eval("Vendor") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Doc. No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgDocNo" runat="server" Text='<%# Eval("VendorDocNo") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Amount" ItemStyle-HorizontalAlign="Right"
                                        HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgAmt" runat="server" Text='<%# Eval("TransAmt") %>'
                                                Style="text-align: right;"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotalAmount" runat="server" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GST" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgGst" runat="server" Text='<%# Eval("GST") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotalGST" runat="server" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PST" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgPst" runat="server" Text='<%# Eval("PST") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotalPST" runat="server" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tips" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgTips" runat="server" Text='<%# Eval("Tips") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotalTips" runat="server" Font-Bold="true"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Net Amtount" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgNetAmt" runat="server" Text='<%# Eval("NetAmt") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotalNetAmount" runat="server" Font-Bold="true">
                                            </asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Particular" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblgParticular" runat="server"
                                                Text='<%# Eval("Particular") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Uploaded File" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <a id="fulink" href='../../FileUpload/<%# Eval("EXPLink") %>'
                                                target="_blank">
                                                <asp:Label ID="lblFileName" runat="server"
                                                    Text='<%# Eval("VoucherNo") %>'></asp:Label>
                                            </a>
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
        <script type="text/javascript">
            function calculateNet() {
                var trnsAmt = parseFloat($("#txtTransAmount").val()) || 0;
                var GSTAmt = parseFloat($("#txtGST").val()) || 0;
                var PSTAmt = parseFloat($("#txtPST").val()) || 0;
                var Tips = parseFloat($("#txtTips").val()) || 0;

                // Formula: Net amount = Gross amount - (GST+PST+Tip)
                var netAmt = trnsAmt - (GSTAmt + PSTAmt + Tips);
                $('#txtNetAmt').val(netAmt.toFixed(2));
            }

            $(document).on("input", "#txtTransAmount, #txtGST, #txtPST, #txtTips", function () {
                if (this.id === "txtTransAmount") {
                    var trnsAmt = parseFloat($(this).val()) || 0;
                    // Formula: Gst = Gross amount/105*5
                    var gst = (trnsAmt / 105 * 5);
                    $("#txtGST").val(gst.toFixed(2));
                }
                calculateNet();
            });
            $(function () {
                //Date picker
                $('#txtDate').datepicker({
                    autoclose: true,
                    format: 'dd-M-yyyy'
                });
                $('#txtTransDate').datepicker({
                    autoclose: true,
                    format: 'dd-M-yyyy'
                });
            });
        </script>
    </asp:Content>