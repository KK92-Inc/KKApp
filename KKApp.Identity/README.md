# Identity Server

In 1.0 we relied on keycloak to handle everything.

Instead we use OpenIddict to manage our own OAuth2.0 IDP.
This lets us be a lot more flexible in terms of control, modernity and features.

## Flows

| Where | What |
| --- | --- |
| `Controllers/AuthorizationController` | `/connect/authorize` (+ consent accept/deny), `/connect/token`, `/connect/logout`. Follows the OpenIddict *Dantooine* sample. |
| `Controllers/UserinfoController` | `/connect/userinfo`. |
| `Pages/Account/*` | Login, 2FA code, recovery code, email confirmation, plus `Manage/TwoFactor` and `Manage/Password`. |
| `Views/Authorization/*` | The consent and logout pages (MVC views because they belong to OIDC endpoints). |
| `Services/TokenIdentityFactory` | Builds the claims that end up in tokens. |

- **First-party clients** (implicit consent) get one *ad hoc* authorization per sign-in, so each browser/device is a session
  that the backend can list and revoke (`GET/DELETE /sessions`). **Third-party clients** (explicit consent) get a
  *permanent* authorization, which is the remembered consent.
- **Permissions** are `permission` claims on a user or on one of the user's roles. A token carries the permissions the user
  owns; third-party tokens only the ones that were also granted as scopes. First-party clients with the `api` scope get all of them.
- Sessions, app grants and revoking are intentionally **not** UI here: that is `KKApp.Backend`'s `SessionController`.
