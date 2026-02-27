// Discover page

const API_KEY = "65b97de5a131672d39836480ef9bd103";
const IMG_PATH = "https://image.tmdb.org/t/p/w500";
const PLACEHOLDER = "/images/placeholder.png";

let currentPage = 1;
let currentGenre = "";
let currentYear = "";
let currentSortBy = "popularity.desc";
let currentSearchQuery = "";

document.addEventListener("DOMContentLoaded", () => {
    console.log("discover.js loaded");

    const movieGrid = document.getElementById("movieGrid");
    const filterForm = document.getElementById("filterForm");
    const searchButton = document.getElementById("searchButton");
    const searchInput = document.getElementById("searchInput");
    const prevPageBtn = document.getElementById("prevPage");
    const nextPageBtn = document.getElementById("nextPage");
    const currentPageSpan = document.getElementById("currentPage");
    const resetBtn = document.getElementById("resetBtn");
    const sectionTitle = document.getElementById("sectionTitle");

  
    // Hämta filmer från TMDB 

    async function fetchMovies(page = 1) {
        try {
            movieGrid.innerHTML = "<p>Laddar filmer...</p>";

            let url;

            // Om det finns en sökning
            if (currentSearchQuery) {
                url = `https://api.themoviedb.org/3/search/movie?api_key=${API_KEY}&query=${encodeURIComponent(currentSearchQuery)}&page=${page}&language=sv-SE`;
                sectionTitle.textContent = `Sökresultat för: "${currentSearchQuery}"`;
            }
            // Annars använd discover med filter
            else {
                url = `https://api.themoviedb.org/3/discover/movie?api_key=${API_KEY}&page=${page}&sort_by=${currentSortBy}&language=sv-SE`;

                // Lägg till genre-filter
                if (currentGenre) {
                    url += `&with_genres=${currentGenre}`;
                }

                // Lägg till år-filter
                if (currentYear) {
                    url += `&primary_release_year=${currentYear}`;
                }

                // Uppdatera titel baserat på filter
                if (currentGenre || currentYear) {
                    sectionTitle.textContent = "Filtrerade filmer";
                } else {
                    sectionTitle.textContent = "Populära filmer";
                }
            }

            console.log("📡 Fetching:", url);

            const response = await fetch(url);
            const data = await response.json();

            if (data.results && data.results.length > 0) {
                console.log(`🎬 Laddade ${data.results.length} filmer från sida ${page}`);
                renderMovies(data.results);

                // Uppdatera paginering
                currentPage = page;
                currentPageSpan.textContent = currentPage;

                prevPageBtn.disabled = currentPage === 1;
                nextPageBtn.disabled = currentPage >= data.total_pages || data.total_pages === 0;

            } else {
                movieGrid.innerHTML = "<p>Inga filmer hittades. Prova andra filter!</p>";
                prevPageBtn.disabled = true;
                nextPageBtn.disabled = true;
            }

        } catch (error) {
            console.error(" Error fetching movies:", error);
            movieGrid.innerHTML = "<p>Kunde inte ladda filmer. Försök igen senare.</p>";
        }
    }

    // Rendera filmer
    function renderMovies(movies) {
        movieGrid.innerHTML = "";

        movies.forEach(movie => {
            const title = escapeHtml(movie.title || movie.name);
            const poster = movie.poster_path ? IMG_PATH + movie.poster_path : PLACEHOLDER;
            const rating = movie.vote_average ? movie.vote_average.toFixed(1) : "N/A";
            const year = movie.release_date ? movie.release_date.substring(0, 4) : "N/A";

            const card = document.createElement("div");
            card.className = "movie-card";
            card.innerHTML = `
                <img src="${poster}" alt="${title}" onerror="this.src='${PLACEHOLDER}'">
                <h3>${title}</h3>
                <p class="movie-info">⭐ ${rating} | 📅 ${year}</p>
            `;

            // Klick för att visa mer info (kan utvecklas senare)
            card.onclick = () => {
                console.log("Klickade på:", movie.title);
                // Här kan du lägga till modal med mer info
            };

            movieGrid.appendChild(card);
        });
    }
    
    // Filter formulär

    filterForm.addEventListener("submit", (e) => {
        e.preventDefault();

        currentGenre = document.getElementById("genre").value;
        currentYear = document.getElementById("year").value;
        currentSortBy = document.getElementById("sortBy").value;
        currentSearchQuery = ""; // Rensa sökning när man filtrerar
        searchInput.value = "";

        console.log("🔍 Filter tillämpade:", { currentGenre, currentYear, currentSortBy });

        currentPage = 1; // Återställ till sida 1
        fetchMovies(1);
    });
    
    // Filter formulär 
    resetBtn.addEventListener("click", () => {
        document.getElementById("genre").value = "";
        document.getElementById("year").value = "";
        document.getElementById("sortBy").value = "popularity.desc";
        searchInput.value = "";

        currentGenre = "";
        currentYear = "";
        currentSortBy = "popularity.desc";
        currentSearchQuery = "";

        console.log("🔄 Filter återställda");

        currentPage = 1;
        fetchMovies(1);
    });

    // Sökning
    
    searchButton.addEventListener("click", () => {
        const query = searchInput.value.trim();

        if (query) {
            currentSearchQuery = query;
            // Rensa filter när man söker
            currentGenre = "";
            currentYear = "";
            document.getElementById("genre").value = "";
            document.getElementById("year").value = "";

            console.log("🔍 Söker efter:", query);

            currentPage = 1;
            fetchMovies(1);
        }
    });

    // Sök med Enter-tangent
    searchInput.addEventListener("keypress", (e) => {
        if (e.key === "Enter") {
            searchButton.click();
        }
    });

    // Paginering
    
    prevPageBtn.addEventListener("click", () => {
        if (currentPage > 1) {
            fetchMovies(currentPage - 1);
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    });

    nextPageBtn.addEventListener("click", () => {
        fetchMovies(currentPage + 1);
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
    // Initialisering
    fetchMovies(1); // Ladda första sidan vid start
});