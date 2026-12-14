

const shippingfee = document.getElementById("shippingfee");
let once = 1;

while (once == 1){
    let total = 0;
    
    document.querySelectorAll(".totali").forEach(
        element => {
        const t = parseFloat(element.textContent.replace("€", ""));
        total = total + t;
    });

    const final = document.getElementById("order-total");
    final.textContent = "€" + total.toFixed(2);

    const nenfinal = document.getElementById("order-final-total");

    nenfinal.textContent = "€" + (total + parseFloat(shippingfee.textContent.replace("€", ""))).toFixed(2);

    once = 2;
}



document.querySelectorAll(".minus").forEach(button => {
    button.addEventListener("click", function() {
        const border = this.closest(".border");

        const c = border.querySelector(".total");
        if(parseInt(c.textContent) > 1){
            c.textContent = parseInt(c.textContent) - 1;

            const total = border.querySelector(".totali");
            const price = parseFloat(total.textContent.replace("€", ""));

            const cost = border.querySelector(".cost");
            const price2 = parseFloat(cost.textContent.replace("€", ""));

            total.textContent = "€" + (price - price2).toFixed(2);

            const order_total = document.getElementById("order-total");

            order_total.textContent = "€" + (
                parseFloat(order_total.textContent.replace("€", "")) - price2
            ).toFixed(2);

            const nenfinal = document.getElementById("order-final-total");

            nenfinal.textContent = "€" + (
                parseFloat(order_total.textContent.replace("€", "")) +
                parseFloat(shippingfee.textContent.replace("€", ""))
            ).toFixed(2);

        }
    });
});



document.querySelectorAll(".plus").forEach(button => {
    button.addEventListener("click", function() {
        const border = this.closest(".border");

        const c = border.querySelector(".total");
        
        c.textContent = parseInt(c.textContent) + 1;

        const total = border.querySelector(".totali");
        const price = parseFloat(total.textContent.replace("€", ""));

        const cost = border.querySelector(".cost");
        const price2 = parseFloat(cost.textContent.replace("€", ""));

        total.textContent = "€" + (price + price2).toFixed(2);

        const order_total = document.getElementById("order-total");

        order_total.textContent = "€" + (
            parseFloat(order_total.textContent.replace("€", "")) + price2
        ).toFixed(2);

        const nenfinal = document.getElementById("order-final-total");

        nenfinal.textContent = "€" + (
            parseFloat(order_total.textContent.replace("€", "")) +
            parseFloat(shippingfee.textContent.replace("€", ""))
        ).toFixed(2);
    });
});



function teBlerja() {
    window.location.href = "/pay";
}


function kthehu() {
    window.history.back();
}