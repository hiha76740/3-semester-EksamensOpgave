const monitors = new WeakMap();
const idleMilliseconds = 90_000;
const warningMilliseconds = 10_000;

export function start(dialog, component) {
    stop(dialog);
    const events = ["pointerdown", "pointermove", "click", "keydown"];
    let lastActivity = Date.now();
    let deadline = null;
    let timer;

    function check() {
        clearTimeout(timer);
        const now = Date.now();

        if (deadline !== null) {
            if (now < deadline) {
                timer = setTimeout(check, deadline - now);
                return;
            }

            restart();
            void component.invokeMethodAsync("ReturnHomeAsync").catch(console.error);
            return;
        }

        const remaining = idleMilliseconds - (now - lastActivity);
        if (remaining > 0) {
            timer = setTimeout(check, remaining);
            return;
        }

        deadline = now + warningMilliseconds;
        dialog.showModal();
        timer = setTimeout(check, warningMilliseconds);
    }

    function restart() {
        deadline = null;
        lastActivity = Date.now();
        if (dialog.open) {
            dialog.close();
        }

        check();
    }

    function activity() {
        if (deadline === null) {
            lastActivity = Date.now();
        }
    }

    function continueVisit(event) {
        if (deadline === null || !event.target.closest("[data-kiosk-continue]")) {
            return;
        }

        if (Date.now() >= deadline) {
            check();
            return;
        }

        restart();
    }

    function preventDismiss(event) {
        event.preventDefault();
    }

    for (const event of events) {
        window.addEventListener(event, activity, { capture: true, passive: true });
    }
    dialog.addEventListener("click", continueVisit);
    dialog.addEventListener("cancel", preventDismiss);

    monitors.set(dialog, () => {
        clearTimeout(timer);
        for (const event of events) {
            window.removeEventListener(event, activity, true);
        }
        dialog.removeEventListener("click", continueVisit);
        dialog.removeEventListener("cancel", preventDismiss);
    });

    check();
}

export function stop(dialog) {
    monitors.get(dialog)?.();
    monitors.delete(dialog);
}
