# Upload to GitHub

This guide pushes the **entire** solution: `backend/`, `client/`, and root files (`README.md`, `SOLUTION.md`, `VIDEO_DEMO_SCRIPT.md`, etc.).

`node_modules/`, `bin/`, and `obj/` are excluded via `.gitignore`.

---

## Prerequisites

1. **Git** — https://git-scm.com/download/win  
   After install, open a **new** PowerShell and run: `git --version`

2. **GitHub CLI** (optional but easiest) — https://cli.github.com/  
   Then: `gh auth login`

---

## Option A — GitHub CLI (recommended)

From the project root:

```powershell
cd c:\_Projects\InventoryManagement

git init
git add .
git status
git commit -m "Initial commit: Inventory Management API and Angular client"

gh repo create InventoryManagement --public --source=. --remote=origin --push
```

Use a different name if you prefer, e.g. `inventory-management-system`.

For a **private** repo:

```powershell
gh repo create InventoryManagement --private --source=. --remote=origin --push
```

---

## Option B — GitHub website + local git

### 1. Create empty repo on GitHub

- https://github.com/new  
- Name: `InventoryManagement` (or your choice)  
- **Do not** add README, .gitignore, or license (you already have them locally)

### 2. Push from your machine

```powershell
cd c:\_Projects\InventoryManagement

git init
git add .
git commit -m "Initial commit: Inventory Management API and Angular client"

git branch -M main
git remote add origin https://github.com/JeanFrancoisMaas/InventoryManagement
git push -u origin main
```

Replace `YOUR_USERNAME` and the repo name with yours.

---

## What gets uploaded

| Included | Excluded |
|----------|----------|
| `backend/src/**` (source) | `backend/**/bin/`, `backend/**/obj/` |
| `client/src/**`, `angular.json`, `package.json` | `client/node_modules/`, `client/dist/` |
| Root `README.md`, `SOLUTION.md`, `VIDEO_DEMO_SCRIPT.md` | `.vs/`, local secrets |

After clone, others run:

```powershell
# Backend
cd backend\src\InventoryManagement.Api
dotnet run

# Frontend
cd client
npm install
npm start
```

---

## Troubleshooting

**`git` not recognized** — Install Git and restart the terminal.

**Large push / slow** — Confirm `client/node_modules` is not staged (`git status` should not list it).

**Authentication failed** — Use GitHub CLI (`gh auth login`) or a [Personal Access Token](https://github.com/settings/tokens) instead of a password for HTTPS.

**Repo already exists on GitHub** — Skip `gh repo create` and only add remote + push:

```powershell
git remote add origin https://github.com/YOUR_USERNAME/InventoryManagement.git
git push -u origin main
```
