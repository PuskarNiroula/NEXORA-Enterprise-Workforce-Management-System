
const API_BASE_URL = "/api/users";

const tableBody = document.getElementById("userTableBody");
const searchInput = document.getElementById("userSearch");
const visibleCount = document.getElementById("visibleCount");

let users = [];

async function getUsers() {
    try {
        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-loading">
                        <div class="loading-spinner"></div>
                        <span>Loading users...</span>
                    </div>
                </td>
            </tr>
        `;

        const response = await fetch(API_BASE_URL, {
            method: "GET",
            headers: {
                "Accept": "application/json"
            }
        });

        if (!response.ok) {
            throw new Error("Failed to fetch users.");
        }

        const result = await response.json();

        users = Array.isArray(result)
            ? result
            : (result.data ?? []);

        renderUsers();

    } catch (error) {
        console.error("User fetch error:", error);

        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-empty">
                        <div class="empty-icon">!</div>
                        <h3>Unable to load users</h3>
                        <p>Please check your connection and try again.</p>
                        <button class="btn-create" onclick="getUsers()">
                            Try Again
                        </button>
                    </div>
                </td>
            </tr>
        `;

        visibleCount.textContent = "0";
    }
}

function renderUsers(searchValue = "") {
    const filteredUsers = users.filter(user =>
        [
            user.name,
            user.email,
            user.phoneNumber
        ]
            .filter(Boolean)
            .join(" ")
            .toLowerCase()
            .includes(searchValue.toLowerCase())
    );

    visibleCount.textContent = filteredUsers.length;

    if (filteredUsers.length === 0) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-empty">
                        <div class="empty-icon">▤</div>
                        <h3>No users found</h3>
                        <p>There are no users matching your search.</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tableBody.innerHTML = filteredUsers.map((user, index) => {
        const id = user.id;

        return `
            <tr class="user-row">

                <td>
                    <span class="department-id">#${index + 1}</span>
                </td>

                <td>
                    <div class="user-name">
                        <div class="user-avatar">
                            ${escapeHtml(user.name?.charAt(0).toUpperCase() ?? "U")}
                        </div>

                        <span>${escapeHtml(user.name)}</span>
                    </div>
                </td>

                <td>
                    ${escapeHtml(user.email)}
                </td>

                <td>
                    ${escapeHtml(user.phoneNumber ?? "N/A")}
                </td>

                <td>
                    <div class="user-actions">

                       <a href="/users/assign-role/${encodeURIComponent(user.id)}"
   class="btn-action btn-assign">
    Assign Role
</a>

                        <a href="/User/Edit/${encodeURIComponent(id)}"
                           class="btn-action btn-edit">
                            <span>✎</span>
                            Edit
                        </a>

                    </div>
                </td>

            </tr>
        `;
    }).join("");
}

searchInput.addEventListener("input", function () {
    renderUsers(this.value.trim());
});


function escapeHtml(value) {
    return String(value ?? "").replace(/[&<>"']/g, char => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[char]);
}

document.addEventListener("DOMContentLoaded", getUsers);
