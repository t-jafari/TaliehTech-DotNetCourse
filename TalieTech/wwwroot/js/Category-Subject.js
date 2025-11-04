$(function () {
$('#CategoryId').change(function () {

    var catId = $(this).val();
    var subjectDropdown = $('#SubjectId');
    subjectDropdown.empty().append($('<option>', {
        value: '',
        text: '-- موضوع --'
    }));
    if (catId) {
        $.getJSON(getSubjectsUrl,
            { categoryId: catId },
            function (data) {
                $.each(data, function (i, subject) {
                    subjectDropdown.append($('<option>', {
                        value: subject.id,
                        text: subject.name
                    }));
                });
            });
    }
});
});