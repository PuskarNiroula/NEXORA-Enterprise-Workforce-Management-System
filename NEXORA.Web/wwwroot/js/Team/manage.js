const manager = document.getElementById("teamManager");
const teamId = Number(manager.dataset.teamId);
const membersBody = document.getElementById("teamMembersBody");
const addMemberDialog = document.getElementById("addMemberDialog");
const changeLeadDialog = document.getElementById("changeLeadDialog");

let teamMembers = [];
let currentTeam = null;

async function requestJson(url, options = {}) {
    const response = await fetch(url, {
        credentials: "same-origin",
        ...options,
        headers: {
            "Accept": "application/json",
            ...(options.body ? { "Content-Type": "application/json" } : {}),
            ...options.headers
        }
    });

    const responseText = await response.text();
    let result = null;
    if (responseText) {
        try {
            result = JSON.parse(responseText);
        } catch {
            result = responseText;
        }
    }

    if (!response.ok) {
        throw new Error(
            result?.message ??
            result?.title ??
            (typeof result === "string" ? result : "The request could not be completed.")
        );
    }

    return result;
}

async function loadTeam() {
    const team = await requestJson(`/api/team/Get/${encodeURIComponent(teamId)}`);
    currentTeam = team;
    document.getElementById("teamName").textContent =
        team.teamName ?? team.TeamName ?? "Team";
    document.getElementById("teamDetails").textContent =
        `${team.departmentName ?? team.DepartmentName ?? "Department"} · ${team.status ?? team.Status ?? ""}`;
}

async function loadMembers() {
    membersBody.innerHTML = '<tr><td colspan="5" class="team-state">Loading team members...</td></tr>';

    try {
        teamMembers = await requestJson(`/api/team-member/${encodeURIComponent(teamId)}`);
        renderMembers();
    } catch (error) {
        membersBody.innerHTML = `
            <tr>
                <td colspan="5" class="team-state">
                    <p>Unable to load team members: ${escapeHtml(error.message)}</p>
                    <button type="button" class="team-button team-button-secondary" id="retryMembersButton">Try again</button>
                </td>
            </tr>`;
        document.getElementById("retryMembersButton").addEventListener("click", loadMembers);
    }
}

function renderMembers() {
    const hasLead = teamMembers.some(member => member.teamRole === "Team Lead");
    const addButton = document.getElementById("addMemberButton");
    const changeLeadButton = document.getElementById("changeLeadButton");
    addButton.disabled = !currentTeam;
    changeLeadButton.disabled = !hasLead || teamMembers.length < 2;
    addButton.textContent = hasLead ? "Add Member" : "Add Team Lead";

    document.getElementById("memberCount").textContent =
        `${teamMembers.length} ${teamMembers.length === 1 ? "member" : "members"}`;

    if (teamMembers.length === 0) {
        membersBody.innerHTML = `
            <tr><td colspan="5" class="team-state">
                This team has no members. The first employee added will become its Team Lead.
            </td></tr>`;
        return;
    }

    membersBody.innerHTML = teamMembers.map(member => {
        const employeeId = member.employeeId ?? member.EmployeeId;
        const employeeName = member.employeeName ?? member.EmployeeName ?? "";
        const email = member.email ?? member.Email;
        const role = member.teamRole ?? member.TeamRole ?? "Member";
        const isLead = role === "Team Lead";
        const hasReplacement = teamMembers.some(candidate =>
            (candidate.employeeId ?? candidate.EmployeeId) !== employeeId);

        const actions = isLead
            ? `<button type="button"
                       class="team-row-action team-row-action-danger"
                       data-action="remove-lead"
                       data-employee-id="${escapeHtml(employeeId)}"
                       ${hasReplacement ? "" : "disabled title=\"Add another member before removing the Team Lead.\""}>
                    Change &amp; Remove
               </button>`
            : `<button type="button"
                       class="team-row-action team-row-action-danger"
                       data-action="remove-member"
                       data-employee-id="${escapeHtml(employeeId)}">
                    Remove
               </button>`;

        return `<tr>
            <td>${escapeHtml(employeeId)}</td>
            <td>${escapeHtml(employeeName)}</td>
            <td>${escapeHtml(email || "—")}</td>
            <td><span class="team-role-badge">${escapeHtml(role)}</span></td>
            <td><div class="team-row-actions">${actions}</div></td>
        </tr>`;
    }).join("");

    membersBody.querySelectorAll("[data-action]").forEach(button => {
        button.addEventListener("click", () => {
            if (button.dataset.action === "remove-member") {
                removeMember(button.dataset.employeeId);
            } else {
                openRemoveLeadDialog(button.dataset.employeeId);
            }
        });
    });
}

