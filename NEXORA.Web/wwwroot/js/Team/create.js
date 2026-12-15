$(document).ready( async function () {
    
    await loadDepartments();
    
    $('#teamCreateForm').on('submit', async function (e) {
        e.preventDefault();

        const submitBtn = document.getElementById("createTeamButton");

        let errors = validateForm();

        if (errors.length > 0) {
            Swal.fire({
                title: "Validation Error!",
                icon: "warning",
                html: errors.join("<br>")
            });
            return;
        }

        const departmentId = document.getElementById("departmentId").value;
        const name = document.getElementById("teamName").value.trim();

        const result = await Swal.fire({
            title: "Create Team?",
            text: "Are you sure you want to create this team?",
            icon: "question",
            showCancelButton: true,
            confirmButtonText: "Yes, Create",
            cancelButtonText: "Cancel",
            confirmButtonColor: "#2563eb"
        });

        if (!result.isConfirmed) {
            return;
        }

        submitBtn.disabled = true;

        try {
            const response = await fetch('/api/team/Store', {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    Name: name,
                    DepartmentId: departmentId,
                })
            });

            if (response.ok) {
                await Swal.fire({
                    title: "Success!",
                    icon: "success",
                    text: "Team Created Successfully!"
                });

                window.location.href = '/Team';
            } else {
                const error = await response.json().catch(() => null);

                Swal.fire({
                    title: "Error!",
                    icon: "error",
                    text: error?.message || "Failed to create team. Please try again."
                });

                submitBtn.disabled = false;
            }

        } catch (error) {
            Swal.fire({
                title: "Error!",
                icon: "error",
                text: "Something went wrong. Please try again."
            });

            submitBtn.disabled = false;
        }
    });

});


    

