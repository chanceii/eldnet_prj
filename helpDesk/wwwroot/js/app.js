"use strict";
document.addEventListener("submit", (event) => {
    const form = event.target;
    if (form.method !== "post" || event.defaultPrevented)
        return;
    // wait until the browser has collected the form data
    setTimeout(() => {
        form.querySelectorAll('button[type="submit"]')
            .forEach((button) => (button.disabled = true));
    });
});
// re-enable buttons when returning with the Back button
window.addEventListener("pageshow", () => {
    document.querySelectorAll('form[method="post"] button[type="submit"]')
        .forEach((button) => (button.disabled = false));
});