async function openAddMemberDialog() {
    const hasLead = teamMembers.some(member => member.teamRole === "Team Lead");
    const select = document.getElementById("availableEmployees");
    const submit = document.getElementById("saveMemberButton");

    document.getElementById("addMemberTitle").textContent =
        hasLead ? "Add Team Member" : "Select the Team Lead";
    document.getElementById("addMemberHint").textContent = hasLead
        ? "Only active employees who are not assigned to a team are listed."
        : "The first employee added to an empty team becomes its Team Lead.";
    submit.textContent = hasLead ? "Add Member" : "Assign Team Lead";
    submit.disabled = true;
    select.innerHTML = '<option value="">Loading employees...</option>';
    addMemberDialog.showModal();

    try {
        const employees = await requestJson("/api/team-member/available");
        select.innerHTML = '<option value="">Select an employee</option>';

        employees.forEach(employee => {
            const option = document.createElement("option");
            option.value = employee.employeeId ?? employee.EmployeeId;
            option.textContent =
                `${employee.employeeName ?? employee.EmployeeName}` +
                `${employee.email ?? employee.Email ? ` · ${employee.email ?? employee.Email}` : ""}`;
            select.appendChild(option);
        });

        if (employees.length === 0) {
            select.innerHTML = '<option value="">No eligible employees available</option>';
        }

        submit.disabled = employees.length === 0;
    } catch (error) {
        select.innerHTML = '<option value="">Unable to load employees</option>';
        notify("Unable to load employees", error.message, "error");
    }
}

async function addMember(event) {
    event.preventDefault();
    const employeeId = document.getElementById("availableEmployees").value;
    if (!employeeId) return;

    const submit = document.getElementById("saveMemberButton");
    submit.disabled = true;
    try {
        const result = await requestJson(`/api/team-member/${encodeURIComponent(teamId)}`, {
            method: "POST",
            body: JSON.stringify({ employeeId })
        });
        addMemberDialog.close();
        await refreshMembers();
        notify("Success", result.message ?? "Employee added to the team.", "success");
    } catch (error) {
        notify("Unable to add employee", error.message, "error");
    } finally {
        submit.disabled = false;
    }
}

function openChangeLeadDialog(removeCurrentLeadId = null) {
    const candidates = teamMembers.filter(member =>
        (member.employeeId ?? member.EmployeeId) !== removeCurrentLeadId &&
        (removeCurrentLeadId || (member.teamRole ?? member.TeamRole) !== "Team Lead"));
    const select = document.getElementById("teamLeadCandidates");
    select.innerHTML = "";

    candidates.forEach(member => {
        const option = document.createElement("option");
        option.value = member.employeeId ?? member.EmployeeId;
        option.textContent = member.employeeName ?? member.EmployeeName;
        select.appendChild(option);
    });

    return candidates.length > 0;
}

function showChangeLeadDialog() {
    if (!openChangeLeadDialog()) {
        notify("No eligible members", "Add another member before changing the Team Lead.", "warning");
        return;
    }

    document.getElementById("changeLeadTitle").textContent = "Change Team Lead";
    document.getElementById("changeLeadHint").textContent =
        "The current Team Lead will become a regular Member.";
    changeLeadDialog.dataset.removeLeadId = "";
    changeLeadDialog.showModal();
}

