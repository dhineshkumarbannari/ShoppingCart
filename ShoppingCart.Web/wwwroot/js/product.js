$(function () {
    var catId = $('#hdnCatId').val();
    loadProducts(catId);
    refreshCartCount();
});

function loadProducts(catId) {
    $.get('/Product/GetProducts', { categoryId: catId }, function (res) {
        var html = '';
        $.each(res, function (i, p) {
            html += '<div class="col-md-3">';
            html += '  <div class="prod-box">';
            html += '    <img class="prod-img mb-2" src="' + (p.prodImg || '/images/placeholder-product.png') + '" alt="' + p.prodName + '" />';
            html += '    <h5>' + p.prodName + '</h5>';
            html += '    <p>' + (p.prodDesc || '') + '</p>';
            html += '    <strong>₹' + parseFloat(p.price).toFixed(2) + '</strong><br/><br/>';
            html += '    <button class="btn btn-success" onclick="addToCart(' + p.prodID + ')">Add to Cart</button>';
            html += '  </div>';
            html += '</div>';
        });
        $('#productContainer').html(html);
    });
}

function addToCart(prodId) {
    $.post('/Cart/AddToCart', { prodId: prodId, quantity: 1 }, function (res) {
        if (res.success) {
            showMessage('Added to cart', 'success');
            refreshCartCount();
        } else {
            showMessage('Error: ' + res.message);
        }
    });
}

function refreshCartCount() {
    $.get('/Cart/GetCartItems', function (res) {
        var count = 0;
        $.each(res, function (i, it) { count += it.quantity; });
        $('#cartCount').text(count);
    });
}
