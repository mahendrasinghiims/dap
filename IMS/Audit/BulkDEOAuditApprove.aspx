<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="BulkDEOAuditApprove.aspx.cs" Inherits="IMS.Audit.BulkDEOAuditApprove" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <script type="text/javascript">
        function toggleDeoAudit(source) {
            var grid = document.getElementById('<%= gvPending.ClientID %>');
            if (!grid) return;
            var inputs = grid.getElementsByTagName('input');
            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].type === 'checkbox') inputs[i].checked = source.checked;
            }
        }
    </script>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li><a href="DeoAudit.aspx">DEO Audit</a></li>
            <li class="active">Bulk Approve</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">Approve DEO Audit</h3>
                    </div>
                    <div class="box-body">
                        <div class="col-md-12" style="margin-bottom: 8px;">
                            Select the DEO audit forms waiting for you, then approve them together.
                            A final approver closes the form. Anyone else on the approval flow forwards it to the next approver.
                        </div>
                        <div class="col-md-12" style="margin-bottom: 12px;">
                            <div class="col-md-3">
                                <asp:Label ID="lblDateFrom" runat="server" Text="Date From"></asp:Label>
                                <asp:TextBox ID="txtDateFrom" Width="200px" runat="server" ClientIDMode="Static" autocomplete="off" placeholder="dd-MMM-yyyy"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <asp:Label ID="lblDateTo" runat="server" Text="Date To"></asp:Label>
                                <asp:TextBox ID="txtToDate" Width="200px" runat="server" ClientIDMode="Static" autocomplete="off" placeholder="dd-MMM-yyyy"></asp:TextBox>
                            </div>
                            <div class="col-md-4" style="padding-top: 18px;">
                                <asp:Button ID="btnApply" runat="server" CssClass="btn btn-primary" Text="Apply" CausesValidation="false" OnClick="btnApply_Click" />
                                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-default" Text="Reset" CausesValidation="false" OnClick="btnReset_Click" Style="margin-left: 8px;" />
                            </div>
                            <div class="col-md-12">
                                <asp:Label ID="lblFilterMsg" runat="server" Font-Bold="true"></asp:Label>
                            </div>
                        </div>
                        <div class="clearfix"></div>
                        <div class="col-md-12" style="margin-bottom: 12px;">
                            <div class="col-md-8">
                                <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                                <asp:TextBox ID="txtRemark" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Applied to every selected form"></asp:TextBox>
                            </div>
                            <div class="col-md-4" style="padding-top: 22px;">
                                <asp:Button ID="btnApproveSelected" runat="server" CssClass="btn btn-warning" Text="Approve Selected" CausesValidation="false" OnClick="btnApproveSelected_Click" OnClientClick="return confirm('Approve the selected DEO audit forms?');" />
                            </div>
                        </div>
                        <div class="clearfix"></div>
                        <div class="col-md-12">
                            <asp:GridView ID="gvPending" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" Width="100%"
                                EmptyDataText="No DEO audit forms are waiting for your approval." ShowHeaderWhenEmpty="true">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <input type="checkbox" onclick="toggleDeoAudit(this);" title="Select all" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                            <asp:HiddenField ID="hfId" runat="server" Value='<%# Eval("TransID") %>' />
                                            <asp:HiddenField ID="hfFlow" runat="server" Value='<%# Eval("FlowType") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="TransactionDocDate" HeaderText="EOD" />
                                    <asp:BoundField DataField="SiteName" HeaderText="Site Name" />
                                    <asp:BoundField DataField="Section" HeaderText="Section" />
                                    <asp:BoundField DataField="FormName" HeaderText="Form" />
                                    <asp:BoundField DataField="Detail" HeaderText="Detail" />
                                    <asp:BoundField DataField="Status" HeaderText="Status" />
                                    <asp:TemplateField HeaderText="Open">
                                        <ItemTemplate>
                                            <a href='<%# Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("SiteId") %>' target="_blank">View</a>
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
</asp:Content>
