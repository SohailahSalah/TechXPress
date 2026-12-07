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
    const totalCount = ordersBody.querySelectorAll("tr").length;

    const filterOrders = () => {
        const query = orderSearch.value.trim().toLowerCase();
        const status = orderFilter.value;
        let visible = 0;
        ordersBody.querySelectorAll("tr").forEach((row) => {
            const matchesQuery = row.textContent.toLowerCase().includes(query);
            const matchesStatus = status === "all" || row.dataset.status === status;
            row.hidden = !(matchesQuery && matchesStatus);
            if (!row.hidden) visible += 1;
        });
        ordersEmpty.hidden = visible > 0;
        document.querySelector("#orders-showing").textContent = `Showing ${visible ? `1–${visible}` : "0"} of ${totalCount} orders`;
    };

    orderSearch.addEventListener("input", filterOrders);
    orderFilter.addEventListener("change", filterOrders);

    ordersBody.addEventListener("change", async (event) => {
        const select = event.target.closest("select");
        if (!select) return;
        const row = select.closest("tr");
        const orderId = row.dataset.id;
        const nextStatusValue = select.value;

        const formData = new URLSearchParams();
        formData.append("id", orderId);
        formData.append("status", nextStatusValue);

        const response = await fetch("/AdminOrders/UpdateStatus", {
            method: "POST",
            body: formData
        });

        if (response.ok) {
            const label = select.closest(".order-status");
            row.dataset.status = nextStatusValue;
            label.classList.remove("pending", "shipped", "delivered");
            label.classList.add(nextStatusValue.toLowerCase());
            filterOrders();
        } else {
            alert("The order status update failed on the server!");
        }
    });
}
