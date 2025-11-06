# 📊 BlazorGithubDashboard

A Blazor Server proof-of-concept that demonstrates federated authentication with GitHub OAuth2 authentication and displays the signed-in user's GitHub profile. This project is designed to be secure, easy to configure, and developer-friendly.


---

## 🚀 Features

- GitHub login using OAuth2/OIDC
- Displays GitHub user profile: username, avatar, email, and profile link
- Secure token handling with environment variables or user-secrets
- Clean separation of configuration and secrets

---

## 🛠️ Requirements

- [.NET SDK 7.0+](https://dotnet.microsoft.com/en-us/download)
- A GitHub account
- A GitHub OAuth App (see below)
- A browser that supports HTTPS localhost

---

## 🔐 GitHub OAuth App Setup

1. Go to [GitHub Developer Settings](https://github.com/settings/developers)
2. Create a new **OAuth App**
3. Use the following settings:
   - **Application name**: BlazorGithubDashboard
   - **Homepage URL**: `https://localhost:7104` the port may change for you
   - **Authorization callback URL**: `https://localhost:7104/signin-github`
4. Copy the **Client ID** and **Client Secret**

---

## ⚙️ Configuration

### 1. Clone the repository

`bash`
git clone https://github.com/pbenavidescoder/BlazorGithubDashboard.git
cd BlazorGithubDashboard

### 2. Create a local configuration file
Copy the example file and edit it:
cp appsettings.json.example appsettings.json

In appsettings.json, fill in your GitHub ClientId. Do not include your ClientSecret here if you plan to publish or share the project.

### 3. Set environment variables if you don't added them in the appsettings.json
You can choose one of the following methods:
Option A — PowerShell (temporary for current session)
$env:GITHUB_CLIENT_ID="your-client-id"
$env:GITHUB_CLIENT_SECRET="your-client-secret"
dotnet run --launch-profile "https"


Option B — PowerShell (persistent for future sessions)
setx GITHUB_CLIENT_ID "your-client-id"
setx GITHUB_CLIENT_SECRET "your-client-secret"


Note: Restart your terminal or Visual Studio after using setx.

Option C — Bash / macOS / WSL
export GITHUB_CLIENT_ID="your-client-id"
export GITHUB_CLIENT_SECRET="your-client-secret"
dotnet run --launch-profile "https"


Option D — dotnet user-secrets (recommended for local development)
dotnet user-secrets init
dotnet user-secrets set "Authentication:GitHub:ClientId" "your-client-id"
dotnet user-secrets set "Authentication:GitHub:ClientSecret" "your-client-secret"


▶️ Run the application
dotnet run --launch-profile "https"


Then open your browser at https://localhost:7104 and click Login with GitHub.

👤 What You’ll See
Once authenticated, the dashboard displays:
- Your GitHub username
- Your avatar
- Your GitHub ID
- Your public email (if available)
- A link to your GitHub profile

🧠 Security Notes
- Secrets are not committed to the repository.
- Use appsettings.json.example as a template only.
- Always store ClientSecret securely using environment variables or dotnet user-secrets.
- Never commit appsettings.json with real credentials.

📎 Resources
- GitHub OAuth Documentation https://docs.github.com/en/apps/oauth-apps
- Blazor Server Authentication https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-9.0&tabs=visual-studio

🤝 Contributing
This is a public proof-of-concept. Feel free to fork, extend, or submit pull requests to improve functionality (e.g., show repositories, contributions, or additional scopes).

