let cartQueue = [];
let isShowingCart = false;

const not_dot = document.getElementById("notification");

async function AddToCart(event, idd, discounted, url) {
    event.preventDefault();

    const product = event.currentTarget.closest(".produkt");

    const picture = product.querySelector(".main-category-img").src;
    const name = product.querySelector("h4").textContent;
    let price = 0;
    if (discounted != 0) {
        price = product.querySelector(".prod-split del").textContent;
    }
    else {
        price = product.querySelector(".prod-split h3").textContent;
    }

    const userData = new URLSearchParams();

    userData.append("id", idd);
    userData.append("quantity", 1);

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
            discount: discounted
        });

        ShowNext();
    }
}



function ShowNext() {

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
    btn.textContent = "Shtuar ne shporte";

    const imgg = document.createElement("img");
    imgg.src = "../pictures/main-pictures/cart.png";

    btn.appendChild(imgg);

    cart_index.appendChild(btn);

    setTimeout(() => {
        cart_index.style.display = "none";
        isShowingCart = false;

        ShowNext();

    }, 2000);
}