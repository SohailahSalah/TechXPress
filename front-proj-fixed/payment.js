document.addEventListener('DOMContentLoaded', () => {
    
    // 1. وظيفة تبديل طرق الدفع (Radio Buttons)
    const paymentOptions = document.querySelectorAll('.payment-option');

    paymentOptions.forEach(option => {
        option.addEventListener('click', function() {
            
            paymentOptions.forEach(opt => opt.classList.remove('active'));
            
            
            this.classList.add('active');
        });
    });


    const cardNumberInput = document.getElementById('cardNumber');
    if (cardNumberInput) {
        cardNumberInput.addEventListener('input', function(e) {
            let value = e.target.value.replace(/\s+/g, '').replace(/[^0-9]/gi, '');
            let formattedValue = '';
            
            for (let i = 0; i < value.length; i++) {
                if (i > 0 && i % 4 === 0) {
                    formattedValue += ' ';
                }
                formattedValue += value[i];
            }
            
            e.target.value = formattedValue;
        });
    }

  
    const expiryInput = document.getElementById('expiryDate');
    if (expiryInput) {
        expiryInput.addEventListener('input', function(e) {
            let value = e.target.value.replace(/\s+/g, '').replace(/[^0-9]/gi, '');
            
            if (value.length > 2) {
                value = value.substring(0, 2) + ' / ' + value.substring(2, 4);
            }
            
            e.target.value = value;
        });
    }

   
    const placeOrderBtn = document.getElementById('placeOrderBtn');
    if (placeOrderBtn) {
        placeOrderBtn.addEventListener('click', () => {
            const originalText = placeOrderBtn.innerHTML;
            placeOrderBtn.innerHTML = 'Processing...';
            placeOrderBtn.style.opacity = '0.7';
            
            setTimeout(() => {
                placeOrderBtn.innerHTML = 'Order Placed Successfully!';
                placeOrderBtn.style.backgroundColor = '#10b981'; 
                
                setTimeout(() => {
                    placeOrderBtn.innerHTML = originalText;
                    placeOrderBtn.style.backgroundColor = '';
                    placeOrderBtn.style.opacity = '1';
                }, 2000);
            }, 1500);
        });
    }

   
    const subscribeBtn = document.querySelector('.btn-subscribe');
    const emailInput = document.querySelector('.input-wrapper input');
    
    if(subscribeBtn && emailInput) {
        subscribeBtn.addEventListener('click', (e) => {
            e.preventDefault();
            if(emailInput.value.trim() !== '') {
                subscribeBtn.textContent = 'Subscribed!';
                subscribeBtn.style.backgroundColor = '#10b981';
                emailInput.value = '';
                
                setTimeout(() => {
                    subscribeBtn.textContent = 'Subscribe';
                    subscribeBtn.style.backgroundColor = '';
                }, 2000);
            }
        });
    }
});