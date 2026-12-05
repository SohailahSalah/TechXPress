const productModal = document.querySelector("#product-modal");
const productForm = document.querySelector("#product-form");
const productRows = document.querySelector("#products-tbody");
const imageInput = document.querySelector("#product-image");
const imagePreview = document.querySelector("#image-preview");
const uploadArea = document.querySelector(".upload-area");
const modalTitle = document.querySelector("#product-modal-title");
let editingProductRow = null;
let productImageData = "";
let productPlaceholder = null;
let modalOpener = null;
let catalogTotal = Number(document.querySelector("#product-count").textContent);

function openProductModal(row = null, opener = document.activeElement) {
  editingProductRow = row;
  modalOpener = opener;
  productForm.reset();
  productImageData = "";
  productPlaceholder = null;
  imagePreview.hidden = true;
  imagePreview.removeAttribute("src");
  productForm.elements.name.value = "";
  productForm.elements.description.value = "";
  modalTitle.textContent = row ? "Edit Product" : "Add New Product";

  if (row) {
    const cells = row.querySelectorAll("td");
    const price = cells[3].textContent.replace(/[^\d.]/g, "");
    productForm.elements.name.value = row.dataset.name;
    productForm.elements.category.value = row.dataset.category;
    productForm.elements.price.value = price;
    productForm.elements.stock.value = cells[4].querySelector(".stock").textContent.trim();
    productForm.elements.description.value = row.dataset.description || `Product details for ${row.dataset.name}.`;
    const currentImage = row.querySelector(".product-thumb");
    if (currentImage) {
      productImageData = currentImage.src;
      imagePreview.src = currentImage.src;
      imagePreview.hidden = false;
    } else {
      productPlaceholder = row.querySelector(".product-thumb-placeholder")?.cloneNode(true) ?? null;
    }
  }

  productModal.hidden = false;
  document.body.classList.add("modal-open");
  productForm.elements.name.focus();
}

function closeProductModal() {
  productModal.hidden = true;
  document.body.classList.remove("modal-open");
  editingProductRow = null;
  if (modalOpener) modalOpener.focus();
}

function updateProductImage(file) {
  if (!file) return;
  if (!["image/png", "image/jpeg", "image/webp"].includes(file.type)) {
    window.alert("Choose a PNG, JPG, or WebP image.");
    imageInput.value = "";
    return;
  }
  const reader = new FileReader();
  reader.addEventListener("load", () => {
    if (typeof reader.result !== "string") {
      window.alert("The selected image could not be previewed.");
      return;
    }
    productImageData = reader.result;
    imagePreview.src = reader.result;
    imagePreview.hidden = false;
  });
  reader.addEventListener("error", () => window.alert("The selected image could not be read."));
  reader.readAsDataURL(file);
}

function makeActionButton(className, label, content) {
  const button = document.createElement("button");
  button.type = "button";
  button.className = className;
  button.setAttribute("aria-label", label);
  button.textContent = content;
  return button;
}

function createProductRow({ name, category, price, stock, image, description }) {
  const row = document.createElement("tr");
  row.dataset.category = category;
  row.dataset.name = name;
  row.dataset.description = description;

  const imageCell = document.createElement("td");
  if (image) {
    const thumbnail = document.createElement("img");
    thumbnail.className = "product-thumb";
    thumbnail.src = image;
    thumbnail.alt = name;
    imageCell.append(thumbnail);
  } else if (productPlaceholder) {
    imageCell.append(productPlaceholder.cloneNode(true));
  } else {
    const placeholder = document.createElement("span");
    placeholder.className = "product-thumb-placeholder";
    placeholder.textContent = "X";
    imageCell.append(placeholder);
  }

  const nameCell = document.createElement("td");
  nameCell.className = "product-name";
  nameCell.textContent = name;
  const categoryCell = document.createElement("td");
  const categoryPill = document.createElement("span");
  categoryPill.className = "category-pill";
  categoryPill.textContent = category;
  categoryCell.append(categoryPill);
  const priceCell = document.createElement("td");
  priceCell.className = "money";
  priceCell.textContent = `EGP ${Number(price).toLocaleString("en-US", { maximumFractionDigits: 2 })}`;
  const stockCell = document.createElement("td");
  const stockCount = document.createElement("strong");
  const quantity = Number(stock);
  stockCount.className = `stock ${quantity === 0 ? "out" : quantity < 10 ? "low" : "good"}`;
  stockCount.textContent = String(quantity);
  const stockLabel = document.createElement("small");
  stockLabel.className = "stock-label";
  stockLabel.textContent = quantity === 0 ? "Out of stock" : quantity < 10 ? "Low stock" : "In stock";
  stockCell.append(stockCount, stockLabel);

  const actionCell = document.createElement("td");
  const actions = document.createElement("div");
  actions.className = "row-actions";
  actions.append(
    makeActionButton("edit-product", `Edit ${name}`, "✎"),
    makeActionButton("delete-product", `Delete ${name}`, "▢")
  );
  actionCell.append(actions);
  row.append(imageCell, nameCell, categoryCell, priceCell, stockCell, actionCell);
  return row;
}

