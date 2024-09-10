const tabs = document.querySelectorAll('.tabs-items');
const tabContents = document.querySelectorAll('.tabs-content');

tabs.forEach(tab => {
    tab.addEventListener('click', () => {
        const target = document.getElementById(tab.dataset.tab);
        tabContents.forEach(content => content.classList.add('hidden'));
        target.classList.remove('hidden');
    });
});


let alertDisplay = document.querySelector(".alert-control");
if (alertDisplay) {
    gsap.delayedCall(2, hideAlert);
}

function hideAlert() {
    let tlHide = gsap.timeline();
    tlHide.to(".alert-control", { x: "100%", opacity: 0, duration: 0.4 });
    tlHide.set(".alert-control", { display: "none" });
}

//$("#registerForm").validate({
//    rules: {
//        Password: {
//            required: true,
//            minlength: 6,
//            pwcheck: true
//        }
//    },
//    messages: {
//        Password: {
//            required: "La contraseña es requeridad.",
//            minlength: "La contraseña debe tener al menos 6 caracteres."
//        }
//    }
//});