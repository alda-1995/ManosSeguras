const tabs = document.querySelectorAll('.tabs-items');
const tabContents = document.querySelectorAll('.tabs-content');
let openMenu = false;

tabs.forEach(tab => {
    tab.addEventListener('click', () => {
        //tabs remove class active
        tabs.forEach(t => t.classList.remove("active"));
        tab.classList.add("active");
        const target = document.getElementById(tab.dataset.tab);
        tabContents.forEach(content => content.classList.add('hidden'));
        target.classList.remove('hidden');
    });
});

let alertDisplay = document.querySelector(".alert-control");
if (alertDisplay) {
    gsap.delayedCall(5, hideAlert);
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

    quillDescriptionWysing.root.innerHTML = document.getElementById("Description").value;
    quillDescriptionWysing.on('text-change', function (delta, oldDelta, source) {
        document.getElementById("Description").value = quillDescriptionWysing.root.innerHTML;
    });
}

if (document.querySelector(".drawer-menu")) {
    document.querySelector(".drawer-menu").addEventListener("click", function (e) {
        e.preventDefault();
        document.querySelector('.content-drawer-menu').classList.toggle("hidden");
    });
}

const letToggleModal = document.querySelectorAll('[data-target-modal]');
if (letToggleModal.length > 0) {
    letToggleModal.forEach(element => {
        let target = element.getAttribute("data-target-modal");
        element.addEventListener("click", function (e) {
            e.preventDefault();
            document.getElementById(target).classList.toggle("hidden");
        });
    });
}

document.querySelectorAll('.password-input').forEach((p) => {
    let inputPassword = p.querySelector("input");
    const eyesBtn = p.querySelectorAll(".icon-password");

    const toggleInputPassword = () => {
        if (inputPassword.type === "password") {
            inputPassword.type = "text";
            p.classList.add("input-show-password");
        } else {
            inputPassword.type = "password";
            p.classList.remove("input-show-password");
        }
    };
    eyesBtn.forEach((eye) => {
        eye.addEventListener("click", toggleInputPassword);
    });
});

const hamburguerMenu = document.querySelector(".hamburguer-menu");
const plastMenu = document.querySelector(".plast-menu");
const sidebarMenu = document.querySelector(".sidebar-menu");

if (hamburguerMenu) {
    const toggleMenu = () => {
        sidebarMenu.classList.toggle("open-menu-sidebar");
        plastMenu.classList.toggle("hidden");
    };

    hamburguerMenu.addEventListener("click", toggleMenu);
    plastMenu.addEventListener("click", toggleMenu);
}

const modalMenuMuni = document.getElementById("modalMunicipio");
if (modalMenuMuni) {
    document.getElementById("open-filter-muni").addEventListener("click", function (e) {
        e.preventDefault();
        modalMenuMuni.classList.toggle("hidden");
    });
}

/*modal confirm*/
const modalConfirm = document.getElementById("modalConfirm");
if (modalConfirm) {
    let urlConfirm = "";
    const btnConfirm = document.getElementById("confirmModal");

    const toggleShowModal = () => {
        modalConfirm.classList.toggle("open-modal");
    };

    const handleConfirmModal = (e, urlAttrConfirm) => {
        e.preventDefault();
        urlConfirm = urlAttrConfirm;
        toggleShowModal();
    };

    const toggleOpenModal = document.querySelectorAll(".toggleOpenModal");
    toggleOpenModal.forEach((elementModalToggle) => {
        let urlAttrConfirm = elementModalToggle.getAttribute("data-url");
        elementModalToggle.addEventListener("click", (e) => handleConfirmModal(e, urlAttrConfirm));
    });

    btnConfirm.addEventListener("click", function (e) {
        e.preventDefault();
        window.location.href = urlConfirm;
    });
}

const btnToggles = document.querySelectorAll("[data-target-toggle]");
if (btnToggles.length > 0) {
    btnToggles.forEach(btn => {
        btn.addEventListener("click", function (e) {
            e.preventDefault();
            let attrId = btn.getAttribute("data-target-toggle");
            let targetToggle = document.getElementById(attrId);
            targetToggle.classList.toggle("hidden");
        });
    });

    const toggleOptions = document.querySelectorAll(".toggleOptions");
    function handleClickOutside(event) {
        const isClickInside = Array.from(toggleOptions).some(option => option.contains(event.target)) ||
            Array.from(btnToggles).some(btn => btn.contains(event.target));

        if (!isClickInside) {
            toggleOptions.forEach(option => {
                if (!option.classList.contains("hidden")) {
                    option.classList.toggle("hidden");
                }
            });
        }
    }

    document.addEventListener("click", handleClickOutside);
}

