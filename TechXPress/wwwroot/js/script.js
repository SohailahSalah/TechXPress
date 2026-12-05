const productGrid = document.querySelector("#product-grid");
const products = [...productGrid.querySelectorAll(".product-card")];
const searchInput = document.querySelector("#product-search");
const categoryButtons = [...document.querySelectorAll("[data-category]")];
const emptyState = document.querySelector(".empty-state");
const cartCount = document.querySelector(".cart-count");
const mobileMenuToggle = document.querySelector(".mobile-menu-toggle");
const navLinks = document.querySelector(".nav-links");
let selectedCategory = "all";
let cartItems = 0;

function filterProducts() {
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

searchInput.addEventListener("input", filterProducts);

categoryButtons.forEach((button) => {
  button.addEventListener("click", () => {
    selectedCategory = button.dataset.category;
    document.querySelectorAll(".category-item").forEach((item) => {
      item.classList.toggle("active", item.dataset.category === selectedCategory);
    });
    filterProducts();
    if (button.closest(".nav-links")) {
      navLinks.classList.remove("is-open");
      mobileMenuToggle.setAttribute("aria-expanded", "false");
    }
  });
});

document.querySelectorAll(".favorite-button").forEach((button) => {
  button.addEventListener("click", () => {
    const isFavorite = button.getAttribute("aria-pressed") === "true";
    button.setAttribute("aria-pressed", String(!isFavorite));
  });
});

document.querySelectorAll(".add-button").forEach((button) => {
  button.addEventListener("click", () => {
    if (!button.dataset.originalLabel) {
      button.dataset.originalLabel = button.getAttribute("aria-label");
    }
    cartItems += 1;
    cartCount.textContent = String(cartItems);
    button.classList.add("added");
    button.querySelector("span").textContent = "Added";
    button.setAttribute("aria-label", "Added to cart");
    window.setTimeout(() => {
      button.classList.remove("added");
      button.querySelector("span").textContent = "Add";
      button.setAttribute("aria-label", button.dataset.originalLabel);
    }, 1000);
  });
});

mobileMenuToggle.addEventListener("click", () => {
  const isExpanded = mobileMenuToggle.getAttribute("aria-expanded") === "true";
  mobileMenuToggle.setAttribute("aria-expanded", String(!isExpanded));
  navLinks.classList.toggle("is-open", !isExpanded);
});

document.querySelector(".search-form").addEventListener("submit", (event) => {
  event.preventDefault();
  document.querySelector("#products").scrollIntoView({ behavior: "smooth" });
});

document.querySelector(".help-button").addEventListener("click", () => {
  window.alert("TechXpress support is available 24/7.");
});

document.querySelector(".cart-icon").addEventListener("click", () => {
  window.alert(cartItems ? `You have ${cartItems} item${cartItems === 1 ? "" : "s"} in your cart.` : "Your cart is empty.");
});
