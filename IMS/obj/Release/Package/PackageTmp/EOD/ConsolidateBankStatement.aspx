<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ConsolidateBankStatement.aspx.cs" Inherits="IMS.EOD.ConsolidateBankStatement" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">    
    <link href="../dist/css/jquery-ui.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
      <h1>
        <a href="Dashboard.aspx"> Welcome To Retail ERP</a>
        <%--<small>Preview</small>--%>
      </h1>
      <ol class="breadcrumb">
        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
        <%--<li><a href="#">Forms</a></li>--%>
        <li class="active">Reconcile Bankstatement</li>
      </ol>
    </section>
        <section class="content">
      <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Consolidate Bank Statement</h3>
                
            </div>
            <!-- /.box-header -->
            <div class="box-body">            
            <div class="col-md-12">
                 <%--      <div class="card-header bg-primary text-uppercase text-white">
                <h5>Import Excel File</h5>
            </div>--%>
                <div class="col-md-3">
                    <div class="form-group">
                    <div class="input-group" style="z-index:1;">
                                            <span class="input-group-addon">Site</span>
                                            <asp:DropDownList ID="ddlSite" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                </div>
                    </div>

               <%-- <div class="col-md-4">
                    <div class="form-group" style="z-index:1;">
                    <div class="input-group">
                                            <span class="input-group-addon">Type</span>
                                            <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control" ></asp:DropDownList>
                                        </div>
                </div>
                </div>--%>
                
                
                <div class="col-md-4">
                    <div class="input-group date" style="z-index:1;">
                <span class="input-group-addon">From Date</span>
                  <asp:TextBox ID="txtDate"  AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
              </div>
                </div>
                <div class="col-md-4">
                    <div class="input-group date" style="z-index:1;">
                <span class="input-group-addon">To Date</span>
                  <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right"
                      ClientIDMode="Static" AutoCompleteType="Disabled" autocomplete="off">
                  </asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
              </div>
                </div>
                <div class="col-md-1">
                    <asp:Button ID="btnView" runat="server" class="btn btn-primary"
                                                Text="View" OnClick="btnView_Click"></asp:Button>
                </div>
                
           <div style="width:100%;overflow:scroll;max-height:700px">
               <asp:GridView ID="GridView1" Width="600px" Height="150px" ShowHeader="true"  runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                    <EmptyDataTemplate>
                        <div class="text-center">No record found</div>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:BoundField HeaderText="Bank Name" DataField="Bank"/>
                        <%--<asp:BoundField HeaderText="Transaction Date" DataField="TransactionDate"/>--%>
                        <asp:TemplateField HeaderText="Transaction Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTrnDate" runat="server" Text='<%# Eval("TransactionDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Description">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDescript" runat="server" CssClass="form-control" Text='<%# Eval("Description") %>' style="width:200px;"></asp:TextBox>                                            
                                            <i class="fa fa-edit" id="iDescp" style="cursor:default;color:green;">Update</i>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:BoundField HeaderText="Vendor Name" DataField="VendorDesc" HeaderStyle-Wrap="false" FooterStyle-Wrap="false" ItemStyle-Wrap="false"/>
                        <asp:BoundField HeaderText="Debit" DataField="BDebit"/>
                        <asp:BoundField HeaderText="Credit" DataField="BCredit"/>
                        <asp:BoundField HeaderText="Cheque No" DataField="BCheque"/>
                        <asp:TemplateField HeaderText="Bank Drops">
                                        <ItemTemplate>
                                            <i class="fa fa-edit" id="iBankDrop"></i>
                                            <asp:Label ID="lblBDrop" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vendor Payment">
                                        <ItemTemplate>
                                            <i class="fa fa-edit" id="iBankPay"></i>
                                            <asp:Label ID="lblVPayment" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="CC(Bank Payment)">
                                        <ItemTemplate>
                                            <i class="fa fa-edit" id="iCreditPay"></i>
                                            <asp:Label ID="lblCrPayment" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="From Bank">
                                        <ItemTemplate>
                                            <i class="fa fa-edit" id="iFrBank"></i>
                                            <asp:Label ID="lblFrBank" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="To Bank">
                                        <ItemTemplate>
                                            <i class="fa fa-edit" id="iToBank"></i>
                                            <asp:Label ID="lblToBank" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Settlement">
                                        <ItemTemplate>
                                            <i class="fa fa-edit" id="iSattlement"></i>
                                            <asp:Label ID="lblSattlement" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Direct Reconcile">
                                        <ItemTemplate>
                                            <i class="fa fa-edit" id="iDiReconcile"></i>
                                            <asp:Label ID="lblDiReconcile" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reconcile Amount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReConcAmt" runat="server" Text='<%# Eval("TotalAmt") %>'></asp:Label>
                                            <i class="fa fa-edit" id="iReAmount" style="cursor:default;">Clear</i>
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
                    <asp:Button ID="btnCreate" runat="server" CssClass="btn btn-success" Text="Create Reconcile No" OnClick="btnCreate_Click" Style="display:none"></asp:Button>
                </div>
                <div>
                    <asp:Label ID="lblReConcile" runat="server" Text=":: Reconciled Records ::" style="font-size:18px;color:#367FA9;font-weight:bold;"></asp:Label>
                </div>
                <div>
                    <div style="width:100%;overflow:scroll;max-height:700px">
               <asp:GridView ID="gvRecon2" Width="600px" Height="150px" ShowHeader="true"  runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                    <EmptyDataTemplate>
                        <div class="text-center">No record found</div>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:BoundField HeaderText="Bank Name" DataField="Bank"/>
                        <asp:BoundField HeaderText="Transaction Date" DataField="TransactionDate"/>
                        <asp:BoundField HeaderText="Description" DataField="Description"/>
                        <asp:BoundField HeaderText="Vendor Name" DataField="VendorDesc" HeaderStyle-Wrap="false" FooterStyle-Wrap="false" ItemStyle-Wrap="false"/>
                        <asp:BoundField HeaderText="Debit" DataField="BDebit"/>
                        <asp:BoundField HeaderText="Credit" DataField="BCredit"/>
                        <asp:BoundField HeaderText="Cheque No" DataField="BCheque"/> 
                         <asp:TemplateField HeaderText="Bank Drop Id">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReConBankDropId" runat="server" Text='<%# Eval("BankDropId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                         <asp:TemplateField HeaderText="Invoice Id">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReConInvId" runat="server" Text='<%# Eval("InvoiceId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                         <asp:TemplateField HeaderText="Invoice Return Id">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReConInvReturnId" runat="server" Text='<%# Eval("InvoiceReturnId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="CC(Bank Payment)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReConCrCard" runat="server" Text='<%# Eval("CreditCardSNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>                        
                        <asp:TemplateField HeaderText="From Bank">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReFrBank" runat="server" Text='<%# Eval("FrBank") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>                        
                        <asp:TemplateField HeaderText="To Bank">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReToBank" runat="server" Text='<%# Eval("ToBank") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Settlement">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReToBank" runat="server" Text='<%# Eval("SattlementNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Direct Reconcile">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReToBank" runat="server" Text='<%# Eval("DirConcile") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                        <asp:BoundField HeaderText="Reconcile Amount" DataField="TotalAmt"/>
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
                    </Columns>
                </asp:GridView>
           </div>
                </div>
                </div> 
                <div id="dialog" style="display: none;z-index:2;background-color:lightblue;"> 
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
        $(document).on("click", "[id*=iBankDrop]", function (ele) {
            var row = $(this).closest("tr");
            var eids = row.find("td").eq(16).find("span").eq(0).html();
            var frdt = $("#txtDate").val();
            var todt = row.find("td").eq(2).find("span").eq(0).html();
            var eid = eids + "|" + frdt + "|" + todt;
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetBankDrop",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Bank Drop Date</label></th><th><label style="font-size:16px;">Bank</label></th><th><label style="font-size:16px;">Particular</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">BankDropId</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr><td><input type=checkbox id=chk1 ></td>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Bank Drop Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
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
                                        var _Bank = this_row.cells[2].innerHTML;
                                        var _Partic = this_row.cells[3].innerHTML;
                                        var _Amt = this_row.cells[4].innerHTML;
                                        var _bid = this_row.cells[5].innerHTML;
                                        amt = parseFloat(amt) + parseFloat(_Amt);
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
                                            url: "/EOD/ConsolidateBankStatement.aspx/ConsoBankDrop",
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
        $(document).on("click", "[id*=iBankPay]", function (ele) {
            var row = $(this).closest("tr");
            var eids = row.find("td").eq(16).find("span").eq(0).html();
            var frdt = $("#txtDate").val();
            var todt = row.find("td").eq(2).find("span").eq(0).html();
            var eid = eids + "|" + frdt + "|" + todt;
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetVendorPay",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Invoice No</label></th><th><label style="font-size:16px;">Invoice Date</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">Invoice Id</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr><td><input type=checkbox id=chk1 ></td>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Invoice Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        buttons: {
                            "Save": {
                                text: 'Match',
                                class: 'btn btn-primary',
                                click: function () {
                                    var amt = 0.00;
                                    var bdid = "";
                                    var bdid_Ret = "";
                                    $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                                        var this_row = $(this).closest("tr")[0];
                                        var _TrnDate = this_row.cells[1].innerHTML;
                                        var _Bank = this_row.cells[2].innerHTML;
                                        var _Partic = this_row.cells[3].innerHTML;
                                        var _Amt = this_row.cells[4].innerHTML;
                                        var _bid = this_row.cells[5].innerHTML;
                                        amt = parseFloat(amt) + parseFloat(_Amt);
                                        if (parseFloat(_Amt) >= 0) {
                                            if (bdid == "") {
                                                bdid = _bid;
                                            }
                                            else {
                                                bdid = bdid + "," + _bid;
                                            }
                                        }
                                        else {
                                            if (bdid_Ret == "") {
                                                bdid_Ret = _bid;
                                            }
                                            else {
                                                bdid_Ret = bdid_Ret + "," + _bid;
                                            }
                                        }
                                    });
                                    eids = eids + "|" + amt + "|" + bdid + "|" + bdid_Ret,
                                        $.ajax({
                                            type: "POST",
                                            url: "/EOD/ConsolidateBankStatement.aspx/ConsoVendorPay",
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
        $(document).on("click", "[id*=iCreditPay]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(16).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetCreditCard",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Site Name</label></th><th><label style="font-size:16px;">Credit Card Name</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr><td><input type=radio id=chk1 name=ccBP ></td>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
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
                            "Save": {
                                text: 'Match',
                                class: 'btn btn-primary',
                                click: function () {
                                    var bdid = "";
                                    $("#tbl_rpt input[type=radio]:checked").each(function () {
                                        var this_row = $(this).closest("tr")[0];
                                        bdid = this_row.cells[1].innerHTML;
                                        bdid += "|" + this_row.cells[2].innerHTML;
                                    });
                                    eids = eid + "|" + bdid,
                                        $.ajax({
                                            type: "POST",
                                            url: "/EOD/ConsolidateBankStatement.aspx/ConsoCreditCard",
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
            var eid = row.find("td").eq(16).find("span").eq(0).html();
            //eid = eid + "|" + bdid + "|" + invid + "|" + invretid;
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/DelUnRecon",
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
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(18).find("span").eq(0).html();
            var bdid = row.find("td").eq(8).find("span").eq(0).html();
            var invid = row.find("td").eq(9).find("span").eq(0).html();
            var invretid = row.find("td").eq(10).find("span").eq(0).html();
            //var Crretid = row.find("td").eq(11).find("span").eq(0).html();
            eid = eid + "|" + bdid + "|" + invid + "|" + invretid;// + "|" + Crretid;
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/DelBankDrop",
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
        $(document).on("click", "[id*=iDescp]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(16).find("span").eq(0).html();
            var toDesc = row.find("td").eq(3).find("input").eq(0).val();
            var eid = eid + "|" + toDesc;
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetDesc",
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
        $(document).on("click", "[id*=lblReConBankDropId]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(8).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetBDropDetail",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Bank Drop Date</label></th><th><label style="font-size:16px;">Bank</label></th><th><label style="font-size:16px;">Particular</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">BankDropId</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Bank Drop Details",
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
        $(document).on("click", "[id*=lblReConInvId]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(9).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetBDropInvDetail",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Invoice No</label></th><th><label style="font-size:16px;">Invoice Date</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">Invoice Id</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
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
        $(document).on("click", "[id*=lblReConInvReturnId]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(10).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetBDropInvRetDetail",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Invoice No</label></th><th><label style="font-size:16px;">Invoice Date</label></th><th><label style="font-size:16px;">Vendor</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">Invoice Id</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Return Invoice Details",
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
        //$(document).on("click", "[id*=lblReConCrCard]", function (ele) {
        //    var row = $(this).closest("tr");
        //    var eid = row.find("td").eq(11).find("span").eq(0).html();
        //    $.ajax({
        //        type: "POST",
        //        url: "/EOD/ConsolidateBankStatement.aspx/GetBDropCrCardDetail",
        //        data: '{eid: "' + eid + '" }',
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "Json",
        //        success: function (response) {
        //            $('#tbl_rpt thead').empty();
        //            $('#tbl_rpt tbody').empty();
        //            var data = JSON.parse(response.d);
        //            $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Transaction Date</label></th><th><label style="font-size:16px;">Bank</label></th><th><label style="font-size:16px;">Description</label></th><th><label style="font-size:16px;">Amount</label></th><th><label style="font-size:16px;">Sr. Id</label></th></tr>');
        //            row = "";
        //            row1 = "";
        //            var flag = 1;
        //            for (var key in data) {
        //                row1 = "<tr>";
        //                for (var k in data[key]) {
        //                    row1 = row1 + '</td><td>' + data[key][k] + '</td>';
        //                }
        //                $('#tbl_rpt tbody').append(row1 + '</tr>');
        //            }
        //            $("#dialog").dialog({
        //                title: "Credit Card Details",
        //                maxWidth: 720,
        //                maxHeight: 400,
        //                width: 720,
        //                height: 400,
        //                buttons: {
        //                    "Ok": {
        //                        text: 'Ok',
        //                        class: 'btn btn-default',
        //                        click: function () {
        //                            $(this).dialog("close");
        //                        }
        //                    }
        //                },
        //                modal: true
        //            });
        //        },
        //        failure: function (response) {
        //            alert(response.responseText);
        //        },
        //        error: function (response) {
        //            alert(response.responseText);
        //        }
        //    });

        //});
        $(document).on("click", "[id*=iToBank]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(16).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetToBank",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Site Name</label></th><th><label style="font-size:16px;">Bank Name</label></th><th><label style="font-size:16px;">Account No</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr><td><input type=radio id=rb1 name=bankinfo ></td>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Bank Name",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        buttons: {
                            "Save": {
                                text: 'Match',
                                class: 'btn btn-primary',
                                click: function () {
                                    var bdid = "";
                                    $("#tbl_rpt input[type=radio]:checked").each(function () {
                                        var this_row = $(this).closest("tr")[0];
                                        bdid = this_row.cells[1].innerHTML;
                                        bdid +="|"+ this_row.cells[2].innerHTML;
                                    });
                                    eids = eid +"|"+bdid,
                                        $.ajax({
                                            type: "POST",
                                            url: "/EOD/ConsolidateBankStatement.aspx/ConsoToBank",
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
        $(document).on("click", "[id*=iFrBank]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(16).find("span").eq(0).html();
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetFrBank",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Site Name</label></th><th><label style="font-size:16px;">Bank Name</label></th><th><label style="font-size:16px;">Account No</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr><td><input type=radio id=chk1 name=bankinfo ></td>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Bank Name",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        buttons: {
                            "Save": {
                                text: 'Match',
                                class: 'btn btn-primary',
                                click: function () {
                                    var bdid = "";
                                    $("#tbl_rpt input[type=radio]:checked").each(function () {
                                        var this_row = $(this).closest("tr")[0];
                                        bdid = this_row.cells[1].innerHTML;
                                        bdid += "|" + this_row.cells[2].innerHTML;
                                    });
                                    eids = eid + "|" + bdid,
                                        $.ajax({
                                            type: "POST",
                                            url: "/EOD/ConsolidateBankStatement.aspx/ConsoFrBank",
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
        $(document).on("click", "[id*=iDiReconcile]", function (ele) {
            var row = $(this).closest("tr");
            var eid = row.find("td").eq(16).find("span").eq(0).html();            
                    $.ajax({
                        type: "POST",
                        url: "/EOD/ConsolidateBankStatement.aspx/DiReconcile",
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
        $(document).on("click", "[id*=iSattlement]", function (ele) {
            var row = $(this).closest("tr");
            var eids = row.find("td").eq(16).find("span").eq(0).html();
            //var frdt = $("#txtDate").val();
            var todt = row.find("td").eq(2).find("span").eq(0).html();
            var eid = eids + "|" + todt;
            $.ajax({
                type: "POST",
                url: "/EOD/ConsolidateBankStatement.aspx/GetSattlement",
                data: '{eid: "' + eid + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "Json",
                success: function (response) {
                    $('#tbl_rpt thead').empty();
                    $('#tbl_rpt tbody').empty();
                    var data = JSON.parse(response.d);
                    $('#tbl_rpt thead').append('<tr><th><label style="font-size:16px;">Select</label></th><th><label style="font-size:16px;">Site</label></th><th><label style="font-size:16px;">Settlement Date</label></th><th><label style="font-size:16px;">Settlement Amount</label></th><th><label style="font-size:16px;">Settlement Id</label></th></tr>');
                    row = "";
                    row1 = "";
                    var flag = 1;
                    for (var key in data) {
                        row1 = "<tr><td><input type=checkbox id=chk1 ></td>";
                        for (var k in data[key]) {
                            row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        }
                        $('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    $("#dialog").dialog({
                        title: "Settlement Details",
                        maxWidth: 720,
                        maxHeight: 400,
                        width: 720,
                        height: 400,
                        buttons: {
                            "Save": {
                                text: 'Match',
                                class: 'btn btn-primary',
                                click: function () {
                                    var amt = 0.00;
                                    var bdid = "";
                                    $("#tbl_rpt input[type=checkbox]:checked").each(function () {
                                        var this_row = $(this).closest("tr")[0];
                                        var _Site = this_row.cells[1].innerHTML;
                                        var _VNo = this_row.cells[2].innerHTML;
                                        var _Amt = this_row.cells[3].innerHTML;
                                        var _bid = this_row.cells[4].innerHTML;
                                        amt = parseFloat(amt) + parseFloat(_Amt);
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
                                            url: "/EOD/ConsolidateBankStatement.aspx/ConsoSattlement",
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
</script>
</asp:Content>
