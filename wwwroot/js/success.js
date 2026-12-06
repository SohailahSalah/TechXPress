document.addEventListener('DOMContentLoaded', () => {
    

    const viewDetailsBtn = document.querySelector('.btn-view-details');
    
    if(viewDetailsBtn) {
        viewDetailsBtn.addEventListener('click', () => {
            const originalText = viewDetailsBtn.innerHTML;
            viewDetailsBtn.innerHTML = 'Loading...';
            
            setTimeout(() => {
                viewDetailsBtn.innerHTML = originalText;
            
            }, 1000);
        });
    }

    
    const continueBtn = document.querySelector('.btn-continue-shopping');
    
    if(continueBtn) {
        continueBtn.addEventListener('click', () => {
            console.log('Redirecting to home page...');
        });
    }
});