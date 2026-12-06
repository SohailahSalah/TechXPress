document.addEventListener('DOMContentLoaded', () => {
    
    const form = document.getElementById('checkoutForm');
    const placeOrderBtn = document.querySelector('.btn-place-order');
    const requiredInputs = form.querySelectorAll('input[required]');

    function checkFormValidity() {
        let allFilled = true;
        requiredInputs.forEach(input => {
            if (input.value.trim() === '') {
                allFilled = false;
            }
        });

        if (allFilled) {
            placeOrderBtn.classList.add('active');
            placeOrderBtn.disabled = false;
        } else {
            placeOrderBtn.classList.remove('active');
            placeOrderBtn.disabled = true;
        }
    }

    requiredInputs.forEach(input => {
        input.addEventListener('input', checkFormValidity);
    });

    form.addEventListener('submit', (e) => {
        e.preventDefault(); 
        
        
        checkFormValidity();

        if (!placeOrderBtn.disabled) {
            const originalText = placeOrderBtn.innerHTML;
            placeOrderBtn.innerHTML = 'Processing...';
            placeOrderBtn.style.opacity = '0.7';

          
            setTimeout(() => {
                placeOrderBtn.innerHTML = 'Order Placed!';
                placeOrderBtn.style.backgroundColor = '#10b981';
                
                setTimeout(() => {
                    alert('Order placed successfully!');
                    placeOrderBtn.innerHTML = originalText;
                    placeOrderBtn.style.backgroundColor = '';
                    placeOrderBtn.style.opacity = '1';
                    placeOrderBtn.classList.remove('active');
                    placeOrderBtn.disabled = true;
                }, 1500);
            }, 1000);
        }
    });

    placeOrderBtn.addEventListener('click', () => {
        if (!placeOrderBtn.disabled) {
            form.dispatchEvent(new Event('submit')); 
        }
    });

});