// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// placeholder: quantity update can be done through form submit
document.addEventListener("DOMContentLoaded", function () {
    // future: enable AJAX cart updates
});
// ===== Scroll Reveal Animation =====
const revealElements = document.querySelectorAll(
    ".slide-card, .fade-box, .about-store, .live-section, .category-carousel"
);

const observer = new IntersectionObserver((entries) => {
    entries.forEach((entry) => {
        if (entry.isIntersecting) {
            entry.target.classList.add("show");
        }
    });
});

revealElements.forEach((el) => observer.observe(el));


// ===== Category Carousel Auto Scroll =====
const scrollContainer = document.querySelector(".scrolling-wrapper");
let scrollAmount = 0;

if (scrollContainer) {
    setInterval(() => {
        scrollAmount += 2;
        scrollContainer.scrollLeft = scrollAmount;

        if (scrollAmount >= scrollContainer.scrollWidth - scrollContainer.clientWidth) {
            scrollAmount = 0; 
        }
    }, 30);
}


// ===== Floating Image Animation (for About Section) =====
function floatImage() {
    const img = document.querySelector(".floating-img");
    if (!img) return;

    img.animate(
        [
            { transform: "translateY(0px)" },
            { transform: "translateY(-15px)" },
            { transform: "translateY(0px)" }
        ],
        {
            duration: 3000,
            iterations: Infinity,
            easing: "ease-in-out"
        }
    );
}
floatImage();


// ===== Smooth Fade-in for Testimonials =====
document.querySelectorAll(".t-card").forEach((card, index) => {
    card.style.opacity = "0";
    card.style.transform = "translateY(20px)";

    setTimeout(() => {
        card.style.transition = "0.8s ease";
        card.style.opacity = "1";
        card.style.transform = "translateY(0)";
    }, 300 * index);
});


// ===== Hover Lift Effect for Book Cards =====
document.querySelectorAll(".book-card").forEach((card) => {
    card.addEventListener("mouseenter", () => {
        card.style.transform = "translateY(-6px) scale(1.02)";
        card.style.transition = "0.3s ease";
    });
    card.addEventListener("mouseleave", () => {
        card.style.transform = "translateY(0) scale(1)";
    });
});

// Navbar scroll shadow
window.addEventListener("scroll", () => {
    const nav = document.querySelector(".sticky-top");
    if (window.scrollY > 10) nav.classList.add("scrolled");
    else nav.classList.remove("scrolled");
});
