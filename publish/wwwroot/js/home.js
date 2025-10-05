let allUsers = []; // store all users for filtering

document.addEventListener("DOMContentLoaded", () => {
    loadUsers();

    // Toolbar buttons
    document.getElementById("blockBtn")?.addEventListener("click", blockUsers);
    document.getElementById("unblockBtn")?.addEventListener("click", unblockUsers);
    document.getElementById("deleteBtn")?.addEventListener("click", deleteUsers);
    document.getElementById("deleteUnverifiedBtn")?.addEventListener("click", deleteUnverifiedUsers);

    // Text filter
    document.getElementById("filter")?.addEventListener("input", filter);
});

// 🔍 Filter users by text
async function filter() {
    const term = document.getElementById("filter").value.toLowerCase().trim();

    if (!term) {
        renderUsers(allUsers);
        return;
    }

    const filtered = allUsers.filter(u =>
        u.name.toLowerCase().includes(term) ||
        u.email.toLowerCase().includes(term) ||
        getStatusLabel(u.status).toLowerCase().includes(term)
    );

    renderUsers(filtered);
}

// 🧠 Load all users from backend
async function loadUsers() {
    const tbody = document.querySelector("tbody");
    tbody.innerHTML = "<tr><td colspan='5'>Loading...</td></tr>";

    const res = await fetch("/Home/GetUsers");
    allUsers = await res.json(); // ✅ keep in memory for filtering

    renderUsers(allUsers);
}

// 🎨 Render user table rows
function renderUsers(users) {
    const tbody = document.querySelector("tbody");

    if (!users || users.length === 0) {
        tbody.innerHTML = "<tr><td colspan='5'>No users found.</td></tr>";
        return;
    }

    tbody.innerHTML = users.map(u => `
        <tr>
            <td><input class="form-check-input row-check" type="checkbox" data-id="${u.id}"></td>
            <td>${u.name}</td>
            <td>${u.email}</td>
            <td>${getStatusBadge(u.status)}</td>
            <td>${formatDate(u.lastSeen)}</td>
        </tr>
    `).join("");

    // Reset "select all"
    const checkAll = document.getElementById("checkAll");
    if (checkAll) {
        checkAll.checked = false;
        checkAll.indeterminate = false;
    }
}

// 🏷️ Status helpers
function getStatusBadge(status) {
    switch (status) {
        case 0: return '<span class="badge bg-success">Active</span>';
        case 1: return '<span class="badge bg-danger">Blocked</span>';
        case 2: return '<span class="badge bg-secondary">Unverified</span>';
        default: return '<span class="badge bg-light text-dark">Unknown</span>';
    }
}

function getStatusLabel(status) {
    switch (status) {
        case 0: return "Active";
        case 1: return "Blocked";
        case 2: return "Unverified";
        default: return "Unknown";
    }
}

function formatDate(dateString) {
    if (!dateString) return "-";
    return new Date(dateString).toLocaleString();
}

// ⚙️ Bulk actions
async function bulkAction(action) {
    const selected = document.querySelectorAll(".row-check:checked");
    if (selected.length === 0) {
        alert("No users selected.");
        return;
    }

    for (const cb of selected) {
        const id = cb.dataset.id;
        const method = (action === "DeleteUser") ? "DELETE" : "PUT";
        const url = `/Home/${action}/${id}`;

        try {
            const res = await fetch(url, { method });
            const msg = await res.text();
            console.log(`${action}(${id}): ${msg}`);
        } catch (err) {
            console.error(`Failed to ${action} user ${id}:`, err);
        }
    }

    await loadUsers();
}

// 🗑️ Delete unverified users
async function deleteUnverifiedUsers() {
    try {
        const res = await fetch("/Home/DeleteUnverified/", { method: "DELETE" });
        const msg = await res.text();
        console.log(msg);
        await loadUsers();
    } catch (err) {
        console.error(err);
    }
}

// 🚫 Block / Unblock / Delete
async function blockUsers() {
    console.log("blockUsers");
    await bulkAction("BlockUser");
}

async function unblockUsers() {
    console.log("unblockUsers");
    await bulkAction("UnblockUser");
}

async function deleteUsers() {
    console.log("deleteUsers");
    await bulkAction("DeleteUser");
}
