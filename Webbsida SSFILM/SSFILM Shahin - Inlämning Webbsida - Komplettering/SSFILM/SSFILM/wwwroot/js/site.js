/*
 * REFERENSER (APA7):
 * 
 * OWASP Foundation. (2024). Cross Site Scripting Prevention Cheat Sheet.
 *   https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html
 * 
 * Mozilla Developer Network. (2024). Fetch API.
 *   https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch
 * 
 * Mozilla Developer Network. (2024). Async functions.
 *   https://developer.mozilla.org/en-US/docs/Learn/JavaScript/Asynchronous/Promises#async_and_await
 * 
 * The Movie Database. (2024). API documentation.
 *   https://developer.themoviedb.org/reference/intro/getting-started
 * 
 * Microsoft. (2024). Fetch data in ASP.NET Core.
 *   https://learn.microsoft.com/en-us/aspnet/core/client-side/fetch-data
 */

/* Escape HTML special characters för att förhindra XSS-attacker
 * Denna funktion konverterar farliga HTML-tecken till säkra entiteter
 * för att skydda mot Cross-Site Scripting (XSS) attacker.
 */
function escapeHtml(text) {
    const map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#39;'
    };
    return String(text).replace(/[&<>"']/g, char => map[char]);
}

/**
 * Hämtar information om den inloggade användaren från servern.
 * Returnerar ett objekt med userId och username om inloggad, annars null.
 * Använder async/await för att hantera asynkrona HTTP-anrop.
 */
async function getCurrentUser() {
    try {
        const response = await fetch('/Users/GetCurrentUser');
        const result = await response.json();

        if (result.isLoggedIn) {
            return { userId: result.userId, username: result.username };
        }
        return null;
    } catch (error) {
        console.error("Kunde inte hämta användare:", error);
        return null;
    }
}

/**
 * Loggar ut den inloggade användaren genom att anropa logout-endpoint
 * och rensar session på servern.
 */
async function logout() {
    try {
        await fetch('/Users/Logout', { method: 'POST' });
        alert("Du har loggats ut!");
        window.location.href = "/Home/Index";
    } catch (error) {
        console.error("Fel vid utloggning:", error);
    }
}

// SIGNUP - Registrera nytt konto
document.addEventListener("DOMContentLoaded", () => {
    const signupBtn = document.getElementById("signupbutton");
    if (!signupBtn) return;

    signupBtn.addEventListener("click", async () => {
        const email = document.getElementById("email")?.value.trim();
        const username = document.getElementById("usernameinsignup")?.value.trim();
        const password = document.getElementById("password")?.value;
        const repeatPassword = document.getElementById("repeatpassword")?.value;

        // Validera input
        if (!email || !username || !password || !repeatPassword) {
            alert("Fyll i alla fält!");
            return;
        }

        if (password !== repeatPassword) {
            alert("Lösenorden matchar inte!");
            return;
        }

        if (password.length < 4) {
            alert("Lösenordet måste vara minst 4 tecken!");
            return;
        }

        // Skicka registreringsdata till backend via POST-request
        try {
            const response = await fetch('/Users/Signup', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ email, username, password })
            });

            const result = await response.json();

            if (result.success) {
                alert("Registrering lyckades! Du loggas in...");
                window.location.href = "/loggedin/loggedin";
            } else {
                alert(result.message);
            }
        } catch (error) {
            console.error("Fel vid registrering:", error);
            alert("Ett fel uppstod vid registrering.");
        }
    });
});

// LOGIN - Logga in
document.addEventListener("DOMContentLoaded", () => {
    const loginBtn = document.getElementById("loginbutton");
    if (!loginBtn) return;

    loginBtn.addEventListener("click", async () => {
        const emailOrUsername = document.getElementById("email")?.value.trim();
        const password = document.getElementById("password")?.value;

        if (!emailOrUsername || !password) {
            alert("Fyll i alla fält!");
            return;
        }

        // Skicka inloggningsdata till backend
        try {
            const response = await fetch('/Users/Login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ emailOrUsername, password })
            });

            const result = await response.json();

            if (result.success) {
                alert("Inloggning lyckades!");
                window.location.href = "/loggedin/loggedin";
            } else {
                alert(result.message);
            }
        } catch (error) {
            console.error("Fel vid inloggning:", error);
            alert("Ett fel uppstod vid inloggning.");
        }
    });
});

