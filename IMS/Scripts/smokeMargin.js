var arrItem=[]
$(document).ready(function () {
    getItemList();
    $('#ddlCategory').change(function () {
        getItemList();
    });
});
function getRecord() {
}

function getItemList() {
    $('#tbd_SmokeMargin').empty();
    let dataToSend = {
        categoryId: $('#ddlCategory option:selected').val() || 0
    };
    $.ajax({
        type: 'POST',
        url: 'SmokeMargin.aspx/BindItems',
        data: JSON.stringify(dataToSend),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            if (response != null && response.d != null) {
                var data = response.d;
                data = $.parseJSON(data);
                let count = 0;
                if (data.length > 0) {
                    $.each(data, function (index, item) {
                        count =  (index + 1);
                        var row = '<tr>' +
                            '<td style="text-align:center">' + (index + 1) + '</td>' +
                            '<td style="text-align:center">' + item.ItemCategoryName + '</td>' +
                            '<td style="text-align:center">' + item.Item + '</td>' +
                            '<td style="text-align:center">' + item.PackSize + '</td>' +
                            '<td style="text-align:center">' + item.PurchasePricePerPack + '</td>' +
                            '<td><input type="text" style="width:50px" id="txtMarkUp_' + count + '"/></td>' +

                            '<td><input type="text" style="width:50px" id="txtSpPkOne_' + count +'"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtMarginPkOne_' + count +'"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtMarginPkDealOne_' + count +'"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtSpPkDealOne_' + count + '"/></td>' +

                            '<td><input type="text" style="width:50px" id="txtSpPkTwo_' + count+'"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtMarginPkTwo_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtMarginPkDealTwo_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtSpPkDealTwo_' + count + '"/></td>' +

                            '<td><input type="text" style="width:50px" id="txtRegularCarton_' + count+'"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtMarginRegularCarton_' + count+'"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtDiscountedCarton_' + count+'"/></td>' +
                            '<td><input type="text" style="width:50px" id="txtMarginDiscountedCarton_' + count+'"/></td>' +

                            '</tr>';
                        $('#tbd_SmokeMargin').append(row);
                    });
                }
                else {
                    var row = '<tr>' +
                        '<td colspan="30" class="text-center"> NO RECORDS FOUND </td>' +
                        '</tr>';
                    $('#tbd_SmokeMargin').append(row);
                }

            }
        },
        error: function (error) {
            console.log('Error:', error);
        }
    });
}
function saveRecord() {

}