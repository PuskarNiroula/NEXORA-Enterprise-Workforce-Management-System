
const API_BASE_URL = "/api/team/";

const tableBody = document.getElementById("teamTableBody");
const searchInput = document.getElementById("teamSearch");
const visibleCount = document.getElementById("visibleCount");

let teams = [];

async function getTeams() {
    try {
        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-loading">
                        <div class="loading-spinner"></div>
                        <span>Loading teams...</span>
                    </div>
                </td>
            </tr>
        `;

        const response = await fetch(`${API_BASE_URL}Index`, {
            method: "GET",
            headers: {
                "Accept": "application/json"
            }
        });

        if (!response.ok) {
            throw new Error("Failed to fetch teams.");
        }

        const result = await response.json();

        teams = Array.isArray(result)
            ? result
            : (result.data ?? []);
        

        renderTeams();

    } catch (error) {
        console.error("Team fetch error:", error);

        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-empty">
                        <div class="empty-icon">!</div>
                        <h3>Unable to load teams</h3>
                        <p>Please check your connection and try again.</p>
                        <button class="btn-create" onclick="getTeams()">
                            Try Again
                        </button>
                    </div>
                </td>
            </tr>
        `;

        visibleCount.textContent = "0";
    }
}

function renderTeams(searchValue = "") {
    let sn = 1;

    const filteredTeams = teams.filter(team =>
        (team.teamName ?? team.TeamName ?? "")
            .toLowerCase()
            .includes(searchValue.toLowerCase()) ||
        (team.departmentName ?? team.DepartmentName ?? "")
            .toLowerCase()
            .includes(searchValue.toLowerCase())
    );

    visibleCount.textContent = filteredTeams.length;

    if (filteredTeams.length === 0) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-empty">
                        <div class="empty-icon">▤</div>
                        <h3>No teams found</h3>
                        <p>There are no teams matching your search.</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tableBody.innerHTML = filteredTeams.map(team => {
        const id = team.teamId ?? team.TeamId ?? team.id ?? team.Id;
        const name = team.teamName ?? team.TeamName ?? "";
        const departmentName = team.departmentName ?? team.DepartmentName ?? "";
        const status = team.status==="Active"? "Active":"Inactive";

        const isActive = status==="Active"?1:0;

        return `
            <tr class="team-row">
                <td>
                    <span class="department-id">#${escapeHtml(sn++)}</span>
                </td>

                <td>
                    <div class="department-name">
                        <div class="department-avatar">
                            ${escapeHtml(name)}
                        </div>
                    </div>
                </td>

                <td>
                    ${escapeHtml(departmentName)}
                </td>

                <td>
                    <span class="status-badge ${isActive ? "status-active" : "status-inactive"}">
                        <span class="status-dot"></span>
                        ${isActive ? "Active" : "Inactive"}
                    </span>
                </td>
<td>
    <div class="department-actions">
        <div class="action-dropdown">
            <button type="button"
                    class="btn-action-dropdown"
                    onclick="toggleActionDropdown(this)">
                Actions
                <span class="dropdown-arrow">⌄</span>
            </button>

            <div class="action-dropdown-menu">
                <a href="/team/manage/${encodeURIComponent(id)}"
                   class="dropdown-item">
                    <span>⚙</span>
                    Manage Team
                </a>

                <a href="/Team/Edit/${encodeURIComponent(id)}"
                   class="dropdown-item">
                    <span>✎</span>
                    Edit Team
                </a>

                <div class="dropdown-divider"></div>

                ${
            isActive
                ? `<button type="button"
                                   class="dropdown-item dropdown-danger"
                                   onclick="deactivateTeam('${escapeHtml(id)}')">
                                <span>⊗</span>
                                Deactivate
                           </button>`
                : `<button type="button"
                                   class="dropdown-item dropdown-success"
                                   onclick="activateTeam('${escapeHtml(id)}')">
                                <span>✓</span>
                                Activate
                           </button>`
        }
            </div>
        </div>
    </div>
</td>
                
            </tr>
        `;
    }).join("");
}

searchInput.addEventListener("input", function () {
    renderTeams(this.value.trim());
});

async function activateTeam(id) {
    const result = await Swal.fire({
        title: "Activate Team?",
        text: "Are you sure you want to activate this team?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Yes, Activate",
        cancelButtonText: "Cancel",
        confirmButtonColor: "#198754",
        cancelButtonColor: "#6c757d"
    });

    if (!result.isConfirmed) return;

    try {
        Swal.fire({
            title: "Activating...",
            text: "Please wait.",
            allowOutsideClick: false,
            allowEscapeKey: false,
            didOpen: () => Swal.showLoading()
        });

        const response = await fetch(
            `${API_BASE_URL}Activate/${encodeURIComponent(id)}`,
            {
                method: "PATCH",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (!response.ok) {
            const error = await response.json().catch(() => null);
            throw new Error(error?.message ?? "Unable to activate team.");
        }

        await Swal.fire({
            title: "Activated!",
            text: "Team has been activated successfully.",
            icon: "success",
            confirmButtonColor: "#198754"
        });

        await getTeams();

    } catch (error) {
        console.error("Team activation error:", error);

        Swal.fire({
            title: "Error!",
            text: error.message || "Something went wrong.",
            icon: "error",
            confirmButtonColor: "#dc3545"
        });
    }
}

async function deactivateTeam(id) {
    const result = await Swal.fire({
        title: "Deactivate Team?",
        text: "Are you sure you want to deactivate this team?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, Deactivate",
        cancelButtonText: "Cancel",
        confirmButtonColor: "#dc3545",
        cancelButtonColor: "#6c757d"
    });

    if (!result.isConfirmed) return;

    try {
        Swal.fire({
            title: "Deactivating...",
            text: "Please wait.",
            allowOutsideClick: false,
            allowEscapeKey: false,
            didOpen: () => Swal.showLoading()
        });

        const response = await fetch(
            `${API_BASE_URL}Deactivate/${encodeURIComponent(id)}`,
            {
                method: "PATCH",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (!response.ok) {
            const error = await response.json().catch(() => null);
            throw new Error(error?.message ?? "Unable to deactivate team.");
        }

        await Swal.fire({
            title: "Deactivated!",
            text: "Team has been deactivated successfully.",
            icon: "success",
            confirmButtonColor: "#198754"
        });

        await getTeams();

    } catch (error) {
        console.error("Team deactivation error:", error);

        Swal.fire({
            title: "Error!",
            text: error.message || "Something went wrong.",
            icon: "error",
            confirmButtonColor: "#dc3545"
        });
    }
}

function escapeHtml(value) {
    return String(value ?? "").replace(/[&<>"']/g, char => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[char]);
}

document.addEventListener("DOMContentLoaded", getTeams);

function toggleActionDropdown(button) {
    const currentMenu = button.nextElementSibling;
    const isOpen = currentMenu.classList.contains("show");

    document.querySelectorAll(".action-dropdown-menu.show").forEach(menu => {
        menu.classList.remove("show");
    });

    if (!isOpen) {
        currentMenu.classList.add("show");
    }
}

document.addEventListener("click", function (event) {
    if (!event.target.closest(".action-dropdown")) {
        document.querySelectorAll(".action-dropdown-menu.show").forEach(menu => {
            menu.classList.remove("show");
        });
    }
});
