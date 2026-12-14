
const change = document.getElementById("quantity");
function minus() {
    const total = document.getElementsByClassName("total")[0];
    
    if (parseInt(total.textContent) == 1) {

    }
    else {
        const c = parseInt(total.textContent) - 1;

        total.textContent = c;

        change.value = c;
    }   
}

function plus() {
    const total = document.getElementsByClassName("total")[0];

    const c = parseInt(total.textContent) + 1;

    total.textContent = c;
    change.value = c;
}