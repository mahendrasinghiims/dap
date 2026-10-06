<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master"
    CodeBehind="DepartmentSalesReport.aspx.cs" Inherits="IMS.Report.DepartmentSalesReport" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
        <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
        <script src="../Scripts/commonReport.js"></script>
        <%------------------- Toggle Reports-----------------%>
            <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
                rel="stylesheet">
            <script type="text/javascript"
                src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>

            <%------------------- Toggle Reports-----------------%>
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
                    .toggle.ios,
                    .toggle-on.ios,
                    .toggle-off.ios {
                        border-radius: 20px;
                    }

                    .toggle.ios .toggle-handle {
                        border-radius: 20px;
                    }

                    table>thead:first-child>tr:first-child>th {
                        border-top: 2px solid #000000 !important;
                        border-top: 0px !important;
                    }

                    .div1 {
                        height: 450px;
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
                    }

                    .table-bordered1 thead tr th,
                    .table-bordered1 tbody tr th,
                    .table-bordered1 tfoot tr th,
                    .table-bordered1 thead tr td,
                    .table-bordered1 tbody tr td,
                    .table-bordered1 tfoot tr td {
                        border: 2px solid #000000 !important;
                    }

                    .tableAmount {
                        text-align: right;
                        /* Set the alignment to right */
                    }

                    /* DepartmentSalesReport: ensure negative Difference cells are red */
                    .report-diff.diff-negative,
                    .report-diff.diff-negative * {
                        color: red !important;
                        font-weight: 700;
                    }

                    /* DepartmentSalesReport: ensure positive Difference cells are green */
                    .report-diff.diff-positive,
                    .report-diff.diff-positive * {
                        color: green !important;
                        font-weight: 700;
                    }

                    /* Loading overlay + progress bar */
                    .vs-loading-overlay {
                        position: fixed;
                        inset: 0;
                        background: rgba(255, 255, 255, .65);
                        z-index: 9999;
                        display: none;
                        align-items: center;
                        justify-content: center;
                    }

                    .vs-loading-overlay.is-active {
                        display: flex;
                    }

                    .vs-loading-box {
                        width: 420px;
                        max-width: calc(100vw - 32px);
                        background: #fff;
                        border: 1px solid #ddd;
                        border-radius: 8px;
                        padding: 16px;
                        box-shadow: 0 10px 30px rgba(0, 0, 0, .12);
                    }

                    .vs-loading-title {
                        font-weight: 700;
                        margin-bottom: 10px;
                    }

                    .vs-progress {
                        width: 100%;
                        height: 10px;
                        background: #e9ecef;
                        border-radius: 999px;
                        overflow: hidden;
                    }

                    .vs-progress>div {
                        height: 100%;
                        width: 40%;
                        background: #3c8dbc;
                        border-radius: 999px;
                        animation: vs-indeterminate 1.1s infinite ease-in-out;
                    }

                    @keyframes vs-indeterminate {
                        0% {
                            transform: translateX(-120%);
                        }

                        100% {
                            transform: translateX(280%);
                        }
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
                    <li class="active">Department Sales Report</li>
                </ol>
            </section>
            <section class="content">
                <div class="row">
                    <div class="col-md-12">
                        <div class="box box-primary">
                            <div class="box-header with-border">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <h3 class="box-title" style="padding: 4%;">Department Sales Report</h3>
                                    </div>
                                    <div class="col-sm-1">
                                        <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox"
                                            data-on="Month Wise" data-off="Day Wise" data-toggle="toggle"
                                            class="chkToggle" data-style="ios" />
                                    </div>
                                </div>
                            </div>
                            <div class="box-body">
                                <div class="col-md-12">

                                    <div class="row mb-3">
                                        <br />
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Company" title="Company" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">
                                                Company</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlCompany">
                                                </select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Site" title="Month" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlSite"
                                                    onchange="bindTable()"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="Month" title="Month" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                            <div class="col-sm-10">
                                                <select class="form-control" id="ddlMonth"></select>
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="From" title="From" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                            <div class="col-sm-10">
                                                <input type="text" autocomplete="off"
                                                    class="form-control form-control-sm" id="fm_Datepicker" />
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <label for="To" title="To" style="padding: 5px"
                                                class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                            <div class="col-sm-10">
                                                <input type="text" autocomplete="off"
                                                    class="form-control form-control-sm" id="to_Datepicker" />
                                            </div>
                                        </div>
                                        <div class="row mb-3 col-sm-4">
                                            <div class="col-sm-10">
                                                <input type="button" title="Search" id="btnSearch"
                                                    onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="table-responsive div1">
                                        <table id="tblElectronicSettlementMonthlyReport"
                                            class="table1 table table-striped table-hover table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Site</th>
                                                    <th class="thead1">Year</th>
                                                    <th class="thead1">Month</th>
                                                    <th class="thead1">Sum Of CStore Sale</th>
                                                    <th class="thead1">Sum Of Tobacco Sale</th>
                                                    <th class="thead1">Sum Of Online Lotto Sale</th>
                                                    <th class="thead1">Sum Of Scratch & Win</th>
                                                    <th class="thead1">Sum Of Milk Sale</th>
                                                    <th class="thead1">Sum Of WWF Sale</th>
                                                    <th class="thead1">Sum Of Phone Card Sale</th>
                                                    <th class="thead1">Sum Of Gift Card Sale</th>
                                                    <th class="thead1">Sum Of Activation Fee</th>
                                                    <th class="thead1">Sum Of Other Sale</th>
                                                    <th class="thead1">Sum Of Ciggrette Sales</th>
                                                    <th class="thead1">Sum Of Total Of Categories Sale</th>
                                                    <th class="thead1">Sum Of Difference Of Category</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="4"><strong
                                                            style="font-size: 18px; font-weight: 700">Total:</strong>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCStoreSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MTobaccoSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MOnlineLottoSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MScratchandWin"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MMilkSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MWWFSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MPhoneCardSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MGiftCardSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MActivationFee"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MOtherSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MCigaretteSales"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MTotalOfCategoriesSale"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_MDifferenceOfCategory"></label>
                                                    </td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                        <table id="tblElectronicSettlementDailyReport"
                                            class="table1 table table-striped table-hover table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Site</th>
                                                    <th class="thead1">Date</th>
                                                    <th class="thead1">CStore Sale</th>
                                                    <th class="thead1">Tobacco Sale</th>
                                                    <th class="thead1">Online Lotto Sale</th>
                                                    <th class="thead1">Scratch & Win</th>
                                                    <th class="thead1">Milk Sale</th>
                                                    <th class="thead1">WWF Sale</th>
                                                    <th class="thead1">Phone Card Sale</th>
                                                    <th class="thead1">Gift Card Sale</th>
                                                    <th class="thead1">Activation Fee</th>
                                                    <th class="thead1">Other Sale</th>
                                                    <th class="thead1">Ciggrette Sales</th>
                                                    <th class="thead1">Total Of Categories Sale</th>
                                                    <th class="thead1">Difference</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="3"><strong
                                                            style="font-size: 18px; font-weight: 700">Total:</strong>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CStoreSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TobaccoSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_OnlineLottoSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_ScratchandWin"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_MilkSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_WWFSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_PhoneCardSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_GiftCardSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_ActivationFee"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_OtherSale"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_CigaretteSales"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_TotalOfCategoriesSale"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_DifferenceOfCategory"></label>
                                                    </td>
                                                </tr>
                                            </tfoot>

                                        </table>
                                    </div>

                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </div>

        <%--<div id="vsLoading" class="vs-loading-overlay" aria-live="polite" aria-busy="true">
            <div class="vs-loading-box">
                <div class="vs-loading-title">Report Processing</div>
                <div class="vs-progress">
                    <div></div>
                </div>
                <div style="margin-top:10px; font-size:12px; color:#555;">Please wait while data is loading.</div>
            </div>
        </div>--%>

        <script type="text/javascript">
            const tblElectronicSettlementDailyReportBody = $('#tblElectronicSettlementDailyReport tbody');
            const tblElectronicSettlementDailyReport = $('#tblElectronicSettlementDailyReport');
            const tblElectronicSettlementMonthlyReportBody = $('#tblElectronicSettlementMonthlyReport tbody');
            const tblElectronicSettlementMonthlyReport = $('#tblElectronicSettlementMonthlyReport');
            var GlbReport = {
                CStoreSale: 0,
                TobaccoSale: 0,
                OnlineLottoSale: 0,
                ScratchandWin: 0,
                WWFSale: 0,
                PhoneCardSale: 0,
                GiftCardSale: 0,
                ActivationFee: 0,
                OtherSale: 0,
                CigaretteSales: 0,
                TotalOfCategoriesSale: 0,
                DifferenceOfCategory: 0,

                SumOfCStoreSale: 0,
                SumOfTobaccoSale: 0,
                SumOfOnlineLottoSale: 0,
                SumOfScratchandWin: 0,
                SumOfMilkSale: 0,
                SumOfWWFSale: 0,
                SumOfPhoneCardSale: 0,
                SumOfGiftCardSale: 0,
                SumOfActivationFee: 0,
                SumOfOtherSale: 0,
                SumOfCigaretteSales: 0,
                SumOfTotalOfCategoriesSale: 0,
                SumOfDifferenceOfCategory: 0,

            };

            $(document).ready(function () {
                reset();
                showHideTables();
                toggle_Report();
                getCompantList();
                $('#ddlCompany').change(function () {
                    getSiteByCompany();
                });
            });
            function formatDate(date) {
                var year = date.getFullYear();
                var month = String(date.getMonth() + 1).padStart(2, '0');
                var day = String(date.getDate()).padStart(2, '0');
                return `${year}-${month}-${day}`;
            }
            function bindTable() {
                let isChecked = $("#chkToggle").is(':checked');
                reset();
                $("#vsLoading").addClass("is-active");
                var siteId = $("#ddlSite").val() || "";
                var fromDate = $("#fm_Datepicker").val();
                var toDate = $("#to_Datepicker").val();
                var dataToSend = {
                    isMonthly: isChecked,
                    siteCode: siteId,
                    fromDate: fromDate,
                    toDate: toDate
                };
                if (fromDate !== "" && toDate !== "") {
                    if (isChecked) {
                        $.ajax({
                            type: 'POST',
                            url: 'DepartmentSalesReport.aspx/GetDepartmentSalesReport',
                            data: JSON.stringify(dataToSend),
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            async: true,
                            success: function (response) {
                                tblElectronicSettlementMonthlyReportBody.empty();
                                if (response != null && response.d != null) {
                                    var data = response.d;
                                    data = $.parseJSON(data);
                                    if (data.length > 0) {
                                        $.each(data, function (index, item) {

                                            GlbReport.SumOfCStoreSale = parseFloat(GlbReport.SumOfCStoreSale || 0) + parseFloat(item.SumOfCStoreSale);
                                            GlbReport.SumOfTobaccoSale = parseFloat(GlbReport.SumOfTobaccoSale || 0) + parseFloat(item.SumOfTobaccoSale);
                                            GlbReport.SumOfOnlineLottoSale = parseFloat(GlbReport.SumOfOnlineLottoSale || 0) + parseFloat(item.SumOfOnlineLottoSale);
                                            GlbReport.SumOfScratchandWin = parseFloat(GlbReport.SumOfScratchandWin || 0) + parseFloat(item.SumOfScratchandWin);
                                            GlbReport.SumOfMilkSale = parseFloat(GlbReport.SumOfMilkSale || 0) + parseFloat(item.SumOfMilkSale);
                                            GlbReport.SumOfWWFSale = parseFloat(GlbReport.SumOfWWFSale || 0) + parseFloat(item.SumOfWWFSale);
                                            GlbReport.SumOfPhoneCardSale = parseFloat(GlbReport.SumOfPhoneCardSale || 0) + parseFloat(item.SumOfPhoneCardSale);
                                            GlbReport.SumOfGiftCardSale = parseFloat(GlbReport.SumOfGiftCardSale || 0) + parseFloat(item.SumOfGiftCardSale);
                                            GlbReport.SumOfActivationFee = parseFloat(GlbReport.SumOfActivationFee || 0) + parseFloat(item.SumOfActivationFee);
                                            GlbReport.SumOfOtherSale = parseFloat(GlbReport.SumOfOtherSale || 0) + parseFloat(item.SumOfOtherSale);
                                            GlbReport.SumOfCigaretteSales = parseFloat(GlbReport.SumOfCigaretteSales || 0) + parseFloat(item.SumOfCigaretteSales);
                                            GlbReport.SumOfTotalOfCategoriesSale = parseFloat(GlbReport.SumOfTotalOfCategoriesSale || 0) + parseFloat(item.SumOfTotalOfCategoriesSale);
                                            GlbReport.SumOfDifferenceOfCategory = parseFloat(GlbReport.SumOfDifferenceOfCategory || 0) + parseFloat(item.SumOfDifferenceOfCategory);

                                            var row = '<tr>' +
                                                '<td>' + (index + 1) + '</td>' +
                                                '<td>' + item.SiteName + '</td>' +
                                                '<td>' + item.YearNumber + '</td>' +
                                                '<td>' + item.MonthName + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfCStoreSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfTobaccoSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfOnlineLottoSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfScratchandWin).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfMilkSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfWWFSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfPhoneCardSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfGiftCardSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfActivationFee).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfOtherSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfCigaretteSales).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.SumOfTotalOfCategoriesSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount report-diff">' + parseFloat(item.SumOfDifferenceOfCategory).toFixed(2) + '</td>' +
                                                '</tr>';
                                            tblElectronicSettlementMonthlyReportBody.append(row);
                                        });
                                        $("#lbl_MCStoreSale").text(GlbReport.SumOfCStoreSale.toFixed(2));
                                        $("#lbl_MTobaccoSale").text(GlbReport.SumOfTobaccoSale.toFixed(2));
                                        $("#lbl_MOnlineLottoSale").text(GlbReport.SumOfOnlineLottoSale.toFixed(2));
                                        $("#lbl_MScratchandWin").text(GlbReport.SumOfScratchandWin.toFixed(2));
                                        $("#lbl_MMilkSale").text(GlbReport.SumOfMilkSale.toFixed(2));
                                        $("#lbl_MWWFSale").text(GlbReport.SumOfWWFSale.toFixed(2));
                                        $("#lbl_MPhoneCardSale").text(GlbReport.SumOfPhoneCardSale.toFixed(2));
                                        $("#lbl_MGiftCardSale").text(GlbReport.SumOfGiftCardSale.toFixed(2));
                                        $("#lbl_MActivationFee").text(GlbReport.SumOfActivationFee.toFixed(2));
                                        $("#lbl_MOtherSale").text(GlbReport.SumOfOtherSale.toFixed(2));
                                        $("#lbl_MCigaretteSales").text(GlbReport.SumOfCigaretteSales.toFixed(2));
                                        $("#lbl_MTotalOfCategoriesSale").text(GlbReport.SumOfTotalOfCategoriesSale.toFixed(2));
                                        $("#lbl_MDifferenceOfCategory").text(GlbReport.SumOfDifferenceOfCategory.toFixed(2));

                                        // Apply negative styling immediately after binding
                                        if (window.applyReportNegativeDiffColors) {
                                            window.applyReportNegativeDiffColors($("#tblElectronicSettlementMonthlyReport")[0]);
                                        }
                                    }
                                    else {
                                        reset();
                                        var row = '<tr>' +
                                            '<td colspan="39"> NO RECORDS FOUND </td>' +
                                            '</tr>';
                                        tblElectronicSettlementMonthlyReportBody.append(row);
                                    }
                                }
                            },
                            error: function (error) {
                                console.log('Error:', error);
                            }
                        });
                    }
                    else {
                        $.ajax({
                            type: 'POST',
                            url: 'DepartmentSalesReport.aspx/GetDepartmentSalesReport',
                            data: JSON.stringify(dataToSend),
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            async: true,
                            success: function (response) {

                                tblElectronicSettlementDailyReportBody.empty();
                                if (response != null && response.d != null) {
                                    var data = response.d;
                                    data = $.parseJSON(data);
                                    if (data.length > 0) {
                                        $.each(data, function (index, item) {

                                            GlbReport.CStoreSale = parseFloat(GlbReport.CStoreSale || 0) + parseFloat(item.CStoreSale);
                                            GlbReport.TobaccoSale = parseFloat(GlbReport.TobaccoSale || 0) + parseFloat(item.TobaccoSale);
                                            GlbReport.OnlineLottoSale = parseFloat(GlbReport.OnlineLottoSale || 0) + parseFloat(item.OnlineLottoSale);
                                            GlbReport.ScratchandWin = parseFloat(GlbReport.ScratchandWin || 0) + parseFloat(item.ScratchandWin);
                                            GlbReport.MilkSale = parseFloat(GlbReport.MilkSale || 0) + parseFloat(item.MilkSale);
                                            GlbReport.WWFSale = parseFloat(GlbReport.WWFSale || 0) + parseFloat(item.WWFSale);
                                            GlbReport.PhoneCardSale = parseFloat(GlbReport.PhoneCardSale || 0) + parseFloat(item.PhoneCardSale);
                                            GlbReport.GiftCardSale = parseFloat(GlbReport.GiftCardSale || 0) + parseFloat(item.GiftCardSale);
                                            GlbReport.ActivationFee = parseFloat(GlbReport.ActivationFee || 0) + parseFloat(item.ActivationFee);
                                            GlbReport.OtherSale = parseFloat(GlbReport.OtherSale || 0) + parseFloat(item.OtherSale);
                                            GlbReport.CigaretteSales = parseFloat(GlbReport.CigaretteSales || 0) + parseFloat(item.CigaretteSales);
                                            GlbReport.TotalOfCategoriesSale = parseFloat(GlbReport.TotalOfCategoriesSale || 0) + parseFloat(item.TotalOfCategoriesSale);
                                            GlbReport.DifferenceOfCategory = parseFloat(GlbReport.DifferenceOfCategory || 0) + parseFloat(item.DifferenceOfCategory);

                                            var row = '<tr>' +
                                                '<td>' + (index + 1) + '</td>' +
                                                '<td>' + item.SiteName + '</td>' +
                                                '<td><a id="aid" href="../EOD/TenderDetails_Park.aspx?dt=' + item.SaleDocDate + '&sid=' + item.SiteCode + '" target="_blank">' + item.SaleDocDate + '</a></td>' +

                                                '<td class="tableAmount ">' + parseFloat(item.CStoreSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.TobaccoSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.OnlineLottoSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.ScratchandWin).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.MilkSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.WWFSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.PhoneCardSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.GiftCardSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.ActivationFee).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.OtherSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.CigaretteSales).toFixed(2) + '</td>' +
                                                '<td class="tableAmount ">' + parseFloat(item.TotalOfCategoriesSale).toFixed(2) + '</td>' +
                                                '<td class="tableAmount report-diff">' + parseFloat(item.DifferenceOfCategory).toFixed(2) + '</td>' +
                                                '</tr>';
                                            tblElectronicSettlementDailyReportBody.append(row);
                                        });
                                        $("#lbl_CStoreSale").text(GlbReport.CStoreSale.toFixed(2));
                                        $("#lbl_TobaccoSale").text(GlbReport.TobaccoSale.toFixed(2));
                                        $("#lbl_OnlineLottoSale").text(GlbReport.OnlineLottoSale.toFixed(2));
                                        $("#lbl_ScratchandWin").text(GlbReport.ScratchandWin.toFixed(2));
                                        $("#lbl_MilkSale").text(GlbReport.MilkSale.toFixed(2));
                                        $("#lbl_WWFSale").text(GlbReport.WWFSale.toFixed(2));
                                        $("#lbl_PhoneCardSale").text(GlbReport.PhoneCardSale.toFixed(2));
                                        $("#lbl_GiftCardSale").text(GlbReport.GiftCardSale.toFixed(2));
                                        $("#lbl_ActivationFee").text(GlbReport.ActivationFee.toFixed(2));
                                        $("#lbl_OtherSale").text(GlbReport.OtherSale.toFixed(2));
                                        $("#lbl_CigaretteSales").text(GlbReport.CigaretteSales.toFixed(2));
                                        $("#lbl_TotalOfCategoriesSale").text(GlbReport.TotalOfCategoriesSale.toFixed(2));
                                        $("#lbl_DifferenceOfCategory").text(GlbReport.DifferenceOfCategory.toFixed(2));

                                        // Apply negative styling immediately after binding
                                        if (window.applyReportNegativeDiffColors) {
                                            window.applyReportNegativeDiffColors($("#tblElectronicSettlementDailyReport")[0]);
                                        }
                                    }
                                    else {
                                        reset();
                                        var row = '<tr>' +
                                            '<td colspan="39"> NO RECORDS FOUND </td>' +
                                            '</tr>';
                                        tblElectronicSettlementDailyReportBody.append(row);
                                    }
                                }
                            },
                            error: function (error) {
                                console.log('Error:', error);
                            }
                        });
                    }
                }
            }

            function reset() {
                $("#lbl_MCStoreSale").text("");
                $("#lbl_MTobaccoSale").text("");
                $("#lbl_MOnlineLottoSale").text("");
                $("#lbl_MScratchandWin").text("");
                $("#lbl_MMilkSale").text("");
                $("#lbl_MWWFSale").text("");
                $("#lbl_MPhoneCardSale").text("");
                $("#lbl_MGiftCardSale").text("");
                $("#lbl_MActivationFee").text("");
                $("#lbl_MOtherSale").text("");
                $("#lbl_MCigaretteSales").text("");
                $("#lbl_MTotalOfCategoriesSale").text("");
                $("#lbl_MDifferenceOfCategory").text("");

                $("#lbl_CStoreSale").text("");
                $("#lbl_TobaccoSale").text("");
                $("#lbl_OnlineLottoSale").text("");
                $("#lbl_ScratchandWin").text("");
                $("#lbl_MilkSale").text("");
                $("#lbl_WWFSale").text("");
                $("#lbl_PhoneCardSale").text("");
                $("#lbl_GiftCardSale").text("");
                $("#lbl_ActivationFee").text("");
                $("#lbl_OtherSale").text("");
                $("#lbl_CigaretteSales").text("");
                $("#lbl_TotalOfCategoriesSale").text("");
                $("#lbl_DifferenceOfCategory").text("");
                GlbReport = {
                    CStoreSale: 0,
                    TobaccoSale: 0,
                    OnlineLottoSale: 0,
                    ScratchandWin: 0,
                    WWFSale: 0,
                    PhoneCardSale: 0,
                    GiftCardSale: 0,
                    ActivationFee: 0,
                    OtherSale: 0,
                    CigaretteSales: 0,
                    TotalOfCategoriesSale: 0,
                    DifferenceOfCategory: 0,

                    SumOfCStoreSale: 0,
                    SumOfTobaccoSale: 0,
                    SumOfOnlineLottoSale: 0,
                    SumOfScratchandWin: 0,
                    SumOfMilkSale: 0,
                    SumOfWWFSale: 0,
                    SumOfPhoneCardSale: 0,
                    SumOfGiftCardSale: 0,
                    SumOfActivationFee: 0,
                    SumOfOtherSale: 0,
                    SumOfCigaretteSales: 0,
                    SumOfTotalOfCategoriesSale: 0,
                    SumOfDifferenceOfCategory: 0,
                };
            }

            function toggle_Report() {
                tblElectronicSettlementDailyReportBody.empty();
                tblElectronicSettlementMonthlyReportBody.empty();
                reset();
                showHideTables()
                if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                    bindTable();
                }
            }

            function showHideTables() {

                let isChecked = $("#chkToggle").is(':checked');
                if (isChecked) {
                    tblElectronicSettlementDailyReport.hide();
                    tblElectronicSettlementMonthlyReport.show();
                } else {
                    tblElectronicSettlementMonthlyReport.hide();
                    tblElectronicSettlementDailyReport.show();
                }
            }

            function getCompantList() {
                $.ajax({
                    type: 'POST',
                    url: 'DepartmentSalesReport.aspx/GetCompanyForDropdown',
                    data: {},
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        if (response != null && response.d != null) {
                            var data = response.d;
                            data = $.parseJSON(data);
                            if (data.length > 0) {
                                populateCompanyDropdown(data);
                            }
                            else {
                            }
                        }
                    },
                    error: function (error) {
                        console.log('Error:', error);
                    }
                });
            }
            function populateCompanyDropdown(data) {
                const dropdown = $('#ddlCompany');
                dropdown.empty();
                dropdown.append($('<option>', {
                    value: '',
                    text: 'Select an option'
                }));
                $.each(data, function (index, item) {
                    dropdown.append($('<option>', {
                        value: item.PayrollCompanyId,
                        text: item.PayrollCompanyName
                    }));
                });
            }

            function getSiteByCompany() {
                var dataToSend = {
                    companyName: $('#ddlCompany option:selected').val() || 0
                };
                $.ajax({
                    type: 'POST',
                    url: 'DepartmentSalesReport.aspx/GetSiteByCompanyNameForDropdown',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        if (response != null && response.d != null) {
                            var data = response.d;
                            data = $.parseJSON(data);
                            if (data.length > 0) {
                                populateSiteDropdown(data);
                            }
                            else {
                            }
                        }
                    },
                    error: function (error) {
                        console.log('Error:', error);
                    }
                });
            }
            function populateSiteDropdown(data) {
                const dropdown = $('#ddlSite');
                dropdown.empty();
                dropdown.append($('<option>', {
                    value: '',
                    text: 'Select an option'
                }));
                $.each(data, function (index, item) {
                    dropdown.append($('<option>', {
                        value: item.SiteId,
                        text: item.SiteName
                    }));
                });
            }
        </script>
    </asp:Content>