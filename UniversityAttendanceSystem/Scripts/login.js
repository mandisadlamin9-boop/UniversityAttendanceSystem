document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("loginForm");
    const passwordInput = document.getElementById("Password");
    const togglePassword = document.getElementById("togglePassword");
    const loginButton = document.getElementById("loginButton");
    const themeToggle = document.getElementById("themeToggle");

    /* THEME */
    const savedTheme = localStorage.getItem("theme")
        || (window.matchMedia("(prefers-color-scheme: light)").matches ? "light" : "dark");
    document.documentElement.setAttribute("data-theme", savedTheme);

    themeToggle?.addEventListener("click", function () {
        const current = document.documentElement.getAttribute("data-theme");
        const next = current === "light" ? "dark" : "light";
        document.documentElement.setAttribute("data-theme", next);
        localStorage.setItem("theme", next);
    });

    /* PASSWORD VISIBILITY */
    togglePassword?.addEventListener("click", function () {
        if (!passwordInput) return;
        const isPassword = passwordInput.type === "password";
        passwordInput.type = isPassword ? "text" : "password";
        const icon = togglePassword.querySelector("i");
        if (icon) {
            icon.classList.toggle("fa-eye", !isPassword);
            icon.classList.toggle("fa-eye-slash", isPassword);
        }
        togglePassword.setAttribute("aria-label", isPassword ? "Hide password" : "Show password");
    });

    /* FORM SUBMISSION */
    form?.addEventListener("submit", function (event) {
        const usernameInput = document.getElementById("UsernameOrEmail");
        const username = usernameInput?.value.trim();
        const password = passwordInput?.value.trim();

        if (!username || !password) {
            event.preventDefault();
            return;
        }

        if (loginButton) {
            loginButton.disabled = true;
            loginButton.classList.add("loading");
        }
    });

    /* TESTIMONIAL SLIDER — smooth fade */
    const testimonial = document.getElementById("testimonial");
    const dots = document.querySelectorAll(".testimonial-dot");
    const blockquote = testimonial?.querySelector("blockquote");
    const cite = testimonial?.querySelector("cite");

    const slides = [
        { quote: "This system has transformed how we manage attendance.", author: "— Academic Excellence Committee" },
        { quote: "The real-time analytics have improved our retention rates.", author: "— Office of the Registrar" },
        { quote: "Faculty love how easy it is to track daily attendance.", author: "— Faculty of Engineering" },
        { quote: "A secure, reliable platform our institution trusts.", author: "— IT & Security Board" }
    ];

    let currentIndex = 0;
    let isAnimating = false;

    function goToSlide(index) {
        if (!testimonial || !blockquote || !cite) return;
        if (index === currentIndex || isAnimating) return;

        isAnimating = true;
        testimonial.classList.add("is-fading");

        setTimeout(function () {
            blockquote.textContent = slides[index].quote;
            cite.textContent = slides[index].author;

            dots.forEach(function (d) { d.classList.remove("active"); });
            dots[index]?.classList.add("active");
            currentIndex = index;

            testimonial.classList.remove("is-fading");
            isAnimating = false;
        }, 450);
    }

    dots.forEach(function (dot, index) {
        dot.addEventListener("click", function () { goToSlide(index); });
    });

    /* Auto-rotate every 5s, pause on hover */
    let autoTimer = setInterval(function () {
        goToSlide((currentIndex + 1) % slides.length);
    }, 5000);

    testimonial?.addEventListener("mouseenter", function () { clearInterval(autoTimer); });
    testimonial?.addEventListener("mouseleave", function () {
        autoTimer = setInterval(function () {
            goToSlide((currentIndex + 1) % slides.length);
        }, 5000);
    });
});
