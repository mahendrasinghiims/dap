/*const { is } = require("core-js/fn/object");*/
var fileName = "";
var gstId = 0;

$(document).ready(function () {
    hideInputFields();
    reset();
    showHideTables();
    /*getCurrentMonthDateRange();*/
    getCompanyList();
    bindMonths();
    toggle_Report();
    $("#quarterSelector").change(function () {
        var quarter = parseInt($("#quarterSelector").val());
        var currentDate = new Date();
        var currentYear = currentDate.getFullYear();
        var dateRange = getQuarterDateRange(quarter, currentYear);
        if (dateRange) {
            var startDate = formatDateString(dateRange.start.toLocaleDateString());
            var endDate = formatDateString(dateRange.end.toLocaleDateString());
            $("#fm_Datepicker").val(startDate);
            $("#to_Datepicker").val(endDate);
            debugger;
            if (quarter > 0) {
                let companyName = $("#ddlCompany option:selected").text() || "";
                let quarterVal = $("#quarterSelector option:selected").text() || "";
                gstId = getGSTPayableId(companyName, 0, quarterVal);
            }
            if (gstId > 0) {
                getGSTPayableRecordByID();
            }
            else {
                bindTable();
            }
        }
    });
    $("#ddlCompany").on("change", function () {
        let companyName = $("#ddlCompany option:selected").text() || "";
        if (gstId == 0) {
            if (companyName != "") {
                bindTable();
            }
        }
        else {
            getGSTPayableRecordByID();
        }
    });
    $('#ddlMonth').change(function () {
        var selectedMonth = parseInt($("#ddlMonth").val(), 10);
        var currentYear = (new Date()).getFullYear();
        var firstDate = new Date(currentYear, selectedMonth - 1, 1);
        var lastDate = new Date(currentYear, selectedMonth, 0);
        var firstDateString = formatDateString(firstDate);
        var lastDateString = formatDateString(lastDate);
        $("#fm_Datepicker").val(firstDateString);
        $("#to_Datepicker").val(lastDateString);
        if (selectedMonth > 0) {
            let companyName = $("#ddlCompany option:selected").text() || "";
            gstId = getGSTPayableId(companyName, selectedMonth, "");
        }
        if (gstId > 0) {
            getGSTPayableRecordByID();
        }
        else {
            bindTable();
        }
    });
    $("#chkIsPenality").change(function () {
        if (this.checked) {
            showInputFields()
        } else {
            hideInputFields();
        }
    });
    $('#gstFile').change(function () {
        uploadFile();
    });
    bindTable();
});
function uploadFile() {
    var fileInput = document.getElementById("gstFile");
    var file = fileInput.files[0];

    if (file) {
        var formData = new FormData();
        formData.append("file", file);

        $.ajax({
            url: 'FileUploadWebService.asmx/UploadFile',
            type: "POST",
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                var data = response.all[0].innerHTML;
                if (data !== "")
                    //data = $.parseJSON(data);
                    fileName = data;
                $('#hd_Filename').val(data);
            },
            error: function (error) {
                console.error(error);
            }
        });
    }
}
function formatDate(date) {
    var year = date.getFullYear();
    var month = String(date.getMonth() + 1).padStart(2, '0');
    var day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}
