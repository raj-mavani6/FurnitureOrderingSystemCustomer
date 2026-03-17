// Site-wide JavaScript functionality

// Smooth scrolling for anchor links
document.addEventListener('DOMContentLoaded', function () {
    // Smooth scroll for anchor links
    const anchorLinks = document.querySelectorAll('a[href^="#"]');
    anchorLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });

    // Auto-hide alerts after 5 seconds
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        setTimeout(() => {
            if (alert.classList.contains('show')) {
                const bsAlert = new bootstrap.Alert(alert);
                bsAlert.close();
            }
        }, 5000);
    });

    // Add loading state to forms
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function () {
            const submitBtn = form.querySelector('button[type="submit"]');
            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Processing...';
            }
        });
    });

    // Quantity input validation
    const quantityInputs = document.querySelectorAll('input[type="number"]');
    quantityInputs.forEach(input => {
        input.addEventListener('change', function () {
            const min = parseInt(this.min) || 1;
            const max = parseInt(this.max) || 999;
            let value = parseInt(this.value);

            if (isNaN(value) || value < min) {
                this.value = min;
            } else if (value > max) {
                this.value = max;
            }
        });
    });

    // Image lazy loading
    const images = document.querySelectorAll('img[data-src]');
    const imageObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                img.src = img.dataset.src;
                img.classList.remove('lazy');
                imageObserver.unobserve(img);
            }
        });
    });

    images.forEach(img => imageObserver.observe(img));
});

// Cart functionality
const Cart = {
    // Add item to cart
    addItem: function (furnitureId, quantity = 1) {
        fetch('/Cart/AddToCart', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
            },
            body: `furnitureId=${furnitureId}&quantity=${quantity}`
        })
            .then(response => {
                if (response.ok) {
                    this.updateCartCount();
                    this.showNotification('Item added to cart!', 'success');
                } else {
                    this.showNotification('Failed to add item to cart', 'error');
                }
            })
            .catch(error => {
                console.error('Error:', error);
                this.showNotification('An error occurred', 'error');
            });
    },

    // Update cart count in navbar
    updateCartCount: function () {
        fetch('/Cart/GetCartCount')
            .then(response => response.json())
            .then(count => {
                const cartCountElement = document.getElementById('cartCount');
                if (cartCountElement) {
                    cartCountElement.textContent = count;
                    if (count > 0) {
                        cartCountElement.style.display = 'inline-block';
                    } else {
                        cartCountElement.style.display = 'none';
                    }
                }
            })
            .catch(error => console.error('Error updating cart count:', error));
    },

    // Show notification
    showNotification: function (message, type = 'info') {
        const alertClass = type === 'success' ? 'alert-success' :
            type === 'error' ? 'alert-danger' : 'alert-info';

        const alertHtml = `
            <div class="alert ${alertClass} alert-dismissible fade show position-fixed" 
                 style="top: 20px; right: 20px; z-index: 9999; min-width: 300px;" role="alert">
                <i class="fas ${type === 'success' ? 'fa-check-circle' :
                type === 'error' ? 'fa-exclamation-circle' : 'fa-info-circle'} me-2"></i>
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </div>
        `;

        document.body.insertAdjacentHTML('beforeend', alertHtml);

        // Auto-remove after 3 seconds
        setTimeout(() => {
            const alert = document.querySelector('.alert.position-fixed');
            if (alert) {
                const bsAlert = new bootstrap.Alert(alert);
                bsAlert.close();
            }
        }, 3000);
    }
};

// Search functionality
const Search = {
    // Initialize search
    init: function () {
        const searchForm = document.querySelector('form[action*="Products"]');
        if (searchForm) {
            const searchInput = searchForm.querySelector('input[name="search"]');
            if (searchInput) {
                // Add search suggestions (if needed)
                this.addSearchSuggestions(searchInput);
            }
        }
    },

    // Add search suggestions
    addSearchSuggestions: function (input) {
        let timeout;
        input.addEventListener('input', function () {
            clearTimeout(timeout);
            timeout = setTimeout(() => {
                const query = this.value.trim();
                if (query.length >= 2) {
                    // Implement search suggestions here if needed
                    console.log('Searching for:', query);
                }
            }, 300);
        });
    }
};

