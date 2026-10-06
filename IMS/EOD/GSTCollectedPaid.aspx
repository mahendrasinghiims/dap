<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="GSTCollectedPaid.aspx.cs" Inherits="IMS.EOD.GSTCollectedPaid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet" />
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <script type="text/javascript" src="../Scripts/gstCollectedPaidEntry.js?v=20260801c"></script>
    <script type="text/javascript">
        $(function () {
            $('#fm_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            $('#to_Datepicker').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
            $('#txtGstPaidDate').datepicker({ autoclose: true, format: 'dd-M-yyyy' });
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

        .gst-header {
            margin-bottom: 15px;
            font-size: 14px;
        }

            .gst-header span {
                display: inline-block;
                min-width: 120px;
                font-weight: 600;
            }

        .gst-table {
            width: 100%;
            margin-bottom: 25px;
        }

            .gst-table th, .gst-table td {
                border: 2px solid #000 !important;
                padding: 8px;
            }

            .gst-table thead th {
                background-color: #3c8dbc;
                color: #fff;
                text-align: center;
            }

            .gst-table .amount {
                text-align: right;
            }

        .gst-summary {
            font-size: 16px;
            font-weight: 700;
            margin: 20px 0;
        }

        .gst-note {
            font-style: italic;
            margin-top: 15px;
            color: #555;
        }

        .report-block {
            margin-bottom: 35px;
            border-bottom: 1px dashed #ccc;
            padding-bottom: 20px;
        }

        .gst-filter-row {
            margin-bottom: 12px;
        }

            .gst-filter-row .gst-filter-label {
                display: block;
                font-weight: 600;
                margin-bottom: 4px;
                padding-top: 0;
                line-height: 1.4;
            }

            .gst-filter-row .form-control {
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

        .gst-filter-actions {
            padding-top: 22px;
        }

        .gst-section-title {
            font-size: 18px;
            font-weight: 700;
            margin: 10px 0 15px;
            padding: 8px 12px;
            background: #f4f4f4;
            border-left: 4px solid #3c8dbc;
        }

        .report-block.gst-consolidated {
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
                <li class="active">GST Collected and Paid Entry</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-5">
                                    <h3 class="box-title">GST Collected and Paid Entry</h3>
                                </div>
                                <div class="col-sm-2">
                                    <input id="chkToggle" checked type="checkbox" data-on="Month Wise" data-off="Day Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                            </div>
                        </div>
                        <div class="box-body" id="gstEntryForm">
                            <input type="hidden" id="hd_ID" value="0" />
                            <div class="row gst-filter-row">
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="ddlCompany">Company</label>
                                    <select class="form-control" id="ddlCompany"></select>
                                </div>
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="ddlSite">Site</label>
                                    <select class="form-control" id="ddlSite" multiple="multiple"></select>
                                </div>
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="ddlMonth">Month</label>
                                    <select class="form-control" id="ddlMonth"></select>
                                </div>
                            </div>
                            <div class="row gst-filter-row">
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="fm_Datepicker">From</label>
                                    <input type="text" autocomplete="off" class="form-control" id="fm_Datepicker" />
                                </div>
                                <div class="col-sm-4">
                                    <label class="gst-filter-label" for="to_Datepicker">To</label>
                                    <input type="text" autocomplete="off" class="form-control" id="to_Datepicker" />
                                </div>
                                <div class="col-sm-4 gst-filter-actions">
                                    <input type="button" id="btnLoad" onclick="loadData(); return false;" class="btn btn-primary" value="Load" />
                                </div>
                            </div>

                            <div id="gstDataPanel">
                                <div class="gst-consolidated-label" id="lblConsolidated" style="display: none;">Consolidated totals for selected sites</div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <table class="table gst-table">
                                            <thead>
                                                <tr>
                                                    <th style="width: 40px">#</th>
                                                    <th>GST RECEIVED</th>
                                                    <th>GST Received</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td>1</td>
                                                    <td>Total Sales</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-db-value" id="txtTotalSales" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>2</td>
                                                    <td>Sales (Total) GST Collected</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-db-value gst-received" id="txtSalesGstCollected" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>3</td>
                                                    <td>PDI Calculations - Total GST Collected and received</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-db-value gst-received" id="txtPdiGstCollectedReceived" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>4</td>
                                                    <td>Other Gst received</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-db-value gst-received" id="txtOtherGstReceived" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td><strong>Total GST Received (2+3+4)</strong></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control" id="txtTotalGstReceived" readonly="readonly" /></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                    <div class="col-md-6">
                                        <table class="table gst-table">
                                            <thead>
                                                <tr>
                                                    <th style="width: 40px">#</th>
                                                    <th>GST PAID</th>                                                    
                                                    <th>Adjustment</th>
                                                    <th>GST Paid</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td>1</td>
                                                    <td>Total Invoice Amount</td>
                                                    <td class="amount"></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-db-value" id="txtTotalInvoiceAmount" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>2</td>
                                                    <td>Invoices (Total) GST PAID</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-adjust" id="txtInvoiceGstAdjustment" value="0.00" onkeyup="calculateTotals()" onchange="calculateTotals()" /></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-db-value gst-paid" id="txtInvoiceGstPaid" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>3</td>
                                                    <td>PDI Calculations - Total GST PAID</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-adjust" id="txtPdiGstAdjustment" value="0.00" onkeyup="calculateTotals()" onchange="calculateTotals()" /></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-db-value gst-paid" id="txtPdiGstPaid" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td>4</td>
                                                    <td>Other Gst Paid</td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-adjust" id="txtOtherGstAdjustment" value="0.00" onkeyup="calculateTotals()" onchange="calculateTotals()" /></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control gst-db-value gst-paid" id="txtOtherGstPaid" readonly="readonly" /></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td><strong>Total Gst Paid (2+3+4)</strong></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control" id="txtTotalGstAdjustment" readonly="readonly" /></td>
                                                    <td class="amount">
                                                        <input type="text" class="form-control" id="txtTotalGstPaid" readonly="readonly" /></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                </div>

                                <div class="row gst-summary-row">
                                    <div class="col-sm-4">
                                        <label>Total GST Payable</label>
                                        <input type="text" class="form-control" id="txtTotalGstPayable" readonly="readonly" />
                                        <small>(Total GST Received - Total Gst Paid)</small>
                                    </div>
                                    <div class="col-sm-4">
                                        <label>Total GST Paid</label>
                                        <input type="text" class="form-control gst-adjust" id="txtNetGstPayable"
                                            value="0.00" onkeyup="onNetGstPayableChanged()" onchange="onNetGstPayableChanged()" />
                                    </div>
                                    <div class="col-sm-4">
                                        <label>GST Paid Date</label>
                                        <input type="text" class="form-control" id="txtGstPaidDate" autocomplete="off" placeholder="dd-MMM-yyyy" />
                                    </div>
                                </div>
                                <input type="hidden" id="txtAdjustment" value="0" />
                                <input type="hidden" id="hdInvoiceGstPaidBase" value="0" />
                                <input type="hidden" id="hdPdiGstPaidBase" value="0" />
                                <input type="hidden" id="hdOtherGstPaidBase" value="0" />

                                <p class="gst-note">GST Paid = Database GST Paid + Adjustment. Changing any adjustment recalculates totals.</p>
                                <p class="gst-note">Note: All invoices entered as per date selection and all those invoices should be marked as GST PAID to Govt (Reconcile Status = Reconcile).</p>
                                <p class="gst-note" id="submitNote" style="display: none;">This period has already been submitted and cannot be changed. Select a different date range to save new data. Super admin can update submitted periods.</p>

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
