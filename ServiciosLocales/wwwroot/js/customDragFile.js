const drapsZones = document.querySelectorAll('.dragFiles');

const validateSize = (file, sizeFileMax) => {
    return file.size > sizeFileMax;
};
const validarExtension = (ext, allowExt) => {
    return allowExt.indexOf(ext) !== -1;
};

const removeSingleFile = function (elementFile, deleteButton, fileToDelete) {
    const files = Array.from(elementFile.files);
    const filteredFiles = files.filter(file => file !== fileToDelete);
    const dataTransfer = new DataTransfer();
    filteredFiles.forEach(file => {
        dataTransfer.items.add(file);
    });
    elementFile.files = dataTransfer.files;
    deleteButton.remove();
}

const createLabelErrorFile = (file, message) => {
    const pElement = document.createElement("p");
    pElement.className = "text-error";
    pElement.innerText = `El archivo ${file.name} ${message}`;
    return pElement;
};

const createChipFile = (file) => {
    const pElement = document.createElement("p");
    pElement.className = "label-file";
    pElement.innerText = file.name;
    return pElement;
};

const removeChipFiles = (parentFile) => {
    const errorLabels = parentFile.querySelectorAll(".label-file");
    errorLabels.forEach(label => label.remove());
}

const showFiles = (fileInputElement, fileList, parentFile) => {
    if (fileList.length == 0)
        return "";
    Array.from(fileList).forEach(file => {
        const chipImgPreviewHtml = createChipFile(file);
        const deleteButton = document.createElement("button");
        deleteButton.type = "button"; 
        deleteButton.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke-width="1.5" stroke="currentColor">
  <path stroke-linecap="round" stroke-linejoin="round" d="m20.25 7.5-.625 10.632a2.25 2.25 0 0 1-2.247 2.118H6.622a2.25 2.25 0 0 1-2.247-2.118L3.75 7.5m6 4.125 2.25 2.25m0 0 2.25 2.25M12 13.875l2.25-2.25M12 13.875l-2.25 2.25M3.375 7.5h17.25c.621 0 1.125-.504 1.125-1.125v-1.5c0-.621-.504-1.125-1.125-1.125H3.375c-.621 0-1.125.504-1.125 1.125v1.5c0 .621.504 1.125 1.125 1.125Z" />
</svg>`;
        deleteButton.addEventListener("click", function (e) {
            e.preventDefault();
            removeSingleFile(fileInputElement, chipImgPreviewHtml, file);
        });
        chipImgPreviewHtml.appendChild(deleteButton);
        parentFile.appendChild(chipImgPreviewHtml);
    });
};

const validacionFiles = (files, sizeValidate, listTypesValidate, parentElement) => {
    if (files.length == 0)
        return;
    let contadorError = 0;
    const mbMaxSize = sizeValidate * 1024 * 1024;
    Array.from(files).forEach(function (file) {
        let nombreArchivo = file.name;
        let extension = nombreArchivo.substring(nombreArchivo.lastIndexOf('.')).toLowerCase();
        const isValidateExt = validarExtension(extension, listTypesValidate);
        if (!isValidateExt) {
            const createError = createLabelErrorFile(file, `tipo de archivo no permitido.`);
            parentElement.appendChild(createError);
            contadorError += 1;
            return;
        }
        const isValidateSize = validateSize(file, mbMaxSize);
        if (isValidateSize) {
            const createError = createLabelErrorFile(file, `excedio el tamaño permitido de ${sizeValidate} mb.`);
            parentElement.appendChild(createError);
            contadorError += 1;
        }
    });
    return contadorError > 0;
};

drapsZones.forEach(labelInput => {

    let fileInput = labelInput.querySelector('input[type="file"]');
    const sizeValidate = fileInput.getAttribute("data-size-max");
    const typesValidate = fileInput.getAttribute("accept");
    const listTypesValidate = typesValidate.split(',').map(t => t.trim().toLowerCase());
    let parentFile = labelInput.closest(".drapzone-parent");
    let parentFileShow = document.querySelector(".preview-files");

    fileInput.addEventListener("change", function (event) {
        const filesTarget = event.target.files;
        handleFilesChange(filesTarget);
    });
    labelInput.addEventListener('dragover', function (e) {
        e.stopPropagation();
        e.preventDefault();
        e.dataTransfer.dropEffect = 'copy';
    });
    labelInput.addEventListener('drop', function (e) {
        e.stopPropagation();
        e.preventDefault();
        const filesTargetDrop = e.dataTransfer.files;
        handleFilesChange(filesTargetDrop, e);
    });


    const handleFilesChange = (files, e) => {
        if (validacionFiles(files, sizeValidate, listTypesValidate, parentFile)) {
            fileInput.value = "";
            return;
        }
        removeChipFiles(parentFileShow);
        showFiles(fileInput, files, parentFileShow);

        if (e && e.dataTransfer.files.length) {
            fileInput.files = e.dataTransfer.files;
        }
    };
});