document.addEventListener("DOMContentLoaded", function () {
    loadDepartments();
});

const employeeForm = document.getElementById("employeeCreateForm");
const createButton = document.getElementById("createEmployeeButton");
const imageInput = document.getElementById("image");
const imagePreview = document.getElementById("imagePreview");

const apiUrl = "/api/employee/create";

async function loadDepartments() {
    const departmentSelect = document.getElementById("departmentId");

    try {
        const response = await fetch("/api/department/active");

        if (!response.ok) {
            throw new Error("Failed to load departments.");
        }

        const departments = await response.json();

        departmentSelect.innerHTML = '<option value="">Select Department</option>';

        departments.forEach(department => {
            const option = document.createElement("option");

            option.value = department.departmentId;
            option.textContent = department.name;

            departmentSelect.appendChild(option);
        });

    } catch (error) {
        console.error(error);

        departmentSelect.innerHTML =
            '<option value="">Unable to load departments</option>';
    }
}

imageInput.addEventListener("change", function () {
    const file = this.files[0];

    if (!file) {
        imagePreview.innerHTML = '<i class="bi bi-person"></i>';
        return;
    }

    const allowedTypes = ["image/jpeg", "image/png", "image/webp"];

    if (!allowedTypes.includes(file.type)) {
        this.value = "";
        imagePreview.innerHTML = '<i class="bi bi-person"></i>';

        document.getElementById("imageError").textContent =
            "Please select a valid PNG, JPG or WEBP image.";

        return;
    }

    if (file.size > 5 * 1024 * 1024) {
        this.value = "";
        imagePreview.innerHTML = '<i class="bi bi-person"></i>';

        document.getElementById("imageError").textContent =
            "Image size must not exceed 5 MB.";

        return;
    }

    document.getElementById("imageError").textContent = "";

    const reader = new FileReader();

    reader.onload = function (e) {
        imagePreview.innerHTML =
            `<img src="${e.target.result}" alt="Employee Preview">`;
    };

    reader.readAsDataURL(file);
});

employeeForm.addEventListener("submit", async function (e) {
    e.preventDefault();

    if (!employeeForm.checkValidity()) {
        employeeForm.reportValidity();
        return;
    }

    const result = await Swal.fire({
        title: "Create Employee?",
        text: "Are you sure you want to add this employee?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Yes, Create Employee",
        cancelButtonText: "Cancel",
        confirmButtonColor: "#2563eb",
        cancelButtonColor: "#6b7280",
        reverseButtons: true
    });

    if (!result.isConfirmed) {
        return;
    }

    const formData = new FormData(employeeForm);

    const photo = imageInput.files[0];

    if (photo) {
        formData.append("Photo", photo);
    }

    try {
        createButton.disabled = true;

        createButton.innerHTML =
            '<span class="spinner-border spinner-border-sm me-2"></span>Creating...';

        const response = await fetch(apiUrl, {
            method: "POST",
            body: formData
        });

        const data = await response.json();

        if (!response.ok) {
            throw new Error(data.message || "Failed to create employee.");
        }

        await Swal.fire({
            title: "Success!",
            text: data.message || "Employee created successfully.",
            icon: "success",
            confirmButtonText: "Continue",
            confirmButtonColor: "#2563eb"
        });

        window.location.href = "/Employee/Index";

    } catch (error) {
        await Swal.fire({
            title: "Error!",
            text: error.message || "Something went wrong.",
            icon: "error",
            confirmButtonText: "OK"
        });

    } finally {
        createButton.disabled = false;

        createButton.innerHTML =
            '<i class="bi bi-person-plus"></i> Create Employee';
    }
});