function openRemoveLeadDialog(teamLeadId) {
    if (!openChangeLeadDialog(teamLeadId)) {
        notify("Cannot remove Team Lead", "Add another member before replacing and removing the Team Lead.", "warning");
        return;
    }

    document.getElementById("changeLeadTitle").textContent = "Replace and Remove Team Lead";
    document.getElementById("changeLeadHint").textContent =
        "Select a current member to become Team Lead. The previous lead will then be removed.";
    changeLeadDialog.dataset.removeLeadId = teamLeadId;
    changeLeadDialog.showModal();
}

async function saveTeamLead(event) {
    event.preventDefault();
    const employeeId = document.getElementById("teamLeadCandidates").value;
    if (!employeeId) return;

    const previousLeadId = changeLeadDialog.dataset.removeLeadId;
    const confirmation = previousLeadId
        ? await Swal.fire({
            title: "Replace and remove Team Lead?",
            text: "The selected member becomes Team Lead and the current Team Lead is removed.",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Replace and Remove",
            confirmButtonColor: "#dc3545"
        })
        : { isConfirmed: true };

    if (!confirmation.isConfirmed) return;

    const url = previousLeadId
        ? `/api/team-member/${encodeURIComponent(teamId)}/${encodeURIComponent(previousLeadId)}/remove-team-lead`
        : `/api/team-member/${encodeURIComponent(teamId)}/team-lead`;

    try {
        const result = await requestJson(url, {
            method: previousLeadId ? "POST" : "PUT",
            body: JSON.stringify({ employeeId })
        });
        changeLeadDialog.close();
        await refreshMembers();
        notify("Success", result.message ?? "Team Lead updated.", "success");
    } catch (error) {
        notify("Unable to update Team Lead", error.message, "error");
    }
}

async function removeMember(employeeId) {
    const member = teamMembers.find(item =>
        (item.employeeId ?? item.EmployeeId) === employeeId);
    const confirmation = await Swal.fire({
        title: "Remove team member?",
        text: `Remove ${member?.employeeName ?? member?.EmployeeName ?? "this employee"} from the team?`,
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Remove",
        confirmButtonColor: "#dc3545"
    });

    if (!confirmation.isConfirmed) return;

    try {
        const result = await requestJson(
            `/api/team-member/${encodeURIComponent(teamId)}/${encodeURIComponent(employeeId)}`,
            { method: "DELETE" });
        await refreshMembers();
        notify("Success", result.message ?? "Employee removed from the team.", "success");
    } catch (error) {
        notify("Unable to remove employee", error.message, "error");
    }
}

async function refreshMembers() {
    await loadMembers();
}

function notify(title, text, icon) {
    return Swal.fire({
        title,
        text,
        icon,
        confirmButtonColor: "#2563eb"
    });
}

function escapeHtml(value) {
    return String(value ?? "").replace(/[&<>"']/g, character => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[character]);
}

document.getElementById("addMemberButton").addEventListener("click", openAddMemberDialog);
document.getElementById("changeLeadButton").addEventListener("click", showChangeLeadDialog);
document.getElementById("addMemberForm").addEventListener("submit", addMember);
document.getElementById("changeLeadForm").addEventListener("submit", saveTeamLead);
document.querySelectorAll("[data-close-dialog]").forEach(button => {
    button.addEventListener("click", () => button.closest("dialog").close());
});

async function initializeTeamManager() {
    if (!Number.isInteger(teamId) || teamId < 1) {
        document.getElementById("teamName").textContent = "Invalid team";
        membersBody.innerHTML = '<tr><td colspan="5" class="team-state">A valid team ID is required.</td></tr>';
        return;
    }

    try {
        await loadTeam();
    } catch (error) {
        document.getElementById("teamName").textContent = "Unable to load team";
        document.getElementById("teamDetails").textContent = error.message;
        membersBody.innerHTML = `
            <tr>
                <td colspan="5" class="team-state">
                    Unable to load team information.
                    <button type="button" class="team-button team-button-secondary" id="retryTeamButton">Try again</button>
                </td>
            </tr>`;
        document.getElementById("retryTeamButton").addEventListener("click", initializeTeamManager);
        return;
    }

    document.getElementById("addMemberButton").disabled = false;
    await loadMembers();
}

initializeTeamManager();
