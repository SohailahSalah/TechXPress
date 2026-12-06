const accountButton = document.querySelector(".account-button");
const profileDropdown = document.querySelector("#profile-dropdown");

if (accountButton && profileDropdown) {
  const closeProfileDropdown = () => {
    profileDropdown.hidden = true;
    accountButton.setAttribute("aria-expanded", "false");
  };

  accountButton.addEventListener("click", () => {
    const shouldOpen = profileDropdown.hidden;
    profileDropdown.hidden = !shouldOpen;
    accountButton.setAttribute("aria-expanded", String(shouldOpen));
  });

  document.addEventListener("click", (event) => {
    if (!event.target.closest(".account-menu-anchor")) closeProfileDropdown();
  });

  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") {
      closeProfileDropdown();
      accountButton.focus();
    }
  });
}
