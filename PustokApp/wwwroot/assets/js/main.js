$(document).ready(function () {
    $(document).on("click", ".bookModalIcon", function (e) {
        e.preventDefault();
        const url = $(this).attr("href");
        if (!url) return;

        fetch(url)
            .then(response => {
                if (!response.ok) {
                    throw new Error("Failed to load book modal.");
                }
                return response.text();
            })
            .then(data => {
                const $modal = $("#quickModal");
                $modal.find(".modal-dialog").html(data);

                $modal.one("shown.bs.modal", function () {
                    const $slider = $modal.find(".product-details-slider");
                    const $nav = $modal.find(".product-slider-nav");

                    if ($slider.length && !$slider.hasClass("slick-initialized")) {
                        $slider.slick({
                            slidesToShow: 1,
                            arrows: false,
                            fade: true,
                            draggable: false,
                            swipe: false,
                            asNavFor: "#quickModal .product-slider-nav"
                        });
                    }

                    if ($nav.length && !$nav.hasClass("slick-initialized")) {
                        $nav.slick({
                            infinite: true,
                            autoplay: true,
                            autoplaySpeed: 8000,
                            slidesToShow: 4,
                            arrows: true,
                            prevArrow: '<button class="slick-prev"><i class="fa fa-chevron-left"></i></button>',
                            nextArrow: '<button class="slick-next"><i class="fa fa-chevron-right"></i></button>',
                            asNavFor: "#quickModal .product-details-slider",
                            focusOnSelect: true
                        });
                    }
                });

                $modal.modal("show");
            })
            .catch(err => console.error(err));
    });
});