function bindTable() {
    let isChecked = $("#chkToggle").is(':checked');
    reset();
    let companyName = $("#ddlCompany option:selected").text() || "";
    var empId = $("#ddlEmployee").val() || "";
    var fromDate = $("#fm_Datepicker").val();
    var toDate = $("#to_Datepicker").val();
    var dataToSend = {
        isMonthly: isChecked,
        siteCode: companyName,
        empId: empId,
        fromDate: fromDate,
        toDate: toDate
    };
    if (fromDate !== "" && toDate !== "") {
        if (isChecked) {
            $.ajax({
                type: 'POST',
                url: 'GSTPayable.aspx/GetGSTPayableReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            $.each(data, function (index, item) {
                                let totalGSTPayable = item.TotalGSTReceived - item.TotalGSTPaid;
                                $('#TotalGSTPaid').val(item.TotalGSTPaid);
                                $('#TotalGSTReceived').val(item.TotalGSTReceived);
                                $('#TotalGSTPayable').val(totalGSTPayable.toFixed(2));
                            });

                        }
                        else {
                            reset();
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
                url: 'GSTPayable.aspx/GetGSTPayableReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            $.each(data, function (index, item) {
                                let totalGSTPayable = item.TotalGSTReceived - item.TotalGSTPaid;
                                $('#TotalGSTPaid').val(item.TotalGSTPaid);
                                $('#TotalGSTReceived').val(item.TotalGSTReceived);
                                $('#TotalGSTPayable').val(totalGSTPayable);
                            });
                        }
                        else {
                            reset();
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
function formatAmount(inputValue) {
    var cleanValue = inputValue.replace(/,/g, '');
    var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    return formattedValue;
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
function reset() {
    gstId = 0;
    $('#TotalGSTPaid').val('');
    $('#TotalGSTReceived').val('');
    $('#TotalGSTPayable').val('');
    $('#btnSubmit').text('Submit');
    $('#hd_Filename').val('');
    $('#hd_ID').val(0);
    $('#TotalBalance').val('');
    $('#TotalAmountPaid').val('');
    $('#PenalityAmount').val('');
    $('#PenalityAmountPaid').val('');
    $('#txt_Remark').val('');
}
//function getCurrentMonthDateRange() {
//    $.ajax({
//        type: 'POST',
//        url: 'Report/CashSettlement.aspx/GetCurrentMonthDateRange',
//        data: {},
//        contentType: 'application/json; charset=utf-8',
//        dataType: 'json',
//        async: true,
//        success: function (response) {
//            if (response != null && response.d != null) {
//                var data = response.d;
//                data = $.parseJSON(data);
//                $("#fm_Datepicker").val(data.FirstDate);
//                $("#to_Datepicker").val(data.LastDate);
//                if (data.FirstDate !== "" && data.LastDate != "") {
//                    if (gstId > 0) {
//                        getGSTPayableRecordByID();
//                    }
//                    else {
//                        bindTable();
//                    }
//                }
//            }
//        },
//        error: function (error) {
//            console.log('Error:', error);
//        }
//    });
//}
function getQuarterDateRange(quarter, year) {
    var startDate, endDate;

    switch (quarter) {
        case 1:
            startDate = new Date(year, 0, 1);
            endDate = new Date(year, 2, 31);
            break;
        case 2:
            startDate = new Date(year, 3, 1);
            endDate = new Date(year, 5, 30);
            break;
        case 3:
            startDate = new Date(year, 6, 1);
            endDate = new Date(year, 8, 30);
            break;
        case 4:
            startDate = new Date(year, 9, 1);
            endDate = new Date(year, 11, 31);
            break;
        default:
            return null;
    }

    return { start: startDate, end: endDate };
}
function toggle_Report() {
    reset();
    showHideTables();
}
function showHideTables() {
    let isChecked = $("#chkToggle").is(':checked');
    if (isChecked) {
        $('#quarterSelector').val(0);
        quarterSelector.hide();
        ddlMonth.show();
        let currentMonth = (new Date()).getMonth() + 1;
        var currentYear = (new Date()).getFullYear();
        var firstDate = new Date(currentYear, currentMonth - 1, 1);
        var lastDate = new Date(currentYear, currentMonth, 0);
        var firstDateString = formatDateString(firstDate);
        var lastDateString = formatDateString(lastDate);
        $("#fm_Datepicker").val(firstDateString);
        $("#to_Datepicker").val(lastDateString);
        //tblFuelCommissionDailyReport.hide();
        //tblFuelCommissionMontlyReport.show();
    } else {
        $('#ddlMonth').val(0);
        quarterSelector.show();
        ddlMonth.hide();
        var currentDate = new Date();
        var currentYear = currentDate.getFullYear();
        var dateRange = getQuarterDateRange(1, currentYear);
        if (dateRange) {
            var startDate = formatDateString(dateRange.start.toLocaleDateString());
            var endDate = formatDateString(dateRange.end.toLocaleDateString());
            $("#fm_Datepicker").val(startDate);
            $("#to_Datepicker").val(endDate);
        }
        //tblFuelCommissionMontlyReport.hide();
        //tblFuelCommissionDailyReport.show();
    }
}
function formatDateString(dateString) {
    var date = new Date(dateString);
    var day = String(date.getDate()).padStart(2, '0');
    var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
    var year = date.getFullYear();
    var formattedDate = `${day}-${monthAbbreviation}-${year}`;
    return formattedDate;
}
function getCompanyList() {
    $.ajax({
        type: 'POST',
        url: 'GSTPayable.aspx/GetPayrollCompany',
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
function calucateBalance() {
    let totalAmountPaid = parseFloat($("#TotalAmountPaid").val()) || 0;
    let totalGSTPayable = parseFloat($("#TotalGSTPayable").val()) || 0;
    let balance = totalAmountPaid - totalGSTPayable;
    $("#TotalBalance").val(balance.toFixed(2));
}
function hideInputFields() {
    $('#dvRow1').hide();
    $('#dvRow2').hide();
}
function showInputFields() {
    $('#dvRow1').show();
    $('#dvRow2').show();
}
function saveRecord() {
    let isChecked = $("#chkToggle").is(':checked');
    let IsQuaterly = false;
    let QuarterName = "";
    if (!isChecked) {
        IsQuaterly = true;
        QuarterName = $("#quarterSelector option:selected").text() || "";
    }
    let ID = $('#hd_ID').val() || 0;
    let CompanyName = $("#ddlCompany option:selected").text() || "";
    let MonthName = $("#ddlMonth option:selected").text() || "";
    let MonthNo = $("#ddlMonth").val() || "";
    let TotalGSTPaid = $("#TotalGSTPaid").val();
    let TotalGSTReceived = $("#TotalGSTReceived").val();
    let TotalGSTPayable = $("#TotalGSTPayable").val();
    let TotalAmountPaid = $("#TotalAmountPaid").val();
    let TotalBalance = $("#TotalBalance").val();
    let IsPenality = $("#chkIsPenality").is(':checked');
    let PenalityAmount = $("#PenalityAmount").val();
    let PenalityAmountPaid = $("#PenalityAmountPaid").val();
    let FileName = $('#hd_Filename').val();
    let Remarks = $("#txt_Remark").val();
    var model = {
        ID: ID,
        CompanyName: CompanyName,
        MonthName: MonthName,
        MonthNo: MonthNo,
        TotalGSTPaid: TotalGSTPaid,
        TotalGSTReceived: TotalGSTReceived,
        TotalGSTPayable: TotalGSTPayable,
        TotalAmountPaid: TotalAmountPaid,
        TotalBalance: TotalBalance,
        IsQuaterly: IsQuaterly,
        QuarterName: QuarterName,
        IsPenality: IsPenality,
        PenalityAmount: PenalityAmount,
        PenalityAmountPaid: PenalityAmountPaid,
        GSTFileName: FileName,
        Remarks: Remarks
    };
    $.ajax({
        type: 'POST',
        url: 'GSTPayable.aspx/SaveUpdateGSTPayable',
        data: JSON.stringify({ model: model }),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            debugger;
            if (response != null && response.d != null) {
                var data = response.d;
                data = $.parseJSON(data);
                alert(data);
                //$('#myModal').modal('show');
                //$('#Message').text(data);
            }
        },
        error: function (error) {
            debugger;
            console.log('Error:', error);
        }
    });
}

function getGSTPayableId(company_Name, selectedMonth, selectedQuarter) {
    let isChecked = $("#chkToggle").is(':checked');
    reset();
    let companyName = company_Name;
    let month = selectedMonth;
    let quarter = selectedQuarter;
    var fromDate = $("#fm_Datepicker").val();
    var toDate = $("#to_Datepicker").val();
    var dataToSend = {
        companyName: companyName,
        month: month,
        quarter: quarter
    };
    if (fromDate !== "" && toDate !== "") {
        $.ajax({
            type: 'POST',
            url: 'GSTPayable.aspx/GETGSTPayableID',
            data: JSON.stringify(dataToSend),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            async: true,
            success: function (response) {
                if (response != null && response.d != null) {
                    var data = response.d;
                    data = $.parseJSON(data);
                    if (data > 0) {
                        gstId = data;
                        getGSTPayableRecordByID(gstId);
                        return gstId;
                    }
                }
            },
            error: function (error) {
                console.log('Error:', error);
            }
        });
    }
}
function getGSTPayableRecordByID(gstId) {
    var dataToSend = {
        id: gstId
    };
    $.ajax({
        type: 'POST',
        url: 'GSTPayable.aspx/GetGSTPayableListById',
        data: JSON.stringify(dataToSend),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            if (response != null && response.d != null) {
                var data = response.d;
                data = $.parseJSON(data);
                if (data != null) {
                    $('#btnSubmit').text('Update');
                    let isCheckedPenality = data.IsPenality;
                    $('#hd_ID').val(data.ID);
                    $('#TotalGSTPaid').val(data.TotalGSTPaid.toFixed(2));
                    $('#TotalGSTReceived').val(data.TotalGSTReceived.toFixed(2));
                    $('#TotalGSTPayable').val(data.TotalGSTPayable.toFixed(2));
                    $('#TotalAmountPaid').val(data.TotalAmountPaid);
                    $('#TotalBalance').val(data.TotalBalance.toFixed(2));
                    $('#txt_Remark').val(data.Remarks);
                    $("#chkIsPenality").prop("checked", isCheckedPenality);
                    if (isCheckedPenality) {
                        showInputFields();
                    }
                    else {
                        hideInputFields();
                    }
                    $('#PenalityAmount').val(data.PenalityAmount.toFixed(2));
                    $('#PenalityAmountPaid').val(data.PenalityAmountPaid.toFixed(2));
                    $('#gst_FileName').text(data.GSTFileName);
                }
                else {
                    reset();
                }
            }
        },
        error: function (error) {
            console.log('Error:', error);
        }
    });

}
function bindTable() {
    $("#tbdGSTPayable").empty();
    $.ajax({
        type: 'POST',
        url: 'GSTPayable.aspx/GetGSTPayableForGrid',
        data: {},
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            $("#tbdGSTPayable").empty();
            if (response != null && response.d != null) {
                var data = response.d;
                data = $.parseJSON(data);
                if (data.length > 0) {
                    count = data.length;
                    $.each(data, function (index, item) {
                        var row = '<tr>' +
                            '<td>' + (index + 1) + '</td>' +
                            '<td>' + item.MonthName + '</td>' +
                            '<td>' + item.CompanyName + '</td>' +
                            '<td class="tableAmount">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
                            '<td class="tableAmount">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
                            '<td class="tableAmount">' + parseFloat(item.TotalGSTPayable).toFixed(2) + '</td>' +
                            '<td class="tableAmount">' + parseFloat(item.TotalAmountPaid).toFixed(2) + '</td>' +
                            '<td class="tableAmount">' + parseFloat(item.TotalBalance).toFixed(2) + '</td>' +
                            '<td class="tableAmount">' + item.IsQuaterly + '</td>' +
                            '<td class="tableAmount">' + item.QuarterName + '</td>' +
                            '<td class="tableAmount">' + item.IsPenality + '</td>' +
                            '<td class="tableAmount">' + parseFloat(item.PenalityAmount).toFixed(2) + '</td>' +
                            '<td class="tableAmount">' + parseFloat(item.PenalityAmountPaid).toFixed(2) + '</td>' +
                            '<td class="tableAmount">' + item.Remarks + '</td>' +
                            '</tr>';
                        $("#tbdGSTPayable").append(row);
                    });
                }
                else {
                    var row = '<tr>' +
                        '<td colspan="12" class="text-center"> NO RECORDS FOUND </td>' +
                        '</tr>';
                    $("#tbdGSTPayable").append(row);
                }
            }
        },
        error: function (error) {
            console.log('Error:', error);
        }
    });

}
