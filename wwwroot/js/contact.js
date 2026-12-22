/* Contact form: regular-expression checks in the browser, then JSON AJAX. */
(function () {
    const form = document.getElementById("contact-form");
    if (!form) {
        return;
    }

    const namePattern = /^[A-Za-z\s]{3,50}$/;
    const emailPattern = /^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$/;
    const phonePattern = /^$|^[0-9+\-\s]{8,15}$/;
    const messagePattern = /^[\s\S]{10,500}$/;

    function setError(id, text) {
        const box = document.getElementById("error-" + id);
        if (box) {
            box.textContent = text;
        }
    }

    function validate() {
        const name = document.getElementById("Name").value.trim();
        const email = document.getElementById("Email").value.trim();
        const phone = document.getElementById("Phone").value.trim();
        const subject = document.getElementById("Subject").value;
        const message = document.getElementById("Message").value.trim();
        let ok = true;

        setError("Name", "");
        setError("Email", "");
        setError("Phone", "");
        setError("Subject", "");
        setError("Message", "");

        if (!namePattern.test(name)) {
            setError("Name", "Name should be 3 to 50 letters only.");
            ok = false;
        }
        if (!emailPattern.test(email)) {
            setError("Email", "Please enter a valid email, for example name@email.com.");
            ok = false;
        }
        if (!phonePattern.test(phone)) {
            setError("Phone", "Phone should be 8 to 15 digits. You may use + or spaces.");
            ok = false;
        }
        if (!subject) {
            setError("Subject", "Please choose a subject.");
            ok = false;
        }
        if (!messagePattern.test(message)) {
            setError("Message", "Message should be between 10 and 500 characters.");
            ok = false;
        }

        return ok ? { name: name, email: email, phone: phone, subject: subject, message: message } : null;
    }

    form.addEventListener("submit", function (event) {
        event.preventDefault();
        const payload = validate();
        const formError = document.getElementById("contact-form-error");
        formError.textContent = "";
        if (!payload) {
            return;
        }

        fetch("/Api/Contact", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": GoTrip.token()
            },
            body: JSON.stringify(payload)
        })
            .then(function (response) { return response.json().then(function (data) { return { ok: response.ok, data: data }; }); })
            .then(function (result) {
                if (!result.ok) {
                    formError.textContent = result.data.message || "Please check the form.";
                    GoTrip.toast(result.data.message || "Please check the form.");
                    return;
                }
                form.reset();
                GoTrip.toast(result.data.message);
            })
            .catch(function () {
                formError.textContent = "Could not send the message. Please try again.";
            });
    });
})();
