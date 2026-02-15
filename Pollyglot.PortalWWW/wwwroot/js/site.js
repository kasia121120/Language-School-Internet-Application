
(() => {
  const form = document.getElementById("call-form");
  if (!form) return;

  form.addEventListener("submit", (event) => {
    event.preventDefault();

    if (!form.checkValidity()) {
      form.reportValidity();
      return;
    }

    const message = form.querySelector(".login-form__message");
    if (message) {
      message.textContent = "Dziekujemy! Skontaktujemy sie z Toba w wybranym terminie.";
      message.classList.add("is-visible");
    }

    form.reset();
  });
})();

(() => {
  const loginForm = document.getElementById("login-form");
  if (!loginForm) return;

  const expectedEmail = "admin@pollyglot.com";
  const expectedPassword = "admin123";
  const message = loginForm.querySelector(".login-form__message");

  loginForm.addEventListener("submit", (event) => {
    event.preventDefault();

    if (!loginForm.checkValidity()) {
      loginForm.reportValidity();
      return;
    }

    const email = loginForm.querySelector("#login-email")?.value?.trim() ?? "";
    const password = loginForm.querySelector("#login-pass")?.value ?? "";

    if (email.toLowerCase() !== expectedEmail || password !== expectedPassword) {
      if (message) {
        message.textContent = "Nieprawidlowy email lub haslo.";
        message.classList.add("is-visible");
      }
      return;
    }

    if (message) {
      message.textContent = "";
      message.classList.remove("is-visible");
    }

    loginForm.submit();
  });
})();
