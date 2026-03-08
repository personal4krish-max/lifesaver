# 🩸 LifeSaver — ASP.NET Core 8 Edition
### Blood & Organ Donation Platform with Real-Time Notifications + PWA (App)

---

## 🌟 FEATURES
- ✅ User registration (Donor / Patient)
- ✅ Admin dashboard — manage users, requests, inventory
- ✅ Blood & organ request system
- ✅ Search donors by blood group, city, organ
- ✅ Search patients
- ✅ Live blood/organ inventory
- ✅ **Real-time notifications via SignalR** — All donors & admin notified INSTANTLY on every device when:
  - A new patient registers
  - A request is submitted
- ✅ Success stories / testimonials
- ✅ Donation facts & education
- ✅ Profile management
- ✅ Forgot / reset password
- ✅ Status update (Available / Donated / Unavailable)
- ✅ **PWA (Progressive Web App)** — Install on phone/desktop like a native app
- ✅ Offline support with service worker

---

## 🛠️ STEP 1: Install Prerequisites (One-Time Setup)

### A. Install .NET 8 SDK
👉 Go to: https://dotnet.microsoft.com/download/dotnet/8.0
- Click **"Download .NET 8.0 SDK"**
- Choose your OS (Windows / Mac / Linux)
- Install it (click Next → Next → Finish)
- **Verify**: Open Command Prompt or Terminal and type:
  ```
  dotnet --version
  ```
  You should see `8.0.xxx`

### B. Install Visual Studio Code (Free Editor)
👉 Go to: https://code.visualstudio.com/
- Download and install
- Open VS Code → Extensions (Ctrl+Shift+X) → Search "C#" → Install the **C# Dev Kit** extension

---

## 🚀 STEP 2: Setup & Run the Project

### A. Extract the ZIP
- Extract **LifeSaver.zip** to a folder, e.g., `C:\LifeSaver` or `~/LifeSaver`

### B. Open Terminal in the Project Folder
- Windows: Right-click the `LifeSaver` folder → "Open in Terminal"
- Mac/Linux: Open Terminal → `cd ~/LifeSaver`

### C. Restore Packages (Internet Required, One-Time)
```bash
dotnet restore
```
This downloads all dependencies automatically. Wait for it to finish.

### D. Build the Project
```bash
dotnet build
```
You should see **Build succeeded** with 0 errors.

### E. Run the Project
```bash
dotnet run
```
Look for output like:
```
Now listening on: http://localhost:5000
```

### F. Open in Browser
- Open: **http://localhost:5000**
- LifeSaver is now running! 🎉

---

## 🔐 STEP 3: Default Admin Login

The database is **automatically created** on first run with:
- **Email:** admin@lifesaver.com
- **Password:** admin123

**IMPORTANT:** Change the admin password after first login!

---

## 🔔 STEP 4: Test Real-Time Notifications

1. Open **two browser windows**
2. In Window 1: Login as Admin or a Donor
3. In Window 2: Register a new patient account
4. **Watch Window 1** — you'll see a real-time notification pop up instantly! 🔔

To test on phone:
1. Find your computer's IP address:
   - Windows: `ipconfig` → look for IPv4 (e.g., 192.168.1.5)
   - Mac: `ifconfig` or System Settings → Wi-Fi → Details
2. Open `LifeSaver\Properties\launchSettings.json`, change URLs to include `0.0.0.0`:
   ```json
   "applicationUrl": "http://0.0.0.0:5000"
   ```
3. Run `dotnet run`
4. On your phone (same Wi-Fi): open `http://192.168.1.5:5000`
5. Notifications work across all devices on the same network!

---

## 📱 STEP 5: Install as App on Phone (PWA - No App Store Needed!)

### On Android (Chrome):
1. Open the website on Chrome
2. Tap the **3-dot menu** (⋮) → **"Add to Home Screen"** or **"Install App"**
3. Tap Install → Done!
4. LifeSaver is now on your home screen like a native app ✅

### On iPhone (Safari):
1. Open the website in Safari
2. Tap the **Share button** (📤) at the bottom
3. Scroll down → Tap **"Add to Home Screen"**
4. Tap **"Add"** → Done!

### On Desktop (Chrome/Edge):
1. Open the site in Chrome or Edge
2. Look for the **install icon** (⊕) in the address bar
3. Click it → **"Install"**

---

## 🌐 STEP 6: FREE Deployment on Railway.app

Railway gives you a free PostgreSQL/SQLite app hosting. Perfect for this project!

### A. Create Free Account
1. Go to: https://railway.app
2. Sign up with GitHub (free)

### B. Create GitHub Repository
1. Go to: https://github.com → Sign in → **"New Repository"**
2. Name it `lifesaver` → Create
3. In your project folder, run:
   ```bash
   git init
   git add .
   git commit -m "Initial LifeSaver commit"
   git branch -M main
   git remote add origin https://github.com/YOUR_USERNAME/lifesaver.git
   git push -u origin main
   ```