// Product functionality
const Product = {
    // Initialize product page
    init: function () {
        // Image gallery
        this.initImageGallery();

        // Quantity controls
        this.initQuantityControls();
    },

    // Initialize image gallery
    initImageGallery: function () {
        const thumbnails = document.querySelectorAll('.product-thumbnail');
        const mainImage = document.querySelector('.product-main-image');

        thumbnails.forEach(thumb => {
            thumb.addEventListener('click', function () {
                if (mainImage) {
                    mainImage.src = this.src;
                    thumbnails.forEach(t => t.classList.remove('active'));
                    this.classList.add('active');
                }
            });
        });
    },

    // Initialize quantity controls
    initQuantityControls: function () {
        const quantityInput = document.querySelector('input[name="quantity"]');
        const decreaseBtn = document.querySelector('.quantity-decrease');
        const increaseBtn = document.querySelector('.quantity-increase');

        if (decreaseBtn && quantityInput) {
            decreaseBtn.addEventListener('click', function () {
                const currentValue = parseInt(quantityInput.value);
                const minValue = parseInt(quantityInput.min) || 1;
                if (currentValue > minValue) {
                    quantityInput.value = currentValue - 1;
                }
            });
        }

        if (increaseBtn && quantityInput) {
            increaseBtn.addEventListener('click', function () {
                const currentValue = parseInt(quantityInput.value);
                const maxValue = parseInt(quantityInput.max) || 999;
                if (currentValue < maxValue) {
                    quantityInput.value = currentValue + 1;
                }
            });
        }
    }
};

// Initialize modules when DOM is loaded
document.addEventListener('DOMContentLoaded', function () {
    Search.init();
    Product.init();
    Cart.updateCartCount();
});

// Utility functions
const Utils = {
    // Format currency
    formatCurrency: function (amount) {
        return new Intl.NumberFormat('en-IN', {
            style: 'currency',
            currency: 'INR',
            minimumFractionDigits: 0,
            maximumFractionDigits: 0
        }).format(amount);
    },

    // Debounce function
    debounce: function (func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    },

    // Show loading state
    showLoading: function (element) {
        element.classList.add('loading');
        element.style.pointerEvents = 'none';
    },

    // Hide loading state
    hideLoading: function (element) {
        element.classList.remove('loading');
        element.style.pointerEvents = 'auto';
    }
};

// Password Toggle functionality
const PasswordToggle = {
    init: function () {
        // Handle password visibility toggle buttons
        document.querySelectorAll('.toggle-password').forEach(button => {
            button.addEventListener('click', function () {
                const targetName = this.getAttribute('data-target');
                const passwordInput = document.querySelector(`input[name="${targetName}"]`);
                const icon = this.querySelector('i');

                if (passwordInput) {
                    if (passwordInput.type === 'password') {
                        passwordInput.type = 'text';
                        icon.classList.remove('fa-eye');
                        icon.classList.add('fa-eye-slash');
                    } else {
                        passwordInput.type = 'password';
                        icon.classList.remove('fa-eye-slash');
                        icon.classList.add('fa-eye');
                    }
                }
            });
        });
    }
};

// Initialize PasswordToggle when DOM is loaded
document.addEventListener('DOMContentLoaded', function () {
    PasswordToggle.init();
});

// Coupon functionality
function copyCouponCode(code, button) {
    navigator.clipboard.writeText(code).then(function () {
        // Store original button content
        const originalHtml = button.innerHTML;

        // Update button to show copied state
        button.innerHTML = '<i class="fas fa-check me-1"></i>Copied!';
        button.classList.add('copied');

        // Show notification
        Cart.showNotification('Coupon code copied to clipboard!', 'success');

        // Reset button after 2 seconds
        setTimeout(() => {
            button.innerHTML = originalHtml;
            button.classList.remove('copied');
        }, 2000);
    }).catch(function (err) {
        console.error('Failed to copy:', err);
        Cart.showNotification('Failed to copy coupon code', 'error');
    });
}

// Coupon validation for checkout
const Coupon = {
    validate: function (code, orderAmount) {
        return fetch('/Coupon/ValidateCoupon', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
            },
            body: `code=${encodeURIComponent(code)}&orderAmount=${orderAmount}`
        })
            .then(response => response.json())
            .then(data => {
                return data;
            })
            .catch(error => {
                console.error('Error:', error);
                return { success: false, message: 'An error occurred' };
            });
    }
};

// Apply coupon on checkout page
let originalTotal = 0;
let appliedCouponDiscount = 0;

