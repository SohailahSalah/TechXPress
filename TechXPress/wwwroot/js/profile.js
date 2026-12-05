const profileForm = document.querySelector("#profile-form");
const profileFeedback = document.querySelector("#profile-feedback");
const profileMenuToggle = document.querySelector(".mobile-menu-toggle");
const profileNavLinks = document.querySelector(".nav-links");

profileForm.addEventListener("submit", (event) => {
  event.preventDefault();
  profileForm.classList.add("was-validated");

  if (!profileForm.checkValidity()) {
    profileFeedback.textContent = "Please check the highlighted information.";
    profileFeedback.style.color = "#ff7674";
    profileForm.reportValidity();
    return;
  }

  profileFeedback.textContent = "Your changes have been saved for this session.";
  profileFeedback.style.color = "#2ee6b2";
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
