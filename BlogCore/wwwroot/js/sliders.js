var dataTable;

$(document).ready(function () {
    cargarDatatable();
});

function cargarDatatable() {
    dataTable = $('#tblSliders').DataTable({
        "ajax": {
            "url": "/Admin/sliders/GetAll",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { "data": "id", "width": "5%" },
            { "data": "nombre", "width": "20%" },
            
            {
                "data": "estado",
                "width": "20%",
                "render": function (estadoActual) {
                    if (estadoActual == true)
                    {
                        return "Activo"
                    } else
                    {
                        return "Inactivo"
                    }
                }
            },

            {
                "data": "urlImagen",
                "width": "20%",
                "render": function (imagen) {
                     return `<img src="../${imagen}" width="120">`
                }
            },
            
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="text-center">
                            <a href="/Admin/Sliders/Edit/${data}" 
                               class="btn btn-success text-white" 
                               style="cursor:pointer; width:140px;">
                                <i class="bi bi-pencil-square"></i> Editar
                            </a>
                            &nbsp;
                            <a onclick="Delete('/Admin/Sliders/Delete/${data}')" 
                               class="btn btn-danger text-white" 
                               style="cursor:pointer; width:140px;">
                                <i class="bi bi-trash3-fill"></i> Borrar
                            </a>
                        </div>
                    `;
                },
                "width": "40%"
            }
        ],
        "language": {
            "decimal": "",
            "emptyTable": "No hay información",
            "info": "Mostrando _START_ a _END_ de _TOTAL_ Entradas",
            "infoEmpty": "Mostrando 0 a 0 de 0 Entradas",
            "infoFiltered": "(Filtrado de _MAX_ total entradas)",
            "infoPostFix": "",
            "thousands": ",",
            "lengthMenu": "Mostrar _MENU_ Entradas",
            "loadingRecords": "Cargando...",
            "processing": "Procesando...",
            "search": "Buscar:",
            "zeroRecords": "Sin resultados encontrados",
            "paginate": {
                "first": "Primero",
                "last": "Último",
                "next": "Siguiente",
                "previous": "Anterior"
            }
        },
        "width": "100%"
    });
}

function Delete(url) {
    swal({
        title: "¿Está seguro de eliminar?",
        text: "Este registro no se podrá recuperar",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Sí, eliminar",
        closeOnConfirm: true
    }, function () {
        $.ajax({
            type: 'DELETE',
            url: url,
            success: function (data) {
                if (data.success) {
                    toastr.success(data.message);
                    dataTable.ajax.reload();
                } else {
                    toastr.error(data.message);
                }
            }
        });
    });
}