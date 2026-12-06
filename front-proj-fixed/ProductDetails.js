document.addEventListener('DOMContentLoaded', () => {
    
    // 1. تغيير الصورة الرئيسية عند الضغط على الصور المصغرة
    const thumbnails = document.querySelectorAll('.thumb');
    const mainImage = document.getElementById('mainProductImage');

    thumbnails.forEach(thumb => {
        thumb.addEventListener('click', function() {
        
            thumbnails.forEach(t => t.classList.remove('active'));

            this.classList.add('active');
            
            
            const newImgSrc = this.querySelector('img').src.replace('w=200', 'w=800');
            mainImage.src = newImgSrc;
            
            const mainImgContainer = document.querySelector('.main-image');
            mainImgContainer.className = 'main-image ' + this.classList[1];
        });
    });

    // 2. التحكم في الكمية (زيادة ونقصان)
    const qtyInput = document.getElementById('qtyInput');
    const minusBtn = document.querySelector('.qty-btn.minus');
    const plusBtn = document.querySelector('.qty-btn.plus');

    minusBtn.addEventListener('click', () => {
        let currentVal = parseInt(qtyInput.value);
        if (currentVal > 1) {
            qtyInput.value = currentVal - 1;
        }
    });

    plusBtn.addEventListener('click', () => {
        let currentVal = parseInt(qtyInput.value);
        if (currentVal < 10) { // حد أقصى 10 مثلاً
            qtyInput.value = currentVal + 1;
        }
    });

   
    const addToCartBtn = document.getElementById('addToCartBtn');
    
    addToCartBtn.addEventListener('click', function() {
        const originalText = this.innerHTML;
        this.innerHTML = `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20 6 9 17 4 12"></polyline></svg> ADDED TO CART`;
        this.style.backgroundColor = '#10b981'; // لون أخضر
        
        setTimeout(() => {
            this.innerHTML = originalText;
            this.style.backgroundColor = '';
        }, 2000);
    });

    
    const wishlistBtn = document.querySelector('.btn-wishlist');
    if(wishlistBtn) {
        wishlistBtn.addEventListener('click', function() {
            const svg = this.querySelector('svg');
            if (svg.getAttribute('fill') === 'none') {
                svg.setAttribute('fill', '#ef4444');
                svg.setAttribute('stroke', '#ef4444');
            } else {
                svg.setAttribute('fill', 'none');
                svg.setAttribute('stroke', 'currentColor');
            }
        });
    }

    
    const tabBtns = document.querySelectorAll('.tab-btn');
    tabBtns.forEach(btn => {
        btn.addEventListener('click', function() {
            tabBtns.forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            
        });
    });

    
    const heartButtons = document.querySelectorAll('.heart-btn');
    heartButtons.forEach(btn => {
        btn.addEventListener('click', function(e) {
            e.preventDefault();
            const svg = this.querySelector('svg');
            if (svg.getAttribute('fill') === 'none') {
                svg.setAttribute('fill', '#ef4444');
                svg.setAttribute('stroke', '#ef4444');
            } else {
                svg.setAttribute('fill', 'none');
                svg.setAttribute('stroke', 'currentColor');
            }
        });
    });

    
    const smallAddBtns = document.querySelectorAll('.btn-add-cart');
    smallAddBtns.forEach(btn => {
        btn.addEventListener('click', function() {
            const originalText = this.innerHTML;
            this.innerHTML = `<svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20 6 9 17 4 12"></polyline></svg> Added`;
            this.style.backgroundColor = '#10b981';
            
            setTimeout(() => {
                this.innerHTML = originalText;
                this.style.backgroundColor = '';
            }, 1500);
        });
    });
});