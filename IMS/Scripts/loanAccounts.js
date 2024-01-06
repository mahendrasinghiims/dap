var arrClientAndPaymentDetails = []
$(document).ready(function () {
    alert(sessionSiteCode);
    getModeOfPayment();
    $('#btnAddClients').click(function () {
        showClientAndPaymentDetails();
    })
    $('#btnAddClientsPaymentDetails').click(function () {
        addClientAndPaymentDetails();
    })
    $('#btnSubmit').click(function () {
        saveRecord();
    });
    $("#txtTransactionDate").change(function () {

    });
});
function showClientAndPaymentDetails() {
    $('#dvClientPaymentDetails').css('display', 'block');
}
function addClientAndPaymentDetails() {
    var model = {
        FirstName: "",
        LastName: "",
        Education: "",
        IELTS: "",
        VisaType: "",
        VisaScheme: "",
        Charges: "",
        FinalCharges: "",
        Discount: "",
        DocFileName: "",
        PaymentDate: "",
        PaymentAmount: "",
        PaidTo: "",
        ModeOfPayment: "",
        PaymentRemark: ""
    }
    model.ClientFirstName = $('#txtFirstName').val();
    model.ClientLastName = $('#txtLastName').val();
    model.Education = $('#txtEducation').val();
    model.IELTS = $('#txtIELTS').val();
    model.VisaType = $('#txtVisaType').val();
    model.VisaScheme = $('#txtVisaScheme').val();
    model.Charges = parseFloat($('#txtCharges').val() || 0);
    model.FinalCharges = parseFloat($('#txtFinalCharges').val() || 0);
    model.Discount = parseFloat($('#txtDiscount').val() || 0);
    model.DocFileName = $('#txtFirstName').val();
    model.PaymentDate = $('#txtDate').val();
    model.PaymentAmount = parseFloat($('#txtAmount').val() || 0);
    model.PaidTo = $('#txtPaidTo').val();
    model.ModeOfPayment = parseInt($('#ddlModeOfPayment').val() || 0);
    model.PaymentRemark = $('#txtPaymentRemark').val();
    arrClientAndPaymentDetails.push(model);
    var row = "";
    row = '<tr>' +
        '<td style="text-align:center">' + model.ClientFirstName + ' ' + model.ClientLastName + '</td>' +
        '<td style="text-align:center">' + model.Education + '</td>' +
        '<td style="text-align:center">' + model.IELTS + '</td>' +
        '<td style="text-align:center">' + model.VisaType + '</td>' +
        '<td style="text-align:center">' + model.VisaScheme + '</td>' +
        '<td style="text-align:center">' + model.Charges + '</td>' +
        '<td style="text-align:center">' + model.FinalCharges + '</td>' +
        '<td style="text-align:center">' + model.Discount + '</td>' +
        '<td style="text-align:center">' + model.DocFileName + '</td>' +
        '<td style="text-align:center">' + model.PaymentDate + '</td>' +
        '<td style="text-align:center">' + model.PaymentAmount + '</td>' +
        '<td style="text-align:center">' + model.PaidTo + '</td>' +
        '<td style="text-align:center">' + model.ModeOfPayment + '</td>' +
        '<td style="text-align:center">' + model.PaymentRemark + '</td>' +
        '</tr>';
    $('#tbdDetails').append(row);
    resetModel();
}
function resetModel() {
    model = {
        FirstName: "",
        LastName: "",
        Education: "",
        IELTS: "",
        VisaType: "",
        VisaScheme: "",
        Charges: "",
        FinalCharges: "",
        Discount: "",
        DocFileName: "",
        PaymentDate: "",
        PaymentAmount: "",
        PaidTo: "",
        ModeOfPayment: "",
        PaymentRemark: ""
    }
    $('#txtFirstName').val("");
    $('#txtLastName').val("");
    $('#txtEducation').val("");
    $('#txtIELTS').val("");
    $('#txtVisaType').val("");
    $('#txtVisaScheme').val("");
    $('#txtCharges').val("");
    $('#txtFinalCharges').val("");
    $('#txtDiscount').val("");
    $('#txtFirstName').val("");
    $('#txtDate').val("");
    $('#txtAmount').val("");
    $('#txtPaidTo').val("");
    $('#ddlModeOfPayment').val(0);
    $('#txtPaymentRemark').val("");
}
function getModeOfPayment() {
    var dataToSend = {}
    $.ajax({
        type: 'POST',
        url: 'LoanAccounts.aspx/GetModeOfPayment',
        data: JSON.stringify(dataToSend),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            if (response != "null" && response.d != "null") {
                var data = response.d;
                data = $.parseJSON(data);
                if (data.length > 0) {
                    const ddlModeOfPayment = $('#ddlModeOfPayment');
                    $('#ddlModeOfPayment').empty();
                    ddlModeOfPayment.append($('<option>', {
                        value: '0',
                        text: 'Select an option'
                    }));
                    $.each(data, function (index, item) {
                        ddlModeOfPayment.append($('<option>', {
                            value: item.ID,
                            text: item.MOP
                        }));
                    });
                }
                else {
                    var row = '<tr>' +
                        '<td colspan="30" class="text-center"> NO RECORDS FOUND </td>' +
                        '</tr>';
                    $('#tbd_SmokeMargin').append(row);
                }

            }
            else {
                resetFields();
            }
        },
        error: function (error) {
            console.log('Error:', error);
        }
    });
}
function saveRecord() {
    var modelData = {
        ConsultantName: $('#txtConsultantName').val(),
        LoanAmount: parseFloat($('#txtLoanAmount').val() || 0),
        Discount: parseFloat($('#txtDiscount').val() || 0),
        FinalTotal: parseFloat($('#txtFinalTotal').val() || 0),
        LoanAccountRemark: $('#txtLoanAccountRemark').val(),
        FinalTotal: parseFloat($('#txtFinalTotal').val() || 0),
        CreatedBy: empId,
        AccountId: "abc1"
    }
    $.ajax({
        type: 'POST',
        url: 'LoanAccounts.aspx/InsertLoanAccounts',
        data: JSON.stringify({ model: modelData, lstLoanAccountDetailModel: arrClientAndPaymentDetails }),

        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            var data = response.d;
            data = $.parseJSON(data);
            alert("record saved successfully!");
        },
        error: function (error) {
            console.log('Error:', error);
        }
    });
}