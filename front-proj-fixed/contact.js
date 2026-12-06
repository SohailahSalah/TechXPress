document.addEventListener('DOMContentLoaded', () => {
    
    const contactForm = document.getElementById('contactForm');
    
    if (contactForm) {
        contactForm.addEventListener('submit', (e) => {
            e.preventDefault(); 
            
            const submitBtn = contactForm.querySelector('.btn-send-message');
            const originalText = submitBtn.innerHTML;
            
            submitBtn.innerHTML = 'Sending...';
            submitBtn.style.opacity = '0.7';
            submitBtn.disabled = true;
            
            setTimeout(() => {
                submitBtn.innerHTML = 'Message Sent Successfully!';
                submitBtn.style.backgroundColor = '#10b981'; 
                submitBtn.style.opacity = '1';
                
                contactForm.reset();
                
                setTimeout(() => {
                    submitBtn.innerHTML = originalText;
                    submitBtn.style.backgroundColor = '';
                    submitBtn.disabled = false;
                }, 2500);
            }, 1500);
        });
    }

    const subscribeBtn = document.querySelector('.btn-subscribe');
    const emailInput = document.querySelector('.input-wrapper input');
    
    if (subscribeBtn && emailInput) {
        subscribeBtn.addEventListener('click', (e) => {
            e.preventDefault();
            if (emailInput.value.trim() !== '') {
                const originalText = subscribeBtn.textContent;
                subscribeBtn.textContent = 'Subscribed!';
                subscribeBtn.style.backgroundColor = '#10b981';
                emailInput.value = '';
                
                setTimeout(() => {
                    subscribeBtn.textContent = originalText;
                    subscribeBtn.style.backgroundColor = '';
                }, 2000);
            }
        });
    }
});