const API_BASE_URL = "/api/employee/";

const tableBody = document.getElementById("employeeTableBody");
const searchInput = document.getElementById("employeeSearch");
const visibleCount = document.getElementById("visibleCount");

let employees = [];

async function getEmployees() {
    try {
        tableBody.innerHTML = `
<tr>
<td colspan="6">
    <div class="employee-loading">
    <div class="loading-spinner"></div>
<span>Loading employees...</span>
</div>
</td>
</tr>
`;

        const response = await fetch(`${API_BASE_URL}`, {
            method: "GET",
            headers: {
                "Accept": "application/json"
            }
        });

        if (!response.ok) {
            throw new Error("Failed to fetch employees.");
        }

        const result = await response.json();

        employees = Array.isArray(result)
            ? result
            : (result.data ?? []);

        renderEmployees();

    } catch (error) {
        console.error("Employee fetch error:", error);

        tableBody.innerHTML = `
<tr>
<td colspan="6">
    <div class="employee-empty">
    <div class="empty-icon">!</div>
<h3>Unable to load employees</h3>
<p>Please check your connection and try again.</p>
<button class="btn-create" onclick="getEmployees()">
    Try Again
</button>
</div>
</td>
</tr>
`;

        visibleCount.textContent = "0";
    }
}

function renderEmployees(searchValue = "") {
    let sn = 1;

    const filteredEmployees = employees.filter(employee =>
        (employee.fullName ?? employee.FullName ?? "")
            .toLowerCase()
            .includes(searchValue.toLowerCase()) ||

        (employee.employeeCode ?? employee.EmployeeCode ?? "")
            .toLowerCase()
            .includes(searchValue.toLowerCase()) ||

        (employee.department ?? employee.Department ?? "")
            .toLowerCase()
            .includes(searchValue.toLowerCase())
    );

    visibleCount.textContent = filteredEmployees.length;

    if (filteredEmployees.length === 0) {
        tableBody.innerHTML = `
<tr>
<td colspan="6">
    <div class="employee-empty">
    <div class="empty-icon">▤</div>
<h3>No employees found</h3>
<p>There are no employees matching your search.</p>
</div>
</td>
</tr>
`;
        return;
    }

    tableBody.innerHTML = filteredEmployees.map(employee => {
        const id = employee.employeeId ?? employee.EmployeeId ?? employee.id ?? employee.Id;
        const name = employee.fullName ?? employee.FullName ?? "";
        const employeeCode = employee.employeeCode ?? employee.EmployeeCode ?? "";
        const department = employee.department ?? employee.Department ?? "";
        const photo = employee.photo ?? employee.Photo;
        const status = employee.status ?? employee.Status;

        const isActive = Number(status) === 1;

        const avatar = photo
            ? `<img src="${escapeHtml(photo)}" alt="${escapeHtml(name)}" class="employee-avatar-img" />`
            : `<div class="employee-avatar">${escapeHtml(name.charAt(0).toUpperCase())}</div>`;

        return `
<tr class="employee-row">
    <td>
    <span class="employee-id">#${escapeHtml(sn++)}</span>
</td>

<td>
    <div class="employee-name">
        ${avatar}
        <span>${escapeHtml(name)}</span>
    </div>
</td>

<td>
                    <span class="employee-code">
                        ${escapeHtml(employeeCode)}
                    </span>
</td>

<td>
                    <span class="employee-department">
                        ${escapeHtml(department)}
                    </span>
</td>

<td>
                    <span class="status-badge ${isActive ? "status-active" : "status-inactive"}">
                        <span class="status-dot"></span>
                        ${isActive ? "Active" : "Inactive"}
                    </span>
</td>

<td>
    <div class="employee-actions">
        <a href="/Employee/Edit/${encodeURIComponent(id)}"
           class="btn-action btn-edit">
            <span>✎</span>
            Edit
        </a>

        ${
            isActive
                ? `<button type="button"
                                           class="btn-action btn-deactivate"
                                           onclick="deactivateEmployee('${escapeHtml(id)}')">
                                       Deactivate
                                   </button>`
                : `<button type="button"
                                           class="btn-action btn-activate"
                                           onclick="activateEmployee('${escapeHtml(id)}')">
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
    renderEmployees(this.value.trim());
});

async function activateEmployee(id) {
    const result = await Swal.fire({
        title: "Activate Employee?",
        text: "Are you sure you want to activate this employee?",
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
            `${API_BASE_URL}${encodeURIComponent(id)}/activate`,
            {
                method: "PATCH",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (!response.ok) {
            const error = await response.json().catch(() => null);
            throw new Error(error?.message ?? "Unable to activate employee.");
        }

        await Swal.fire({
            title: "Activated!",
            text: "Employee has been activated successfully.",
            icon: "success",
            confirmButtonColor: "#198754"
        });

        await getEmployees();

    } catch (error) {
        console.error("Employee activation error:", error);

        Swal.fire({
            title: "Error!",
            text: error.message || "Something went wrong.",
            icon: "error",
            confirmButtonColor: "#dc3545"
        });
    }
}

async function deactivateEmployee(id) {
    const result = await Swal.fire({
        title: "Deactivate Employee?",
        text: "Are you sure you want to deactivate this employee?",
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
            `${API_BASE_URL}${encodeURIComponent(id)}/deactivate`,
            {
                method: "PATCH",
                headers: {
                    "Accept": "application/json"
                }
            }
        );

        if (!response.ok) {
            const error = await response.json().catch(() => null);
            throw new Error(error?.message ?? "Unable to deactivate employee.");
        }

        await Swal.fire({
            title: "Deactivated!",
            text: "Employee has been deactivated successfully.",
            icon: "success",
            confirmButtonColor: "#198754"
        });

        await getEmployees();

    } catch (error) {
        console.error("Employee deactivation error:", error);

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

document.addEventListener("DOMContentLoaded", getEmployees);