const monitors = new WeakMap();

export function start(dialog, component, idleMilliseconds, warningMilliseconds) {
    stop(dialog);

    const activityEvents = ["pointerdown", "pointermove", "keydown", "scroll"];
    let lastActivity = Date.now();
    let warningDeadline = null;
    let timer;
    let processingAnswer = false;

    function recordActivity() {
        if (warningDeadline === null) {
            if (Date.now() - lastActivity >= idleMilliseconds) {
                checkInactivity();
            } else {
                lastActivity = Date.now();
            }
        }
    }

    function checkInactivity() {
        clearTimeout(timer);
        const now = Date.now();

        if (warningDeadline !== null) {
            if (now >= warningDeadline) {
                logOut();
            } else {
                timer = setTimeout(checkInactivity, warningDeadline - now);
            }
            return;
        }

        const idleRemaining = idleMilliseconds - (now - lastActivity);
        if (idleRemaining > 0) {
            timer = setTimeout(checkInactivity, idleRemaining);
            return;
        }

        warningDeadline = now + warningMilliseconds;
        dialog.showModal();
        timer = setTimeout(checkInactivity, warningMilliseconds);
    }

    function logOut() {
        processingAnswer = true;
        clearTimeout(timer);
        if (dialog.open) {
            dialog.close();
        }

        component.invokeMethodAsync("LogOutAsync").catch(error => console.error(error)).finally(() => {
            // Restart monitoring if the logout request failed and the layout is still active.
            if (monitors.get(dialog) === cleanup) {
                processingAnswer = false;
                warningDeadline = null;
                lastActivity = Date.now();
                timer = setTimeout(checkInactivity, idleMilliseconds);
            }
        });
    }

    async function handleClick(event) {
        const action = event.target.closest("[data-idle-action]")?.dataset.idleAction;
        if (processingAnswer || !action) {
            return;
        }

        if (action === "logout" || Date.now() >= warningDeadline) {
            logOut();
            return;
        }

        processingAnswer = true;
        clearTimeout(timer);
        let renewed = false;
        try {
            renewed = await component.invokeMethodAsync("RefreshSessionAsync");
        } catch (error) {
            console.error(error);
        }

        if (monitors.get(dialog) !== cleanup) {
            return;
        }

        if (!renewed) {
            logOut();
            return;
        }

        processingAnswer = false;
        warningDeadline = null;
        lastActivity = Date.now();
        dialog.close();
        checkInactivity();
    }

    function preventDismiss(event) {
        event.preventDefault();
    }

    function cleanup() {
        clearTimeout(timer);
        for (const event of activityEvents) {
            window.removeEventListener(event, recordActivity, true);
        }
        dialog.removeEventListener("click", handleClick);
        dialog.removeEventListener("cancel", preventDismiss);
    }

    for (const event of activityEvents) {
        window.addEventListener(event, recordActivity, { capture: true, passive: true });
    }
    dialog.addEventListener("click", handleClick);
    dialog.addEventListener("cancel", preventDismiss);
    monitors.set(dialog, cleanup);
    timer = setTimeout(checkInactivity, idleMilliseconds);
}

export function stop(dialog) {
    monitors.get(dialog)?.();
    monitors.delete(dialog);
}
