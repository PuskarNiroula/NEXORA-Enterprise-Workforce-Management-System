
document.addEventListener("DOMContentLoaded", function () {

    const departmentId = document.getElementById("departmentId").value;
    const form = document.getElementById("departmentEditForm");
    const departmentName = document.getElementById("departmentName");
    const nameError = document.getElementById("departmentNameError");
    const formMessage = document.getElementById("formMessage");
    const updateButton = document.getElementById("updateDepartmentButton");

    async function loadDepartment() {
        try {
            const response = await fetch(`/api/department/${departmentId}`);

            if (!response.ok) {
                throw new Error("Failed to load department.");
            }

            const data = await response.json();

            departmentName.value = data.name;

        } catch (error) {
            formMessage.textContent = error.message;
            formMessage.className = "form-message error";
        }
    }

    form.addEventListener("submit", async function (e) {
        e.preventDefault();

        nameError.textContent = "";
        formMessage.textContent = "";

        const name = departmentName.value.trim();

        if (!name) {
            nameError.textContent = "Department name is required.";
            return;
        }

        updateButton.disabled = true;

        try {
            const response = await fetch(`/api/department/${departmentId}/update`, {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    DepartmentId: String(departmentId),
                    Name: name
                })
            });

            const result = await response.text();

            if (!response.ok) {
                throw new Error(result || "Failed to update department.");
            }

            formMessage.textContent = "Department updated successfully.";
            formMessage.className = "form-message success";

        } catch (error) {
            formMessage.textContent = error.message;
            formMessage.className = "form-message error";
        } finally {
            updateButton.disabled = false;
        }
    });

    loadDepartment();
});
