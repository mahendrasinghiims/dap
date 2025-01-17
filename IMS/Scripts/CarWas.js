var baseUrl = window.location.origin;
var cashWashId_pk = 0;

$(document).ready(function () {
    if (sessionDate !== "") {
        $("#txtDate").val(sessionDate);
    }
    else {

        var dateInput = $("#txtDate");
        function formatDateToYYYYMMMDD(date) {
            var year = date.getFullYear();
            var monthNames = [
                "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
            ];
            var month = monthNames[date.getMonth()];
            var day = String(date.getDate()).padStart(2, '0'); // Pad day with '0' if needed

            return year + "-" + month + "-" + day;
        }

        var today = new Date();
        var formattedDate = formatDateToYYYYMMMDD(today);

        // Set the value of the textbox to the formatted date
        dateInput.val(formattedDate);
    }
    getRecord();
});

function resetFields() {
    $("#btnSubmit").val("Submit");
    $("#txt_ItemSalePOS").val("0");
    $("#txt_GSTCollected").val("0");
    $("#txt_TotalSalePOS").val("0");

    $("#txt_TotalPOS").val("0");
    $("#txt_TapWashPayout").val("0");
    $("#txt_CanadianCash").val("0");
    $("#txt_DiffFromCarWashShiftWise").val("0");

    $("#txt_AutomotiveProduct").val("0");
    $("#txt_GSTAutomotive").val("0");
    $("#txt_TapNWash").val("0");
    $("#txt_OneMinCarWash").val("0");
    $("#txt_OneMinGSTOnCarWash").val("0");
    $("#txt_TotalAutomotiveSection").val("0");
    $("#txt_Diff_AutoFromPOS").val("0");

    $("#txt_DummyCoinSold").val("0");
    $("#txt_CarWashMoneyCoins").val("0");
    $("#txt_DummyCoins").val("0");
    $("#txt_TotalCoins").val("0");
    $("#txt_PhyDiff").val("0");
    cashWashId_pk = 0;

    $("#txt_AccupumpTapNWash").val("0");
    $("#txt_AccupumpCashIncome").val("0");
    $("#txt_AccuDifference").val("0");

    $("#txt_CarwashRent").val("0");
    $("#txt_CarWashRentCalculation").val("0");
    $("#txt_TotalCarWashSale").val("0");
    $("#txt_RentDiff").val("0");
}
function totalSalesPOS() {
    var itemSalePOS = parseFloat($("#txt_ItemSalePOS").val()) || 0;
    var getCollected = parseFloat($("#txt_GSTCollected").val()) || 0;
    var totalSalesPOS = (parseFloat(itemSalePOS) || 0) + (parseFloat(getCollected) || 0);
    $("#txt_TotalSalePOS").val(totalSalesPOS.toFixed(2));
    $("#txt_DiffFromCarWashShiftWise").val(totalSalesPOS.toFixed(2));
    totalCarWashSale();
}
function calculatePOSDiff() {
    var totalPOS = parseFloat($("#txt_TotalPOS").val()) || 0;
    var tapWashPayout = parseFloat($("#txt_TapWashPayout").val()) || 0;
    var canadianCash = parseFloat($("#txt_CanadianCash").val()) || 0;
    var sumOfThree = (parseFloat(totalPOS) || 0) + (parseFloat(tapWashPayout) || 0) + (parseFloat(canadianCash) || 0);
    var totalSalesPOS = parseFloat($("#txt_TotalSalePOS").val()) || 0;
    var diffFromTotalSalesPOS = totalSalesPOS.toFixed(2) - sumOfThree.toFixed(2);
    $("#txt_DiffFromCarWashShiftWise").val(diffFromTotalSalesPOS.toFixed(2));
}
function calculateAutoMotiveSection() {
    var autoMotiveProducts = parseFloat($("#txt_AutomotiveProduct").val()) || 0;
    var gSTAutomotive = parseFloat($("#txt_GSTAutomotive").val()) || 0;
    var tapNWash = parseFloat($("#txt_TapNWash").val()) || 0;
    var oneMinCarWash = parseFloat($("#txt_OneMinCarWash").val()) || 0;
    var oneMinGSTOnCarWash = parseFloat($("#txt_OneMinGSTOnCarWash").val()) || 0;
    var sumOfAutoMotive = (parseFloat(autoMotiveProducts) || 0) + (parseFloat(gSTAutomotive) || 0) + (parseFloat(tapNWash) || 0)
        + (parseFloat(oneMinCarWash) || 0) + (parseFloat(oneMinGSTOnCarWash) || 0);
    $("#txt_TotalAutomotiveSection").val(sumOfAutoMotive.toFixed(2));
    var diffFromPOS = parseFloat($("#txt_DiffFromCarWashShiftWise").val()) || 0;
    var diffFromTotalSalesPOS = sumOfAutoMotive.toFixed(2) - diffFromPOS.toFixed(2);
    $("#txt_Diff_AutoFromPOS").val(diffFromTotalSalesPOS.toFixed(2));

    var carWashRentCalculation = (((parseFloat(tapNWash) || 0) + (parseFloat(oneMinCarWash) || 0)) * 75) / 100;
    $("#txt_CarWashRentCalculation").val(carWashRentCalculation.toFixed(2));
    totalCarWashSale();
}
function calculatePhysicalSection() {
    var dummyCoinSold = parseFloat($("#txt_DummyCoinSold").val()) || 0;
    var carWashMoneyCoins = parseFloat($("#txt_CarWashMoneyCoins").val()) || 0;
    var dummyCoins = parseFloat($("#txt_DummyCoins").val()) || 0;
    var totalCoins = (parseFloat(carWashMoneyCoins) || 0) + (parseFloat(dummyCoins) || 0);
    $("#txt_TotalCoins").val(totalCoins.toFixed(2));
    var sumOfDummyAndMoneyCoins = (parseFloat(dummyCoinSold) || 0) + (parseFloat(carWashMoneyCoins) || 0);

    var oneMinCarWash = parseFloat($("#txt_OneMinCarWash").val()) || 0;
    var oneMinGSTOnCarWash = parseFloat($("#txt_OneMinGSTOnCarWash").val()) || 0;
    var sumOf1MinCarWashAnd1MinCarWashGST = (parseFloat(oneMinCarWash) || 0) + (parseFloat(oneMinGSTOnCarWash) || 0);

    var diff = (parseFloat(sumOfDummyAndMoneyCoins) || 0) - (parseFloat(sumOf1MinCarWashAnd1MinCarWashGST) || 0);
    $("#txt_PhyDiff").val(diff.toFixed(2));
}
function calculateAccupump() {
    var accupumpCashIncome = parseFloat($("#txt_AccupumpCashIncome").val()) || 0;
    var t_Coins = parseFloat($("#txt_TotalCoins").val()) || 0;
    var diffAcc = (parseFloat(accupumpCashIncome) || 0) - (parseFloat(t_Coins) || 0);
    $("#txt_AccuDifference").val(diffAcc.toFixed(2));
    totalCarWashSale();
}
function calculateCarWashRent() {
    var carwashRent = parseFloat($("#txt_CarwashRent").val()) || 0;
    var carWashRentCalculation = parseFloat($("#txt_CarWashRentCalculation").val()) || 0;
    var rentDiff = (parseFloat(carWashRentCalculation) || 0) - (parseFloat(carwashRent) || 0);
    $("#txt_RentDiff").val(rentDiff.toFixed(2));
}
function totalCarWashSale() {
    var itemSalePOS = parseFloat($("#txt_ItemSalePOS").val()) || 0;
    var autoMotiveProducts = parseFloat($("#txt_AutomotiveProduct").val()) || 0;
    var accupumpTapNWash = parseFloat($("#txt_AccupumpTapNWash").val()) || 0;
    var totalCarWashSale = (itemSalePOS - autoMotiveProducts) +
        (accupumpTapNWash - (accupumpTapNWash * 5 / 100));
    $("#txt_TotalCarWashSale").val(totalCarWashSale.toFixed(2));
}
function getRecord() {
    var dt = getParameterByName("dt")||"";
    var sid = getParameterByName("sid")||"";
    var dataToSend = {}
    if (dt == "" && sid == "") {
        dataToSend = {
            sitecode: sessionSiteCode,
            date: $("#txtDate").val()
        }
    }
    else {
        $('#btnSubmit').hide();
        dataToSend = {
            sitecode: sid,
            date: dt
        }
    }
    $.ajax({
        type: 'POST',
        url: 'Carwash.aspx/GetCarWashRecord',
        data: JSON.stringify(dataToSend),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            if (response != "null" && response.d != "null") {
                var data = response.d;
                data = $.parseJSON(data);
                $("#txt_ItemSalePOS").val(data.ItemSalePos.toFixed(2));
                $("#txt_GSTCollected").val(data.GSTCollected.toFixed(2));
                $("#txt_TotalSalePOS").val(data.TotalSalePos.toFixed(2));

                $("#txt_TotalPOS").val(data.TotalPos.toFixed(2));
                $("#txt_TapWashPayout").val(data.TapWashPayment.toFixed(2));
                $("#txt_CanadianCash").val(data.CanadianCash.toFixed(2));
                $("#txt_DiffFromCarWashShiftWise").val(data.Diff.toFixed(2));

                $("#txt_AutomotiveProduct").val(data.AutomativeProdOther.toFixed(2));
                $("#txt_GSTAutomotive").val(data.GSTOnAutomative.toFixed(2));
                $("#txt_TapNWash").val(data.TapWash.toFixed(2));
                $("#txt_OneMinCarWash").val(data.OneMinCarWash.toFixed(2));
                $("#txt_OneMinGSTOnCarWash").val(data.GSTOnOneMinCarWash.toFixed(2));
                $("#txt_TotalAutomotiveSection").val(data.Total.toFixed(2));
                $("#txt_Diff_AutoFromPOS").val(data.SaleDiff.toFixed(2));

                $("#txt_DummyCoinSold").val(data.DummyCoinSold.toFixed(2));
                $("#txt_CarWashMoneyCoins").val(data.CarWashMoneyCoins.toFixed(2));
                $("#txt_DummyCoins").val(data.DummyCoins.toFixed(2));
                $("#txt_TotalCoins").val(data.TotalCoins.toFixed(2));
                $("#txt_PhyDiff").val(data.CashDiff.toFixed(2));
                cashWashId_pk = data.Id;

                $("#txt_AccupumpTapNWash").val(data.AccupumpTapWash.toFixed(2));
                $("#txt_AccupumpCashIncome").val(data.AccupumpCashIncomeIncludeDummy.toFixed(2));
                $("#txt_AccuDifference").val(data.DiffCashAccuVSActual.toFixed(2));

                $("#txt_CarwashRent").val(data.CarwasRentPDI.toFixed(2));
                $("#txt_CarWashRentCalculation").val(data.CarwashRentCalculation.toFixed(2));
                $("#txt_TotalCarWashSale").val(data.TotalCarWashSale.toFixed(2));
                $("#txt_RentDiff").val(data.CarwashDiffLast.toFixed(2));
                $("#txtRemark").val(data.Remark);
                $("#btnSubmit").val("Update");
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
function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}
