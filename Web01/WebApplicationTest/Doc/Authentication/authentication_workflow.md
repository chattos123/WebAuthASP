# Authentication & Security Workflow

This document outlines the end-to-end authentication, authorization, and account-lifecycle architecture for the **Atelier Hobby Gallery** full-stack application (`web-auth-ui` in React/Vite + `WebApplicationTest` in ASP.NET Core with SQLite/EF Core).

---

## 1. High-Level Architecture Overview

The authentication system pairs **stateless JWT access tokens** for fast API authorization with **server-side session tracking** in SQLite for secure logout, token revocation, and account management.

* **Frontend (`web-auth-ui`):** React UI running on Vite. Handles user input, stores tokens securely in memory/`localStorage`, decodes JWT claims for UI state (username, role), and attaches `Authorization: Bearer <token>` headers to protected requests.
* **Backend (`WebApplicationTest`):** ASP.NET Core Web API configured with Kestrel (`0.0.0.0:7141` HTTPS / `5042` HTTP) and the `ReactDevClient` CORS policy.
* **Security Middleware Pipeline Order (`Program.cs`):**
  1. `app.UseHttpsRedirection()`
  2. `app.UseCors("ReactDevClient")`
  3. `app.UseRateLimiter()` *(for brute-force protection)*
  4. `app.UseAuthentication()` *(validates JWT signature, issuer, audience, lifetime)*
  5. `app.UseAuthorization()` *(evaluates `[Authorize]` and `[Authorize(Roles = "Admin")]`)*

---

## 2. Core Authentication Flows

### A. User Registration (`POST /api/Auth/register`)
1. **Frontend:** User submits `username` and `password`. Basic UX hints display password requirements.
2. **Backend Validation (`AuthService`):**
   * Checks if the username already exists.
   * Validates password against **best practices** (minimum 8–12 characters, max 128 characters, rejects common weak passwords, encourages passphrases/variety).
   * Returns `400 Bad Request` with clear validation messages if checks fail.
3. **Hashing & Storage (`IUserRoleStore` / `SqliteAppDbContext`):**
   * Hashes the plaintext password using `IPasswordHasher<AppUser>` (salted PBKDF2).
   * Assigns the default role (`"User"`).
   * Saves the new `AppUser` record to SQLite (`app.db`).
4. **Response:** Returns `201 Created` (never returns the password or hash).

### B. User Login & JWT Issuance (`POST /api/Auth/login`)
1. **Rate Limiting:** ASP.NET Core `AddRateLimiter` protects the login endpoint against rapid automated requests (`429 Too Many Requests`).
2. **Brute-Force Lockout Check:**
   * Backend checks `LockoutEndUtc` on the user record. If currently locked out, returns a generic lockout/retry message without verifying the password.
3. **Credential Verification:**
   * Compares the submitted password against `PasswordHash` using `IPasswordHasher<AppUser>.VerifyHashedPassword`.
   * **On Failure:** Increments `FailedLoginCount`. If threshold (e.g., 5 attempts) is reached, sets `LockoutEndUtc` (e.g., +15 minutes). Returns a generic `401 Unauthorized` ("Invalid username or password") to prevent username enumeration.
   * **On Success:** Resets `FailedLoginCount` to `0` and clears `LockoutEndUtc`.
4. **Session & Token Creation:**
   * Creates a **Session / Refresh Token** record in SQLite (`SessionId` / `jti`, `UserId`, `ExpiresAt`, `RevokedAt`).
   * Generates a short-lived **JWT Access Token** containing claims: `NameIdentifier` (`UserId`), `Name` (`Username`), `Role` (`User` or `Admin`), and `jti` (Token ID).
5. **Frontend Handling:**
   * Receives `{ token }` (and refresh token/session info).
   * Decodes the JWT payload to update React UI state (showing signed-in user and Admin coupon controls if role is `Admin`).
   * Transitions from the Login/Register view to the Painting Gallery Workspace.

---

## 3. Sequence Diagram: Login & Protected API Request

