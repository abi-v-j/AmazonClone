document.addEventListener("DOMContentLoaded", function () {
    var form = document.getElementById("categoryCreateForm");
    var categoryName = document.getElementById("CategoryName");
    var errorBox = document.getElementById("categoryNameError");

    if (!form) {
        return;
    }

    form.addEventListener("submit", function (event) {
        var name = categoryName.value.trim();

        errorBox.innerText = "";

        if (name === "") {
            event.preventDefault();
            errorBox.innerText = "Category name is required.";
            categoryName.focus();
            return;
        }

        if (name.length > 100) {
            event.preventDefault();
            errorBox.innerText = "Category name cannot be more than 100 characters.";
            categoryName.focus();
            return;
        }
    });
});