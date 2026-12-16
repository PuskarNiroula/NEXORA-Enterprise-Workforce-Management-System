
$(document).on('submit', '#designationCreateForm', async function (e) {
    e.preventDefault();

    let btn = document.getElementById("createDesignationButton");

    btn.disabled = true;
    btn.innerText = "Creating...";

    try {
        await submitCreateForm();
    } catch (error) {
        Swal.fire({
            icon: "error",
            title: "Error",
            text: error.message || "Something went wrong."
        });
    } finally {
        btn.disabled = false;
        btn.innerHTML = '<i class="bi bi-plus-circle"></i> Create Designation';
    }
});

async function submitCreateForm() {

    let name = document.getElementById("designationName").value.trim();
    let description = document.getElementById("designationDescription").value.trim();

    if (name === "")
        throw new Error("Please enter a designation name.");

    let confirmation = await Swal.fire({
        icon: "warning",
        title: "Are you sure?",
        text: "Do you want to create this designation?",
        showCancelButton: true,
        confirmButtonText: "Yes, Create"
    });

    if (!confirmation.isConfirmed)
        return;

    let response = await fetch('/api/position/create', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify({
            Name: name,
            Description: description
        })
    });

    let result = await response.json();

    if (!response.ok)
        throw new Error(result.message || result.title || "Something went wrong.");

    await Swal.fire({
        icon: "success",
        title: "Success",
        text: result.message || "Designation created successfully."
    });

    window.location.href = "/designations";
}

