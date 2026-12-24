const imageInput = document.getElementById("image");
const imagePreview = document.getElementById("imagePreview");

imageInput.addEventListener("change", function () {
    const file = this.files[0];

    if (!file) {
        imagePreview.innerHTML = '<i class="bi bi-person"></i>';
        return;
    }

    const allowedTypes = ["image/jpeg", "image/png", "image/webp"];

    if (!allowedTypes.includes(file.type)) {
        this.value = "";
        imagePreview.innerHTML = '<i class="bi bi-person"></i>';
        document.getElementById("imageError").textContent = "Please select a valid image.";
        return;
    }

    document.getElementById("imageError").textContent = "";

    const reader = new FileReader();

    reader.onload = function (e) {
        imagePreview.innerHTML = `<img src="${e.target.result}" alt="Employee Preview">`;
    };

    reader.readAsDataURL(file);
});