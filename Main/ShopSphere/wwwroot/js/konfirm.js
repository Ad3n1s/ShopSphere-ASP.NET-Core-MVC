const inputs = document.querySelectorAll(".konfirm-code input");
const button = document.getElementById("confirmButton");

function checkCode() {

    const allFilled = [...inputs].every(input => input.value.length === 1);

    button.disabled = !allFilled;

    button.classList.toggle("active", allFilled);
}



inputs.forEach((input, index) => {

    input.addEventListener("input", function () {

        this.value = this.value.replace(/[^0-9]/g, "");

        if (this.value.length === 1 && index < inputs.length - 1) {
            inputs[index + 1].focus();
        }
        checkCode();
    });

});


let time = 180;

const timer = setInterval(function () {

    time--;

    let minutes = Math.floor(time / 60);
    let seconds = time % 60;

    document.getElementById("timer").textContent =
        String(minutes).padStart(2, '0') + ":" +
        String(seconds).padStart(2, '0');

    if (time <= 0) {
        clearInterval(timer);
    }

}, 1000);



const resend_btn = document.getElementById("resend");

resend_btn.addEventListener("click", () => {
    resend_btn.disabled = true;
    fetch("/ConfirmCode/Resend", {
        method: "POST"
    }).then(response => {
        if (response.ok) {
            console.log("Code resent!");
        }
        setTimeout(() => {
            resend_btn.disabled = false;
        }, 180000)
    }).catch(error => {
        console.log(error);
        resend_btn.disabled = false;
    });
})
