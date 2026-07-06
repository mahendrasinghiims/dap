<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ConsolidateCreditCard.aspx.cs" Inherits="IMS.EOD.ConsolidateCreditCard" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../dist/css/jquery-ui.css" rel="stylesheet" />
    <style type="text/css">
        .auto-style1 {
            display: block;
            width: 100%;
            font-size: 14px;
            line-height: 1.42857143;
            color: #555;
            border-radius: 0;
            -webkit-box-shadow: inset 0 1px 1px rgba(0, 0, 0, .075);
            box-shadow: none;
            -webkit-transition: border-color ease-in-out .15s, -webkit-box-shadow ease-in-out .15s;
            -o-transition: border-color ease-in-out .15s, box-shadow ease-in-out .15s;
            transition: border-color ease-in-out .15s, box-shadow ease-in-out .15s;
            left: 0px;
            top: 0px;
            border: 1px solid #d2d6de;
            padding: 6px 12px;
            background-color: #fff;
            background-image: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Reconcile Credit Card</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Consolidate Credit Card</h3>

                        </div>
                        <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                            <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                <ItemTemplate>
                                    <table class="table">
                                        <tr>
                                            <td colspan="2">
                                                <a href='<%# Eval("FileUrl") %>' target="_blank">
                                                    <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("fileName") %>'></asp:Label>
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
                                <%--<div class="col-md-3">
                                    <div class="form-group">
                                        <div class="input-group" style="z-index: 1;">
                                            <span class="input-group-addon">Site</span>
                                            <asp:DropDownList ID="ddlSite" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>--%>

                                <div class="col-md-5">
                                    <div class="form-group" style="z-index: 1;">
                                        <div class="input-group">
                                            <span class="input-group-addon">Credit Card</span>
                                            <asp:DropDownList ID="ddlType" runat="server" CssClass="auto-style1" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddlType_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group" style="z-index: 1;">
                                        <div class="input-group">
                                            <span class="input-group-addon">Statement Date</span>
                                            <asp:DropDownList ID="ddlstatement" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnView" runat="server" class="btn btn-primary"
                                        Text="View" OnClick="btnView_Click"></asp:Button>
                                </div>

                            </div>
                            <div class="col-md-12">
                                <div class="col-md-3" style="display: none;">
                                    <div class="input-group date" style="z-index: 1;">
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3" style="display: none;">
                                    <div class="input-group date" style="z-index: 1;">
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static" AutoCompleteType="Disabled" autocomplete="off">
                                        </asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12" style="padding-top: 8px">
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
                                            <asp:TemplateField HeaderText="Transaction Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTrnDate" runat="server" Text='<%# Eval("TransactionDate") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtDescript" runat="server" CssClass="form-control" Text='<%# Eval("Description") %>' Style="width: 200px;" TextMode="MultiLine"></asp:TextBox>
                                                    <i class="fa fa-edit" id="iDescp" style="cursor: default; color: green;">Update</i>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Debit" DataField="BDebit" />
                                            <asp:BoundField HeaderText="Credit" DataField="BCredit" />
                                            <asp:TemplateField HeaderText="Credit Card Expenses">
                                                <ItemTemplate>
                                                    <i class="fa fa-edit" id="iCreditPay"></i>
                                                    <asp:Label ID="lblCrPayment" runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Invoice">
                                                <ItemTemplate>
                                                    <i class="fa fa-edit" id="invoicePay"></i>
                                                    <asp:Label ID="lblInvPayment" runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="CC(Bank Payment)">
                                                <ItemTemplate>
                                                    <i class="fa fa-edit" id="iCrDeposit"></i>
                                                    <asp:Label ID="lblcrInvPayment" runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Direct Reconcile" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <HeaderStyle Width="120px" />
                                                <ItemStyle Width="120px" />
                                                <ItemTemplate>
                                                    <i class="fa fa-edit" style="margin-right: 5px;" id="iDiReconcile"></i>
                                                    <asp:Label ID="lblDiReconcile" runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reconcile Amount">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblReConcAmt" runat="server" Text='<%# Eval("TotalAmt") %>'></asp:Label>
                                                    <i class="fa fa-edit" id="iReAmount" style="cursor: default;">Clear</i>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="">
                                                <ItemTemplate>
                                                    <asp:Label ID="hfSNo" runat="server" Text='<%# Eval("SNo") %>' ForeColor="White"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div>
                                    <asp:Button ID="btnReconsile" runat="server" CssClass="btn btn-primary" Text="Reconcile" OnClick="btnReconsile_Click"></asp:Button>
                                    <asp:Button ID="btnCreate" runat="server" CssClass="btn btn-success" Text="Create Reconcile No" OnClick="btnCreate_Click" Style="display: none"></asp:Button>
                                </div>
                                <div>
                                    <asp:Label ID="lblReConcile" runat="server" Text=":: Reconciled Records ::" Style="font-size: 18px; color: #367FA9; font-weight: bold;"></asp:Label>
                                </div>
                                <div>
                                    <div style="width: 100%; overflow: scroll; max-height: 700px">
                                        <asp:GridView ID="gvRecon2" Width="100%" Height="150px" ShowHeader="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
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
                                                <asp:BoundField HeaderText="Description" DataField="BankRefNo" />
                                                <asp:BoundField HeaderText="Vendor Name" DataField="VendorDesc" HeaderStyle-Wrap="false" FooterStyle-Wrap="false" ItemStyle-Wrap="false" />
                                                <asp:BoundField HeaderText="Debit" DataField="BDebit" />
                                                <asp:BoundField HeaderText="Credit" DataField="BCredit" />
                                                <asp:BoundField HeaderText="Cheque No" DataField="BCheque" />
                                                <asp:TemplateField HeaderText="Credit Card">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReConCrCard" runat="server" Text='<%# Eval("CrCardNm") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Invoice No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReInv" runat="server" Text='<%# Eval("InvId") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="CC(Bank Payment)">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReCrCardDeposit" runat="server" Text='<%# Eval("CrCardPayId") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Reconcile Amount" DataField="TotalAmt" />
                                                <asp:TemplateField HeaderText="Action">
                                                    <ItemTemplate>
                                                        <i class="fa fa-remove" id="iClearBank"></i>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="">
                                                    <ItemTemplate>
                                                        <asp:Label ID="hfSNoRe" runat="server" Text='<%# Eval("SNo") %>' ForeColor="White"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="InvoiceType" DataField="MatchType" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                            <div id="dialog" style="display: none; z-index: 2; background-color: lightblue;">
                                <table id="tbl_rpt" class="table scrolltable">
                                    <thead>
                                    </thead>
                                    <tbody>
                                    </tbody>
                                </table>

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
    <script type="text/javascript">    

        $(document).on("click", "[id*=iCreditPay]", function (ele) {
            debugger;
            $('#lblInvtotalamount').text("0.00");
            var row = $(this).closest("tr");
            var eids = row.find("td").eq(11).find("span").eq(0).html();
            var sdate = $('#ddlstatement').val().split('|');
            var frdt = sdate[0];
            var todt = sdate[1];// row.find("td").eq(2).find("span").eq(0).html();
            var card = $("#ddlType option:selected").val();
            var eid = eids + "|" + frdt + "|" + todt + "|" + card;
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/GetCreditCard",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Transaction Date</label></th><th><label style="font-size:16px;">Credit Card Name</label></th><th><label style="font-size:16px;">Credit Card No</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Net Amount</label></th><th><label style="font-size:16px;">CreditCardId</label></th><th><label style="font-size:16px;">SiteName</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr><td><input type=checkbox id=chk1 onclick='calculateInvoiceAmount()'></td>";
                        for (var k in data[key]) {
                            //row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                            if (k === "SNo") {
                                invoiceNo = data[key][k];
                                var url = "../EOD/CreditCardExp.aspx?SId=" + data[key]["SiteId"] + "&VId=" + encodeURIComponent(data[key]["SNo"]);
                                row1 = row1 + '<td><a href="' + url + '" target="_blank">' + invoiceNo + '</a></td>';
                            }
                            else {
                                row1 = row1 + '<td>' + data[key][k] + '</td>';
                            }
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    if ($('#searchInput').length === 0) {
                        $('#tbl_rpt').before('<label for="Search">Search:</label><input type="text" id="searchInput" placeholder="Search for Particular..."></tr></td>');
                    }
                    $("#searchInput").off("keyup").on("keyup", function () {
                        var value = $(this).val().toLowerCase();
                        $("#tbl_rpt tbody tr").filter(function () {
                            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
                        });
                    });
                    $("#dialog").dialog({
                        title: "Credit Card Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        create: function () {
                            $(this).closest(".ui-dialog").find(".ui-dialog-buttonpane")
                                .prepend('<div style="float:left; padding: 10px;" id=divInv>Total Amount: $<span id="lblInvtotalamount">0.00</span></div>');
                        },
                        buttons: {
                            "Save": {
                                text: 'Match',
                                class: 'btn btn-primary',
                                click: function () {
                                    var amt = 0.00;
                                    var bdid = "";
                                    $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                                        var this_row = $(this).closest("tr")[0];
                                        var _TrnDate = this_row.cells[1].innerHTML;
                                        var _CrNm = this_row.cells[2].innerHTML;
                                        var _CrNo = this_row.cells[3].innerHTML;
                                        var _Vendor = this_row.cells[4].innerHTML;
                                        var _NetAmt = this_row.cells[5].innerHTML;
                                        var _bid = this_row.cells[6].innerText;
                                        amt = parseFloat(amt) + parseFloat(_NetAmt);
                                        if (bdid == "") {
                                            bdid = _bid;
                                        }
                                        else {
                                            bdid = bdid + "," + _bid;
                                        }
                                    });
                                    eids = eids + "|" + amt + "|" + bdid,
                                        $.ajax({
                                            type: "POST",
                                            url: "../EOD/ConsolidateCreditCard.aspx/ConsoCreditCard",
                                            data: '{eid: "' + eids + '" }',
                                            contentType: "application/json; charset=utf-8",
                                            dataType: "Json",
                                            success: function (response) {
                                                $("#dialog").dialog("close");
                                                alert('This Record Successfully Reconciled');
                                                location.reload();
                                            },
                                            failure: function (response) {
                                                alert(response.responseText);
                                            },
                                            error: function (response) {
                                                alert(response.responseText);
                                            }
                                        });
                                }
                            },
                            "Cancel": {
                                text: 'Cancel',
                                class: 'btn btn-default',
                                click: function () {
                                    $(this).dialog("close");
                                }
                            }
                        },
                        modal: true
                    });
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });
        $(document).on("click", "[id*=invoicePay]", function (ele) {
            debugger;
            $('#lblInvtotalamount').text("0.00");
            var row = $(this).closest("tr");
            var eids = row.find("td").eq(11).find("span").eq(0).html();
            var sdate = $('#ddlstatement').val().split('|');
            var frdt = sdate[0];
            var todt = sdate[1];// row.find("td").eq(2).find("span").eq(0).html();
            var card = $("#ddlType option:selected").text();

            var ddlSite = $("[id*=ddlSite]");
            var siteid = ddlSite.val();

            var ddlcreditcard = $("[id*=ddlType]");
            var creditCard = ddlcreditcard.val();

            var eid = eids + "|" + frdt + "|" + todt + "|" + card + "|" + siteid + "|" + creditCard;
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/GetInvCard",
                data: '{eid: "' + eid + '" }',
                data: JSON.stringify({ eid: eid }),
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Invoice Date</label></th><th><label style="font-size:16px;"> </label></th><th><label style="font-size:16px;">Invoice No</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Total Amount</label></th><th><label style="font-size:16px;">Invoice Id</label></th><th><label style="font-size:16px;">SiteName</label></th><th><label style="font-size:16px;">SiteCode</label><label style="font-size:16px;">Date</label></th><label style="font-size:16px;">InvoiceType</label></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        //row1 = "<tr><td><input type=checkbox id=chk1 onclick='calculateInvoiceAmount()'></td>";
                        var isReconciled = data[key]["ReconcileStatus"] == "1";
                        if (isReconciled) {
                            row1 = "<tr><td><span class='label label-success'>Reconciled</span></td>";
                        } else {
                            row1 = "<tr><td><input type=checkbox id=chk1 onclick='calculateInvoiceAmount()'></td>";
                        }

                        for (var k in data[key]) {
                            //row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                            if (k === "SNo") {
                                invoiceNo = data[key][k];
                                var url = "../EOD/Invoice.aspx?SId=" + data[key]["SiteId"] + "&VId=" + encodeURIComponent(data[key]["SNo"]);
                                row1 = row1 + '<td style=color:blue;><a href="' + url + '" target="_blank">' + invoiceNo + '</a></td>';
                            } else if (k === "InvoiceId") {
                                invoiceId = data[key][k];
                            } else {
                                row1 = row1 + '<td>' + data[key][k] + '</td>';
                            }
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    if ($('#searchInput').length === 0) {
                        $('#tbl_rpt').before('<label for="Search">Search:</label><input type="text" id="searchInput" placeholder="Search for Particular..."></tr></td>');
                    }
                    $("#searchInput").off("keyup").on("keyup", function () {
                        var value = $(this).val().toLowerCase();
                        $("#tbl_rpt tbody tr").filter(function () {
                            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
                        });
                    });
                    $("#dialog").dialog({
                        title: "Invoice Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        create: function () {
                            $(this).closest(".ui-dialog").find(".ui-dialog-buttonpane")
                                .prepend('<div style="float:left; padding: 10px;" id=divInv>Total Amount: $<span id="lblInvtotalamount">0.00</span></div>');
                        },
                        buttons: {
                            "Save": {
                                text: 'Match',
                                class: 'btn btn-primary',
                                click: function () {
                                    debugger;
                                    var amt = 0.00;
                                    var bdid = "";
                                    var _type = "";
                                    $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                                        var this_row = $(this).closest("tr")[0];
                                        var _TrnDate = this_row.cells[1].innerHTML;
                                        var _CrNm = this_row.cells[2].innerHTML;
                                        var _CrNo = this_row.cells[3].innerHTML;
                                        var _Vendor = this_row.cells[4].innerHTML;
                                        var _bid = this_row.cells[6].innerText;
                                        var _NetAmt = this_row.cells[5].innerHTML;
                                        _type = this_row.cells[10].innerText;
                                        amt = parseFloat(amt) + parseFloat(_NetAmt);
                                        if (bdid == "") {
                                            bdid = _bid;
                                        }
                                        else {
                                            bdid = bdid + "," + _bid;
                                        }
                                    });
                                    eids = eids + "|" + amt + "|" + bdid + "|" + _type,
                                        $.ajax({
                                            type: "POST",
                                            url: "../EOD/ConsolidateCreditCard.aspx/ConsoInvCard",
                                            data: JSON.stringify({ eid: eids }),
                                            contentType: "application/json; charset=utf-8",
                                            dataType: "Json",
                                            success: function (response) {
                                                $("#dialog").dialog("close");
                                                alert('This Record Successfully Reconciled');
                                                location.reload();
                                            },
                                            failure: function (response) {
                                                alert(response.responseText);
                                            },
                                            error: function (response) {
                                                alert(response.responseText);
                                            }
                                        });
                                }
                            },
                            "Cancel": {
                                text: 'Cancel',
                                class: 'btn btn-default',
                                click: function () {
                                    $(this).dialog("close");
                                }
                            }
                        },
                        modal: true
                    });
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });
        $(document).on("click", "[id*=iCrDeposit]", function (ele) {
            $('#lblInvtotalamount').text("0.00");
            var row = $(this).closest("tr");
            var eids = row.find("td").eq(11).find("span").eq(0).html();
            var sdate = $('#ddlstatement').val().split('|');
            var frdt = sdate[0];
            var todt = sdate[1];// row.find("td").eq(2).find("span").eq(0).html();
            var card = $("#ddlType option:selected").text();
            var eid = eids + "|" + frdt + "|" + todt + "|" + card;
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/GetCrCardDeposit",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Transaction Date</label></th><th><label style="font-size:16px;">Credit Card Name</label></th><th><label style="font-size:16px;"> </label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Net Amount</label></th><th><label style="font-size:16px;">CreditCardId</label></th><th><label style="font-size:16px;">SiteName</label></th><th><label style="font-size:16px;">SiteId</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr><td><input type=checkbox id=chk1 ></td>";
                        for (var k in data[key]) {
                            //   row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                            if (k === "SNo") {
                                invoiceNo = data[key][k];
                                var url = "../EOD/CreditCardPayment.aspx?SId=" + data[key]["SiteId"] + "&VId=" + encodeURIComponent(data[key]["SNo"]);
                                row1 = row1 + '<td><a href="' + url + '" target="_blank">' + invoiceNo + '</a></td>';
                            }
                            else {
                                row1 = row1 + '<td>' + data[key][k] + '</td>';
                            }
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    if ($('#searchInput').length === 0) {
                        $('#tbl_rpt').before('<label for="Search">Search:</label><input type="text" id="searchInput" placeholder="Search for Particular..."></tr></td>');
                    }
                    $("#searchInput").off("keyup").on("keyup", function () {
                        var value = $(this).val().toLowerCase();
                        $("#tbl_rpt tbody tr").filter(function () {
                            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
                        });
                    });
                    $("#dialog").dialog({
                        title: "CC(Bank Payment) Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        create: function () {
                            $(this).closest(".ui-dialog").find(".ui-dialog-buttonpane")
                                .prepend('<div style="float:left; padding: 10px;" id=divInv>Total Amount: $<span id="lblInvtotalamount">0.00</span></div>');
                        },
                        buttons: {
                            "Save": {
                                text: 'Match',
                                class: 'btn btn-primary',
                                click: function () {
                                    var amt = 0.00;
                                    var bdid = "";
                                    $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                                        var this_row = $(this).closest("tr")[0];
                                        var _TrnDate = this_row.cells[1].innerHTML;
                                        var _CrNm = this_row.cells[2].innerHTML;
                                        var _CrNo = this_row.cells[3].innerHTML;
                                        var _Vendor = this_row.cells[4].innerHTML;
                                        var _NetAmt = this_row.cells[5].innerHTML;
                                        var _bid = this_row.cells[6].innerText;
                                        amt = parseFloat(amt) + parseFloat(_NetAmt);
                                        if (bdid == "") {
                                            bdid = _bid;
                                        }
                                        else {
                                            bdid = bdid + "," + _bid;
                                        }
                                    });
                                    eids = eids + "|" + amt + "|" + bdid,
                                        $.ajax({
                                            type: "POST",
                                            url: "../EOD/ConsolidateCreditCard.aspx/ConsoCrCardDeposit",
                                            data: '{eid: "' + eids + '" }',
                                            contentType: "application/json; charset=utf-8",
                                            dataType: "Json",
                                            success: function (response) {
                                                $("#dialog").dialog("close");
                                                alert('This Record Successfully Reconciled');
                                                location.reload();
                                            },
                                            failure: function (response) {
                                                alert(response.responseText);
                                            },
                                            error: function (response) {
                                                alert(response.responseText);
                                            }
                                        });
                                }
                            },
                            "Cancel": {
                                text: 'Cancel',
                                class: 'btn btn-default',
                                click: function () {
                                    $(this).dialog("close");
                                }
                            }
                        },
                        modal: true
                    });
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });

        $(document).on("click", "[id*=iReAmount]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(11).find("span").eq(0).html();
            //eid = eid + "|" + bdid + "|" + invid + "|" + invretid;
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/DelUnRecon",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    alert('This Record Successfully Unreconciled');
                    location.reload();
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });
        $(document).on("click", "[id*=iClearBank]", function (ele) {
            debugger;
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(13).find("span").eq(0).html();
            var ccpay = row.find("td").eq(10).find("span").eq(0).html();
            var invretid = row.find("td").eq(9).find("span").eq(0).html();
            var Crretid = row.find("td").eq(8).find("span").eq(0).html();
            eid = eid + "|" + invretid + "|" + Crretid + "|" + ccpay + "";
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/DelBankDrop",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    location.reload();
                    alert('This Record Successfully Unreconciled');

                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });
        $(document).on("click", "[id*=iDescp]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(11).find("span").eq(0).html();
            var toDesc = row.find("textarea[id*=txtDescript]").val();
            var eid = eid + "|" + toDesc;
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/GetDesc",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    alert('Update Description Successfully.');
                    location.reload();
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });


        $(document).on("click", "[id*=lblReConCrCard]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(8).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/GetBDropCrCardDetail",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Transaction Date</label></th><th><label style="font-size:16px;">Credit Card Name</label></th><th><label style="font-size:16px;">Credit Card No</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Net Amount</label></th><th><label style="font-size:16px;">CreditCardId</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr>";
                        for (var k in data[key]) {
                            //row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                            if (k === "SNo") {
                                invoiceNo = data[key][k];
                                var url = "../EOD/CreditCardExp.aspx?SId=0&VId=" + encodeURIComponent(data[key]["SNo"]);
                                row1 = row1 + '<td><a href="' + url + '" target="_blank">' + invoiceNo + '</a></td>';
                            }
                            else {
                                row1 = row1 + '<td>' + data[key][k] + '</td>';
                            }
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Credit Card Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        buttons: {
                            "Ok": {
                                text: 'Ok',
                                class: 'btn btn-default',
                                click: function () {
                                    $(this).dialog("close");
                                }
                            }
                        },
                        modal: true
                    });
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });
        $(document).on("click", "[id*=lblReInv]", function (ele) {
            debugger;
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(9).find("span").eq(0).html();
            var etype = row.find("td").eq(14).html();
            var sid = eid + "|" + etype;
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/GetInvDetail",
                data: '{eid: "' + sid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Invoice No</label></th><th><label style="font-size:16px;">Invoice Date</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Total Amount</label></th><th><label style="font-size:16px;">Invoice Id</label></th><th><label style="font-size:16px;">Invoice TYpe</label></th><th><label style="font-size:16px;">SiteId</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var i = 0; i < data.length; i++) {
                        let rowHtml = "<tr>";

                        // Build row for each column
                        for (var key in data[i]) {

                            if (key === "SNo") {    // Invoice ID column
                                let invoiceId = data[i][key];
                                let invoiceType = data[i]["InvoiceType"]; // Return, Other, Purchase
                                let siteId = data[i]["SiteId"]; // if available

                                // Build URL based on Invoice Type
                                let url = "";

                                if (invoiceType === "Return") {
                                    url = "../EOD/ReturnInventoryList.aspx?returninvoiceId=" + invoiceId + "&SId=" + siteId;
                                }
                                else if (invoiceType === "Other") {                                   
                                    url = "../EOD/OtherCreditInvoice.aspx?otherinvoiceid=" + invoiceId + "&SId=" + siteId;
                                }
                                else if (invoiceType === "Purchase") {
                                    url = "../EOD/Invoice.aspx?SId=" + siteId + "&VId=" + encodeURIComponent(invoiceId);
                                    //url = "../EOD/Invoice.aspx?Id=" + invoiceId;
                                }

                                rowHtml += `<td><a href="${url}" target="_blank">${invoiceId}</a></td>`;
                            }
                            else {
                                rowHtml += "<td>" + data[i][key] + "</td>";
                            }
                        }

                        rowHtml += "</tr>";
                        $("#tbl_rpt tbody").append(rowHtml);
                    }
                    $("#dialog").dialog({
                        title: "Invoice Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        buttons: {
                            "Ok": {
                                text: 'Ok',
                                class: 'btn btn-default',
                                click: function () {
                                    $(this).dialog("close");
                                }
                            }
                        },
                        modal: true
                    });
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });
        $(document).on("click", "[id*=lblReCrCardDeposit]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(10).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/GetCrCardDeposite",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Transaction Date</label></th><th><label style="font-size:16px;">Credit Card Name</label></th><th><label style="font-size:16px;">Credit Card No</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Net Amount</label></th><th><label style="font-size:16px;">CreditCardId</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr>";
                        for (var k in data[key]) {
                            //row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                            if (k === "SNo") {
                                invoiceNo = data[key][k];
                                var url = "../EOD/CreditCardPayment.aspx?SId=0&VId=" + encodeURIComponent(data[key]["SNo"]);
                                row1 = row1 + '<td><a href="' + url + '" target="_blank">' + invoiceNo + '</a></td>';
                            }
                            else {
                                row1 = row1 + '<td>' + data[key][k] + '</td>';
                            }
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Credit Card Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        buttons: {
                            "Ok": {
                                text: 'Ok',
                                class: 'btn btn-default',
                                click: function () {
                                    $(this).dialog("close");
                                }
                            }
                        },
                        modal: true
                    });
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });

        });

        $(document).on("click", "[id*=iDiReconcile]", function (ele) {
            var row = $(this).closest("tr");
            if ($("#divamt").length) {
                $("#divamt").hide();
            }
            var eid = row.find("td").eq(11).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "../EOD/ConsolidateCreditCard.aspx/DiReconcile",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    //$("#dialog").dialog("close");
                    alert('This Record Successfully Reconciled');
                    location.reload();
                },
                failure: function (response) {
                    alert(response.responseText);
                },
                error: function (response) {
                    alert(response.responseText);
                }
            });
        });
        function calculateInvoiceAmount() {
            var amt = 0.00;
            $("#divInv").show();
            $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                var this_row = $(this).closest("tr")[0];
                var _Amt = this_row.cells[5].innerHTML;
                amt = parseFloat(amt) + parseFloat(_Amt);
            });
            $('#lblInvtotalamount').text(amt.toFixed(2));  // use the same ID as in dialog
        }
    </script>
</asp:Content>
