(() => {
  const root = document.documentElement;
  const themeButton = document.getElementById("theme-toggle");
  themeButton?.addEventListener("click", () => {
    const theme = root.dataset.theme === "dark" ? "light" : "dark";
    root.dataset.theme = theme;
    try { localStorage.setItem("mdms.theme", theme); } catch { /* Theme still works for this visit. */ }
  });

  const toggle = document.querySelector("[data-nav-toggle]");
  const backdrop = document.querySelector("[data-nav-backdrop]");
  const closeNavigation = () => {
    document.body.classList.remove("nav-open");
    toggle?.setAttribute("aria-expanded", "false");
  };
  toggle?.addEventListener("click", () => {
    const isOpen = document.body.classList.toggle("nav-open");
    toggle.setAttribute("aria-expanded", String(isOpen));
  });
  backdrop?.addEventListener("click", closeNavigation);
  document.querySelectorAll(".nav-link").forEach(link => link.addEventListener("click", closeNavigation));

  document.querySelectorAll("[data-tab-button]").forEach(button => {
    button.addEventListener("click", () => {
      const card = button.closest("[data-settings-tabs]");
      card?.querySelectorAll("[data-tab-button]").forEach(tab => {
        const selected = tab === button;
        tab.classList.toggle("active", selected);
        tab.setAttribute("aria-selected", String(selected));
      });
      card?.querySelectorAll("[data-tab-panel]").forEach(panel => {
        panel.hidden = panel.dataset.tabPanel !== button.dataset.tab;
      });
    });
  });

  document.querySelectorAll("[data-phase-action]").forEach(button => {
    button.addEventListener("click", () => {
      const toast = document.createElement("div");
      toast.className = "toast";
      toast.setAttribute("role", "status");
      toast.textContent = "This action is available in a later MDMS phase.";
      document.body.append(toast);
      window.setTimeout(() => toast.remove(), 3200);
    });
  });

  const passwordForm = document.querySelector("[data-password-form]");
  passwordForm?.addEventListener("submit", event => {
    const values = passwordForm.querySelectorAll('input[autocomplete="new-password"], input[data-password]');
    const error = passwordForm.querySelector("[data-password-error]");
    if (values[0].value !== values[1].value) {
      event.preventDefault();
      error.hidden = false;
      values[1].setAttribute("aria-invalid", "true");
    } else {
      error.hidden = true;
      values[1].removeAttribute("aria-invalid");
    }
  });
})();
