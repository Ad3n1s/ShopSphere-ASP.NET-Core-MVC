let cartQueue = [];
let isShowingCart = false;


const not_dot = document.getElementsByClassName("notification-dot")[0];


async function AddToCart(idd, discountt, url) {
    event.preventDefault();
    const picture = document.querySelector("#main-image").src;

    const name = document.querySelector(".tags h1").textContent;

    const price = document.querySelector(".tags h1:nth-child(2)").textContent;

    const userData = new URLSearchParams();

    const final_total = document.getElementsByClassName("total")[0].textContent;

    userData.append("id", idd);
    userData.append("quantity", final_total);

    const res = await fetch(url, {
        method: "POST",
        headers: {
            "Content-Type": "application/x-www-form-urlencoded"
        },
        body: userData
    });

    if (res.ok) {
        not_dot.style.display = "block";
        cartQueue.push({
            name: name,
            price: price,
            picture: picture,
            discount: discountt
        });

        ShowNextCart();
     }
}




function ShowNextCart() {

    if (isShowingCart || cartQueue.length === 0)
        return;

    isShowingCart = true;

    const item = cartQueue.shift();

    const cart_index = document.querySelector(".cart-item-added");

    cart_index.innerHTML = "";


    cart_index.style.display = "none";
    cart_index.style.animation = "none";

    cart_index.offsetHeight;

    cart_index.style.display = "flex";
    cart_index.style.animation = "animation2 0.6s ease";

    


    const both = document.createElement("div");
    both.classList.add("both");

    cart_index.appendChild(both);

    const both_index = document.querySelector(".both");

    const b = document.createElement("div");
    b.classList.add("cart-item-split");

    const h1 = document.createElement("h1");
    h1.textContent = item.name;

   

    const h2 = document.createElement("h2");
    h2.textContent = item.price;

    if (item.discount == 1) {
        h2.style.color = "red";
    }

    b.appendChild(h1);
    b.appendChild(h2);

    const img = document.createElement("img");
    img.src = item.picture;


    both_index.appendChild(img);
    both_index.appendChild(b);


    cart_index.appendChild(both_index);
    const h6 = document.createElement("h6");

    cart_index.appendChild(h6);
    const btn = document.createElement("button");
    btn.onclick = () => window.location.href = "/Cart";
    btn.textContent = "Shiko Shporten";

    const imgg = document.createElement("img");
    imgg.src = "../pictures/main-pictures/right-arrow.png";

    btn.appendChild(imgg);

    cart_index.appendChild(btn);

    setTimeout(() => {
        cart_index.style.display = "none";
        isShowingCart = false;

        ShowNextCart();

    }, 2000);
}


let cartQueue2 = [];
let isShowingCart2 = false;



async function AddToCart2(event, idd, discounted, url) {
    event.preventDefault();


    const picture = document.querySelector("#main-image").src;

    const name = document.querySelector(".tags h1").textContent;


    const price = document.querySelector(".tags h1:nth-child(2)").textContent;



    const userData = new URLSearchParams();

    const final_total = 1;

    userData.append("id", idd);
    userData.append("quantity", final_total);

    const res = await fetch(url, {
        method: "POST",
        headers: {
            "Content-Type": "application/x-www-form-urlencoded"
        },
        body: userData
    });

    if (res.ok) {
        not_dot.style.display = "block";
        cartQueue2.push({
            name: name,
            price: price,
            picture: picture,
            discount: discounted
        });

        ShowNextCart2();
    }
}



function ShowNextCart2() {

    if (isShowingCart2 || cartQueue2.length === 0)
        return;

    isShowingCart2 = true;

    const item = cartQueue2.shift();

    const cart_index = document.querySelector(".cart-item-added");

    cart_index.innerHTML = "";


    cart_index.style.display = "none";
    cart_index.style.animation = "none";

    cart_index.offsetHeight;

    cart_index.style.display = "flex";
    cart_index.style.animation = "animation2 0.6s ease";




    const both = document.createElement("div");
    both.classList.add("both");

    cart_index.appendChild(both);

    const both_index = document.querySelector(".both");

    const b = document.createElement("div");
    b.classList.add("cart-item-split");

    const h1 = document.createElement("h1");
    h1.textContent = item.name;

    if (item.discount > 0) {

        const del = document.createElement("del");
        del.textContent = item.price;
        const h2 = document.createElement("h2");

        const price = parseFloat(item.price.replace("€", ""));
        const discount = Number(item.discount);

        const newPrice = price - (price * discount / 100);

        h2.textContent = "€" + newPrice.toFixed(2);

        h2.id = "item-discounted";

        const thefin = document.createElement("div");

        thefin.classList.add("prices-prod")

        thefin.appendChild(del);
        thefin.appendChild(h2);

        b.appendChild(h1);
        b.appendChild(thefin);
    }
    else {
        const h2 = document.createElement("h2");
        h2.textContent = item.price;

        b.appendChild(h1);
        b.appendChild(h2);
    }

    const img = document.createElement("img");
    img.src = item.picture;


    both_index.appendChild(img);
    both_index.appendChild(b);


    cart_index.appendChild(both_index);
    const h6 = document.createElement("h6");

    cart_index.appendChild(h6);
    const btn = document.createElement("button");
    btn.onclick = () => window.location.href = "/Cart";
    btn.textContent = "Shiko Shporten";

    const imgg = document.createElement("img");
    imgg.src = "../pictures/main-pictures/right-arrow.png";

    btn.appendChild(imgg);

    cart_index.appendChild(btn);

    setTimeout(() => {
        cart_index.style.display = "none";
        isShowingCart2 = false;

        ShowNextCart2();

    }, 2000);
}