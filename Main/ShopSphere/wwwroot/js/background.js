const slide = document.querySelector(".slide");
const slideBg = document.querySelector(".slide-bg");

const images = [
    "../pictures/main-pictures/background.png",
    "../pictures/main-pictures/background2.png"
];

let current = 0;

slideBg.style.backgroundImage = `url("${images[current]}")`;

function NextImage() {

    current++;

    if (current >= images.length) {
        current = 0;
    }

    slideBg.style.transform = "translateX(-100%)";

    setTimeout(() => {
        slideBg.style.transition = "none";
        slideBg.style.transform = "translateX(100%)";
        slideBg.style.backgroundImage = `url("${images[current]}")`;

        setTimeout(() => {
            slideBg.style.transition = "transform 0.5s ease";
            slideBg.style.transform = "translateX(0)";
        }, 50);

    }, 500);
}

// Automatic change every 3 seconds
setInterval(NextImage, 7000);