import { useState } from "react";
import "./App.css";

const API_BASE_URL = "https://localhost:7141"; // Replace with your HTTPS port from Properties/launchSettings.json

export default function App() {
  const [mode, setMode] = useState("login"); // "login" | "register"
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [role, setRole] = useState("User");

  const [isSubmitting, setIsSubmitting] = useState(false);
  const [statusMessage, setStatusMessage] = useState("");
  const [errorMessage, setErrorMessage] = useState("");
  const [token, setToken] = useState("");

  function switchMode(nextMode) {
    setMode(nextMode);
    setStatusMessage("");
    setErrorMessage("");
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setIsSubmitting(true);
    setStatusMessage("");
    setErrorMessage("");

    const endpoint =
      mode === "register"
        ? `${API_BASE_URL}/api/Auth/register`
        : `${API_BASE_URL}/api/Auth/login`;

    const payload =
      mode === "register"
        ? { username, password, role }
        : { username, password };

    try {
      const response = await fetch(endpoint, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(payload),
      });

      const data = await response.json().catch(() => ({}));

      if (!response.ok) {
        setErrorMessage(
          data.message || `Request failed with status ${response.status}.`
        );
        return;
      }

      if (mode === "register") {
        setStatusMessage(
          data.message || "User registered successfully. You can log in now."
        );
        setMode("login");
        setPassword("");
      } else {
        setToken(data.token || "");
        setStatusMessage("Logged in successfully. JWT received.");
      }
    } catch (err) {
      setErrorMessage(
        err instanceof Error
          ? `Network error: ${err.message}`
          : "Could not reach the API server."
      );
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <main className="auth-shell">
      <section className="auth-card" aria-label="Authentication">
        <div className="auth-header">
          <h1>WebAuthASP UI</h1>
          <p className="auth-subtitle">
            {mode === "login"
              ? "Sign in to receive a JWT token."
              : "Create a new user in the database."}
          </p>
        </div>

        <div className="mode-toggle" role="tablist" aria-label="Auth mode">
          <button
            type="button"
            role="tab"
            aria-selected={mode === "login"}
            className={`mode-btn ${mode === "login" ? "active" : ""}`}
            onClick={() => switchMode("login")}
            disabled={isSubmitting}
          >
            Login
          </button>
          <button
            type="button"
            role="tab"
            aria-selected={mode === "register"}
            className={`mode-btn ${mode === "register" ? "active" : ""}`}
            onClick={() => switchMode("register")}
            disabled={isSubmitting}
          >
            Register
          </button>
        </div>

        <form className="auth-form" onSubmit={handleSubmit}>
          <div className="field">
            <label htmlFor="username">Username</label>
            <input
              id="username"
              type="text"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              placeholder="Enter username"
              required
            />
          </div>

          <div className="field">
            <label htmlFor="password">Password</label>
            <input
              id="password"
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="Enter password"
              required
            />
          </div>

          {mode === "register" && (
            <div className="field">
              <label htmlFor="role">Role</label>
              <select
                id="role"
                value={role}
                onChange={(e) => setRole(e.target.value)}
              >
                <option value="User">User</option>
                <option value="Admin">Admin</option>
              </select>
            </div>
          )}

          <button type="submit" className="submit-btn" disabled={isSubmitting}>
            {isSubmitting
              ? "Please wait..."
              : mode === "login"
              ? "Sign In"
              : "Create Account"}
          </button>
        </form>

        {errorMessage && (
          <p
            className="status-banner"
            role="alert"
            style={{
              background: "#fef2f2",
              borderColor: "#fecaca",
              color: "#991b1b",
            }}
          >
            {errorMessage}
          </p>
        )}

        {statusMessage && (
          <p className="status-banner" role="status">
            {statusMessage}
          </p>
        )}

        {token && (
          <div className="status-banner" style={{ wordBreak: "break-all" }}>
            <strong>JWT Token:</strong>
            <div>{token}</div>
          </div>
        )}
      </section>
    </main>
  );
}