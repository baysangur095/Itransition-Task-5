const selectAll = document.getElementById("selectAll");
const checkboxes = document.querySelectorAll(".user-checkbox");

const blockBtn = document.getElementById("blockBtn");
const unblockBtn = document.getElementById("unblockBtn");
const deleteBtn = document.getElementById("deleteBtn");
const deleteUnverifiedBtn = document.getElementById("deleteUnverifiedBtn");

const errorMessage = document.getElementById("errorMessage");

const token = document.querySelector(
    'input[name="__RequestVerificationToken"]'
).value;

let busy = false;

function getSelectedIds() {
    return Array.from(checkboxes)
        .filter(checkbox => checkbox.checked)
        .map(checkbox => Number(checkbox.value));
}

function updateToolbar() {
    const count = getSelectedIds().length;

    blockBtn.disabled = busy || count === 0;
    unblockBtn.disabled = busy || count === 0;
    deleteBtn.disabled = busy || count === 0;
    deleteUnverifiedBtn.disabled = busy;

    selectAll.checked =
        count > 0 && count === checkboxes.length;

    selectAll.indeterminate =
        count > 0 && count < checkboxes.length;
}

selectAll.addEventListener("change", () => {
    checkboxes.forEach(checkbox => {
        checkbox.checked = selectAll.checked;
    });

    updateToolbar();
});

checkboxes.forEach(checkbox => {
    checkbox.addEventListener("change", updateToolbar);
});

async function sendRequest(url, method, data) {
    if (busy) return;

    busy = true;
    updateToolbar();

    errorMessage.classList.add("d-none");

    try {
        const response = await fetch(url, {
            method: method,
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": token
            },
            body: data === undefined
                ? undefined
                : JSON.stringify(data)
        });

        if (response.redirected || response.status === 401) {
            window.location.href = "/Account/Login";
            return;
        }

        if (!response.ok) {
            throw new Error("Operation failed. Please try again.");
        }

        window.location.reload();

    } catch (error) {
        errorMessage.textContent = error.message;
        errorMessage.classList.remove("d-none");

        busy = false;
        updateToolbar();
    }
}

blockBtn.addEventListener("click", () => {
    sendRequest("/Users/UpdateBlockStatus", "PATCH", {
        userIds: getSelectedIds(),
        isBlocked: true
    });
});

unblockBtn.addEventListener("click", () => {
    sendRequest("/Users/UpdateBlockStatus", "PATCH", {
        userIds: getSelectedIds(),
        isBlocked: false
    });
});

deleteBtn.addEventListener("click", () => {
    sendRequest("/Users/Delete", "DELETE", {
        userIds: getSelectedIds()
    });
});

deleteUnverifiedBtn.addEventListener("click", () => {
    sendRequest("/Users/DeleteUnverified", "DELETE");
});

document.querySelectorAll('[data-bs-toggle="tooltip"]')
    .forEach(element => {
        new bootstrap.Tooltip(element, {
            animation: false
        });
    });

updateToolbar();