function refreshCatalog() {
  const search = document.querySelector("#product-search-admin").value.trim().toLowerCase();
  const category = document.querySelector("#product-category-filter").value;
  let visibleCount = 0;
  productRows.querySelectorAll("tr").forEach((row) => {
    const matchesSearch = row.textContent.toLowerCase().includes(search);
    const matchesCategory = category === "all" || row.dataset.category === category;
    row.hidden = !(matchesSearch && matchesCategory);
    if (!row.hidden) visibleCount += 1;
  });
  document.querySelector("#products-empty").hidden = visibleCount > 0;
  document.querySelector("#products-showing").textContent = `Showing ${visibleCount ? `1–${visibleCount}` : "0"} of ${catalogTotal} products`;
}

document.querySelector("#open-product-modal").addEventListener("click", (event) => openProductModal(null, event.currentTarget));
document.querySelector(".modal-close").addEventListener("click", closeProductModal);
document.querySelector(".cancel-button").addEventListener("click", closeProductModal);
productModal.addEventListener("click", (event) => {
  if (event.target === productModal) closeProductModal();
});
document.addEventListener("keydown", (event) => {
  if (event.key === "Escape" && !productModal.hidden) closeProductModal();
});

imageInput.addEventListener("change", () => updateProductImage(imageInput.files[0]));
["dragenter", "dragover"].forEach((eventName) => {
  uploadArea.addEventListener(eventName, (event) => {
    event.preventDefault();
    uploadArea.classList.add("is-dragging");
  });
});
["dragleave", "drop"].forEach((eventName) => {
  uploadArea.addEventListener(eventName, (event) => {
    event.preventDefault();
    uploadArea.classList.remove("is-dragging");
  });
});
uploadArea.addEventListener("drop", (event) => {
  const [file] = event.dataTransfer.files;
  updateProductImage(file);
});

productForm.addEventListener("submit", (event) => {
  event.preventDefault();
  if (!productForm.reportValidity()) return;

  const product = {
    name: productForm.elements.name.value.trim(),
    category: productForm.elements.category.value,
    price: productForm.elements.price.value,
    stock: productForm.elements.stock.value,
    description: productForm.elements.description.value.trim(),
    image: productImageData
  };

  if (editingProductRow) {
    productPlaceholder = editingProductRow.querySelector(".product-thumb-placeholder")?.cloneNode(true) ?? null;
    const replacement = createProductRow(product);
    editingProductRow.replaceWith(replacement);
  } else {
    productPlaceholder = null;
    productRows.prepend(createProductRow(product));
    catalogTotal += 1;
    document.querySelector("#product-search-admin").value = "";
    document.querySelector("#product-category-filter").value = "all";
  }
  document.querySelector("#product-count").textContent = String(catalogTotal);
  document.querySelector("#catalog-count").textContent = String(catalogTotal);
  refreshCatalog();
  closeProductModal();
});

productRows.addEventListener("click", (event) => {
  const editButton = event.target.closest(".edit-product");
  const deleteButton = event.target.closest(".delete-product");
  if (!editButton && !deleteButton) return;
  const row = event.target.closest("tr");

  if (editButton) {
    openProductModal(row, editButton);
    return;
  }

  const productName = row.dataset.name;
  if (!window.confirm(`Delete "${productName}" from the catalog?`)) return;
  row.remove();
  catalogTotal = Math.max(0, catalogTotal - 1);
  document.querySelector("#product-count").textContent = String(catalogTotal);
  document.querySelector("#catalog-count").textContent = String(catalogTotal);
  refreshCatalog();
});

document.querySelector("#product-search-admin").addEventListener("input", refreshCatalog);
document.querySelector("#product-category-filter").addEventListener("change", refreshCatalog);
