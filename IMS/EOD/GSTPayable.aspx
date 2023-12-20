<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="GSTPayable.aspx.cs" Inherits="IMS.EOD.GSTPayable" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>
    <script type="text/javascript" src="../Scripts/gstPayable.js"></script>
    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
            $('#fm_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#to_Datepicker').datepicker({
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
                <li class="active">GST Payable</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-2">
                                    <h3 class="box-title" style="padding: 4%;">GST Payable</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Monthly" data-off="Quaterly" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div>
                            </div>
                        </div>

                        <div class="box-body">
                            <div class="col-md-12">
                                <input type="hidden" id="hd_ID" value="0" />
                                <input type="hidden" id="hd_Filename" value="" />
                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-3">
                                        <label for="Company" title="Company" style="padding: 5px" class="col-sm-3 col-form-label col-form-label-sm">Company</label>
                                        <div class="col-sm-9">
                                            <%--<select class="form-control" id="ddlSite" onchange="bindTable()"></select>--%>
                                            <select class="form-control" id="ddlCompany"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-3" id="divMonth">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-3" id="divQuarter">
                                        <label for="Quaterly" title="Quaterly" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Quaterly</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="quarterSelector">
                                                <option value="0">Select Quater</option>
                                                <option value="1">Q1</option>
                                                <option value="2">Q2</option>
                                                <option value="3">Q3</option>
                                                <option value="4">Q4</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-2">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" disabled autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>


                                    <div class="row mb-3 col-sm-2">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" disabled autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <%--<div class="row mb-3 col-sm-4">
                                        <label style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">&nbsp;</label>

                                        <div class="col-sm-9">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>--%>
                                </div>
                                <br />
                                <div id="div1">
                                        <div class="col-md-12">
                                            <div class="row">
                                                <label class="col-sm-2 col-form-label">Total GST Paid</label>
                                                <div class="col-sm-4">
                                                    <input type="text" disabled class="form-control" id="TotalGSTPaid" />
                                                </div>
                                                <label class="col-sm-2 col-form-label">Total GST Received</label>
                                                <div class="col-sm-4">
                                                    <input type="text" disabled class="form-control" id="TotalGSTReceived" />
                                                </div>

                                            </div>
                                            <br />
                                            <div class="row">
                                                <label class="col-sm-2 col-form-label">Total GST Payable</label>
                                                <div class="col-sm-4">
                                                    <input type="text" disabled class="form-control" id="TotalGSTPayable" />
                                                </div>
                                                <label class="col-sm-2 col-form-label">Amount Paid</label>
                                                <div class="col-sm-4">
                                                    <input type="text" class="form-control" id="TotalAmountPaid" onkeyup="calucateBalance()" />
                                                </div>
                                            </div>
                                            <br />
                                            <div class="row">
                                                <label class="col-sm-2 col-form-label">Total Balance Amount</label>
                                                <div class="col-sm-4">
                                                    <input type="text" disabled class="form-control" id="TotalBalance" />
                                                </div>
                                            </div>

                                        </div>



                                        <div>
                                            <div class="form-group form-check">
                                                <input type="checkbox" class="form-check-input" id="chkIsPenality" />
                                                <label class="form-check-label" for="exampleCheck1">Is Penality</label>
                                            </div>
                                            <div class="col-md-12">
                                                <div class="row" id="dvRow1">
                                                    <label class="col-sm-2 col-form-label">Penality Amount</label>
                                                    <div class="col-sm-4">
                                                        <input type="text" class="form-control" id="PenalityAmount" />
                                                    </div>
                                                    <label class="col-sm-2 col-form-label">Penality Amount Paid</label>
                                                    <div class="col-sm-4">
                                                        <input type="text" class="form-control" id="PenalityAmountPaid" />
                                                    </div>
                                                </div>
                                                <br />
                                                <div class="row" id="dvRow2">
                                                    <label class="col-sm-2 col-form-label">Upload File</label>
                                                    <div class="col-sm-4">
                                                        <input type="file" class="form-control-file" id="gstFile" />
                                                        
                                                    </div>
                                                   <div>
                                                       <a id="gst_FileName" href="#"></a>
                                                   </div>
                                                </div>
                                                <br />
                                                <div class="row">
                                                  
                                                         <label class="col-sm-2 col-form-label">Remarks</label>
                                                    <div class="col-sm-4">
                                                        <textarea class="form-control" id="txt_Remark" rows="3"></textarea>
                                                    </div>
                                                        <div class="col-sm-4">
                                                            <button type="submit" id="btnSubmit" class="btn btn-primary" onclick="saveRecord()">Submit</button>
                                                        </div>
                                                   
                                                </div>
                                            </div>
                                        </div>
                                 
                                </div>
                           <div  style="height: 100%;">
                                    <table id="tblGSTPayable" class="table table-striped table-hover table-bordered table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1">#</th>
                                                <th class="thead1">Month</th>
                                                <th class="thead1">Company Name</th>
                                                <th class="thead1">Total GST Paid</th>
                                                <th class="thead1">Total GST Received</th>
                                                <th class="thead1">Total GST Payable</th>
                                                <th class="thead1">Total Amount Paid</th>
                                                <th class="thead1">Total Balance</th>
                                                <th class="thead1">IsQuaterly</th>
                                                <th class="thead1">Quarter Name</th>
                                                <th class="thead1">Is Penality</th>
                                                <th class="thead1">Penality Amount</th>
                                                <th class="thead1">Penality Amount Paid</th>
                                                <th class="thead1">Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody id="tbdGSTPayable">
                                        </tbody>

                                    </table>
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

        var GlbReport = {
            TotalGSTPaid: 0,
            TotalGSTReceived: 0,
            TotalGSTPayable: 0,
            TotalAmountPaid: 0,
            TotalBalance: 0
        };
    </script>
</asp:Content>
