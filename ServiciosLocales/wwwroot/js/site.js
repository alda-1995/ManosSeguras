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

if (document.getElementById("descriptionWysing")) {
    const quillDescriptionWysing = new Quill('#descriptionWysing', {
        theme: 'snow',
        placeholder: 'Como te describes en tu servicio, detalles de tu servicio',
    });
    quillDescriptionWysing.on('text-change', function (delta, oldDelta, source) {
        document.getElementById("Description").value = quillDescriptionWysing.root.innerHTML;
    });
}