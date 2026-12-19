import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { API_BASE_URL } from "../config/api";

export default function LandingPage({ token, onLogout }) {
  const [paintings, setPaintings] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    let ignore = false;

    async function fetchFeaturedPaintings() {
      setLoading(true);
      setError("");

      try {
        const response = await fetch(`${API_BASE_URL}/api/Paintings/featured`);
        if (!response.ok) {
          throw new Error(`Failed to load paintings (status ${response.status}).`);
        }
        const data = await response.json();
        if (!ignore) {
          setPaintings(Array.isArray(data) ? data.slice(0, 2) : []);
        }
      } catch (err) {
        if (!ignore) {
          setError(
            err instanceof Error
              ? `Could not load paintings: ${err.message}`
              : "Could not load paintings."
          );
        }
      } finally {
        if (!ignore) {
          setLoading(false);
        }
      }
    }

    fetchFeaturedPaintings();
    return () => {
      ignore = true;
    };
  }, []);

  return (
    <main className="gallery-shell">
      <header className="top-bar">
        <div>
          <h1>Hobby Painting Gallery</h1>
          <p className="auth-subtitle">
            Featured works stored as binary BLOBs in SQLite.
          </p>
        </div>

        <nav className="nav-actions" aria-label="Primary navigation">
          {token ? (
            <>
              <span className="session-badge">Signed in</span>
              <button type="button" className="secondary-btn" onClick={onLogout}>
                Log Out
              </button>
            </>
          ) : (
            <Link className="primary-link-btn" to="/login">
              Login / Register
            </Link>
          )}
        </nav>
      </header>

      <section aria-label="Featured Paintings">
        {loading && <p>Loading 2 default paintings...</p>}
        {error && (
          <p
            className="status-banner"
            role="alert"
            style={{
              background: "#fef2f2",
              borderColor: "#fecaca",
              color: "#991b1b",
            }}
          >
            {error}
          </p>
        )}

        <div className="paintings-grid">
          {paintings.map((painting) => (
            <article key={painting.id ?? painting.title} className="painting-card">
              <img
                src={painting.imageUrl}
                alt={painting.title}
                className="painting-image"
              />
              <div className="painting-meta">
                <h2>{painting.title}</h2>
                <p>Artist: {painting.artistName}</p>
                <strong>${Number(painting.price).toFixed(2)}</strong>
              </div>
            </article>
          ))}
        </div>
      </section>
    </main>
  );
}