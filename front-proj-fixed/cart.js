document.addEventListener('DOMContentLoaded', () => {
    
    const quantitySelectors = document.querySelectorAll('.quantity-selector');

    quantitySelectors.forEach(selector => {
        const plusBtn = selector.querySelector('.plus');
        const minusBtn = selector.querySelector('.minus');
        const input = selector.querySelector('input');

        plusBtn.addEventListener('click', () => {
            let currentVal = parseInt(input.value);
            if (currentVal < 10) {
                input.value = currentVal + 1;
                updateTotals(); 
            }
        });

        minusBtn.addEventListener('click', () => {
            let currentVal = parseInt(input.value);
            if (currentVal > 1) {
                input.value = currentVal - 1;
                updateTotals(); 
            }
        });
    });

    const removeButtons = document.querySelectorAll('.btn-remove');
    removeButtons.forEach(btn => {
        btn.addEventListener('click', function() {
            const cartItem = this.closest('.cart-item');
            cartItem.style.opacity = '0';
            setTimeout(() => {
                cartItem.remove();
                updateTotals(); 
            }, 300);
        });
    });

   
    const clearAllBtn = document.querySelector('.btn-clear-all');
    if(clearAllBtn) {
        clearAllBtn.addEventListener('click', () => {
            const cartItems = document.querySelectorAll('.cart-item');
            cartItems.forEach(item => {
                item.style.opacity = '0';
                setTimeout(() => item.remove(), 300);
            });
            setTimeout(() => updateTotals(), 350);
        });
    }

    const applyBtn = document.querySelector('.btn-apply');
    const promoInput = document.querySelector('.promo-input-group input');

    if(applyBtn && promoInput) {
        applyBtn.addEventListener('click', () => {
            if(promoInput.value.trim() !== '') {
                applyBtn.textContent = 'Applied!';
                applyBtn.style.backgroundColor = '#10b981';
                
                setTimeout(() => {
                    applyBtn.textContent = 'Apply code';
                    applyBtn.style.backgroundColor = '';
                    promoInput.value = '';
                }, 2000);
            }
        });
    }

    const checkoutBtn = document.querySelector('.btn-checkout');
    if(checkoutBtn) {
        checkoutBtn.addEventListener('click', () => {
            const originalText = checkoutBtn.innerHTML;
            checkoutBtn.innerHTML = 'Processing...';
            checkoutBtn.style.opacity = '0.7';
            
            setTimeout(() => {
                checkoutBtn.innerHTML = originalText;
                checkoutBtn.style.opacity = '1';
                alert('Proceeding to checkout...');
            }, 1500);
        });
    }

    function updateTotals() {
    
        console.log("Totals updated");
    }
});