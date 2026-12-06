document.addEventListener('DOMContentLoaded', () => {
    

    const contactBtn = document.querySelector('.btn-contact');
    
    if(contactBtn) {
        contactBtn.addEventListener('click', () => {
            const originalText = contactBtn.innerHTML;
            contactBtn.innerHTML = 'Opening Chat...';
            contactBtn.style.opacity = '0.7';
            
            setTimeout(() => {
                contactBtn.innerHTML = originalText;
                contactBtn.style.opacity = '1';
                console.log('Opening support chat...');
            }, 1000);
        });
    }

    
    const placeOrderBtn = document.querySelector('.btn-place-order-track');
    
    if(placeOrderBtn) {
        placeOrderBtn.addEventListener('click', () => {
            const originalText = placeOrderBtn.innerHTML;
            placeOrderBtn.innerHTML = 'Processing...';
            placeOrderBtn.style.opacity = '0.7';
            
            setTimeout(() => {
                placeOrderBtn.innerHTML = 'Order Placed!';
                placeOrderBtn.style.backgroundColor = '#10b981';
                placeOrderBtn.style.borderColor = '#10b981';
                placeOrderBtn.style.opacity = '1';
                
                setTimeout(() => {
                    placeOrderBtn.innerHTML = originalText;
                    placeOrderBtn.style.backgroundColor = '';
                    placeOrderBtn.style.borderColor = '';
                }, 2000);
            }, 1500);
        });
    }
});