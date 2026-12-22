document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("roleCreateForm");
    const roleName = document.getElementById("roleName");
    const description = document.getElementById("description");
    const submitButton = document.getElementById("createRoleButton");
    const roleNameError = document.getElementById("roleNameError");
    const descriptionError = document.getElementById("descriptionError");

    form.addEventListener("submit", async function (e) {
        e.preventDefault();

        roleNameError.textContent = "";
        descriptionError.textContent = "";

        const name = roleName.value.trim();
        const roleDescription = description.value.trim() || null;

        if (!name) {
            roleNameError.textContent = "Role name is required.";
            roleName.focus();
            return;
        }

        const confirmation = await Swal.fire({
            title: "Create Role?",
            text: `Are you sure you want to create the role "${name}"?`,
            icon: "question",
            showCancelButton: true,
            confirmButtonText: "Yes, Create Role",
            cancelButtonText: "Cancel",
            confirmButtonColor: "#2563eb",
            cancelButtonColor: "#6b7280"
        });

        if (!confirmation.isConfirmed) return;

        try {
            submitButton.disabled = true;
            submitButton.innerHTML = '<i class="bi bi-hourglass-split"></i> Creating...';

            const response = await fetch("/api/roles/create", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    name: name,
                    description: roleDescription
                })
            });

            const result = await response.json().catch(() => null);

            if (!response.ok) {
                throw new Error(
                    result?.message ||
                    result?.Message ||
                    "Failed to create role. Please try again."
                );
            }

            await Swal.fire({
                title: "Success!",
                text: result?.message || result?.Message || "Role created successfully.",
                icon: "success",
                confirmButtonText: "OK",
                confirmButtonColor: "#2563eb"
            });

            window.location.href = "/roles";

        } catch (error) {
            await Swal.fire({
                title: "Error!",
                text: error.message || "Something went wrong while creating the role.",
                icon: "error",
                confirmButtonText: "OK"
            });
        } finally {
            submitButton.disabled = false;
            submitButton.innerHTML = '<i class="bi bi-plus-circle"></i> Create Role';
        }
    });
});