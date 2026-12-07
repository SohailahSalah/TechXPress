const adminSidebar = document.querySelector(".admin-sidebar");
const adminMenuToggle = document.querySelector(".admin-menu-toggle");
const sidebarScrim = document.querySelector(".sidebar-scrim");

if (adminSidebar && adminMenuToggle && sidebarScrim) {
    const closeSidebar = () => {
        adminSidebar.classList.remove("is-open");
        sidebarScrim.hidden = true;
        adminMenuToggle.setAttribute("aria-expanded", "false");
    };

    adminMenuToggle.addEventListener("click", () => {
        const shouldOpen = !adminSidebar.classList.contains("is-open");
        adminSidebar.classList.toggle("is-open", shouldOpen);
        sidebarScrim.hidden = !shouldOpen;
        adminMenuToggle.setAttribute("aria-expanded", String(shouldOpen));
    });
    sidebarScrim.addEventListener("click", closeSidebar);
    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") closeSidebar();
    });
}

document.querySelectorAll(".pagination-controls").forEach((pagination) => {
    pagination.addEventListener("click", (event) => {
        const button = event.target.closest("button");
        if (!button || button.textContent.trim() === "…") return;
        pagination.querySelectorAll("button").forEach((item) => item.classList.remove("active"));
        button.classList.add("active");
    });
});

const ordersBody = document.querySelector("#orders-tbody");

if (ordersBody) {
    const orderSearch = document.querySelector("#order-search");
    const orderFilter = document.querySelector("#order-status-filter");
    const ordersEmpty = document.querySelector("#orders-empty");
    const ordersShowing = document.querySelector("#orders-showing");
    const pagination = document.querySelector("#orders-pagination");

    const rows = Array.from(ordersBody.querySelectorAll("tr"));
    const pageSize = 5;
    let currentPage = 1;

    const getFilteredRows = () => {
        const query = orderSearch.value.trim().toLowerCase();
        const status = orderFilter.value;

        return rows.filter((row) => {
            const matchesQuery = row.textContent.toLowerCase().includes(query);
            const matchesStatus = status === "all" || row.dataset.status === status;

            return matchesQuery && matchesStatus;
        });
    };

    const renderOrders = () => {
        const filteredRows = getFilteredRows();
        const totalPages = Math.ceil(filteredRows.length / pageSize);

        if (currentPage > totalPages) {
            currentPage = Math.max(1, totalPages);
        }

        const start = (currentPage - 1) * pageSize;
        const end = Math.min(start + pageSize, filteredRows.length);
        const visibleRows = filteredRows.slice(start, end);

        rows.forEach((row) => {
            row.hidden = !visibleRows.includes(row);
        });

        ordersEmpty.hidden = filteredRows.length > 0;

        ordersShowing.textContent = filteredRows.length === 0
            ? "Showing 0 of 0 orders"
            : `Showing ${start + 1}–${end} of ${filteredRows.length} orders`;

        pagination.innerHTML = "";

        if (totalPages <= 1) return;

        const previousButton = document.createElement("button");
        previousButton.type = "button";
        previousButton.textContent = "Previous";
        previousButton.dataset.page = currentPage - 1;
        previousButton.disabled = currentPage === 1;
        pagination.appendChild(previousButton);

        for (let page = 1; page <= totalPages; page++) {
            const button = document.createElement("button");
            button.type = "button";
            button.textContent = page;
            button.dataset.page = page;

            if (page === currentPage) {
                button.classList.add("active");
                button.setAttribute("aria-current", "page");
            }

            pagination.appendChild(button);
        }

        const nextButton = document.createElement("button");
        nextButton.type = "button";
        nextButton.textContent = "Next";
        nextButton.dataset.page = currentPage + 1;
        nextButton.disabled = currentPage === totalPages;
        pagination.appendChild(nextButton);
    };

    orderSearch.addEventListener("input", () => {
        currentPage = 1;
        renderOrders();
    });

    orderFilter.addEventListener("change", () => {
        currentPage = 1;
        renderOrders();
    });

    pagination.addEventListener("click", (event) => {
        const button = event.target.closest("button");

        if (!button || button.disabled) return;

        const page = Number(button.dataset.page);

        if (!Number.isInteger(page)) return;

        currentPage = page;
        renderOrders();
    });

    ordersBody.addEventListener("change", async (event) => {
        const select = event.target.closest("select");
        if (!select) return;

        const row = select.closest("tr");
        const orderId = row.dataset.id;
        const nextStatusValue = select.value;

        const formData = new URLSearchParams();
        formData.append("id", orderId);
        formData.append("status", nextStatusValue);

        try {
            const response = await fetch("/AdminOrders/UpdateStatus", {
                method: "POST",
                body: formData
            });

            if (response.ok) {
                const label = select.closest(".order-status");

                row.dataset.status = nextStatusValue;

                label.classList.remove(
                    "pending",
                    "processing",
                    "shipped",
                    "delivered",
                    "cancelled"
                );

                label.classList.add(nextStatusValue.toLowerCase());

                renderOrders();
            } else {
                alert("The order status update failed on the server!");
            }
        } catch (error) {
            alert("Could not connect to the server. Please try again.");
        }
    });

    renderOrders();
}