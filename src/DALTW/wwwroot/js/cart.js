const Cart = {
    init: function() {
        console.log("Cart initialized");
        this.updateCartCount();
        this.registerEvents();
    },

    registerEvents: function() {
        const self = this;
        // Sử dụng event delegation vào body để đảm bảo nút luôn được bắt sự kiện
        $(document).on('click', '.btn-add-cart', function(e) {
            e.preventDefault();
            const productId = $(this).data('id');
            console.log("Adding product to cart:", productId);
            if (productId) {
                self.addToCart(productId, 1);
            } else {
                console.error("No product ID found on button");
            }
        });
    },

    addToCart: function(productId, quantity) {
        const self = this;
        $.ajax({
            url: '/Cart/AddToCart',
            type: 'POST',
            data: { productId: productId, quantity: quantity },
            success: function(response) {
                if (response.success) {
                    // Cập nhật badge trên header
                    $('#cartCount').text(response.totalItems);
                    
                    // Hiệu ứng rung icon giỏ hàng
                    $('.bx-cart').parent().addClass('animate__animated animate__rubberBand');
                    setTimeout(() => {
                        $('.bx-cart').parent().removeClass('animate__animated animate__rubberBand');
                    }, 1000);

                    // Thông báo
                    alert(response.message);
                } else {
                    alert(response.message);
                }
            },
            error: function(xhr, status, error) {
                console.error("Cart error:", error);
                alert('Có lỗi xảy ra khi thêm vào giỏ hàng');
            }
        });
    },

    updateCartCount: function() {
        $.get('/Cart/GetCartCount', function(response) {
            $('#cartCount').text(response.count);
        });
    }
};

$(document).ready(function() {
    Cart.init();
});
