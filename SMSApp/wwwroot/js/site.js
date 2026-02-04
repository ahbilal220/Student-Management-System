// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(document).ready(function() {
    var courseDropdown = $("#course");

    $.get('/Admin/AllCourses', function(courses) {
        console.log(courses); // check what is returned
        courses.forEach(function(course) {
            courseDropdown.append(
                $('<option></option>').val(course.courseName).text(course.courseName)
            );
        });
    }).fail(function(err) {
        console.error('Error fetching courses:', err);
    });
});
