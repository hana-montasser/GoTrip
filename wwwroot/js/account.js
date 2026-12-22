/* Login and register: regular-expression checks in the browser, then the server checks again. */
(function () {
    const namePattern = /^[A-Za-z\s]{3,50}$/;
    const gmailPattern = /^[A-Za-z0-9._%+\-]+@gmail\.com$/i;
    const passwordPattern = /^(?=.*[A-Za-z])(?=.*\d).{6,50}$/;

    function setError(id, text) {
        const box = document.getElementById("error-" + id);
        if (box) {
            box.textContent = text;
        }
    }

    function value(id) {
        const field = document.getElementById(id);
        return field ? field.value.trim() : "";
    }

    const registerForm = document.getElementById("register-form");
    if (registerForm) {
        registerForm.addEventListener("submit", function (event) {
            let ok = true;
            setError("FullName", "");
            setError("Email", "");
            setError("Password", "");
            setError("ConfirmPassword", "");

            const fullName = value("FullName");
            const email = value("Email");
            const password = document.getElementById("Password").value;
            const confirmPassword = document.getElementById("ConfirmPassword").value;

            if (!namePattern.test(fullName)) {
                setError("FullName", "Name should be 3 to 50 letters only.");
                ok = false;
            }
            if (!gmailPattern.test(email)) {
                setError("Email", "Please use a Gmail address, for example name@gmail.com.");
                ok = false;
            }
            if (!passwordPattern.test(password)) {
                setError("Password", "Password should be 6 to 50 characters and include a letter and a number.");
                ok = false;
            }
            if (!confirmPassword) {
                setError("ConfirmPassword", "Please type the password again.");
                ok = false;
            } else if (password !== confirmPassword) {
                setError("ConfirmPassword", "The two passwords do not match.");
                ok = false;
            }

            if (!ok) {
                event.preventDefault();
            }
        });
    }

    const loginForm = document.getElementById("login-form");
    if (loginForm) {
        loginForm.addEventListener("submit", function (event) {
            let ok = true;
            setError("Email", "");
            setError("Password", "");

            const email = value("Email");
            const password = document.getElementById("Password").value;

            if (!gmailPattern.test(email)) {
                setError("Email", "Please use a Gmail address, for example name@gmail.com.");
                ok = false;
            }
            if (!password) {
                setError("Password", "Please enter your password.");
                ok = false;
            }

            if (!ok) {
                event.preventDefault();
            }
        });
    }
})();
