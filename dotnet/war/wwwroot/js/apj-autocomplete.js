/*
 * Autocomplétion AJAX - portage de l'initialisation générée par
 * affichage.Champ#getAutocompleteDynamiqueJs et de fetchAutocomplete (js.jsp).
 */
(function () {
    function fetchAutocomplete(request, response, affiche, valeur, colFiltre, nomTable, classe, useMotcle, champRetour, aWhere) {
        $.ajax({
            url: '/autocomplete',
            method: 'GET',
            dataType: 'json',
            data: {
                libelle: request.term,
                affiche: affiche,
                valeur: valeur,
                colFiltre: colFiltre,
                nomTable: nomTable,
                classe: classe,
                useMotcle: useMotcle,
                champRetour: champRetour,
                ac_Where: aWhere
            }
        }).done(function (data) {
            response($.map(data.valeure || [], function (item) {
                return { label: item.valeur, value: item.id, retour: item.retour };
            }));
        });
    }
    window.fetchAutocomplete = fetchAutocomplete;

    $(function () {
        $('[data-ac-classe]').each(function () {
            var $libelle = $(this);
            var hiddenId = $libelle.data('ac-hidden') || ($libelle.attr('id') || '').replace(/libelle$/, '');
            var $hidden = $('#' + hiddenId);
            var $button = $('#' + hiddenId + 'searchBtn');
            var triggered = false;

            $libelle.autocomplete({
                source: function (request, response) {
                    if (!triggered) {
                        return;
                    }
                    $hidden.val('');
                    fetchAutocomplete(
                        request,
                        response,
                        'null',
                        $libelle.data('ac-valeur') || 'id',
                        'null',
                        $libelle.data('ac-table'),
                        $libelle.data('ac-classe'),
                        'true',
                        $libelle.data('champ-retour') || '',
                        $libelle.data('ac-where') || 'null'
                    );
                },
                open: function () {
                    var wrapper = $(this).closest('.d-flex.input-with-addons');
                    var width = wrapper.length ? wrapper.outerWidth() : $(this).outerWidth();
                    $(this).autocomplete('widget').width(width);
                },
                select: function (event, ui) {
                    $libelle.val(ui.item.label);
                    $hidden.val(ui.item.value);
                    var mapping = ($libelle.data('champ-retour-mapping') || '').toString().split(';');
                    var retours = (ui.item.retour || '').split(';');
                    for (var i = 0; i < mapping.length; i++) {
                        if (!mapping[i]) {
                            continue;
                        }
                        var target = $('#' + mapping[i].replace(/_\d+$/, ''));
                        if (target.length) {
                            target.val(retours[i] || '');
                        }
                    }
                    $hidden.trigger('change');
                    triggered = false;
                    $libelle.autocomplete('disable');
                    return false;
                }
            }).autocomplete('disable');

            $libelle.on('keydown', function (event) {
                if (event.key === 'Tab') {
                    event.preventDefault();
                    triggered = true;
                    $libelle.autocomplete('enable').autocomplete('search', $libelle.val());
                }
            });

            $libelle.on('input', function () {
                $hidden.val('');
                triggered = false;
                $libelle.autocomplete('disable');
            });

            $button.on('click', function () {
                triggered = true;
                $libelle.autocomplete('enable').autocomplete('search', $libelle.val());
            });
        });
    });
})();
