const API = "/api/tasks";

const form = document.querySelector("#task-form");
const list = document.querySelector("#task-list");
const titleInput = document.querySelector("#title");
const descriptionInput = document.querySelector("#description");
const categoryInput = document.querySelector("#category");
const projectInput = document.querySelector("#project-name");
const subjectInput = document.querySelector("#subject-name");
const priorityInput = document.querySelector("#priority");
const dueDateInput = document.querySelector("#due-date");
const notesInput = document.querySelector("#notes");
const filterButtons = document.querySelectorAll("#filters button");

let allTasks = [];
let currentFilter = "all";

function showMessage(text) {
    document.querySelector("#message").textContent = text;
}

function toDateValue(value) {
    return value ? value.substring(0, 10) : null;
}

function isOverdue(task) {
    if (!task.dueDate || task.isCompleted) return false;
    const today = new Date().toISOString().substring(0, 10);
    return toDateValue(task.dueDate) < today;
}

function updateCategoryFields() {
    projectInput.classList.toggle("hidden", categoryInput.value !== "Work");
    subjectInput.classList.toggle("hidden", categoryInput.value !== "Study");
}

function toUpdateBody(task, changes) {
    return {
        title: task.title,
        description: task.description,
        isCompleted: task.isCompleted,
        priority: task.priority,
        dueDate: toDateValue(task.dueDate),
        category: task.category,
        projectName: task.projectName,
        subjectName: task.subjectName,
        notes: task.notes,
        ...changes
    };
}

async function loadTasks() {
    try {
        const response = await fetch(API);
        if (!response.ok) {
            throw new Error(`API error: ${response.status}`);
        }
        allTasks = await response.json();   // TaskDto[]
        renderTasks();
        showMessage("");
    } catch (error) {
        console.error(error);
        showMessage("Could not load tasks. Is the API running?");
    }
}

function renderTasks() {
    list.innerHTML = "";                  // clear old items

    let tasks = allTasks;
    if (currentFilter === "pending") tasks = tasks.filter(t => !t.isCompleted);
    if (currentFilter === "completed") tasks = tasks.filter(t => t.isCompleted);
    if (currentFilter === "Work" || currentFilter === "Study") tasks = tasks.filter(t => t.category === currentFilter);

    if (tasks.length === 0) {
        const empty = document.createElement("li");
        empty.textContent = "No tasks here.";
        list.appendChild(empty);
        return;
    }

    for (const task of tasks) {
        const li = document.createElement("li");
        if (task.isCompleted) li.classList.add("done");
        if (isOverdue(task)) li.classList.add("overdue");

        const checkbox = document.createElement("input");
        checkbox.type = "checkbox";
        checkbox.checked = task.isCompleted;
        checkbox.addEventListener("change", () => updateTask(task));

        const body = document.createElement("div");
        body.className = "body";

        const title = document.createElement("div");
        title.className = "title";
        title.textContent = task.title;

        const priority = document.createElement("span");
        priority.className = `badge ${task.priority}`;
        priority.textContent = task.priority;
        title.appendChild(priority);

        if (task.category !== "Other") {
            const category = document.createElement("span");
            category.className = `badge cat-${task.category}`;
            category.textContent = task.category === "Work"
                ? `Work · ${task.projectName}`
                : `Study · ${task.subjectName}`;
            title.appendChild(category);
        }
        body.appendChild(title);

        if (task.description) {
            const desc = document.createElement("div");
            desc.className = "desc";
            desc.textContent = task.description;
            body.appendChild(desc);
        }

        if (task.dueDate) {
            const due = document.createElement("div");
            due.className = "meta due";
            due.textContent = `Due: ${toDateValue(task.dueDate)}` + (isOverdue(task) ? " (overdue)" : "");
            body.appendChild(due);
        }

        const notesBox = document.createElement("details");
        notesBox.className = "notes";
        const summary = document.createElement("summary");
        summary.textContent = task.notes ? "Notes ✎" : "Add notes";
        const notesText = document.createElement("textarea");
        notesText.rows = 2;
        notesText.value = task.notes ?? "";
        const saveNotes = document.createElement("button");
        saveNotes.type = "button";
        saveNotes.textContent = "Save notes";
        saveNotes.addEventListener("click", () => saveTaskNotes(task.id, notesText.value));
        notesBox.append(summary, notesText, saveNotes);
        if (task.notes) {
            const preview = document.createElement("div");
            preview.className = "notes-preview";
            preview.textContent = task.notes;
            body.appendChild(preview);
        }
        body.appendChild(notesBox);

        const del = document.createElement("button");
        del.type = "button";
        del.className = "delete";
        del.textContent = "Delete";
        del.addEventListener("click", () => deleteTask(task.id));

        li.append(checkbox, body, del);
        list.appendChild(li);
    }
}

async function addTask() {
    const title = titleInput.value.trim();
    if (!title) {
        showMessage("Please enter a task title.");
        return false;
    }

    try {
        const response = await fetch(API, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                title,
                description: descriptionInput.value.trim() || null,
                priority: priorityInput.value,
                dueDate: dueDateInput.value || null,
                category: categoryInput.value,
                projectName: projectInput.value.trim() || null,
                subjectName: subjectInput.value.trim() || null,
                notes: notesInput.value.trim() || null
            })
        });

        if (!response.ok) {
            showMessage(await response.text());
            return false;
        }

        await loadTasks();                      // refresh the UI
        return true;
    } catch (error) {
        console.error(error);
        showMessage("Could not add the task.");
        return false;
    }
}

async function updateTask(task) {
    try {
        const response = await fetch(`${API}/${task.id}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(toUpdateBody(task, {
                isCompleted: !task.isCompleted   // toggle
            }))
        });

        if (!response.ok) {
            showMessage(await response.text() || `Update failed: ${response.status}`);
            return;
        }
        await loadTasks();
    } catch (error) {
        console.error(error);
        showMessage("Could not update the task.");
    }
}

async function saveTaskNotes(id, notes) {
    try {
        const response = await fetch(`${API}/${id}/notes`, {
            method: "PATCH",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ notes: notes.trim() || null })
        });

        if (!response.ok) {
            showMessage(`Saving notes failed: ${response.status}`);
            return;
        }
        await loadTasks();
    } catch (error) {
        console.error(error);
        showMessage("Could not save the notes.");
    }
}

async function deleteTask(id) {
    if (!confirm("Delete this task?")) return;

    try {
        const response = await fetch(`${API}/${id}`, { method: "DELETE" });
        if (!response.ok) {
            showMessage(`Delete failed: ${response.status}`);
            return;
        }
        await loadTasks();                    // refresh the UI
    } catch (error) {
        console.error(error);
        showMessage("Could not delete the task.");
    }
}

form.addEventListener("submit", async (event) => {
    event.preventDefault();          // no page reload
    if (await addTask()) {
        form.reset();
        updateCategoryFields();
    }
});

categoryInput.addEventListener("change", updateCategoryFields);

for (const button of filterButtons) {
    button.addEventListener("click", () => {
        currentFilter = button.dataset.filter;
        filterButtons.forEach(b => b.classList.toggle("active", b === button));
        renderTasks();
    });
}

document.addEventListener("DOMContentLoaded", loadTasks);