// DISCOVER SECTION - För logged in-sidan
document.addEventListener("DOMContentLoaded", async () => {
    // Kolla om vi är på logged in-sidan genom att kolla om movieGrid finns
    const movieGrid = document.getElementById("movieGrid");
    if (!movieGrid) return; // Om movieGrid inte finns, är vi inte på discover-sidan

    // TMDb API-konfiguration
    const API_KEY = "65b97de5a131672d39836480ef9bd103";
    const IMG_PATH = "https://image.tmdb.org/t/p/w500";

    // Kontrollera om användaren är inloggad
    const user = await getCurrentUser();
    if (!user) {
        alert("Du måste logga in först!");
        window.location.href = "/login/login";
        return;
    }

    // Hämta DOM-element
    const discoverSection = document.getElementById("discoverSection");

    if (!discoverSection || !movieGrid) {
        console.log("Discover-element hittades inte");
        return;
    }

    // Filter variabler
    let currentPage = 1;
    let currentGenre = "";
    let currentYear = "";
    let currentSort = "popularity.desc";
    let searchQuery = "";

    /**
     * Hämtar filmer från TMDb API baserat på filter och sökning.
     */
    async function loadMovies(page = 1) {
        try {
            movieGrid.innerHTML = "<p>Laddar filmer...</p>";

            let url;

            if (searchQuery) {
                // Sökning
                url = `https://api.themoviedb.org/3/search/movie?api_key=${API_KEY}&query=${encodeURIComponent(searchQuery)}&page=${page}&language=sv-SE`;
            } else {
                // Filter
                url = `https://api.themoviedb.org/3/discover/movie?api_key=${API_KEY}&page=${page}&sort_by=${currentSort}&language=sv-SE`;

                if (currentGenre) url += `&with_genres=${currentGenre}`;
                if (currentYear) url += `&primary_release_year=${currentYear}`;
            }

            const response = await fetch(url);
            const data = await response.json();

            if (data.results && data.results.length > 0) {
                renderDiscoverMovies(data.results);

                // Uppdatera paginering
                currentPage = page;
                const currentPageEl = document.getElementById("currentPageDiscover");
                const prevPageBtn = document.getElementById("prevPageDiscover");
                const nextPageBtn = document.getElementById("nextPageDiscover");

                if (currentPageEl) currentPageEl.textContent = page;
                if (prevPageBtn) prevPageBtn.disabled = page === 1;
                if (nextPageBtn) nextPageBtn.disabled = page >= data.total_pages;
            } else {
                movieGrid.innerHTML = "<p>Inga filmer hittades.</p>";
            }
        } catch (error) {
            console.error("Fel vid hämtning av filmer:", error);
            movieGrid.innerHTML = "<p>Kunde inte ladda filmer.</p>";
        }
    }

    /**
     * Renderar filmer i discover-grid med knappar för att lägga till i listor.
     */
    function renderDiscoverMovies(movies) {
        movieGrid.innerHTML = "";

        movies.forEach(movie => {
            const title = escapeHtml(movie.title || movie.name);
            const posterPath = movie.poster_path;
            const poster = posterPath ? IMG_PATH + posterPath : "/images/placeholder.png";
            const rating = movie.vote_average || 0;
            const year = movie.release_date ? new Date(movie.release_date).getFullYear() : "N/A";

            // Skapa filmkort
            const card = document.createElement("div");
            card.className = "movie-card";

            // Bild
            const img = document.createElement("img");
            img.src = poster;
            img.alt = title;
            img.onerror = () => img.src = "/images/placeholder.png";
            card.appendChild(img);

            // Titel
            const titleEl = document.createElement("h3");
            titleEl.textContent = title;
            card.appendChild(titleEl);

            // Info
            const info = document.createElement("p");
            info.className = "movie-info";
            info.textContent = `⭐ ${rating.toFixed(1)} | 📅 ${year}`;
            card.appendChild(info);

            // Knappar för att lägga till i listor
            const btnRow = document.createElement("div");
            btnRow.className = "btn-row";

            const createAddButton = (icon, listType, tooltip) => {
                const btn = document.createElement("button");
                btn.textContent = icon;
                btn.title = tooltip;
                btn.onclick = (e) => {
                    e.stopPropagation();
                    addToList(listType, movie);
                };
                btnRow.appendChild(btn);
            };

            createAddButton("❤️", "favorites", "Lägg till i favoriter");
            createAddButton("👁️", "watchlist", "Lägg till i att-se-lista");
            createAddButton("✅", "completed", "Markera som sedd");

            card.appendChild(btnRow);
            movieGrid.appendChild(card);
        });
    }

    /**
     * Lägger till en film i användarens lista genom att skicka data till backend.
     */
    async function addToList(listType, movie) {
        try {
            const response = await fetch('/Movie/AddToUserList', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    username: user.username,
                    tmdbId: movie.id,
                    title: movie.title || movie.name,
                    posterPath: movie.poster_path || "",
                    overview: movie.overview || "",
                    genre: movie.genre_ids?.[0]?.toString() || "Unknown",
                    rating: movie.vote_average || 0,
                    releaseDate: movie.release_date || null,
                    listType: listType
                })
            });

            const result = await response.json();

            if (result.success) {
                alert("Film tillagd i listan!");
            } else {
                alert(result.message);
            }
        } catch (error) {
            console.error("Fel vid tillägg av film:", error);
            alert("Kunde inte lägga till film.");
        }
    }

    // Event listeners för filter och sökning
    const applyFiltersBtn = document.getElementById("applyFiltersBtn");
    const resetFiltersBtn = document.getElementById("resetFiltersBtn");
    const searchButton = document.getElementById("searchButton");
    const searchInput = document.getElementById("searchInput");
    const prevPageBtn = document.getElementById("prevPageDiscover");
    const nextPageBtn = document.getElementById("nextPageDiscover");

    if (applyFiltersBtn) {
        applyFiltersBtn.addEventListener("click", () => {
            currentGenre = document.getElementById("genreFilter")?.value || "";
            currentYear = document.getElementById("yearFilter")?.value || "";
            currentSort = document.getElementById("sortFilter")?.value || "popularity.desc";
            searchQuery = "";
            if (searchInput) searchInput.value = "";
            loadMovies(1);
        });
    }

    if (resetFiltersBtn) {
        resetFiltersBtn.addEventListener("click", () => {
            const genreFilter = document.getElementById("genreFilter");
            const yearFilter = document.getElementById("yearFilter");
            const sortFilter = document.getElementById("sortFilter");

            if (genreFilter) genreFilter.value = "";
            if (yearFilter) yearFilter.value = "";
            if (sortFilter) sortFilter.value = "popularity.desc";
            if (searchInput) searchInput.value = "";

            currentGenre = "";
            currentYear = "";
            currentSort = "popularity.desc";
            searchQuery = "";
            loadMovies(1);
        });
    }

    if (searchButton && searchInput) {
        searchButton.addEventListener("click", () => {
            const query = searchInput.value.trim();
            if (query) {
                searchQuery = query;
                currentGenre = "";
                currentYear = "";
                loadMovies(1);
            }
        });

        searchInput.addEventListener("keypress", (e) => {
            if (e.key === "Enter") {
                searchButton.click();
            }
        });
    }

    if (prevPageBtn) {
        prevPageBtn.addEventListener("click", () => {
            if (currentPage > 1) {
                loadMovies(currentPage - 1);
                window.scrollTo({ top: 0, behavior: 'smooth' });
            }
        });
    }

    if (nextPageBtn) {
        nextPageBtn.addEventListener("click", () => {
            loadMovies(currentPage + 1);
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }

    // Ladda filmer när sidan öppnas - DETTA ÄR DET VIKTIGA!
    console.log("Laddar filmer...");
    loadMovies(1);
});