if (document.querySelector(".nameGenerateSlug")) {
    document.querySelector(".nameGenerateSlug").addEventListener("input", function (e) {
        var value = e.target.value;
        const slug = value
            .toLowerCase()
            .trim()
            .replace(/[áàäâã]/g, 'a')
            .replace(/[éèëê]/g, 'e')
            .replace(/[íìïî]/g, 'i')
            .replace(/[óòöôõ]/g, 'o')
            .replace(/[úùüû]/g, 'u')
            .replace(/[ñ]/g, 'n')
            .replace(/[^a-z0-9 -]/g, '')
            .replace(/\s+/g, '-')
            .replace(/-+/g, '-');
        document.getElementById("Slug").setAttribute("value", slug);
    });
}


if (document.getElementById('addMunicipality')) {
    document.getElementById('addMunicipality').addEventListener('click', function () {
        let municipalityIndex = document.querySelectorAll(".field-category").length;
        const template = document.getElementById('municipality-template').cloneNode(true);
        let inputHidden = template.querySelectorAll('input[type="hidden"]').length;
        template.setAttribute("id", "");
        template.querySelectorAll('input').forEach((inp, idx) => {
            inp.name = inp.name.replace(/\[\d+\]/, `[${municipalityIndex}]`);
            switch (inp.type) {
                case 'text':
                    inp.value = "";
                    break;
                case 'hidden':
                    inp.value = 0;
                    break;
                case 'checkbox':
                    inp.checked = false;
                    break;
            }
        });
        if (inputHidden > 0) {
            template.querySelector(".toggleOpenModal").classList.add("remove-municipality");
        }
        document.getElementById('municipalities').appendChild(template);
    });
    document.getElementById('municipalities').addEventListener('click', function (e) {
        if (e.target.classList.contains('remove-municipality')) {
            e.preventDefault();
            const parentCategory = e.target.closest('.field-category');
            if (parentCategory) {
                parentCategory.remove();
            }
        }
    });
}

var inputPhones = document.querySelectorAll('.phoneValidationMark input');
if (inputPhones.length > 0) {
    inputPhones.forEach(input => {
        input.addEventListener("input", function (e) {
            var a = e.target.value.replace(/\D/g, '').match(/(\d{0,3})(\d{0,3})(\d{0,4})/);
            e.target.value = !a[2] ? a[1] : '(' + a[1] + ') ' + a[2] + (a[3] ? '-' + a[3] : '');
        });
    });
}

if (document.getElementById('isActiveAccount')) {
    document.getElementById('isActiveAccount').addEventListener('change', function () {
        document.getElementById('formAccountActive').submit();
    });
}

$("#reportProfileForm").validate({
    rules: {
        email: {
            required: true,
            email: true
        },
        reason: {
            required: true,
            minlength: 50,
            maxlength: 1000
        }
    },
    messages: {
        email: {
            required: "El correo es obligatorio.",
            email: "Por favor, introduce un correo válido."
        },
        reason: {
            required: "Por favor, proporciona un motivo.",
            minlength: "El motivo debe tener al menos 50 caracteres.",
            maxlength: "El motivo debe tener máximo 1000 caracteres."
        }
    },
    submitHandler: function (form, event) {
        event.preventDefault();
        sendReportProfile(form);
    },
});

function sendReportProfile(form) {
    $('#loaderReport').removeClass("hidden");
    $('.custom-error').add("hidden");
    gsap.delayedCall(1, ajaxSendProfileReport, [form]);
}

function ajaxSendProfileReport(form) {
    var formData = $(form).serialize();
    $.ajax({
        url: form.action,
        type: "POST",
        data: formData,
        success: function (response) {
            $('#loaderReport').addClass("hidden");
            if (!response.success) {
                $('.custom-error').remove("hidden");
                $('.custom-error').text(response.message);
                return;
            }
            $("#reportProfileForm")[0].reset();
            $('#modalDenuncia').addClass("hidden");
            $('#modalSuccess').removeClass("hidden");
        },
        error: function () {
            $('#loaderReport').addClass("hidden");
            $('#modalError').removeClass("hidden");
        }
    });
}