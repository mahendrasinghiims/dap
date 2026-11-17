<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="PSTCollectedPaid.aspx.cs" Inherits="IMS.EOD.PSTCollectedPaid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet" />
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <script type="text/javascript" src="../Scripts/pstCollectedPaidEntry.js?v=20260801c"></script>
    <script type="text/javascript">
        $(function () {
            $('#fm_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            $('#to_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            $('#txtPstPaidDate').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            if (typeof initSiteSelect === 'function') {
                initSiteSelect();
            }
        });
    </script>
    <style type="text/css">
        .toggle.ios, .toggle-on.ios, .toggle-off.ios {
            border-radius: 20px;
        }

            .toggle.ios .toggle-handle {
                border-radius: 20px;
            }

        .pst-header {
            margin-bottom: 15px;
            font-size: 14px;
        }

            .pst-header span {
                display: inline-block;
                min-width: 120px;
                font-weight: 600;
            }

        .pst-table {
            width: 100%;
            margin-bottom: 25px;
        }

            .pst-table th, .pst-table td {
                border: 2px solid #000 !important;
                padding: 8px;
            }

            .pst-table thead th {
                background-color: #3c8dbc;
                color: #fff;
                text-align: center;
            }

            .pst-table .amount {
                text-align: right;
            }

        .pst-summary {
            font-size: 16px;
            font-weight: 700;
            margin: 20px 0;
        }

        .pst-note {
            font-style: italic;
            margin-top: 15px;
            color: #555;
        }

        .report-block {
            margin-bottom: 35px;
            border-bottom: 1px dashed #ccc;
            padding-bottom: 20px;
        }

        .pst-filter-row {
            margin-bottom: 12px;
        }

            .pst-filter-row .pst-filter-label {
                display: block;
                font-weight: 600;
                margin-bottom: 4px;
                padding-top: 0;
                line-height: 1.4;
            }

            .pst-filter-row .form-control {
                height: 34px;
            }

        #ddlSite + .select2-container {
            width: 100% !important;
        }

            #ddlSite + .select2-container .select2-selection--multiple {
                min-height: 34px;
                max-height: 72px;
                overflow-y: auto;
            }

            #ddlSite + .select2-container .select2-selection__choice {
                margin-top: 4px;
                margin-bottom: 2px;
            }

        .pst-filter-actions {
            padding-top: 22px;
        }

        .pst-section-title {
            font-size: 18px;
            font-weight: 700;
            margin: 10px 0 15px;
            padding: 8px 12px;
            background: #f4f4f4;
            border-left: 4px solid #3c8dbc;
        }

        .report-block.pst-consolidated {
            border-bottom: 2px solid #3c8dbc;
            background: #fafcff;
            padding: 15px 10px 20px;
            margin-bottom: 25px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1><a href="Dashboard.aspx">Welcome To Retail ERP</a></h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">PST Collected and Paid Entry</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-5">
                                    <h3 class="box-title">PST Collected and Paid Entry</h3>
                                </div>
                                <div class="col-sm-2">
                                    <input id="chkToggle" checked type="checkbox" data-on="Month Wise" data-off="Day Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                            </div>
                        </div>
                        <div class="box-body" id="pstEntryForm">
                            <input type="hidden" id="hd_ID" value="0" />
                            <div class="row pst-filter-row">
                                <div class="col-sm-4">
                                    <label class="pst-filter-label" for="ddlCompany">Company</label>
                                    <select class="form-control" id="ddlCompany"></select>
                                </div>
                                <div class="col-sm-4">
                                    <label class="pst-filter-label" for="ddlSite">Site</label>
                                    <select class="form-control" id="ddlSite" multiple="multiple"></select>
                                </div>
                                <div class="col-sm-4">
                                    <label class="pst-filter-label" for="ddlMonth">Month</label>
                                    <select class="form-control" id="ddlMonth"></select>
                                </div>
                            </div>
                            <div class="row pst-filter-row">
                                <div class="col-sm-4">
                                    <label class="pst-filter-label" for="fm_Datepicker">From</label>
                                    <input type="text" autocomplete="off" class="form-control" id="fm_Datepicker" />
                                </div>
                                <div class="col-sm-4">
                                    <label class="pst-filter-label" for="to_Datepicker">To</label>
                                    <input type="text" autocomplete="off" class="form-control" id="to_Datepicker" />
                                </div>
                                <div class="col-sm-4 pst-filter-actions">
                                    <input type="button" id="btnLoad" onclick="loadData(); return false;" class="btn btn-primary" value="Load" />
                                </div>
                            </div>

                            <div id="pstDataPanel">
                                <div class="pst-consolidated-label" id="lblConsolidated" style="display: none;">Consolidated totals for selected sites</div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <table class="table pst-table">
                                            <thead>
                                                <tr>
                                                    <th style="width: 40px">#</th>
                                                    <th>PST RECEIVED</th>
                                                    <th>PST Received</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td>1</td>
                                                    <td>Total Sales</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-db-value" id="txtTotalSales" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>2</td>
                                                    <td>Sales (Total) PST Collected</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-db-value pst-received" id="txtSalesPstCollected" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>3</td>
                                                    <td>PDI Calculations - Total PST Collected and received</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-db-value pst-received" id="txtPdiPstCollectedReceived" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>4</td>
                                                    <td>Other Pst received</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-db-value pst-received" id="txtOtherPstReceived" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td><strong>Total PST Received (2+3+4)</strong></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control" id="txtTotalPstReceived" readonly="readonly" /></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                    <div class="col-md-6">
                                        <table class="table pst-table">
                                            <thead>
                                                <tr>
                                                    <th style="width: 40px">#</th>
                                                    <th>PST PAID</th>                                                    
                                                    <th>Adjustment</th>
                                                    <th>PST Paid</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td>1</td>
                                                    <td>Total Invoice Amount</td>
                                                    <td class="amount"></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-db-value" id="txtTotalInvoiceAmount" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>2</td>
                                                    <td>Invoices (Total) PST PAID</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-adjust" id="txtInvoicePstAdjustment" value="0.00" onkeyup="calculateTotals()" onchange="calculateTotals()" /></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-db-value pst-paid" id="txtInvoicePstPaid" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>3</td>
                                                    <td>PDI Calculations - Total PST PAID</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-adjust" id="txtPdiPstAdjustment" value="0.00" onkeyup="calculateTotals()" onchange="calculateTotals()" /></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-db-value pst-paid" id="txtPdiPstPaid" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>4</td>
                                                    <td>Other Pst Paid</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-adjust" id="txtOtherPstAdjustment" value="0.00" onkeyup="calculateTotals()" onchange="calculateTotals()" /></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control pst-db-value pst-paid" id="txtOtherPstPaid" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td><strong>Total Pst Paid (2+3+4)</strong></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control" id="txtTotalPstAdjustment" readonly="readonly" /></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control" id="txtTotalPstPaid" readonly="readonly" /></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                </div>

                                <div class="row pst-summary-row">
                                    <div class="col-sm-4">
                                        <label>Total PST Payable</label>
                                        <input type="text" class="form-control" id="txtTotalPstPayable" readonly="readonly" />
                                        <small>(Total PST Received - Total Pst Paid)</small>
                                    </div>
                                    <div class="col-sm-4">
                                        <label>Total PST Paid</label>
                                        <input type="text" class="form-control pst-adjust" id="txtNetPstPayable"
                                            value="0.00" onkeyup="onNetPstPayableChanged()" onchange="onNetPstPayableChanged()" />
                                    </div>
                                    <div class="col-sm-4">
                                        <label>PST Paid Date</label>
                                        <input type="text" class="form-control" id="txtPstPaidDate" autocomplete="off" placeholder="dd-MMM-yyyy" />
                                    </div>
                                </div>
                                <input type="hidden" id="txtAdjustment" value="0" />
                                <input type="hidden" id="hdInvoicePstPaidBase" value="0" />
                                <input type="hidden" id="hdPdiPstPaidBase" value="0" />
                                <input type="hidden" id="hdOtherPstPaidBase" value="0" />

                                <p class="pst-note">PST Paid = Database PST Paid + Adjustment. Changing any adjustment recalculates totals.</p>
                                <p class="pst-note">Note: All invoices entered as per date selection and all those invoices should be marked as PST PAID to Govt (Reconcile Status = Reconcile).</p>
                                <p class="pst-note" id="submitNote" style="display: none;">This period has already been submitted and cannot be changed. Select a different date range to save new data. Super admin can update submitted periods.</p>

                                <div class="row" style="margin-top: 20px;">
                                    <div class="col-sm-12">
                                        <button type="button" id="btnSubmit" class="btn btn-success" onclick="saveRecord()">Submit</button>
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
        var sessionSiteCode = '<%= Session["SId"] %>';
        var sessionRoleId = '<%= Session["mRoleID"] %>';
        var sessionEmployeeId = '<%= Session["EId"] %>';
    </script>
</asp:Content>