function applyCoupon() {
    const couponInput = document.getElementById('couponCode');
    const couponMessage = document.getElementById('couponMessage');
    const couponDiscount = document.getElementById('couponDiscount');
    const discountAmount = document.getElementById('discountAmount');
    const finalTotal = document.getElementById('final-total');
    const appliedCouponCode = document.getElementById('appliedCouponCode');
    const appliedDiscountInput = document.getElementById('appliedDiscount');
    const applyBtn = document.getElementById('applyCouponBtn');

    const code = couponInput.value.trim();

    if (!code) {
        showCouponMessage('Please enter a coupon code', 'error');
        return;
    }

    // Get original total from the subtotal element
    const subtotalText = document.getElementById('subtotal-amount').textContent;
    originalTotal = parseFloat(subtotalText.replace(/[₹,]/g, ''));

    // Disable button and show loading
    applyBtn.disabled = true;
    applyBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i>';

    Coupon.validate(code, originalTotal).then(data => {
        applyBtn.disabled = false;
        applyBtn.innerHTML = 'Apply';

        if (data.success) {
            appliedCouponDiscount = data.discount;

            // Update UI
            couponDiscount.style.display = 'flex';
            discountAmount.textContent = '-₹' + data.discount.toLocaleString('en-IN');

            // Update final total
            const newTotal = originalTotal - appliedCouponDiscount;
            finalTotal.textContent = '₹' + newTotal.toLocaleString('en-IN');

            // Store in hidden fields
            appliedCouponCode.value = code;
            appliedDiscountInput.value = appliedCouponDiscount;

            // Show success message
            showCouponMessage(data.message, 'success');

            // Disable input and change button to Remove
            couponInput.disabled = true;
            applyBtn.textContent = 'Remove';
            applyBtn.classList.remove('btn-outline-primary');
            applyBtn.classList.add('btn-outline-danger');
            applyBtn.onclick = removeCoupon;
        } else {
            showCouponMessage(data.message, 'error');
        }
    });
}

function removeCoupon() {
    const couponInput = document.getElementById('couponCode');
    const couponMessage = document.getElementById('couponMessage');
    const couponDiscount = document.getElementById('couponDiscount');
    const finalTotal = document.getElementById('final-total');
    const appliedCouponCode = document.getElementById('appliedCouponCode');
    const appliedDiscountInput = document.getElementById('appliedDiscount');
    const applyBtn = document.getElementById('applyCouponBtn');

    // Reset values
    appliedCouponDiscount = 0;
    couponInput.value = '';
    couponInput.disabled = false;
    appliedCouponCode.value = '';
    appliedDiscountInput.value = '0';

    // Hide discount row
    couponDiscount.style.display = 'none';
    couponMessage.style.display = 'none';

    // Restore original total
    finalTotal.textContent = '₹' + originalTotal.toLocaleString('en-IN');

    // Reset button
    applyBtn.textContent = 'Apply';
    applyBtn.classList.remove('btn-outline-danger');
    applyBtn.classList.add('btn-outline-primary');
    applyBtn.onclick = applyCoupon;
}

function showCouponMessage(message, type) {
    const couponMessage = document.getElementById('couponMessage');
    couponMessage.style.display = 'block';
    couponMessage.className = 'mt-2 small ' + (type === 'success' ? 'text-success' : 'text-danger');
    couponMessage.innerHTML = '<i class="fas ' + (type === 'success' ? 'fa-check-circle' : 'fa-exclamation-circle') + ' me-1"></i>' + message;
}

// Star Rating Functionality
document.addEventListener('DOMContentLoaded', function () {
    initStarRating();
});

function initStarRating() {
    const starContainer = document.getElementById('starRating');
    if (!starContainer) return;

    const stars = starContainer.querySelectorAll('.star');
    const ratingInput = document.getElementById('ratingInput');
    const ratingText = document.getElementById('ratingText');

    const ratingLabels = {
        1: 'Poor',
        2: 'Fair',
        3: 'Good',
        4: 'Very Good',
        5: 'Excellent'
    };

    stars.forEach(star => {
        // Hover effect
        star.addEventListener('mouseenter', function () {
            const rating = parseInt(this.dataset.rating);
            highlightStars(stars, rating);
            ratingText.textContent = ratingLabels[rating];
        });

        // Click to set rating
        star.addEventListener('click', function () {
            const rating = parseInt(this.dataset.rating);
            ratingInput.value = rating;
            setActiveStars(stars, rating);
            ratingText.textContent = ratingLabels[rating] + ' ★';
            ratingText.classList.add('text-gold', 'fw-bold');
        });
    });

    // Mouse leave - reset to selected rating
    starContainer.addEventListener('mouseleave', function () {
        const currentRating = parseInt(ratingInput.value) || 0;
        if (currentRating > 0) {
            setActiveStars(stars, currentRating);
            ratingText.textContent = ratingLabels[currentRating] + ' ★';
        } else {
            highlightStars(stars, 0);
            ratingText.textContent = 'Click to rate';
            ratingText.classList.remove('text-gold', 'fw-bold');
        }
    });
}

function highlightStars(stars, rating) {
    stars.forEach(star => {
        const starRating = parseInt(star.dataset.rating);
        if (starRating <= rating) {
            star.classList.remove('far');
            star.classList.add('fas');
        } else {
            star.classList.remove('fas');
            star.classList.add('far');
        }
    });
}

function setActiveStars(stars, rating) {
    stars.forEach(star => {
        const starRating = parseInt(star.dataset.rating);
        star.classList.remove('active');
        if (starRating <= rating) {
            star.classList.remove('far');
            star.classList.add('fas', 'active');
        } else {
            star.classList.remove('fas');
            star.classList.add('far');
        }
    });
}