```mermaid
sequenceDiagram
    autonumber
    actor User as User (Linux Browser)
    participant React as React App (web-auth-ui)
    participant API as ASP.NET Core API (Windows)
    participant Auth as AuthService / RateLimiter
    participant DB as SQLite (app.db)

    User->>React: Enter credentials & click "Sign In"
    React->>API: POST /api/Auth/login (JSON body)
    API->>Auth: Check Rate Limit (IP)
    Auth->>DB: Query AppUser by Username
    DB-->>Auth: Return AppUser (Hash, FailedLoginCount, LockoutEndUtc)
    
    alt Account is locked out
        Auth-->>React: 429 Too Many Requests / 403 Lockout message
    else Invalid password
        Auth->>DB: Increment FailedLoginCount (lock if >= 5)
        Auth-->>React: 401 Unauthorized ("Invalid credentials")
    else Valid password
        Auth->>DB: Reset FailedLoginCount & insert Session row
        Auth-->>React: 200 OK { token, expiresAt }
        React->>React: Store token & decode JWT claims (User, Role)
        React->>User: Render authenticated gallery workspace
    end

    Note over User,DB: Accessing a Protected Endpoint (e.g., Upload Painting)
    User->>React: Upload Painting / Submit Coupon
    React->>API: POST /api/paintings\nHeader: Authorization: Bearer <JWT>
    API->>API: Validate JWT signature, lifetime & Role claim
    API-->>React: 200 OK / 201 Created (or 401/403 if invalid/unauthorized)
```

---

## 4. Account Lifecycle & Security Requirements

### 1. Session Management
* **Short-lived JWTs** (15–60 minutes) limit exposure if a token is intercepted.
* **Server-Side Session Table:** Tracks active sessions per user (`Id`, `UserId`, `TokenId`, `CreatedAtUtc`, `ExpiresAtUtc`, `RevokedAtUtc`).
* **Silent Refresh / Expiration Handling:** If a protected API call returns `401 Unauthorized`, React clears local state and prompts the user to log in again (or exchanges a valid refresh token).

### 2. Log Out (`POST /api/Auth/logout`)
Requires `[Authorize]`. Must perform both **server-side** and **client-side** cleanup:
* **Server:** Marks the current session/refresh token as revoked (`RevokedAtUtc = DateTime.UtcNow`) in SQLite so the token cannot be reused even if copied.
* **Client:** Removes stored tokens from memory/`localStorage`, resets React auth state (`user`, `role`), and navigates back to the public landing gallery / login screen.

### 3. Delete Account (`DELETE /api/Auth/account`)
Requires `[Authorize]`:
* **Identity Source:** Extracts `UserId` strictly from the verified JWT `ClaimTypes.NameIdentifier` claim—never from the request body.
* **Confirmation:** Requires explicit UI confirmation (and optionally password re-entry).
* **Database Cleanup Strategy:**
  * **Soft Delete (Recommended for Marketplaces):** Set `IsDeleted = true`, `DeletedAtUtc = UtcNow`, anonymize/disable credentials, and revoke all active sessions. Preserves historical painting sales/comments integrity.
  * **Hard Delete:** Remove `AppUser` and configure cascading deletes or nullability for related `Paintings`, `Likes`, and `Comments`.
* **Client:** Triggers the same cleanup as Log Out.

### 4. Brute-Force Protection
* **Per-Account Lockout:** Track `FailedLoginCount` and `LockoutEndUtc` in `AppUser`.
* **Per-IP Rate Limiting:** Configure ASP.NET Core `builder.Services.AddRateLimiter(...)` on `/api/Auth/login` and `/api/Auth/register`.
* **Generic Errors:** Always return consistent error messages for wrong usernames and wrong passwords.

### 5. Password Validation Best Practices
* **Length:** Minimum 8–12 characters, maximum 128 characters (supports passphrases and password managers).
* **Blocklist:** Reject common weak passwords (e.g., `password123`, `12345678`, username matches).
* **Storage:** Always hash using `IPasswordHasher<AppUser>`. Never log, return, or store plaintext passwords.

---

## 5. Endpoint Authorization Matrix

| Feature | Route | HTTP Method | Auth Requirement |
| :--- | :--- | :--- | :--- |
| **Featured Gallery (Landing)** | `/api/Paintings/featured` | `GET` | `[AllowAnonymous]` |
| **Register** | `/api/Auth/register` | `POST` | `[AllowAnonymous]` + Rate Limit |
| **Login** | `/api/Auth/login` | `POST` | `[AllowAnonymous]` + Rate Limit |
| **Log Out** | `/api/Auth/logout` | `POST` | `[Authorize]` |
| **Delete Account** | `/api/Auth/account` | `DELETE` | `[Authorize]` |
| **Upload Painting** | `/api/paintings` | `POST` | `[Authorize]` |
| **Like / Comment** | `/api/paintings/{id}/like` | `POST` | `[Authorize]` |
| **Buy / Sell Painting** | `/api/paintings/{id}/buy` | `POST` | `[Authorize]` |
| **Create Coupon** | `/api/coupons` | `POST` | `[Authorize(Roles = "Admin")]` |