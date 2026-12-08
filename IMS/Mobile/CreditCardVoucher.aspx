<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreditCardVoucher.aspx.cs"
    Inherits="IMS.Mobile.CreditCardVoucher" %>

    <!DOCTYPE html>
    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">
        <title>Credit Card Payment Through Bank</title>
        <meta name="viewport" content="width=device-width, initial-scale=1" />
        <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
        <style>
            a.btn.doc-upload {
                background-color: #ffd8a8 !important;
                color: #5f370e !important;
                border: 1px solid #ffc078 !important;
            }

            a.btn.doc-view {
                background-color: #0d6efd !important;
                color: #ffffff !important;
                border: 1px solid #0d6efd !important;
            }
        </style>
    </head>

    <body class="bg-light">
        <form id="form1" runat="server" class="container py-4">
            <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />

            <div class="content-wrapper">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <ol class="breadcrumb mb-0">
                        <li class="breadcrumb-item active">Credit Card Payment Through Bank</li>
                    </ol>
                    <a href="CreditCardVoucher.aspx" class="btn btn-outline-danger btn-sm">RESET</a>
                    <a href="../Report/CreditCardVoucherReport.aspx" class="btn btn-outline-primary btn-sm">Report</a>
                    <asp:LinkButton ID="lnkLogout" runat="server" CssClass="btn btn-outline-danger btn-sm"
                        OnClick="lnkLogout_Click">
                        Logout
                    </asp:LinkButton>
                </div>

                <div class="card shadow p-3 mb-4">
                    <div class="card-header bg-primary text-white">
                        <h5 class="mb-0">Vendor Payment Details</h5>
                    </div>

                    <div class="card-body">
                        <div class="row g-3">
                            <!-- Voucher Info -->
                            <div class="col-md-4">
                                <label class="form-label fw-bold">Voucher No</label>
                                <asp:TextBox ID="txtVNo" runat="server" CssClass="form-control" ReadOnly="true">
                                </asp:TextBox>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label fw-bold">Voucher Date</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date">
                                    </asp:TextBox>

                                </div>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label fw-bold">Transaction Date</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtTransDate" runat="server" CssClass="form-control"
                                        TextMode="Date"></asp:TextBox>

                                </div>
                            </div>

                            <!-- Credit Card Details -->
                            <div class="col-md-4">
                                <label class="form-label fw-bold">Credit Card</label>
                                <asp:DropDownList ID="ddlCrCard" runat="server" CssClass="form-select"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlCrCard_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <%--<div class="col-md-4">
                                <label class="form-label fw-bold">Site</label>
                                <asp:DropDownList ID="ddlSite" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>--%>

                        <div class="col-md-4">
                            <label class="form-label fw-bold">Credit Card No</label>
                            <asp:TextBox ID="txtCrCardNo" runat="server" CssClass="form-control" ReadOnly="true">
                            </asp:TextBox>
                        </div>

                        <!-- Vendor Info -->
                        <div class="col-md-4">
                            <label class="form-label fw-bold">Local Vendor</label>
                            <asp:DropDownList ID="ddlVendor" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>

                        <%--<div class="col-md-4">
                            <label class="form-label fw-bold">Vendor Doc. No</label>
                            <asp:TextBox ID="txtVDocNo" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>--%>

                    <div class="col-md-4">
                        <label class="form-label fw-bold">Gross Amount</label>
                        <asp:TextBox ID="txtTransAmount" runat="server" CssClass="form-control text-end" Text="0.00"
                            AutoPostBack="true" OnTextChanged="txtTransAmount_TextChanged"></asp:TextBox>
                    </div>

                    <!-- Amount Section -->
                    <div class="col-md-4">
                        <label class="form-label fw-bold">GST</label>
                        <asp:TextBox ID="txtGST" runat="server" CssClass="form-control text-end" Text="0.00"
                            AutoPostBack="true" OnTextChanged="txtTransAmount_TextChanged"></asp:TextBox>
                    </div>

                    <div class="col-md-4">
                        <label class="form-label fw-bold">PST</label>
                        <asp:TextBox ID="txtPST" runat="server" CssClass="form-control text-end" Text="0.00"
                            AutoPostBack="true" OnTextChanged="txtTransAmount_TextChanged"></asp:TextBox>
                    </div>

                    <div class="col-md-4">
                        <label class="form-label fw-bold">Tips</label>
                        <asp:TextBox ID="txtTip" runat="server" CssClass="form-control text-end" Text="0.00"
                            AutoPostBack="true" OnTextChanged="txtTransAmount_TextChanged"></asp:TextBox>
                    </div>

                    <div class="col-md-4">
                        <label class="form-label fw-bold">Net Amount</label>
                        <asp:TextBox ID="txtNetAmt" runat="server" CssClass="form-control text-end" Text="0.00"
                            ReadOnly="true"></asp:TextBox>
                    </div>

                    <!-- Particulars -->
                    <div class="col-md-12">
                        <label class="form-label fw-bold">Particular</label>
                        <asp:TextBox ID="txtParticular" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <!-- Upload -->
                    <%--<div class="col-md-12">
                        <label class="form-label fw-bold">Upload File</label>
                        <asp:FileUpload ID="flUploadImage" runat="server" CssClass="form-control"></asp:FileUpload>
                </div>--%>

                <!-- Buttons -->
                <div class="col-md-12 d-flex flex-wrap gap-2 mt-3">
                    <asp:HiddenField ID="hfSNo" runat="server" />
                    <asp:Button ID="btnCreate" runat="server" Text="Create Expense" CssClass="btn btn-primary"
                        OnClick="btnCreate_Click" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update Expense" OnClick="btnUpdate_Click"
                        CssClass="btn btn-success" Style="display: none;" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete Expense" OnClick="btnDelete_Click"
                        CssClass="btn btn-danger" Style="display: none;"
                        OnClientClick="return confirm('Are You Sure Want To Delete The Record...!');" />
                </div>
            </div>
            </div>
            </div>

            <!-- Grid Section -->
            <div class="card shadow p-3">
                <div class="card-header bg-secondary text-white">
                    <h6 class="mb-0">Saved Vendor Payment Records</h6>
                </div>
                <div class="card-body border-bottom">
                    <div class="row g-3">
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Filter by Trans Date</label>
                            <asp:TextBox ID="txtFilterTransDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Filter by Amount</label>
                            <asp:TextBox ID="txtFilterAmount" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label class="form-label fw-bold">Filter by Total Amount</label>
                            <asp:TextBox ID="txtFilterTotalAmount" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-3 d-flex align-items-end">
                            <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary me-2" OnClick="btnFilter_Click" />
                            <asp:Button ID="btnClearFilter" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClearFilter_Click" />
                        </div>
                    </div>
                </div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvCrCard" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-bordered table-hover table-striped" ShowFooter="true"
                        AutoGenerateSelectButton="True" OnSelectedIndexChanged="gvCrCard_SelectedIndexChanged" AllowPaging="True" OnPageIndexChanging="gvCrCard_PageIndexChanging" OnRowDataBound="gvCrCard_RowDataBound">
                        <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="Site" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgSite" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                                    <asp:HiddenField ID="hfgSite" runat="server" Value='<%# Eval("SiteIds") %>'>
                                    </asp:HiddenField>
                                    <asp:HiddenField ID="hfgVendor" runat="server" Value='<%# Eval("Vendors") %>'>
                                    </asp:HiddenField>
                                    <asp:HiddenField ID="hfgSNo" runat="server" Value='<%# Eval("SNo") %>'>
                                    </asp:HiddenField>
                                    <asp:HiddenField ID="hfgVNo" runat="server" Value='<%# Eval("VoucherNo") %>'>
                                    </asp:HiddenField>
                                    <asp:HiddenField ID="hfgVDate" runat="server" Value='<%# Eval("VoucherDate") %>'>
                                    </asp:HiddenField>
                                    <asp:HiddenField ID="hfglink" runat="server" Value='<%# Eval("EXPLink") %>'>
                                    </asp:HiddenField>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Transaction Date" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgTransDate" runat="server" Text='<%# Eval("TransDate") %>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Credit Card " HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgCrCard" runat="server" Text='<%# Eval("CrCardNm") %>'>
                                    </asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Card No" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgCrCardNo" runat="server" Text='<%# Eval("CrCardNo") %>'>
                                    </asp:Label>
                                    <asp:HiddenField ID="hfgcrCard" runat="server" Value='<%# Eval("CrCardNo") %>'>
                                    </asp:HiddenField>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Vendor" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgVendor" runat="server" Text='<%# Eval("Vendor") %>'></asp:Label>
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
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="GST" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgGst" runat="server" Text='<%# Eval("GST") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PST" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgPst" runat="server" Text='<%# Eval("PST") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tips" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgTip" runat="server" Text='<%# Eval("Tips") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total Amtount" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgNetAmt" runat="server" Text='<%# Eval("NetAmt") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Particular" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblgParticular" runat="server" Text='<%# Eval("Particular") %>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Upload File">
                                <ItemTemplate>
                                    <a href='<%#"CreditCardUploadFile.aspx?SNO=" + Eval("SNo") %>'
                                        class="btn btn-sm btn-info text-white">Upload
                                    </a>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="View Document" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:HyperLink ID="lnkDocument" runat="server" CssClass="btn btn-sm"></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            </div>

            <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
            <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
            <script>
                function Changed() {
                    var trnsAmt = parseFloat($("#txtTransAmount").val()) || 0;
                    var GSTAmt = (trnsAmt / 105) * 5;
                    $("#txtGST").val(GSTAmt.toFixed(2));

                    var PSTAmt = parseFloat($("#txtPST").val()) || 0;
                    var TipAmt = parseFloat($("#txtTip").val()) || 0;

                    var netAmt = trnsAmt - (GSTAmt + PSTAmt + TipAmt);
                    $('#txtNetAmt').val(netAmt.toFixed(2));
                }

                $(function () {
                    // Datepickers (you can replace with a Bootstrap 5 datepicker if desired)
                    $('#txtDate, #txtTransDate').attr('type', 'date');

                    // Attach change events for real-time calculation if desired
                    $("#txtTransAmount, #txtPST, #txtTip").on("change keyup", function () {
                        Changed();
                    });
                });
            </script>

        </form>

        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
    </body>

    </html>