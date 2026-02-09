<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="CreditCardUploadFile.aspx.cs" Inherits="IMS.Mobile.CreditCardUploadFile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Login </title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server" class="container py-4">
        <div class="card shadow-lg p-4 rounded-3">           
            <div class="d-flex justify-content-between align-items-center mb-3">
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item active">Credit Card Attachement Details</li>
                </ol>
                <a class="link-dark" href="CreditCardVoucher.aspx">BACK</a>
                <asp:LinkButton ID="lnkLogout" runat="server" CssClass="btn btn-outline-danger btn-sm" OnClick="lnkLogout_Click">
                    Logout
                </asp:LinkButton>
            </div>
            <div class="row g-3">
                <div class="col-md-4">
                    <label for="txtVoucherNo" class="form-label">Credit Card SNO</label>
                    <asp:TextBox ID="txtSno" runat="server" CssClass="form-control" Enabled="false" />
                </div>
                <div class="col-md-12">
                    <label class="form-label fw-bold">Upload File</label>
                    <asp:FileUpload ID="flUploadImage" runat="server" CssClass="form-control"></asp:FileUpload>
                </div>
                <div class="col-12 text-center mt-4">
                    <asp:Button ID="btnSave" runat="server" Text="Upload" CssClass="btn btn-primary px-4" OnClick="btnSave_Click" />
                </div>
                <div class="col-md-4">
                    <asp:Label ID="lblInvalidUser" runat="server" ForeColor="Red"></asp:Label>
                </div>

                <div class="card shadow p-3">
                    <div class="card-header bg-secondary text-white">
                        <h6 class="mb-0">Saved Vendor Payment Records</h6>
                    </div>
                    <div class="card-body table-responsive">
                        <asp:GridView ID="gvCrCard" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-bordered table-hover table-striped"
                            ShowFooter="true" DataKeyNames="ID"
                            OnRowDeleting="gvCrCard_RowDeleting">

                            <HeaderStyle BackColor="#DEB886" HorizontalAlign="Center" />

                            <Columns>
                                <asp:BoundField DataField="CreditCardExpSNO" HeaderText="Credit Card SNO" />

                                <asp:TemplateField HeaderText="Uploaded File" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                         <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("ExpLink").ToString()) %>' target="_blank">
                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("ExpLink") %>'></asp:Label>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:CommandField ShowDeleteButton="true" ButtonType="Button" HeaderText="Action" />
                            </Columns>
                        </asp:GridView>

                    </div>
                </div>

            </div>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>

