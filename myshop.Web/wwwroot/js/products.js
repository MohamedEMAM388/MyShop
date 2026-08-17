$(document).ready(function () {

    var table = $("#mytable").DataTable({

        pageLength: 5,
        lengthChange: false,

        ajax: {
            url: "/Product/GetData",
            type: "GET",
            dataSrc: "data"
        },

        columns: [
            { data: "name" },
            { data: "description" },
            { data: "price" },
            { data: "categoryName" },

            {
                data: "id",
                render: function (id) {
                    return `
                        <a href="/Product/Edit/${id}" class="btn btn-success btn-sm">
                            <i class="fa-solid fa-pen"></i>
                        </a>

                        <button type="button"
                                class="btn btn-danger btn-sm delete-product"
                                data-id="${id}">
                            <i class="fa-solid fa-trash"></i>
                        </button>
                    `;
                }
            }
        ],

        autoWidth: false,
        scrollX: true
    });

    $("#mytable").on("click", ".delete-product", function () {

        if (!confirm("Are you sure you want to delete this product?"))
            return;

        $.ajax({
            url: "/Product/Delete",
            type: "POST",
            data: { id: $(this).data("id") },

            success: function () {
                table.ajax.reload(null, false);
            }
        });
    });
});