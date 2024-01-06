<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="LoanAccounts.aspx.cs" Inherits="IMS.EOD.LoanAccounts" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>
    <script type="text/javascript" src="../Scripts/loanAccounts.js"></script>
    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtTransactionDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
    <style type="text/css">
        table > thead:first-child > tr:first-child > th {
            border-top: 2px solid #000000 !important;
            border-top: 0px !important;
        }

        .div1 {
            height: 250px;
            overflow: auto
        }

        table th {
            position: -webkit-sticky;
            position: sticky;
            top: 0;
        }

        .thead1 {
            border-top: 2px solid #000000 !important;
            background-color: #3c8dbc !important;
            color: #fff !important;
            text-align: center
        }

        .table-bordered1 thead tr th,
        .table-bordered1 tbody tr th,
        .table-bordered1 tfoot tr th,
        .table-bordered1 thead tr td,
        .table-bordered1 tbody tr td,
        .table-bordered1 tfoot tr td {
            border: 2px solid #000000 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Loan Accounts</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-2">
                                    <h3 class="box-title" style="padding: 4%;">Loan Accounts</h3>
                                </div>

                            </div>
                        </div>

                        <div class="box-body">
                            <div class="col-md-12">
                                <input type="hidden" id="hd_ID" value="0" />
                                <input type="hidden" id="hd_Filename" value="" />

                                <br />
                                <div id="div1">
                                    <div class="col-md-12">
                                        <div class="row">
                                            <label class="col-sm-2 col-form-label">Transaction Date</label>
                                            <div class="col-sm-4">
                                                <input type="text" class="form-control" id="txtTransactionDate" />
                                            </div>
                                            <label class="col-sm-2 col-form-label">&nbsp;</label>
                                            <div class="col-sm-4">
                                                &nbsp;
                                            </div>

                                        </div>
                                        <div class="row">
                                            <label class="col-sm-2 col-form-label">Consultant Name</label>
                                            <div class="col-sm-4">
                                                <input type="text" class="form-control" id="txtConsultantName" />
                                            </div>
                                            <label class="col-sm-2 col-form-label">Loan Amount</label>
                                            <div class="col-sm-4">
                                                <input type="text" class="form-control" id="txtLoanAmount" />
                                            </div>

                                        </div>
                                        <br />
                                        <div class="row">
                                            <label class="col-sm-2 col-form-label">Discount</label>
                                            <div class="col-sm-4">
                                                <input type="text" class="form-control" id="txtTotalDiscount" />
                                            </div>
                                            <label class="col-sm-2 col-form-label">Final Total</label>
                                            <div class="col-sm-4">
                                                <input type="text" disabled class="form-control" id="txtFinalTotal" onkeyup="calucateBalance()" />
                                            </div>
                                        </div>
                                        <br />
                                        <div class="row">
                                            <label class="col-sm-2 col-form-label">Remark</label>
                                            <div class="col-sm-6">
                                                <input type="text" class="form-control" id="txtLoanAccountRemark" />
                                            </div>

                                            <div class="col-sm-3">
                                                <input type="button" class="btn btn-primary" id="btnAddClients" value="Add Clients" />

                                            </div>
                                        </div>
                                        <div id="dvClientPaymentDetails" style="display: none">

                                            <hr />
                                            <div class="row">
                                                <strong style="text-decoration: underline;">Client Details</strong>

                                            </div>
                                            <br />
                                            <div class="row">
                                                <label class="col-sm-1 col-form-label" style="padding: 0">First Name</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtFirstName" />
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Last Name</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtLastName" />
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Education</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtEducation" />
                                                </div>
                                            </div>
                                            <br />
                                            <div class="row">
                                                <label class="col-sm-1 col-form-label" style="padding: 0">I E L T S</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtIELTS" />
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Visa Type</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtVisaType" />
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Visa Scheme</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtVisaScheme" />
                                                </div>
                                            </div>
                                            <br />
                                            <div class="row">
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Charges</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtCharges" />
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Final Charges</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtFinalCharges" />
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Discount</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtDiscount" />
                                                </div>
                                            </div>
                                            <div class="row" id="dvRow2">
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Upload File</label>
                                                <div class="col-sm-4">
                                                    <input type="file" class="form-control-file" id="gstFile" />

                                                </div>
                                                <div>
                                                    <a id="gst_FileName" href="#"></a>
                                                </div>
                                            </div>
                                            <br />
                                            <div class="row">
                                                <strong style="text-decoration: underline;">Payment Details</strong>

                                            </div>
                                            <br />
                                            <div class="row">
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Date</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtDate" />
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Amount</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtAmount" />
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Paid To</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtPaidTo" />
                                                </div>
                                            </div>
                                            <br />
                                            <div class="row">
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Mode Of Payment</label>
                                                <div class="col-sm-3">
                                                    <select class="form-control" id="ddlModeOfPayment">
                                                    </select>
                                                </div>
                                                <label class="col-sm-1 col-form-label" style="padding: 0">Remark</label>
                                                <div class="col-sm-3">
                                                    <input type="text" class="form-control" id="txtPaymentRemark" />
                                                </div>
                                                <input type="button" class="btn btn-primary" id="btnAddClientsPaymentDetails" value="Add Clients" />

                                            </div>
                                            <table id="tblDetails" class="table table-striped table-hover table-bordered table-bordered1 border-1 ">
                                                <thead>
                                                    <tr>
                                                        <th class="thead1">Name</th>
                                                        <th class="thead1">Education</th>
                                                        <th class="thead1">IELTS</th>
                                                        <th class="thead1">Visa Type</th>
                                                        <th class="thead1">Visa Scheme</th>
                                                        <th class="thead1">Charges</th>
                                                        <th class="thead1">Final Charges</th>
                                                        <th class="thead1">Discount</th>
                                                        <th class="thead1">File</th>
                                                        <th class="thead1">Date</th>
                                                        <th class="thead1">Amount</th>
                                                        <th class="thead1">Paid To</th>
                                                        <th class="thead1">Mode</th>
                                                        <th class="thead1">Remark</th>
                                                    </tr>
                                                </thead>
                                                <tbody id="tbdDetails">
                                                </tbody>

                                            </table>
                                            <br />
                                        </div>
                                        <button type="submit" id="btnSubmit" class="btn btn-primary">Submit</button>

                                    </div>
                                </div>

                            </div>

                        </div>
                    </div>
                </div>
                <div class="modal" id="myModal">
                    <div class="modal-dialog">
                        <div class="modal-content">

                            <!-- Modal Header -->
                            <div class="modal-header">
                                <h4 id="MessageHeading" class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                            </div>

                            <!-- Modal body -->
                            <div id="Message" class="modal-body">
                            </div>

                            <!-- Modal footer -->
                            <div class="modal-footer">
                                <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript">

        var ddlMonth = $('#divMonth');
        var quarterSelector = $('#divQuarter');
        var sessionSiteCode = '<%= Session["SId"] %>';
        var sessionDate = '<%= Session["DEODt"] %>';
        var empId = '<%= Session["EId"]%>'
        var GlbReport = {

        };
    </script>
</asp:Content>
