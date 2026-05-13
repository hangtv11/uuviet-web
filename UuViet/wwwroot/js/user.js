var users = [
    { id: 1, name: "Nguyễn Văn A", email: "a@gmail.com" },
    { id: 2, name: "Trần Thị B", email: "b@gmail.com" },
    { id: 3, name: "Lê Văn C", email: "c@gmail.com" },
    { id: 4, name: "Phạm Văn D", email: "d@gmail.com" },
    { id: 5, name: "Hoàng Thị E", email: "e@gmail.com" },
    { id: 6, name: "Bùi Văn F", email: "f@gmail.com" },
    { id: 7, name: "Đặng Văn G", email: "g@gmail.com" },
    { id: 8, name: "Vũ Thị H", email: "h@gmail.com" },
    { id: 9, name: "Ngô Văn I", email: "i@gmail.com" },
    { id: 10, name: "Dương Thị J", email: "j@gmail.com" }
];
var rowsPerPage = 5;
var currentPage = 1;

function renderTable(filteredUsers) {
    var start = (currentPage - 1) * rowsPerPage;
    var end = start + rowsPerPage;
    var paginatedUsers = filteredUsers.slice(start, end);
    var tableContent = "";
    for (var i = 0; i < paginatedUsers.length; i++) {
        tableContent += "<tr><td>" + paginatedUsers[i].id + "</td><td>" + paginatedUsers[i].name + "</td><td>" + paginatedUsers[i].email + "</td></tr>";
    }
    $("#userTableBody").html(tableContent);
    renderPagination(filteredUsers.length);
}

function renderPagination(totalUsers) {
    var totalPages = Math.ceil(totalUsers / rowsPerPage);
    var buttons = "";
    for (var i = 1; i <= totalPages; i++) {
        buttons += '<button class="page-btn" data-page="' + i + '">' + i + '</button>';
    }
    $("#pagination").html(buttons);
}

function changePage(page) {
    currentPage = page;
    filterUsers();
}

function filterUsers() {
    var searchTerm = $("#filterInput").val().toLowerCase();
    var filteredUsers = users.filter(function (user) {
        return user.name.toLowerCase().indexOf(searchTerm) !== -1;
    });
    renderTable(filteredUsers);
}

$(() => {
    $("#filterInput").on("input", filterUsers);
    $("#pagination").on("click", ".page-btn", function () {
        var page = $(this).data("page");
        changePage(page);
    });
    renderTable(users);
});