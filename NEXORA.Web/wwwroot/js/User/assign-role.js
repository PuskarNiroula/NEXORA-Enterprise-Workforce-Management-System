
const userId = window.location.pathname.split("/").filter(Boolean).pop();

const rolesContainer = document.getElementById("rolesContainer");
const assignRoleForm = document.getElementById("assignRoleForm");

let roles = [];
let selectedRoles = [];

async function getRoles() {
    try {
        rolesContainer.innerHTML = `
            <div class="index-loading">
                <div class="loading-spinner"></div>
                <span>Loading roles...</span>
            </div>
        `;

        const [rolesResponse, userRolesResponse] = await Promise.all([
            fetch("/api/roles", {
                headers: {
                    "Accept": "application/json"
                }
            }),
            fetch(`/api/users/roles/${encodeURIComponent(userId)}`, {
                headers: {
                    "Accept": "application/json"
                }
            })
        ]);

        if (!rolesResponse.ok || !userRolesResponse.ok) {
            throw new Error("Unable to load roles.");
        }

        const rolesResult = await rolesResponse.json();
        const userRolesResult = await userRolesResponse.json();

        roles = Array.isArray(rolesResult)
            ? rolesResult
            : (rolesResult.data ?? []);

        const userRoles = Array.isArray(userRolesResult)
            ? userRolesResult
            : (userRolesResult.data ?? []);

        selectedRoles = userRoles.map(role =>
            String(role.id ?? role.Id)
        );

        const superAdmin = roles.find(role =>
            (role.name ?? role.Name ?? "").toLowerCase() === "super administrator"
        );

        if (superAdmin && selectedRoles.includes(String(superAdmin.id ?? superAdmin.Id))) {
            selectedRoles = [String(superAdmin.id ?? superAdmin.Id)];
        }

        renderRoles();

    } catch (error) {
        console.error("Role loading error:", error);

        rolesContainer.innerHTML = `
            <p class="assign-role-error">
                Unable to load roles. Please try again.
            </p>
        `;
    }
}

function renderRoles() {
    if (roles.length === 0) {
        rolesContainer.innerHTML = `
            <p class="assign-role-error">No roles available.</p>
        `;
        return;
    }

    const isSuperAdminSelected = selectedRoles.some(id => {
        const role = roles.find(
            r => String(r.id ?? r.Id) === String(id)
        );

        return (role?.name ?? role?.Name ?? "").toLowerCase() === "super administrator";
    });

    rolesContainer.innerHTML = roles.map(role => {
        const id = String(role.id ?? role.Id);
        const name = role.name ?? role.Name;

        const isSelected = selectedRoles.includes(id);

        const isSuperAdmin =
            name.toLowerCase() === "super administrator";

        const disabled = isSuperAdminSelected && !isSuperAdmin;

        return `
            <label class="role-option ${isSelected ? "selected" : ""} ${disabled ? "disabled" : ""}">
                <input type="checkbox"
                       class="role-checkbox"
                       value="${escapeHtml(id)}"
                       ${isSelected ? "checked" : ""}
                       ${disabled ? "disabled" : ""} />

                <span class="role-checkmark"></span>

                <span class="role-name">
                    ${escapeHtml(name)}
                </span>
            </label>
        `;
    }).join("");

    document.querySelectorAll(".role-checkbox").forEach(checkbox => {
        checkbox.addEventListener("change", function () {
            const selectedId = this.value;

            const selectedRole = roles.find(
                r => String(r.id ?? r.Id) === selectedId
            );

            const isSuperAdmin =
                (selectedRole?.name ?? selectedRole?.Name ?? "")
                    .toLowerCase() === "super administrator";

            if (isSuperAdmin && this.checked) {
                selectedRoles = [selectedId];
            } else if (this.checked) {
                selectedRoles.push(selectedId);
            } else {
                selectedRoles = selectedRoles.filter(
                    id => id !== selectedId
                );
            }

            renderRoles();
        });
    });
}

assignRoleForm.addEventListener("submit", async function (e) {
    e.preventDefault();

    if (selectedRoles.length === 0) {
        Swal.fire({
            title: "Select a Role",
            text: "Please select at least one role.",
            icon: "warning"
        });
        return;
    }

    try {
        Swal.fire({
            title: "Saving Roles...",
            text: "Please wait.",
            allowOutsideClick: false,
            didOpen: () => Swal.showLoading()
        });

        const response = await fetch(
            `/api/users/roles/${encodeURIComponent(userId)}/assign`,
            {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "Accept": "application/json"
                },
                body: JSON.stringify({
                    userId: userId,
                    roleIds: selectedRoles
                })
            }
        );

        if (!response.ok) {
            const error = await response.json().catch(() => null);
            throw new Error(error?.message ?? "Unable to assign roles.");
        }

        await Swal.fire({
            title: "Success!",
            text: "User roles have been updated successfully.",
            icon: "success",
            confirmButtonColor: "#198754"
        });

        window.location.href = "/users";

    } catch (error) {
        Swal.fire({
            title: "Error!",
            text: error.message || "Something went wrong.",
            icon: "error"
        });
    }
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

document.addEventListener("DOMContentLoaded", getRoles);
