
const positionId = window.location.pathname.split('/').filter(Boolean).pop();

document.addEventListener("DOMContentLoaded", async () => {
    await getPosition();
});

$(document).on("submit", "#designationEditForm", async function (e) {
    e.preventDefault();

    const result = await Swal.fire({
        icon: "warning",
        title: "Are you sure?",
        text: "Do you want to update this designation?",
        showCancelButton: true,
        confirmButtonText: "Yes, update"
    });

    if (result.isConfirmed) {
        await submitPosition();
    }
});

async function getPosition() {
    if (!positionId || isNaN(Number(positionId))) {
        Swal.fire({
            icon: "warning",
            text: "Position ID missing or invalid."
        });
        return;
    }

    try {
        const response = await fetch(`/api/position/${positionId}/get`);

        if (!response.ok) {
            throw new Error("Unable to load designation details.");
        }

        const result = await response.json();
        const data = result.data ?? result;

        document.getElementById("designationId").value =
            data.positionId ?? data.PositionId ?? positionId;

        document.getElementById("designationName").value =
            data.name ?? data.Name ?? "";

        document.getElementById("designationDescription").value =
            data.description ?? data.Description ?? "";

    } catch (error) {
        Swal.fire({
            icon: "error",
            text: error.message || "Something went wrong while loading designation."
        });
    }
}

async function submitPosition() {
    const name = document.getElementById("designationName").value.trim();
    const description = document.getElementById("designationDescription").value.trim();
    const button = document.getElementById("updateDesignationButton");

    if (!positionId || isNaN(Number(positionId))) {
        Swal.fire({
            icon: "warning",
            text: "Position ID missing or invalid."
        });
        return;
    }

    if (!name) {
        Swal.fire({
            icon: "warning",
            text: "Please enter a designation name."
        });
        return;
    }

    button.disabled = true;

    try {
        const response = await fetch(`/api/position/${positionId}/update`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
                "Accept": "application/json"
            },
            body: JSON.stringify({
                PositionId: Number(positionId),
                Name: name,
                Description: description
            })
        });

        const result = await response.json().catch(() => ({}));

        if (!response.ok) {
            throw new Error(
                result.message ??
                result.Message ??
                "Something went wrong. Please try again."
            );
        }

        await Swal.fire({
            icon: "success",
            text: "Designation updated successfully."
        });

        window.location.href = "/designations";

    } catch (error) {
        Swal.fire({
            icon: "error",
            text: error.message || "Unable to update designation."
        });
    } finally {
        button.disabled = false;
    }
}
