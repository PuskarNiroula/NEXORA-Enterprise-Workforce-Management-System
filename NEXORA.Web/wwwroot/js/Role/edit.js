
document.addEventListener("DOMContentLoaded", async function () {
    const form = document.getElementById("roleEditForm");
    const roleNameInput = document.getElementById("roleName");
    const descriptionInput = document.getElementById("description");
    const updateButton = document.getElementById("updateRoleButton");
    const formMessage = document.getElementById("formMessage");

    const roleId = window.location.pathname.split("/").filter(Boolean).pop();

    let currentRole = null;

    async function loadRole() {
        try {
            const response = await fetch(`/api/roles/${encodeURIComponent(roleId)}`);

            if (!response.ok) {
                throw new Error("Failed to load role information.");
            }

            currentRole = await response.json();

            if (!currentRole) {
                throw new Error("Role not found.");
            }

            roleNameInput.value = currentRole.name ?? "";
            descriptionInput.value = currentRole.description ?? "";

        } catch (error) {
            Swal.fire({
                icon: "error",
                title: "Unable to Load Role",
                text: error.message,
                confirmButtonColor: "#d33"
            });
        }
    }

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        if (!currentRole) {
            Swal.fire({
                icon: "error",
                title: "Role Not Loaded",
                text: "Please reload the page and try again."
            });
            return;
        }

        const name = roleNameInput.value.trim();
        const description = descriptionInput.value.trim();

        if (!name) {
            document.getElementById("roleNameError").textContent = "Role name is required.";
            roleNameInput.focus();
            return;
        }

        document.getElementById("roleNameError").textContent = "";
        document.getElementById("descriptionError").textContent = "";

        const result = await Swal.fire({
            title: "Update Role?",
            text: "Are you sure you want to update this role?",
            icon: "question",
            showCancelButton: true,
            confirmButtonText: "Yes, Update",
            cancelButtonText: "Cancel",
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#6c757d"
        });

        if (!result.isConfirmed) {
            return;
        }

        const payload = {
            id: currentRole.id,
            name: name,
            description: description || null,
        };

        try {
            updateButton.disabled = true;

            Swal.fire({
                title: "Updating Role...",
                text: "Please wait.",
                allowOutsideClick: false,
                allowEscapeKey: false,
                didOpen: () => Swal.showLoading()
            });

            const response = await fetch("/api/roles/update", {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(payload)
            });

            if (!response.ok) {
                const errorMessage = await response.text();
                throw new Error(errorMessage || "Failed to update role.");
            }

            await Swal.fire({
                icon: "success",
                title: "Role Updated!",
                text: "Role information has been updated successfully.",
                confirmButtonText: "OK"
            });

            window.location.href = "/roles";

        } catch (error) {
            Swal.fire({
                icon: "error",
                title: "Update Failed",
                text: error.message
            });
        } finally {
            updateButton.disabled = false;
        }
    });

    await loadRole();
});
