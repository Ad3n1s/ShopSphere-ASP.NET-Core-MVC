




function d(id){
    if(id == 1){
        const a = document.getElementById("radio0");
        a.style.border = "none";
    }
    if(id == 0){
        const a = document.getElementById("radio1");
        a.style.border = "none";
    }
    const c = document.getElementById("radio" +id);
    c.style.border = "2px solid black";
    
}



function vazhdo() {
    const emri = document.getElementById("emri").value.trim();
    const telefoni = document.getElementById("telefoni").value.trim();
    const adresa = document.getElementById("adresa").value.trim();
    const qyteti = document.getElementById("qyteti").value.trim();
    const kodi = document.getElementById("kodi").value.trim();
    const email = document.getElementById("email").value.trim();

    if (!/@.+\..+$/.test(email)) {
        alert("Ju lutem shkruani E-Mail Adressen edhe nje her, diqka nuk eshte e sakt.");
        return;
    }


    if (emri.length <= 5) {
        alert("Emri dhe mbiemri duhen te jen mbi 5 Shkronja");
        return;
    }

    if (!telefoni || !adresa || !qyteti || !kodi) {
        alert("Plotëso të gjitha fushat!");
        return;
    }

    const shipped = document.querySelector('input[name="shipping"]:checked');

    if (!shipped) {
        alert("Zgjedhe mënyrën e dërgeses.");
        return;
    }

    const items = document.querySelectorAll(".konfirmo-item");

    items[0].querySelector("h2").textContent = emri;
    items[1].querySelector("h2").textContent = telefoni;
    items[2].querySelector("h2").textContent = adresa + " " + qyteti + " " + kodi;
    items[3].querySelector("h2").textContent = email;

    const c = document.getElementsByClassName("slide-1")[0];
    c.style.display = "none";

    const b = document.getElementsByClassName("slide-2")[0];
    b.style.display = "block";

    const top = document.getElementsByClassName("top-pay");

    top[0].querySelector("h1").removeAttribute("id");
    top[1].querySelector("h1").id = "selected";
}


function validCard(cardNumber) {
    cardNumber = cardNumber.replace(/\s/g, "");

    if (!/^\d{13,19}$/.test(cardNumber)) {
        return false;
    }

    let sum = 0;
    let doubleDigit = false;

    for (let i = cardNumber.length - 1; i >= 0; i--) {
        let digit = Number(cardNumber[i]);

        if (doubleDigit) {
            digit *= 2;

            if (digit > 9) {
                digit -= 9;
            }
        }

        sum += digit;
        doubleDigit = !doubleDigit;
    }

    return sum % 10 === 0;
}

function final(){
    const emri = document.getElementById("nameoncard").value.trim();
    const cardnumber = document.getElementById("cardnumber").value.trim();
    const skadimi = document.getElementById("skadimi").value.trim();
    const cvc = document.getElementById("cvc").value.trim();

    const payment = document.querySelector('input[name="payment"]:checked');

    if (!payment) {
        alert("Zgjedhe mënyrën e pagesës.");
        return;
    }

    if(payment.value == "card"){
        if (emri.length <= 5) {
            alert("Emri dhe mbiemri duhen te jen mbi 5 Shkronja");
            return;
        }

        if (!cardnumber || !skadimi || !cvc) {
            alert("Plotëso të gjitha fushat!");
            return;
        }

        const [mm, yy] = skadimi.split("/");

        const month = Number(mm);
        const year = Number("20" + yy);

        if (month < 1 || month > 12 || year < 2026) {
            alert("Data e skadimit është gabim!");
            return;
        }
        const a = validCard(cardnumber);
        if(a){

        }
        else{
            alert("Numri i karteles nuk eshte i sakt.");
            return
        }



    }

    const c = document.getElementsByClassName("slide-1")[0];
    c.style.display = "none";

    const b = document.getElementsByClassName("slide-2")[0];
    b.style.display = "none";

    const d = document.getElementsByClassName("slide-3")[0];
    d.style.display = "block";


    const top = document.getElementsByClassName("top-pay");

    top[1].querySelector("h1").removeAttribute("id");
    top[2].querySelector("h1").id = "selected";
}



function changeAddress(){
    const c = document.getElementsByClassName("slide-1")[0];
    c.style.display = "block";

    const b = document.getElementsByClassName("slide-2")[0];
    b.style.display = "none";

    const d = document.getElementsByClassName("slide-3")[0];
    d.style.display = "none";


    const top = document.getElementsByClassName("top-pay");

    top[2].querySelector("h1").removeAttribute("id");
    top[0].querySelector("h1").id = "selected";

}

function changePayment(){
    const c = document.getElementsByClassName("slide-1")[0];
    c.style.display = "none";

    const b = document.getElementsByClassName("slide-2")[0];
    b.style.display = "block";

    const d = document.getElementsByClassName("slide-3")[0];
    d.style.display = "none";

    const top = document.getElementsByClassName("top-pay");

    top[2].querySelector("h1").removeAttribute("id");
    top[1].querySelector("h1").id = "selected";
}


document.getElementById("skadimi").addEventListener("input", function() {
    let value = this.value.replace(/\D/g, "").slice(0, 4);

    if (value.length > 2) {
        value = value.slice(0, 2) + "/" + value.slice(2);
    }

    this.value = value;
});


const radios = document.querySelectorAll('input[name="payment"]');
    const kartel = document.querySelector('.kartel');

    radios.forEach(function(radio) {
        radio.addEventListener('change', function() {
            if (radio.value === "card" && radio.checked) {
                const f = document.getElementsByClassName("pagesa--card");
                f[0].style.display = "flex";
                f[1].style.display = "none";
                
                kartel.classList.add("show");
            } else if(radio.value == "cash" && radio.checked) {
                const f = document.getElementsByClassName("pagesa--card");
                f[1].style.display = "flex";
                f[0].style.display = "none";
                
                kartel.classList.remove("show");
            }
            });
    });