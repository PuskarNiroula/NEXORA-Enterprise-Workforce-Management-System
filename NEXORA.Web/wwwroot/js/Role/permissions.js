document.addEventListener("DOMContentLoaded", async function () {

    const updatePermissionsButton = document.getElementById("updatePermissionsButton");
    const roleTitle = document.getElementById("roleTitle");
    const roleDescription = document.getElementById("roleDescription");
    const permissionModules = document.getElementById("permissionModules");
    const selectedCount = document.getElementById("selectedCount");
    const clearPermissions = document.getElementById("clearPermissions");

    const roleId = window.location.pathname.split("/").filter(Boolean).pop();

    let permissions = [];
    let selectedPermissions = new Set();
    let groupedPermissions = {};

    const moduleIcons = {
        Department: "bi-diagram-3",
        Employee: "bi-people",
        Team: "bi-people-fill"
    };

    async function loadRole() {
        try {
            const response = await fetch(`/api/roles/${encodeURIComponent(roleId)}`);

            if (!response.ok) {
                throw new Error("Unable to load role information.");
            }

            const role = await response.json();

            if (!role) {
                throw new Error("Role not found.");
            }

            roleTitle.textContent = role.name ?? "Unnamed Role";
            roleDescription.textContent = role.description || "No description available.";

        } catch (error) {
            roleTitle.textContent = "Role unavailable";
            roleDescription.textContent = error.message;
            throw error;
        }
    }

    async function loadPermissions() {
        try {
            const response = await fetch("/api/permissions");

            if (!response.ok) {
                throw new Error("Unable to load permissions.");
            }

            permissions = await response.json();

            if (!Array.isArray(permissions)) {
                throw new Error("Invalid permissions response.");
            }

            permissions = permissions.filter(permission =>
                permission.name && permission.module
            );

            groupPermissions();

        } catch (error) {
            permissionModules.textContent = error.message;
            throw error;
        }
    }

    async function loadRolePermissions() {
        try {
            const response = await fetch(
                `/api/roles/permissions/${encodeURIComponent(roleId)}`
            );

            if (!response.ok) {
                throw new Error("Unable to load role permissions.");
            }

            const rolePermissions = await response.json();

            if (!Array.isArray(rolePermissions)) {
                throw new Error("Invalid role permissions response.");
            }

            selectedPermissions = new Set(
                rolePermissions.map(permission => permission.name)
            );

        } catch (error) {
            permissionModules.textContent = error.message;
            throw error;
        }
    }

    function groupPermissions() {
        groupedPermissions = {};

        permissions.forEach(permission => {
            if (!groupedPermissions[permission.module]) {
                groupedPermissions[permission.module] = [];
            }

            groupedPermissions[permission.module].push(permission);
        });
    }

    function renderPermissions() {
        permissionModules.innerHTML = "";

        if (permissions.length === 0) {
            permissionModules.textContent = "No permissions available.";
            updateSummary();
            return;
        }

        Object.entries(groupedPermissions).forEach(([module, items]) => {

            const card = document.createElement("div");
            card.className = "permission-module-card";

            const moduleHeader = document.createElement("div");
            moduleHeader.className = "permission-module-header";

            const heading = document.createElement("div");
            heading.className = "permission-module-heading";

            const icon = document.createElement("div");
            icon.className = "permission-module-icon";

            const iconElement = document.createElement("i");
            iconElement.className = `bi ${moduleIcons[module] || "bi-grid"}`;

            icon.appendChild(iconElement);

            const titleWrapper = document.createElement("div");

            const moduleTitle = document.createElement("h4");
            moduleTitle.textContent = module;

            const moduleSubtitle = document.createElement("span");
            moduleSubtitle.textContent = `${items.length} available permissions`;

            titleWrapper.append(moduleTitle, moduleSubtitle);
            heading.append(icon, titleWrapper);

            const selectAllLabel = document.createElement("label");
            selectAllLabel.className = "permission-select-all";

            const selectAll = document.createElement("input");
            selectAll.type = "checkbox";
            selectAll.className = "permission-checkbox module-select-all";
            selectAll.dataset.module = module;

            selectAllLabel.append(
                selectAll,
                document.createTextNode("Select All")
            );

            moduleHeader.append(heading, selectAllLabel);

            const permissionList = document.createElement("div");
            permissionList.className = "permission-list";

            items.forEach(permission => {

                const item = document.createElement("label");
                item.className = "permission-item";

                const info = document.createElement("div");
                info.className = "permission-item-info";

                const actionName = document.createElement("strong");
                actionName.textContent = permission.name.split(".").slice(1).join(".");

                const permissionName = document.createElement("span");
                permissionName.textContent = permission.name;

                info.append(actionName, permissionName);

                const checkbox = document.createElement("input");
                checkbox.type = "checkbox";
                checkbox.className = "permission-checkbox permission-action";
                checkbox.value = permission.name;
                checkbox.dataset.module = module;
                checkbox.checked = selectedPermissions.has(permission.name);

                checkbox.addEventListener("change", function () {

                    if (this.checked) {
                        selectedPermissions.add(this.value);
                    } else {
                        selectedPermissions.delete(this.value);
                    }

                    updateModuleCheckbox(module);
                    updateSummary();
                });

                item.append(info, checkbox);
                permissionList.appendChild(item);
            });

            selectAll.addEventListener("change", function () {

                items.forEach(permission => {
                    if (this.checked) {
                        selectedPermissions.add(permission.name);
                    } else {
                        selectedPermissions.delete(permission.name);
                    }
                });

                permissionList.querySelectorAll(".permission-action").forEach(checkbox => {
                    checkbox.checked = this.checked;
                });

                updateSummary();
            });

            card.append(moduleHeader, permissionList);
            permissionModules.appendChild(card);
        });

        updateSummary();
    }

    function updateModuleCheckbox(module) {

        const moduleCheckbox = permissionModules.querySelector(
            `.module-select-all[data-module="${module}"]`
        );

        const checkboxes = permissionModules.querySelectorAll(
            `.permission-action[data-module="${module}"]`
        );

        const checkedCount = [...checkboxes].filter(item => item.checked).length;

        moduleCheckbox.checked = checkedCount === checkboxes.length;
        moduleCheckbox.indeterminate =
            checkedCount > 0 && checkedCount < checkboxes.length;
    }

    function updateSummary() {

        selectedCount.textContent =
            `${selectedPermissions.size} / ${permissions.length}`;

        Object.keys(groupedPermissions).forEach(module => {
            updateModuleCheckbox(module);
        });
    }

    clearPermissions.addEventListener("click", async function () {

        const result = await Swal.fire({
            title: "Clear All Permissions?",
            text: "All selected permissions will be unchecked.",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Yes, Clear All",
            cancelButtonText: "Cancel",
            confirmButtonColor: "#dc3545"
        });

        if (!result.isConfirmed) {
            return;
        }

        selectedPermissions.clear();

        permissionModules.querySelectorAll(".permission-action").forEach(checkbox => {
            checkbox.checked = false;
        });

        updateSummary();
    });

    async function updateRolePermissions() {

        if (!roleId) {
            await Swal.fire({
                icon: "error",
                title: "Invalid Role",
                text: "Role ID is missing."
            });

            return;
        }

        const selected = [...selectedPermissions];

        const result = await Swal.fire({
            title: "Update Permissions?",
            html: `
                You are about to update permissions for
                <strong>${roleTitle.textContent}</strong>.
                <br><br>
                <strong>${selected.length}</strong> permissions selected.
            `,
            icon: "question",
            showCancelButton: true,
            confirmButtonText: "Yes, Update",
            cancelButtonText: "Cancel",
            confirmButtonColor: "#5265b8"
        });

        if (!result.isConfirmed) {
            return;
        }

        const payload = {
            roleId: roleId,
            permissions: selected
        };

        try {
            updatePermissionsButton.disabled = true;

            Swal.fire({
                title: "Updating Permissions...",
                text: "Please wait.",
                allowOutsideClick: false,
                allowEscapeKey: false,
                didOpen: () => Swal.showLoading()
            });

            const response = await fetch(
                `/api/roles/permissions/${encodeURIComponent(roleId)}/update`,
                {
                    method: "PUT",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(payload)
                }
            );

            if (!response.ok) {
                const errorMessage = await response.text();
                throw new Error(errorMessage || "Failed to update permissions.");
            }

            await Swal.fire({
                icon: "success",
                title: "Permissions Updated!",
                text: "Role permissions have been updated successfully.",
                confirmButtonText: "OK",
                confirmButtonColor: "#5265b8"
            });

        } catch (error) {

            await Swal.fire({
                icon: "error",
                title: "Update Failed",
                text: error.message
            });

        } finally {
            updatePermissionsButton.disabled = false;
        }
    }

    updatePermissionsButton.addEventListener("click", updateRolePermissions);

    try {
        await Promise.all([
            loadRole(),
            loadPermissions(),
            loadRolePermissions()
        ]);

        renderPermissions();

    } catch (error) {
        console.error(error);
        updatePermissionsButton.disabled = true;
    }

});