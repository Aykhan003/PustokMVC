$(document).ready(function() {
    $(".BookModalIcon").click(function() {
let url = $(this).attr("href");
fetch(url)
.then(response => response.text())
.then(data => {
$("#quickModal .modal-dialog").html(data);

let firstSlider = {
    "slidesToShow": 1,
"arrows": false,
"fade": true,
"draggable": false,

}


$(".product-details-slider").slick(firstSlider);")
});