### C. Deploy on Railway
1. Go to: https://railway.app/new
2. Click **"Deploy from GitHub repo"**
3. Select your `lifesaver` repository
4. Railway auto-detects ASP.NET Core and deploys it!
5. Click on your deployment → **"Settings"** → **"Generate Domain"**
6. Your app is live at: `https://lifesaver-xxx.up.railway.app` 🎉

### D. Environment Variables on Railway
In Railway dashboard → Your project → **Variables**, add:
```
ASPNETCORE_ENVIRONMENT = Production
ASPNETCORE_URLS = http://0.0.0.0:$PORT
```

---

## 🌐 ALTERNATIVE: Deploy FREE on Render.com

1. Go to: https://render.com → Sign up free with GitHub
2. **New → Web Service** → Connect your GitHub repo
3. Settings:
   - **Environment:** Docker (or select .NET)
   - **Build Command:** `dotnet publish -c Release -o out`
   - **Start Command:** `dotnet out/LifeSaver.dll`
4. Click **"Create Web Service"**
5. Free tier URL: `https://lifesaver.onrender.com`

---

## 📦 STEP 7: Convert to APK (Android App) using PWA Builder

You can generate a real APK from the PWA for free!

### Method 1: PWA Builder (Easiest, 100% Free)
1. Deploy your site first (Step 6)
2. Go to: https://www.pwabuilder.com
3. Enter your site URL (e.g., `https://lifesaver.up.railway.app`)
4. Click **"Start"** — it analyzes your PWA
5. Click **"Package for stores"**
6. Select **Android** → **"Download Package"**
7. You get an `.apk` file ready to install on any Android phone!

### Method 2: Install APK on Android
1. Enable "Install from Unknown Sources":
   - Android Settings → Security → Enable "Unknown sources"
2. Copy the `.apk` to your phone
3. Open it → Install
4. Done! LifeSaver is now a real native-looking app on your phone ✅

---

## 🗂️ PROJECT STRUCTURE

```
LifeSaver/
├── Controllers/
│   ├── HomeController.cs       ← Landing page, Facts
│   ├── AccountController.cs    ← Login, Register, Forgot/Reset password
│   ├── AdminController.cs      ← Admin dashboard, manage users/requests
│   ├── DashboardController.cs  ← Donor/Patient dashboard
│   ├── RequestController.cs    ← Submit requests (triggers real-time notif)
│   ├── ProfileController.cs    ← Profile management
│   └── SearchController.cs     ← Search donors & patients
├── Hubs/
│   └── NotificationHub.cs      ← SignalR Hub (real-time magic ✨)
├── Models/
│   ├── Models.cs               ← User, Request, Inventory, Story
│   └── ViewModels.cs           ← ViewModels for forms
├── Data/
│   └── AppDbContext.cs         ← Database context (SQLite)
├── Views/                      ← All Razor HTML views
│   ├── Home/                   ← Landing, Facts
│   ├── Account/                ← Login, Register, ForgotPassword
│   ├── Admin/                  ← Admin dashboard, AddStock
│   ├── Dashboard/              ← Main user dashboard
│   ├── Request/                ← Request form
│   ├── Search/                 ← Search donors/patients
│   ├── Profile/                ← Edit profile
│   └── Shared/                 ← _Layout (with SignalR)
├── wwwroot/
│   ├── css/site.css
│   ├── js/site.js
│   ├── sw.js                   ← Service Worker (PWA offline)
│   ├── manifest.json           ← PWA manifest
│   └── images/                 ← App icons
├── Program.cs                  ← App startup (DB auto-creates)
├── LifeSaver.csproj
└── lifesaver.db                ← SQLite database (auto-created)
```

---

## ⚡ HOW REAL-TIME NOTIFICATIONS WORK

```
Patient submits request
        ↓
RequestController.Create() runs
        ↓
SignalR Hub notifies:
  → "donor" group (all logged-in donors)
  → "admin" group (admin)
        ↓
Browser receives message via WebSocket
        ↓
showToast() displays notification card
  → Red toast pops up with sound on EVERY device ✅
```

Every donor who is currently logged in (on phone, tablet, or desktop) receives the notification **instantly**, without refreshing.

---

## 🆘 TROUBLESHOOTING

| Problem | Fix |
|---------|-----|
| `dotnet: command not found` | Restart terminal after installing .NET SDK |
| Port 5000 already in use | Run `dotnet run --urls http://localhost:5001` |
| Database errors | Delete `lifesaver.db` and re-run |
| SignalR not connecting | Check browser console (F12) for errors |
| Notifications not showing | Allow notifications in browser when prompted |

---

## 📝 IMPORTANT SECURITY NOTES FOR PRODUCTION

1. **Change admin password** immediately after first login
2. Add **HTTPS** (Railway/Render provide this automatically)
3. Set a strong **session secret** in appsettings.json
4. For email password reset: Integrate **SendGrid** (free tier) or **SMTP**

---

Made with ❤️ for the LifeSaver project.
