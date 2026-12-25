// The student list: loading, adding, editing and deleting without a page reload.
$(function () {
    var page = $("#students");
    var form = $("#StudentForm");
    var deleteId = null;

    // Server errors look like { message: "..." }; anything else gets a general text.
    function errorText(xhr) {
        return (xhr.responseJSON && xhr.responseJSON.message) || "Something went wrong. Please try again.";
    }

    // Values go in with .text(), so a name that contains HTML is shown and never run.
    function buildRow(student) {
        function cell(content) {
            return $("<td>").append(content);
        }

        function button(style, icon, label, onClick) {
            return $("<button type='button'>")
                .addClass("btn " + style)
                .attr("aria-label", label + " " + student.StudentName)
                .append($("<span aria-hidden='true'>").addClass("glyphicon " + icon))
                .on("click", onClick);
        }

        return $("<tr>").append(
            $("<td>").text(student.StudentID),
            $("<td>").text(student.StudentName || ""),
            $("<td>").text(student.Email || ""),
            $("<td>").text(student.DepartmentName || ""),
            cell(button("btn-warning", "glyphicon-edit", "Edit", function () { openEdit(student.StudentID); })),
            cell(button("btn-danger", "glyphicon-trash", "Delete", function () { openDelete(student); }))
        );
    }

    function loadStudents() {
        return $.getJSON(page.data("list-url"))
            .done(function (students) {
                $("#StudentRows").empty().append(students.map(buildRow));
                $("#PageMessage").text(students.length ? "" : "There are no students yet.");
            })
            .fail(function (xhr) {
                $("#PageMessage").text(errorText(xhr));
            });
    }

    function openForm(title, student) {
        form[0].reset();
        form.validate().resetForm();
        $("#StudentFormError").text("");
        $("#StudentDialogTitle").text(title);
        $("#StudentID").val(student ? student.StudentID : 0);

        if (student) {
            $("#StudentName").val(student.StudentName);
            $("#Email").val(student.Email);
            $("#DepartmentID").val(student.DepartmentID === null ? "" : student.DepartmentID);
        }

        $("#StudentDialog").modal("show");
    }

    function openEdit(studentId) {
        $.getJSON(page.data("get-url"), { studentId: studentId })
            .done(function (student) { openForm("Update Student Record", student); })
            .fail(function (xhr) { $("#PageMessage").text(errorText(xhr)); });
    }

    function openDelete(student) {
        deleteId = student.StudentID;
        $("#DeleteName").text(student.StudentName);
        $("#DeleteError").text("");
        $("#DeleteDialog").modal("show");
    }

    $("#AddStudent").on("click", function () {
        openForm("Add New Student", null);
    });

    form.on("submit", function (event) {
        event.preventDefault();
        if (!form.valid()) {
            return;
        }

        var save = form.find("button[type=submit]").prop("disabled", true);
        $.post(page.data("save-url"), form.serialize())
            .done(function () {
                $("#StudentDialog").modal("hide");
                loadStudents();
            })
            .fail(function (xhr) { $("#StudentFormError").text(errorText(xhr)); })
            .always(function () { save.prop("disabled", false); });
    });

    $("#ConfirmDelete").on("click", function () {
        $.post(page.data("delete-url"), {
            studentId: deleteId,
            __RequestVerificationToken: form.find("[name=__RequestVerificationToken]").val()
        })
            .done(function () {
                $("#DeleteDialog").modal("hide");
                loadStudents();
            })
            .fail(function (xhr) { $("#DeleteError").text(errorText(xhr)); });
    });

    loadStudents();
});
