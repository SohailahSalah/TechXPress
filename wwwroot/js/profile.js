const profileForm = document.querySelector("#profile-form");
const profileFeedback = document.querySelector("#profile-feedback");
const profileMenuToggle = document.querySelector(".mobile-menu-toggle");
const profileNavLinks = document.querySelector(".nav-links");

profileForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    profileForm.classList.add("was-validated");

    if (!profileForm.checkValidity()) {
        profileFeedback.textContent = "Please check the highlighted information.";
        profileFeedback.style.color = "#ff7674";
        profileForm.reportValidity();
        return;
    }

    const userId = parseInt(profileForm.dataset.userId || "1");
    const payload = {
        userID: userId,
        name: profileForm.fullName.value.trim(),
        email: profileForm.email.value.trim(),
        phoneNumber: profileForm.phone.value.trim(),
        address: profileForm.address.value.trim()
    };

    try {
        const response = await fetch("/Account/UpdateProfile", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload)
        });

        if (response.ok) {
            profileFeedback.textContent = "Your changes have been saved successfully.";
            profileFeedback.style.color = "#2ee6b2";

            const newInitials = payload.name.length >= 2 ? payload.name.substring(0, 2).toUpperCase() : "US";

            // تحديث البيانات في الكارت الجانبي (Sidebar)
            document.querySelector(".profile-person strong").textContent = payload.name;
            document.querySelector(".profile-person small").textContent = payload.email;
            document.querySelector(".profile-avatar").textContent = newInitials;

            // تحديث البيانات في قائمة الحساب فوق (Header Dropdown)
            const dropdownUser = document.querySelector(".dropdown-user");
            if (dropdownUser) {
                dropdownUser.querySelector("strong").textContent = payload.name;
                dropdownUser.querySelector("small").textContent = payload.email;
                dropdownUser.querySelector(".avatar").textContent = newInitials;
            }
        }
        else {
            profileFeedback.textContent = "Failed to save changes.";
            profileFeedback.style.color = "#ff7674";
        }
    } catch (err) {
        profileFeedback.textContent = "Server connection error.";
        profileFeedback.style.color = "#ff7674";
    }
});

profileForm.addEventListener("input", () => {
    profileFeedback.textContent = "";
});

if (profileMenuToggle && profileNavLinks) {
    profileMenuToggle.addEventListener("click", () => {
        const expanded = profileMenuToggle.getAttribute("aria-expanded") === "true";
        profileMenuToggle.setAttribute("aria-expanded", String(!expanded));
        profileNavLinks.classList.toggle("is-open", !expanded);
    });
}

document.querySelector(".subscribe-form").addEventListener("submit", (event) => {
    event.preventDefault();
    const email = document.querySelector("#subscribe-email");
    if (email.reportValidity()) window.alert("This demo does not send subscription emails yet.");
});
