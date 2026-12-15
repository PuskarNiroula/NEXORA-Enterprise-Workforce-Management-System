
const API_BASE_URL = "/api/position";

const tableBody = document.getElementById("designationTableBody");
const searchInput = document.getElementById("designationSearch");
const visibleCount = document.getElementById("visibleCount");

let Designations = [];

document.addEventListener("DOMContentLoaded", getDesignations);

async function getDesignations() {
    try {
        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-loading">
                        <div class="loading-spinner"></div>
                        <span>Loading Designations...</span>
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
            throw new Error("Failed to fetch Designations.");
        }

        const result = await response.json();

        Designations = Array.isArray(result)
            ? result
            : (result.data ?? []);

        renderDesignations();

    } catch (error) {
        console.error("Designation fetch error:", error);

        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-empty">
                        <div class="empty-icon">!</div>
                        <h3>Unable to load Designations</h3>
                        <p>Please check your connection and try again.</p>
                        <button class="btn-create" onclick="getDesignations()">
                            Try Again
                        </button>
                    </div>
                </td>
            </tr>
        `;

        visibleCount.textContent = "0";
    }
}

function renderDesignations(searchValue = "") {
    let sn = 1;

    const filteredDesignations = Designations.filter(designation =>
        (designation.name ?? designation.Name ?? "")
            .toLowerCase()
            .includes(searchValue.toLowerCase())
    );

    visibleCount.textContent = filteredDesignations.length;

    if (filteredDesignations.length === 0) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="5">
                    <div class="index-empty">
                        <div class="empty-icon">▤</div>
                        <h3>No Designations found</h3>
                        <p>There are no Designations matching your search.</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tableBody.innerHTML = filteredDesignations.map(designation => {

        const id = designation.positionId ?? designation.PositionId;
        const name = designation.name ?? designation.Name ?? "";
        const description = designation.description ?? designation.Description ?? "";
        const status = designation.status==="active"?'Active':"Inactive";

        const isActive = (status === "Active");

        return `
            <tr class="index-row">
                <td>
                    <span class="index-id">#${escapeHtml(sn++)}</span>
                </td>

                <td>
                    <div class="index-name">
                        <div class="index-avatar">
                            ${escapeHtml(name)}
                        </div>
                    </div>
                </td>

                <td>
                    ${escapeHtml(description)}
                </td>

                <td>
                    <span class="status-badge ${isActive ? "status-active" : "status-inactive"}">
                        <span class="status-dot"></span>
                        ${isActive ? "Active" : "Inactive"}
                    </span>
                </td>

                <td>
                    <div class="index-actions">
                        <a href="/designations/edit/${encodeURIComponent(id)}"
                           class="btn-action btn-edit">
                            <span>✎</span>
                            Edit
                        </a>

                        ${
            isActive
                ? `<button type="button"
                                           class="btn-action btn-deactivate"
                                           onclick="deactivateDesignation('${escapeHtml(id)}')">
                                       Deactivate
                                   </button>`
                : `<button type="button"
                                           class="btn-action btn-activate"
                                           onclick="activateDesignation('${escapeHtml(id)}')">
                                       Activate
                                   </button>`
        }
                    </div>
                </td>
            </tr>
        `;
    }).join("");
}

searchInput.addEventListener("input", function () {
    renderDesignations(this.value.trim());
});

async function activateDesignation(id) {

    const result = await Swal.fire({
        title: "Activate Designation?",
        text: "Are you sure you want to activate this designation?",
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
            `${API_BASE_URL}/${encodeURIComponent(id)}/activate`,
            {
                method: "PATCH",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (!response.ok) {
            const error = await response.json().catch(() => null);
            throw new Error(error?.message ?? "Unable to activate designation.");
        }

        await Swal.fire({
            title: "Activated!",
            text: "Designation has been activated successfully.",
            icon: "success",
            confirmButtonColor: "#198754"
        });

        await getDesignations();

    } catch (error) {
        console.error("Designation activation error:", error);

        Swal.fire({
            title: "Error!",
            text: error.message || "Something went wrong.",
            icon: "error",
            confirmButtonColor: "#dc3545"
        });
    }
}

async function deactivateDesignation(id) {

    const result = await Swal.fire({
        title: "Deactivate Designation?",
        text: "Are you sure you want to deactivate this designation?",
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
            `${API_BASE_URL}/${encodeURIComponent(id)}/deactivate`,
            {
                method: "PATCH",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (!response.ok) {
            const error = await response.json().catch(() => null);
            throw new Error(error?.message ?? "Unable to deactivate designation.");
        }

        await Swal.fire({
            title: "Deactivated!",
            text: "Designation has been deactivated successfully.",
            icon: "success",
            confirmButtonColor: "#198754"
        });

        await getDesignations();

    } catch (error) {
        console.error("Designation deactivation error:", error);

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
