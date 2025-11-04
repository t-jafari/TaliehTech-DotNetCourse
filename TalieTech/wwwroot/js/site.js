$(function () {
    // Load cart count & items on page load
    loadCart();

    function loadCart() {
        $.getJSON('/Cart/GetCartInfo', function (resp) {
            // resp example: { count: 2, itemsHtml: "<div>...</div>" }
            $('#cartCount').text(resp.count);
            $('#cartItems').html(resp.itemsHtml || '<em>Your cart is empty</em>');
        });
    }

    // After an item is added to cart, call loadCart() to refresh badge & dropdown.
});
