// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Portage de pages/elements/js.jsp : coche/décoche toutes les cases "name" du formulaire.
function CocheToutCheckbox(ref, name) {
    var form = ref;

    while (form.parentNode && form.nodeName.toLowerCase() != 'form') {
        form = form.parentNode;
    }

    var elements = form.getElementsByTagName('input');

    for (var i = 0; i < elements.length; i++) {
        if (elements[i].type == 'checkbox' && elements[i].name == name) {
            elements[i].checked = ref.checked;
        }
    }
}
