$(function () {
    loadCategories();
    refreshCartCount();
});

function loadCategories() {
    $.ajax({
        url: '/Category/GetCategories',
        type: 'GET',
        success: function (res) {
            var html = '';
            $.each(res, function (i, cat) {
                html += '<div class="col-md-4">';
                html += '  <div class="cat-box">';
                html += '    <img class="cat-img mb-2" src="' + (cat.catImage || '/images/placeholder-category.png') + '" alt="' + cat.catName + '" />';
                html += '    <h5>' + cat.catName + '</h5>';
                html += '    <p>' + (cat.catDesc || '') + '</p>';
                html += '    <a class="btn btn-primary" href="/Product/Index/' + cat.catID + '">View Products</a>';
                html += '  </div>';
                html += '</div>';
            });
            $('#categoryContainer').html(html);
        },
        error: function () { $('#categoryContainer').html('<div class="col-12">Error loading categories.</div>'); }
    });
}

function refreshCartCount() {
    $.get('/Cart/GetCartItems', function (res) {
        var count = 0;
        $.each(res, function (i, it) { count += it.quantity; });
        $('#cartCount').text(count);
    });
}
