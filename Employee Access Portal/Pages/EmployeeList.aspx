<%@ Page Language="VB"
    AutoEventWireup="false"
    CodeBehind="EmployeeList.aspx.vb"
    Inherits="Employee_Access_Portal.Pages.EmployeeList" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Employee List</title>

    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
        rel="stylesheet" />

    <style>
        .sortable {
            cursor: pointer;
            user-select: none;
            position: relative;
        }

        .sort-icon {
            display: inline-block;
            width: 12px;
            margin-left: 5px;
            opacity: 0;
            transition: .2s;
        }

        .sortable:hover .sort-icon {
            opacity: 1;
        }

        .sortable.asc .sort-icon,
        .sortable.desc .sort-icon {
            opacity: 1;
        }

            .sortable.asc .sort-icon::after {
                content: "▲";
                font-size: 10px;
            }

            .sortable.desc .sort-icon::after {
                content: "▼";
                font-size: 10px;
            }

        .sortable:hover:not(.asc):not(.desc) .sort-icon::after {
            content: "↕";
            font-size: 10px;
        }
    </style>
</head>

<body class="container mt-4">

    <!-- Employee Modal -->
    <div class="modal fade" id="employeeModal" tabindex="-1" aria-hidden="true">

        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable modal-md">
            <div class="modal-content">

                <div class="modal-header bg-primary text-white">

                    <h5 class="modal-title" id="modalTitle">Add Employee
                    </h5>

                    <button type="button"
                        class="btn-close btn-close-white"
                        data-bs-dismiss="modal">
                    </button>

                </div>

                <div class="modal-body">

                    <input type="hidden" id="hdnEmployeeId" value="0" />

                    <div class="mb-3">
                        <label class="form-label">Full Name</label>
                        <input type="text"
                            id="txtFullName"
                            class="form-control"
                            maxlength="100" />
                        <small id="errFullName" class="text-danger d-none"></small>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Email</label>
                        <input type="email"
                            id="txtEmail"
                            class="form-control"
                            maxlength="100" />
                        <small id="errEmail" class="text-danger d-none"></small>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Department</label>
                        <input type="text"
                            id="txtDepartment"
                            class="form-control"
                            maxlength="100" />
                        <small id="errDepartment" class="text-danger d-none"></small>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Job Title</label>
                        <input type="text"
                            id="txtJobTitle"
                            class="form-control"
                            maxlength="100" />
                        <small id="errJobTitle" class="text-danger d-none"></small>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Date Joined</label>
                        <input type="date"
                            id="txtDateJoined"
                            class="form-control" />
                        <small id="errDateJoined" class="text-danger d-none"></small>
                    </div>

                </div>

                <div class="modal-footer">

                    <button class="btn btn-secondary"
                        data-bs-dismiss="modal">
                        Cancel
                    </button>

                    <button class="btn btn-primary"
                        id="btnSaveEmployee">
                        Save
                    </button>

                </div>

            </div>

        </div>

    </div>

    <form id="form1" runat="server">

        <div class="d-flex justify-content-between align-items-center mb-3">

            <h2>Employee List</h2>

            <div>
                <button type="button"
                    class="btn btn-primary"
                    id="btnAddEmployee">
                    Add Employee
                </button>

                <a href="Logout.aspx" class="btn btn-danger">Logout
                </a>
            </div>

        </div>

        <input type="text"
            id="txtSearch"
            class="form-control mb-3"
            placeholder="Search by Name, Email or Department" />

        <div id="loading"
            class="text-center my-3"
            style="display: none;">

            <div class="spinner-border text-primary" role="status">
                <span class="visually-hidden">Loading...</span>
            </div>

        </div>

        <div id="error"
            class="alert alert-danger"
            style="display: none;">
        </div>

        <table id="employeeTable" class="table table-bordered table-striped">

            <thead class="table-dark">
                <tr>
                    <th class="sortable" data-column="EmployeeID">ID <span class="sort-icon"></span>
                    </th>

                    <th class="sortable" data-column="FullName">Name <span class="sort-icon"></span>
                    </th>

                    <th class="sortable" data-column="Email">Email <span class="sort-icon"></span>
                    </th>

                    <th class="sortable" data-column="Department">Department <span class="sort-icon"></span>
                    </th>

                    <th class="sortable" data-column="JobTitle">Job Title <span class="sort-icon"></span>
                    </th>

                    <th class="sortable" data-column="DateJoined">Date Joined <span class="sort-icon"></span>
                    </th>

                    <th>Edit</th>
                    <th>Delete</th>
                </tr>
            </thead>

            <tbody id="employeeBody">
            </tbody>

        </table>
        <div class="d-flex justify-content-between align-items-center mt-3">

            <div class="d-flex align-items-center">

                <span class="me-2">Show</span>

                <select id="ddlPageSize" class="form-select form-select-sm" style="width: 90px;">

                    <option value="5">5</option>
                    <option value="10" selected>10</option>
                    <option value="25">25</option>
                    <option value="50">50</option>

                </select>

                <span class="ms-2">entries</span>

            </div>

            <div id="lblPagingInfo"></div>

            <nav>
                <ul class="pagination pagination-sm mb-0" id="pagination"></ul>
            </nav>

        </div>

    </form>

    <script>

        var debounceTimer = null;
        var lastKeyword = "";
        var isLoading = false;

        var currentPage = 1;
        var pageSize = 10;

        var sortColumn = "EmployeeID";
        var sortDirection = "DESC";

        var totalRecords = 0;
        var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        var csrfToken = '<%= Session("CSRFToken") %>';

        $(document).ready(function () {
            var today = new Date().toISOString().split("T")[0];
            $("#txtDateJoined").attr("max", today);

            loadEmployees("");

            $("#txtSearch").on("input", function () {

                var keyword = $(this).val().trim();

                clearTimeout(debounceTimer);

                debounceTimer = setTimeout(function () {

                    if (keyword !== lastKeyword) {

                        lastKeyword = keyword;
                        loadEmployees(keyword);

                    }

                }, 300);

            });

        });

        function loadEmployees(keyword) {

            if (isLoading)
                return;

            isLoading = true;

            keyword = keyword.trim();

            $("#error").hide();

            $("#employeeTable").hide();

            $("#loading").fadeIn(150);

            $.ajax({

                url: "SearchEmployees.ashx",
                type: "GET",
                dataType: "json",
                data: {
                    keyword: keyword,
                    page: currentPage,
                    pageSize: pageSize,
                    sortColumn: sortColumn,
                    sortDirection: sortDirection
                },

                success: function (data) {

                    var rows = "";
                    totalRecords = data.TotalRecords;

                    $.each(data.Employees, function (i, emp) {

                        rows += "<tr>";

                        rows += "<td>" + emp.EmployeeID + "</td>";
                        rows += "<td>" + escapeHtml(emp.FullName) + "</td>";
                        rows += "<td>" + escapeHtml(emp.Email) + "</td>";
                        rows += "<td>" + escapeHtml(emp.Department) + "</td>";
                        rows += "<td>" + escapeHtml(emp.JobTitle) + "</td>";
                        rows += "<td>" + formatDate(emp.DateJoined) + "</td>";

                        rows += "<td>";
                        rows += "<button type='button' class='btn btn-warning btn-sm btn-edit' data-id='" + emp.EmployeeID + "'>Edit</button>";
                        rows += "</td>";

                        rows += "<td>";
                        rows += "<button class='btn btn-danger btn-sm' onclick='deleteEmployee(" + emp.EmployeeID + "); return false;'>Delete</button>";
                        rows += "</td>";

                        rows += "</tr>";

                    });

                    $("#employeeBody").html(rows);
                    var start = ((currentPage - 1) * pageSize) + 1;

                    var end = start + data.Employees.length - 1;

                    if (data.TotalRecords == 0) {

                        start = 0;
                        end = 0;

                    }

                    $("#lblPagingInfo").text(
                        "Showing " +
                        start +
                        " to " +
                        end +
                        " of " +
                        data.TotalRecords +
                        " employees"
                    );

                    $("#pagination").empty();

                    var totalPages = Math.ceil(data.TotalRecords / pageSize);

                    if (totalPages > 1) {

                        $("#pagination").append(
                            '<li class="page-item ' +
                            (currentPage == 1 ? "disabled" : "") +
                            '">' +
                            '<a class="page-link page-nav" data-page="' +
                            (currentPage - 1) +
                            '">Previous</a></li>'
                        );

                        for (var i = 1; i <= totalPages; i++) {

                            $("#pagination").append(
                                '<li class="page-item ' +
                                (currentPage == i ? "active" : "") +
                                '">' +
                                '<a class="page-link page-nav" data-page="' +
                                i +
                                '">' +
                                i +
                                '</a></li>'
                            );

                        }

                        $("#pagination").append(
                            '<li class="page-item ' +
                            (currentPage == totalPages ? "disabled" : "") +
                            '">' +
                            '<a class="page-link page-nav" data-page="' +
                            (currentPage + 1) +
                            '">Next</a></li>'
                        );

                    }

                    isLoading = false;

                    $("#loading").fadeOut(150, function () {

                        $("#employeeTable").fadeIn(150);

                    });

                },

                error: function (xhr) {

                    isLoading = false;

                    $("#loading").fadeOut(150);

                    if (xhr.status == 401) {

                        window.location = "Login.aspx";

                    } else {

                        $("#error")
                            .text(xhr.responseText)
                            .show();

                        $("#employeeTable").show();

                    }

                }

            });

        }

        function saveEmployee() {

            var employee = {

                EmployeeID: $("#hdnEmployeeId").val(),
                FullName: $("#txtFullName").val().trim(),
                Email: $("#txtEmail").val().trim(),
                Department: $("#txtDepartment").val().trim(),
                JobTitle: $("#txtJobTitle").val().trim(),
                DateJoined: $("#txtDateJoined").val()

            };

            $(".text-danger")
                .text("")
                .addClass("d-none");

            var isValid = true;

            if (employee.FullName === "") {

                $("#errFullName")
                    .text("Full Name is required.")
                    .removeClass("d-none");

                isValid = false;
            }

            if (employee.Email === "") {

                $("#errEmail")
                    .text("Email is required.")
                    .removeClass("d-none");

                isValid = false;
            }
            else if (!emailRegex.test(employee.Email)) {

                $("#errEmail")
                    .text("Please enter a valid email.")
                    .removeClass("d-none");

                isValid = false;
            }

            if (employee.Department === "") {

                $("#errDepartment")
                    .text("Department is required.")
                    .removeClass("d-none");

                isValid = false;
            }

            if (employee.JobTitle === "") {

                $("#errJobTitle")
                    .text("Job Title is required.")
                    .removeClass("d-none");

                isValid = false;
            }

            if (employee.DateJoined === "") {

                $("#errDateJoined")
                    .text("Date Joined is required.")
                    .removeClass("d-none");

                isValid = false;
            }

            if (!isValid)
                return;

            $.get("CheckEmail.ashx", {
                email: employee.Email,
                employeeId: employee.EmployeeID
            }, function (response) {

                if (response.exists) {

                    $("#errEmail")
                        .text("Email already exists.")
                        .removeClass("d-none");

                    return;
                }

                var url = employee.EmployeeID == 0
                    ? "SaveEmployee.ashx"
                    : "UpdateEmployee.ashx";
                console.log(employee);
                employee.csrfToken = csrfToken;

                $.ajax({
                    url: url,
                    type: "POST",
                    data: employee,
                    success: function () {
                        employeeModal.hide();
                        loadEmployees($("#txtSearch").val());
                    },
                    error: function (xhr) {
                        if (xhr.status === 401) {
                            window.location.href = "Login.aspx";
                            return;
                        }
                        $("#error").text(xhr.responseText).show();
                    }
                });

            }, "json");

        }

        function editEmployee(id) {

            clearForm();

            $.ajax({

                url: "GetEmployee.ashx",

                type: "GET",

                data: { id: id },

                success: function (emp) {

                    $("#modalTitle").text("Edit Employee");

                    $("#hdnEmployeeId").val(emp.EmployeeID);

                    $("#txtFullName").val(emp.FullName);

                    $("#txtEmail").val(emp.Email);

                    $("#txtDepartment").val(emp.Department);

                    $("#txtJobTitle").val(emp.JobTitle);

                    $("#txtDateJoined").val(convertJsonDate(emp.DateJoined));

                    employeeModal.show();

                },

                error: function () {
                    if (xhr.status === 401) {
                        window.location.href = "Login.aspx";
                        return;
                    }
                    alert("Unable to load employee.");

                }

            });

        }

        function convertJsonDate(value) {

            var ticks = parseInt(value.match(/\d+/)[0]);

            var d = new Date(ticks);

            var month = ("0" + (d.getMonth() + 1)).slice(-2);
            var day = ("0" + d.getDate()).slice(-2);

            return d.getFullYear() + "-" + month + "-" + day;

        }

        var deleteModal;
        var deleteEmployeeId = 0;
        function deleteEmployee(id) {

            deleteEmployeeId = id;

            deleteModal.show();
        }

        function escapeHtml(text) {

            return $("<div/>").text(text).html();

        }

        function formatDate(dateString) {

            if (!dateString)
                return "";

            // Extract milliseconds from "/Date(1783621800000)/"
            var ticks = parseInt(dateString.replace(/\/Date\((\d+)\)\//, "$1"));

            var date = new Date(ticks);

            var day = String(date.getDate()).padStart(2, '0');
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var year = date.getFullYear();

            return day + "/" + month + "/" + year;
        }

        var employeeModal;

        $(document).ready(function () {

            employeeModal = new bootstrap.Modal(document.getElementById("employeeModal"));
            deleteModal = new bootstrap.Modal(document.getElementById("deleteModal"));

            loadEmployees("");

            // Search
            $("#txtSearch").on("input", function () {

                var keyword = $(this).val().trim();

                clearTimeout(debounceTimer);

                debounceTimer = setTimeout(function () {

                    currentPage = 1;
                    loadEmployees(keyword);

                }, 300);

            });

            // Add
            $("#btnAddEmployee").click(function () {

                clearForm();

                $("#modalTitle").text("Add Employee");

                $("#hdnEmployeeId").val(0);

                employeeModal.show();

            });

            // Edit
            $("#employeeBody").on("click", ".btn-edit", function () {

                editEmployee($(this).data("id"));

            });

            // Save
            $("#btnSaveEmployee").click(function () {

                saveEmployee();

            });

            // Delete Confirm
            $("#btnConfirmDelete").click(function () {

                $.ajax({

                    url: "DeleteEmployee.ashx",
                    type: "POST",
                    data: {
                        id: deleteEmployeeId,
                        csrfToken: csrfToken
                    },

                    success: function () {

                        deleteModal.hide();

                        loadEmployees($("#txtSearch").val());

                    },

                    error: function (xhr) {
                        if (xhr.status === 401) {
                            window.location.href = "Login.aspx";
                            return;
                        }
                        alert(xhr.responseText);

                    }

                });

            });

            // Pagination
            $(document).on("click", ".page-nav", function (e) {

                e.preventDefault();

                if ($(this).parent().hasClass("disabled"))
                    return;

                currentPage = parseInt($(this).data("page"));

                loadEmployees($("#txtSearch").val());

            });

            // Sorting
            $(".sortable").click(function () {

                var column = $(this).data("column");

                if (sortColumn === column) {

                    sortDirection = sortDirection === "ASC"
                        ? "DESC"
                        : "ASC";

                }
                else {

                    sortColumn = column;
                    sortDirection = "ASC";

                }

                $(".sortable").removeClass("asc desc");

                $(this).addClass(sortDirection.toLowerCase());

                currentPage = 1;

                loadEmployees($("#txtSearch").val());

            });

            // Page Size
            $("#ddlPageSize").change(function () {

                pageSize = parseInt($(this).val());

                currentPage = 1;

                loadEmployees($("#txtSearch").val());

            });

        });
        function clearForm() {

            $("#hdnEmployeeId").val(0);

            $("#txtFullName").val("");
            $("#txtEmail").val("");
            $("#txtDepartment").val("");
            $("#txtJobTitle").val("");
            $("#txtDateJoined").val("");

            $(".text-danger").text("").addClass("d-none");

        }
    </script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
    <!-- Delete Confirmation Modal -->
    <div class="modal fade" id="deleteModal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header bg-danger text-white">
                    <h5 class="modal-title">Confirm Delete</h5>
                    <button type="button" class="btn-close btn-close-white"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body">
                    Are you sure you want to delete this employee?
                </div>

                <div class="modal-footer">
                    <button class="btn btn-secondary"
                        data-bs-dismiss="modal">
                        Cancel
                    </button>

                    <button class="btn btn-danger"
                        id="btnConfirmDelete">
                        Delete
                    </button>
                </div>
            </div>
        </div>
    </div>
</body>
</html>
