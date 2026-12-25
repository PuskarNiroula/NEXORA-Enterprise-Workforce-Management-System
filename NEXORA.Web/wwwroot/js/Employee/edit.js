document.addEventListener("DOMContentLoaded", function () {

    const employeeId = window.location.pathname.split("/").filter(Boolean).pop();

    const form = document.getElementById("employeeEditForm");
    const employeeIdInput = document.getElementById("employeeId");

    const fullName = document.getElementById("fullName");
    const employeeCode = document.getElementById("employeeCode");
    const workEmail = document.getElementById("workEmail");
    const personalEmail = document.getElementById("personalEmail");
    const dob = document.getElementById("dob");
    const gender = document.getElementById("gender");
    const image = document.getElementById("image");
    const imagePreview = document.getElementById("imagePreview");

    const formMessage = document.getElementById("formMessage");
    const updateButton = document.getElementById("updateEmployeeButton");

    const fields = [
        "fullName",
        "employeeCode",
        "workEmail",
        "personalEmail",
        "dob",
        "gender",
        "image"
    ];

    async function loadEmployee() {
        try {
            const response = await fetch(`/api/employee/${encodeURIComponent(employeeId)}`);

            if (!response.ok) {
                throw new Error("Failed to load employee.");
            }

            const data = await response.json();

            employeeIdInput.value = data.employeeId ?? employeeId;
            fullName.value = data.fullName ?? "";
            employeeCode.value = data.employeeCode ?? "";
            workEmail.value = data.workEmail ?? "";
            personalEmail.value = data.personalEmail ?? "";
            dob.value = data.dob && data.dob !== "0001-01-01"
                ? data.dob.split("T")[0]
                : "";
            gender.value = data.gender ?? "";

            if (data.photo) {
                imagePreview.innerHTML = `
<img src="${escapeHtml(data.photo)}"
alt="Employee Photo"
class="employee-preview-img" />
    `;
            }

        } catch (error) {
            formMessage.textContent = error.message;
            formMessage.className = "form-message error";
        }
    }

    image.addEventListener("change", function () {
        const file = this.files[0];

        if (!file) return;

        if (!file.type.startsWith("image/")) {
            document.getElementById("imageError").textContent = "Please select a valid image.";
            this.value = "";
            return;
        }

        document.getElementById("imageError").textContent = "";

        const reader = new FileReader();

        reader.onload = function (e) {
            imagePreview.innerHTML = `
    <img src="${e.target.result}"
alt="Employee Preview"
class="employee-preview-img" />
    `;
        };

        reader.readAsDataURL(file);
    });

    form.addEventListener("submit", async function (e) {
        e.preventDefault();

        fields.forEach(field => {
            const error = document.getElementById(`${field}Error`);
            if (error) error.textContent = "";
        });

        formMessage.textContent = "";

        const name = fullName.value.trim();
        const code = employeeCode.value.trim();
        const email = workEmail.value.trim();

        let hasError = false;

        if (!name) {
            document.getElementById("fullNameError").textContent = "Full name is required.";
            hasError = true;
        }

        if (!code) {
            document.getElementById("employeeCodeError").textContent = "Employee code is required.";
            hasError = true;
        }

        if (!email) {
            document.getElementById("workEmailError").textContent = "Work email is required.";
            hasError = true;
        }

        if (hasError) return;

        const confirmation = await Swal.fire({
            title: "Are you sure?",
            text: "Do you want to update this employee?",
            icon: "question",
            showCancelButton: true,
            confirmButtonText: "Yes, update",
            cancelButtonText: "Cancel",
            reverseButtons: true
        });

        if (!confirmation.isConfirmed) return;

        updateButton.disabled = true;

        try {
            const formData = new FormData();

            formData.append("EmployeeId", employeeId);
            formData.append("FullName", name);
            formData.append("EmployeeCode", code);
            formData.append("WorkEmail", email);
            formData.append("PersonalEmail", personalEmail.value.trim());
            formData.append("Dob", dob.value);
            formData.append("Gender", gender.value);

            if (image.files.length > 0) {
                formData.append("Photo", image.files[0]);
            }

            const response = await fetch(`/api/employee/${encodeURIComponent(employeeId)}/update`, {
                method: "PUT",
                body: formData
            });

            const result = await response.text();

            if (!response.ok) {
                throw new Error(result || "Failed to update employee.");
            }

            formMessage.textContent = "Employee updated successfully.";
            formMessage.className = "form-message success";

            await Swal.fire({
                title: "Success!",
                text: result || "Employee updated successfully.",
                icon: "success",
                confirmButtonText: "OK"
            });

        } catch (error) {
            formMessage.textContent = error.message;
            formMessage.className = "form-message error";

            await Swal.fire({
                title: "Update Failed!",
                text: error.message,
                icon: "error",
                confirmButtonText: "OK"
            });

        } finally {
            updateButton.disabled = false;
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

    loadEmployee();
});