<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CreditCard.aspx.cs" Inherits="IMS.EOD.CreditCard" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            position: relative;
            display: table;
            border-collapse: separate;
            top: 1px;
            left: 0px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
        <h1>
            <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            <%--<small>Preview</small>--%>
        </h1>
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <%--<li><a href="#">Forms</a></li>--%>
            <li class="active">Credit Card Master</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">Credit Card Master</h3>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4 col-md-offset-4">
                                    <%--<div class="input-group">
                                        
                                        <table><tr><td><asp:RadioButton ID="rbActive" runat="server" GroupName="Act" CssClass="form-control" Text=" Active" Checked="true"></asp:RadioButton></td><td><asp:RadioButton ID="rbInActive" runat="server" GroupName="Act" CssClass="form-control" Text=" Inactive"></asp:RadioButton></td></tr></table>
                                            
                                            
                                    </div>--%>
                                </div>
                            </div>
                            <div class="col-md-12" style="padding-top: 8px">
                                <div class="col-md-4">
                                    <div class="auto-style1">
                                        <span class="input-group-addon">Company</span>
                                    <asp:DropDownList ID="ddlCompany" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site</span>
                                    <asp:DropDownList ID="ddlSite" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">cr. Card Name</span>
                                    <asp:TextBox ID="txtCreditNm" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12" style="padding-top: 4px">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Credit Card No</span>
                                        <asp:TextBox ID="txtCreditNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Expiry Date<i class="fa fa-calendar right"></i></span>
                                        <asp:TextBox ID="txtEDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Security No</span>
                                        <asp:TextBox ID="txtSecurityNo" runat="server" class="form-control" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12" style="padding-top: 4px">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Bank</span>
                                        <asp:DropDownList ID="ddlBank" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-8">
                                    <div class="input-group">
                                        <span class="input-group-addon">Particular</span>
                                        <asp:TextBox ID="txtParticular" runat="server" class="form-control" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>                                
                            </div>
                            <div class="col-md-12" style="padding-top: 4px">
                                <div class="col-md-4">
                                    <asp:HiddenField ID="hfSNo" runat="server"></asp:HiddenField>
                                    <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                        Text="Save" OnClick="btnSubmit_Click"></asp:Button>
                                    <asp:Button ID="btnUpdate" runat="server" Text="Update Expense" OnClick="btnUpdate_Click" CssClass="btn btn-success" style="display:none;"/>
                                <asp:Button ID="btnDelete" runat="server" Text="Delete Expense" OnClick="btnDelete_Click" CssClass="btn btn-danger" style="display:none;" OnClientClick="return confirm('Are You Sure Want To Delete The Record...!');"/>
                                </div>
                            </div>
                            <div class="col-md-12" style="padding-top: 8px">
                                <div style="width: 100%; overflow: scroll; max-height: 700px">
                                    <asp:GridView ID="GridView1" Width="600px" Height="150px" ShowHeader="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" AutoGenerateSelectButton="True" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                                        <EmptyDataTemplate>
                                            <div class="text-center">No record found</div>
                                        </EmptyDataTemplate>
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    <asp:HiddenField ID="hfgSNo" runat="server" Value='<%# Eval("SNo") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="hfgComp" runat="server" Value='<%# Eval("Companuy") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="hfgSite" runat="server" Value='<%# Eval("SiteIds") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="hfgBank" runat="server" Value='<%# Eval("Bank") %>'></asp:HiddenField>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Company" ItemStyle-Wrap="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComp" runat="server" Text='<%# Eval("CompanuyNm") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Site" ItemStyle-Wrap="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgSiteId" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Credit Card Name"  ItemStyle-Wrap="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCrCardNm" runat="server" Text='<%# Eval("CrCardNm") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Credit Card No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCrCardNo" runat="server" Text='<%# Eval("CrCardNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Expiry Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblExpDt" runat="server" Text='<%# Eval("ExpDate") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Security No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSCode" runat="server" Text='<%# Eval("SCode") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Credit Card Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCrCardStatus" runat="server"></asp:Label>
                                                    <asp:HiddenField ID="hfgStatus" runat="server" Value='<%# Eval("CardStatus") %>'></asp:HiddenField>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Bank Name" DataField="Bank" />                                            
                                            <asp:TemplateField HeaderText="Particular">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblParticular" runat="server" Text='<%# Eval("Particular") %>'></asp:Label>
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
        </div>
        </section>
    </div>


    <script type="text/javascript">
        //$(document).on("click", "[id*=iCrDel]", function (ele) {
        //    var row = $(this).closest("tr");
        //    var eid = row.find("td").eq(9).find("span").eq(0).html();
        //    $.ajax({
        //        type: "POST",
        //        url: "/EOD/CreditCard.aspx/DelCrCard",
        //        data: '{eid: "' + eid + '" }',
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "Json",
        //        success: function (response) {
        //            alert('This Record is Deleted Successfully');
        //            location.reload();
        //        },
        //        failure: function (response) {
        //            alert(response.responseText);
        //        },
        //        error: function (response) {
        //            alert(response.responseText);
        //        }
        //    });

        //});
        $(function () {
            $('#txtEDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>


</asp:Content>
