const productGrid = document.querySelector("#product-grid");
const products = productGrid ? [...productGrid.querySelectorAll(".product-card")] : [];
const searchInput = document.querySelector("#product-search");
const categoryButtons = [
    ...document.querySelectorAll(".category-nav [data-category], .category-sidebar .category-item")
];
const emptyState = document.querySelector(".empty-state");
const cartCount = document.querySelector(".cart-count");
const mobileMenuToggle = document.querySelector(".mobile-menu-toggle");
const navLinks = document.querySelector(".nav-links");
const urlParams = new URLSearchParams(window.location.search);

let selectedCategory = urlParams.get("category") || "all";

if (searchInput) {
    searchInput.value = urlParams.get("search") || "";
}

// 1. تحميل عدد المنتجات الحقيقي في السلة أول ما الصفحة تفتح
async function loadCartCount() {
    if (!cartCount) return;
    try {
        const res = await fetch("/Cart/GetCartCount");
        if (res.ok) {
            const data = await res.json();
            cartCount.textContent = String(data.count ?? 0);
        }
    } catch (err) {
        console.error("Failed to load cart count:", err);
    }
}
loadCartCount();

function filterProducts() {
    if (!searchInput || !emptyState) return;
    const query = searchInput.value.trim().toLowerCase();
    let visibleCount = 0;

    products.forEach((product) => {
        const matchesCategory = selectedCategory === "all" || product.dataset.category === selectedCategory;
        const matchesSearch = product.dataset.name.toLowerCase().includes(query) || product.textContent.toLowerCase().includes(query);
        const isVisible = matchesCategory && matchesSearch;
        product.hidden = !isVisible;
        if (isVisible) visibleCount += 1;
    });

    emptyState.hidden = visibleCount > 0;
}

if (searchInput) {
    searchInput.addEventListener("input", filterProducts);
}

categoryButtons.forEach((button) => {
    button.addEventListener("click", () => {
        selectedCategory = button.dataset.category;

        document.querySelectorAll(".category-item").forEach((item) => {
            item.classList.toggle("active", item.dataset.category === selectedCategory);
        });

        filterProducts();

        if (button.closest(".nav-links") && navLinks && mobileMenuToggle) {
            navLinks.classList.remove("is-open");
            mobileMenuToggle.setAttribute("aria-expanded", "false");
        }

        document.querySelector("#products")?.scrollIntoView({
            behavior: "smooth",
            block: "start"
        });
    });
});

// Apply search and category filters when arriving from Product Details
categoryButtons.forEach((button) => {
    button.classList.toggle(
        "active",
        button.dataset.category === selectedCategory
    );
});

filterProducts();

// 2. ربط زرار Add بالـ API الحقيقي عبر CartController
document.querySelectorAll(".add-button").forEach((button) => {
    button.addEventListener("click", async () => {
        const productId = parseInt(button.dataset.productId);
        if (!productId) return;

        if (!button.dataset.originalLabel) {
            button.dataset.originalLabel = button.getAttribute("aria-label");
        }

        try {
            const response = await fetch("/Cart/AddToCart", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ productID: productId, quantity: 1 })
            });

            if (response.ok) {
                const data = await response.json();
                if (cartCount) cartCount.textContent = String(data.count);

                button.classList.add("added");
                button.querySelector("span").textContent = "Added";
                button.setAttribute("aria-label", "Added to cart");
                window.setTimeout(() => {
                    button.classList.remove("added");
                    button.querySelector("span").textContent = "Add";
                    button.setAttribute("aria-label", button.dataset.originalLabel);
                }, 1000);
            }
        } catch (err) {
            console.error("Error adding to cart:", err);
        }
    });
});

if (mobileMenuToggle && navLinks) {
    mobileMenuToggle.addEventListener("click", () => {
        const isExpanded = mobileMenuToggle.getAttribute("aria-expanded") === "true";
        mobileMenuToggle.setAttribute("aria-expanded", String(!isExpanded));
        navLinks.classList.toggle("is-open", !isExpanded);
    });
}

const searchForm = document.querySelector(".search-form");
if (searchForm) {
    searchForm.addEventListener("submit", (event) => {
        event.preventDefault();
        document.querySelector("#products")?.scrollIntoView({ behavior: "smooth" });
    });
}

const helpButton = document.querySelector(".help-button");
if (helpButton) {
    helpButton.addEventListener("click", () => {
        window.alert("TechXpress support is available 24/7.");
    });
}