async function loadDepartments(id) {

    let selectDepartment = document.getElementById("departmentId");

    try {
        let response = await fetch('/api/department/');

        if (!response.ok) {
            throw new Error("Failed to load departments");
        }

        let departments = await response.json();

        if (departments.length > 0) {
            departments.forEach(department => {
                let option = document.createElement("option");

                option.value = department.departmentId;
                option.textContent = department.name;

                if(id!=null && id===department.departmentId)
                    option.selected = true;

                selectDepartment.appendChild(option);
            });
        }
    } catch (error) {
        console.error(error);
    }
}

function validateForm() {
    let errors = [];

    let departmentId = document.getElementById("departmentId").value;
    let name = document.getElementById("teamName").value;

    if (departmentId.trim() === "" || parseInt(departmentId) <= 0) {
        errors.push("Please select a valid department.");
    }

    if (name.trim() === "") {
        errors.push("Please enter a valid team name.");
    }

    return errors;
}

