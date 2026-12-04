document.addEventListener("DOMContentLoaded", function () {
    var shell = document.querySelector(".app-shell");
    var toggle = document.querySelector(".sidebar-toggle");
    var overlay = document.querySelector(".sidebar-overlay");

    if (toggle && shell) {
        toggle.addEventListener("click", function () {
            shell.classList.toggle("sidebar-open");
        });
    }

    if (overlay && shell) {
        overlay.addEventListener("click", function () {
            shell.classList.remove("sidebar-open");
        });
    }

    var hiddenSkills = document.getElementById("Skills");
    var tagInput = document.getElementById("skillInput");
    var tagsContainer = document.getElementById("skillsTags");
    var skills = [];

    function renderTags() {
        tagsContainer.innerHTML = "";

        skills.forEach(function (skill, index) {
            var chip = document.createElement("span");
            chip.className = "tag-chip";
            chip.textContent = skill;

            var remove = document.createElement("button");
            remove.type = "button";
            remove.className = "tag-remove";
            remove.dataset.index = index;
            remove.setAttribute("aria-label", "Remove " + skill);
            remove.textContent = "×";

            chip.appendChild(remove);
            tagsContainer.appendChild(chip);
        });

        tagsContainer.appendChild(tagInput);
    }

    function addSkill(value) {
        var skill = value.trim().replace(/,$/, "").trim();
        if (!skill) {
            return;
        }

        var exists = skills.some(function (item) {
            return item.toLowerCase() === skill.toLowerCase();
        });

        if (!exists) {
            skills.push(skill);
            renderTags();
        }

        tagInput.value = "";
    }

    if (hiddenSkills && tagInput && tagsContainer) {
        skills = hiddenSkills.value
            .split(",")
            .map(function (item) {
                return item.trim();
            })
            .filter(function (item) {
                return item.length > 0;
            });

        renderTags();

        tagInput.addEventListener("keydown", function (event) {
            if (event.key === "Enter" || event.key === ",") {
                event.preventDefault();
                addSkill(tagInput.value);
            }

            if (event.key === "Backspace" && !tagInput.value && skills.length > 0) {
                skills.pop();
                renderTags();
            }
        });

        tagInput.addEventListener("blur", function () {
            addSkill(tagInput.value);
        });

        tagsContainer.addEventListener("click", function (event) {
            var removeButton = event.target.closest(".tag-remove");
            if (!removeButton) {
                return;
            }

            skills.splice(Number(removeButton.dataset.index), 1);
            renderTags();
            tagInput.focus();
        });

        var createForm = document.querySelector("form[method='post']");
        if (createForm) {
            createForm.addEventListener("submit", function () {
                addSkill(tagInput.value);
                hiddenSkills.value = skills.join(", ");
            });
        }
    }

    var resumeInput = document.getElementById("ResumeFile");
    var dropzone = document.getElementById("resumeDropzone");
    var resumeName = document.getElementById("resumeName");

    function updateResumeName() {
        if (resumeName && resumeInput.files.length > 0) {
            resumeName.textContent = resumeInput.files[0].name;
        }
    }

    if (resumeInput && dropzone) {
        ["dragenter", "dragover"].forEach(function (eventName) {
            dropzone.addEventListener(eventName, function (event) {
                event.preventDefault();
                dropzone.classList.add("dragover");
            });
        });

        ["dragleave", "drop"].forEach(function (eventName) {
            dropzone.addEventListener(eventName, function (event) {
                event.preventDefault();
                dropzone.classList.remove("dragover");
            });
        });

        dropzone.addEventListener("drop", function (event) {
            var files = event.dataTransfer && event.dataTransfer.files;
            if (files && files.length > 0) {
                resumeInput.files = files;
                updateResumeName();
            }
        });

        resumeInput.addEventListener("change", updateResumeName);
    }
});
