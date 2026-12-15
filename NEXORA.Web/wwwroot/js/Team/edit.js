const teamId = window.location.pathname.split('/').pop();

$(document).ready(async function () {
    await loadTeam();
});

async function loadTeam() {
    const teamName = document.getElementById('teamName');

    try {
        const response = await fetch('/api/team/Get/' + teamId);

        if (!response.ok) {
            throw new Error("Failed to load team.");
        }

        const team = await response.json();

        teamName.value = team.teamName ?? team.TeamName ?? "";

        await loadDepartments(team.departmentId ?? team.DepartmentId);

    } catch (error) {
        console.error(error);
        Swal.fire("Error", error.message, "error");
    }
}

$(document).on('submit', async function (e) {
    e.preventDefault();

    const errors = validateForm();

    if (errors.length > 0) {
        Swal.fire({
            icon: "warning",
            title: "Validation Error",
            text: errors.join("\n")
        });
        return;
    }

    const teamName = document.getElementById('teamName').value;
    const departmentId = document.getElementById('departmentId').value;

    const result = await Swal.fire({
        title: "Are you sure?",
        icon: "warning",
        text: "This will update the team...",
        showCancelButton: true,
        confirmButtonText: "Yes, update"
    });

    if (!result.isConfirmed) return;

    const updateBtn = document.getElementById('updateTeamButton');

    updateBtn.disabled = true;
    updateBtn.innerHTML = 'Updating.....';

    try {
        const response = await fetch('/api/team/Update/' + teamId, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                Name: teamName,
                DepartmentId: departmentId,
                TeamId: teamId
            })
        });

        const data = await response.json();

        if (response.ok) {
            await Swal.fire({
                icon: "success",
                title: "Success",
                text: data.message ?? "Team updated successfully."
            });

            window.location.href = '/team';
        } else {
            throw new Error(data.message ?? "Something went wrong.");
        }

    } catch (error) {
        Swal.fire({
            icon: "error",
            title: "Error",
            text: error.message
        });

        updateBtn.disabled = false;
        updateBtn.innerHTML = 'Update Team';
    }
});


