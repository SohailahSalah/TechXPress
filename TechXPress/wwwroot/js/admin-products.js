const productModal = document.querySelector("#product-modal");
const productForm = document.querySelector("#product-form");
const productRows = document.querySelector("#products-tbody");
const imageInput = document.querySelector("#product-image");
const imagePreview = document.querySelector("#image-preview");
const uploadArea = document.querySelector(".upload-area");
const modalTitle = document.querySelector("#product-modal-title");
let modalOpener = null;
let catalogTotal = Number(document.querySelector("#product-count").textContent);

function openProductModal(row = null, opener = document.activeElement) {
    modalOpener = opener;
    productForm.reset();
    imagePreview.hidden = true;
    imagePreview.removeAttribute("src");

    if (row) {
        // وضع التعديل (Edit)
        modalTitle.textContent = "Edit Product";
        productForm.action = "/AdminProducts/Edit";

        document.querySelector("#product-id").value = row.dataset.id || "";
        document.querySelector("#product-name").value = row.dataset.name || "";
        document.querySelector("#product-category").value = row.dataset.categoryId || "";
        document.querySelector("#product-price").value = row.dataset.price || "";
        document.querySelector("#product-quantity").value = row.dataset.quantity || "";
        document.querySelector("#product-description").value = row.dataset.description || "";
        document.querySelector("#product-existing-image").value = row.dataset.image || "";

        if (row.dataset.image) {
            imagePreview.src = row.dataset.image;
            imagePreview.hidden = false;
        }
    } else {
        // وضع الإضافة (Create)
        modalTitle.textContent = "Add New Product";
        productForm.action = "/AdminProducts/Create";
        document.querySelector("#product-id").value = "";
        document.querySelector("#product-existing-image").value = "";
    }

    productModal.hidden = false;
    document.body.classList.add("modal-open");
    document.querySelector("#product-name").focus();
}

function closeProductModal() {
    productModal.hidden = true;
    document.body.classList.remove("modal-open");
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
        if (typeof reader.result === "string") {
            imagePreview.src = reader.result;
            imagePreview.hidden = false;
        }
    });
    reader.readAsDataURL(file);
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

// فتح وقفل الـ Modal
document.querySelector("#open-product-modal").addEventListener("click", (event) => openProductModal(null, event.currentTarget));
document.querySelector(".modal-close").addEventListener("click", closeProductModal);
document.querySelector(".cancel-button").addEventListener("click", closeProductModal);

productModal.addEventListener("click", (event) => {
    if (event.target === productModal) closeProductModal();
});

document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && !productModal.hidden) closeProductModal();
});

// معاينة الصورة عند الاختيار أو السحب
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
    if (file) {
        const dataTransfer = new DataTransfer();
        dataTransfer.items.add(file);
        imageInput.files = dataTransfer.files;
        updateProductImage(file);
    }
});

// زرار التعديل (Edit) في الجدول
productRows.addEventListener("click", (event) => {
    const editButton = event.target.closest(".edit-product");
    if (!editButton) return;
    const row = event.target.closest("tr");
    openProductModal(row, editButton);
});

// البحث والفلترة
document.querySelector("#product-search-admin").addEventListener("input", refreshCatalog);
document.querySelector("#product-category-filter").addEventListener("change", refreshCatalog);
