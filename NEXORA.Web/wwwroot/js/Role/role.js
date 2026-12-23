
document.addEventListener("DOMContentLoaded", () => {
    const tableBody = document.getElementById("roleTableBody");
    const searchInput = document.getElementById("roleSearch");
    const visibleCount = document.getElementById("visibleCount");

    let roles = [];

    async function loadRoles() {
        try {
            const response = await fetch("/api/roles", {
                method: "GET",
                headers: {
                    "Content-Type": "application/json"
                }
            });

            if (!response.ok) {
                throw new Error("Failed to load roles.");
            }

            roles = await response.json();
            renderRoles(roles);

        } catch (error) {
            tableBody.innerHTML = `
                <tr>
                    <td colspan="5">
                        <div class="index-loading">
                            ${error.message}
                        </div>
                    </td>
                </tr>
            `;

            visibleCount.textContent = "0";
            console.error(error);
        }
    }

    function renderRoles(data) {
        tableBody.innerHTML = "";

        if (!data || data.length === 0) {
            tableBody.innerHTML = `
    <tr>
    <td colspan="5">
        <div class="index-loading">
        No roles found.
</div>
</td>
</tr>
    `;

            visibleCount.textContent = "0";
            return;
        }

        data.forEach((role, index) => {
            const row = document.createElement("tr");
            const isActive = role.isActive ?? role.IsActive;

            row.innerHTML = `
    <td class="col-id">${index + 1}</td>

    <td>
        <strong>${escapeHtml(role.name || role.Name || "N/A")}</strong>
    </td>

    <td>
        ${escapeHtml(role.description || role.Description || "No description")}
    </td>

    <td class="col-status">
                <span class="status-badge ${isActive ? "status-active" : "status-inactive"}">
                    ${isActive ? "Active" : "Inactive"}
                </span>
    </td>

 <td class="col-actions">
    <div class="action-buttons">

        <a href="/roles/permissions/${encodeURIComponent(role.id ?? role.Id)}"
           class="btn-permissions"
           title="Manage Permissions">
            <i class="bi bi-shield-lock"></i>
            Permissions
        </a>

        ${!(role.isDefault ?? role.IsDefault) ? `
            <a href="/roles/edit/${encodeURIComponent(role.id ?? role.Id)}"
               class="btn-edit">
                Edit
            </a>
        ` : ""}

        ${isActive ? `
            <button type="button"
                    class="btn-deactivate"
                    onclick="deactivateRole('${escapeHtml(role.id ?? role.Id)}')">
                Deactivate
            </button>
        ` : `
            <button type="button"
                    class="btn-activate"
                    onclick="activateRole('${escapeHtml(role.id ?? role.Id)}')">
                Activate
            </button>
        `}

    </div>
</td>
        `;

            tableBody.appendChild(row);
        });

        visibleCount.textContent = data.length;
    }

    async function activateRole(id) {
        await updateRoleStatus(id, "activate");
    }

    async function deactivateRole(id) {
        await updateRoleStatus(id, "deactivate");
    }

    async function updateRoleStatus(id, action) {
        try {
            const response = await fetch(`/api/roles/${encodeURIComponent(id)}/${action}`, {
                method: "PATCH",
                headers: {
                    "Content-Type": "application/json"
                }
            });

            if (!response.ok) {
                throw new Error(`Failed to ${action} role.`);
            }

            await loadRoles();

        } catch (error) {
            console.error(error);
            alert(error.message);
        }
    }

    function escapeHtml(value) {
        return String(value).replace(/[&<>"']/g, char => ({
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#039;"
        })[char]);
    }

    searchInput.addEventListener("input", function () {
        const searchTerm = this.value.toLowerCase().trim();

        const filteredRoles = roles.filter(role =>
            (role.name ?? role.Name ?? "").toLowerCase().includes(searchTerm) ||
            (role.description ?? role.Description ?? "").toLowerCase().includes(searchTerm)
        );

        renderRoles(filteredRoles);
    });

    loadRoles();
});