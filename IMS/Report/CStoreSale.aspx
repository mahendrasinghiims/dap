<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="CStoreSale.aspx.cs" Inherits="IMS.Report.CStoreSale" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.css">
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.js"></script>

    <script type="text/javascript">
        $(function () {
            $("#fm_Datepicker").datepicker();
        });
        $(function () {
            $("#to_Datepicker").datepicker();
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">CStore Sales Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">CStore Sales Report</h3>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="container">
                                    <div class="row mb-3">
                                        <br />
                                         <div class="row mb-3 col-sm-3">
                                            <label for="Month" title="Month" style="padding:5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlMonth"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-3">
                                            <label for="From" title="From" style="padding:5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                            <div class="col-sm-10">
                                                <input type="text" class="form-control form-control-sm" id="fm_Datepicker" />
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-3">
                                            <label for="To" title="To" style="padding:5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                            <div class="col-sm-10">
                                                <input type="text" class="form-control form-control-sm" id="to_Datepicker" />
                                            </div>
                                        </div>
                                       
                                        <div class="row mb-3 col-sm-2">
                                            <label for="" class="form-label">&nbsp;</label>
                                            <div class="col-sm-10">
                                                <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search"/>
                                            </div>
                                        </div>

                                    </div>
                                    <br />
                                    <table id="tblCStoreReport" class="table table-striped table-hover table-bordered border-1 ">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Month</th>
                                                <th>C-Store Sale</th>
                                                <th>GST Collected</th>
                                                <th>PST Collected</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                    </table>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <div class="modal fade" id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="exampleModalLongTitle">Info</h5>
        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
          <span aria-hidden="true">&times;</span>
        </button>
      </div>
      <div class="modal-body">
        <p class="blockquote">No record found! Please check with other dates.</p>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
    <script type="text/javascript">
        $(document).ready(function () {

            bindMonths();
            bindTable();
            $('#ddlMonth').change(function () {
                /*bindTable();*/
                var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                // Get the current year
                var currentYear = (new Date()).getFullYear();

                // Calculate the first date of the selected month in the current year
                var firstDate = new Date(currentYear, selectedMonth - 1, 1);

                // Calculate the last date of the selected month in the current year
                var lastDate = new Date(currentYear, selectedMonth, 0);

                // Format the dates as strings (assuming "YYYY-MM-DD" format)
                var firstDateString = formatDate(firstDate);
                var lastDateString = formatDate(lastDate);

                // Display the dates in the HTML
                $("#fm_Datepicker").val(firstDateString);
                $("#to_Datepicker").val(lastDateString);
            });
        });
        function formatDate(date) {
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var day = String(date.getDate()).padStart(2, '0');
            return `${year}-${month}-${day}`;
        }
        function bindTable() {
            var month = $("#ddlMonth").val();
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            // var params = '{fromDate:' + fromDate + ',toDate:' + toDate + ',month:' + month + '}';
            var dataToSend = {
                fromDate: fromDate,
                toDate: toDate
            };
            $.ajax({
                type: 'POST',
                url: 'CStoreSale.aspx/GetCStoreSaleReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    debugger;
                    var tableBody = $('#tblCStoreReport tbody');
                    tableBody.empty();
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            $.each(data, function (index, item) {
                                var row = '<tr>' +
                                    '<td>' + (index + 1) + '</td>' +
                                    '<td>' + item.CStoreDate + '</td>' +
                                    '<td>' + item.TotalCStoreSale + '</td>' +
                                    '<td>' + item.GSTCollected + '</td>' +
                                    '<td>' + item.PSTCollected + '</td>' +
                                    '</tr>';
                                tableBody.append(row);
                            });
                        }

                        else {
                            $("#exampleModalCenter").modal('show');
                            /*toastr.success('This is a toast message!', 'Success', { timeOut: 3000 });*/
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function bindMonths() {
            var monthDropdown = $('#ddlMonth');
            var months = [
                "Select Month", "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"
            ];
            var option = "";
            for (var i = 0; i < months.length; i++) {
                option = $('<option>', {
                    value: i,
                    text: months[i]
                });
                monthDropdown.append(option);
            }
        }
    </script>
</asp:Content>


