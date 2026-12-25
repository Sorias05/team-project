# Path of Shadows

**Path of Shadows** is a puzzle-platformer in which all the gameplay mechanics are built around dynamic light and shadows.

The player constantly switches between two modes:

**Director Mode** - controls the light source (a flashlight or a flame). By moving it, the player changes the shape and position of the shadows cast by walls, crates, and columns.

**Performer Mode** - controls the shadow character. This shadow can only move through dark areas. If it enters the light, it instantly “vanishes” and returns to the checkpoint.

The goal of each level is simple: create a safe path (“shadow bridge”) out of shadows and guide the character from point A to point B.

<!-- > **Note:** The project name (`Path of Shadows`) is a temporary placeholder. You can update it anytime in **Settings → Secrets and variables → Actions → Variables → `GAME_NAME`** (for CI/CD artifacts and releases) and in Unity under **Project Settings → Player → Product Name**. -->

---

## Repository Structure

```text
.
├── .github/
│   └── workflows/              # CI/CD
│       └── release-build.yml
│       └── pr-check.yml
├── project/                    # Unity project root
│   ├── Assets/
│   ├── Packages/
│   └── ProjectSettings/
├── .gitattributes              # Git LFS rules & Unity text/merge settings
├── .gitignore                  # Unity, IDE, build, and OS ignores
└── README.md
```

---

## Prerequisites

- **Git** & **[Git LFS](https://git-lfs.com/)** (required for binary assets like textures, 3D models, and audio)
- **Unity Hub** + the exact Unity Editor version specified in `project/ProjectSettings/ProjectVersion.txt` (once the project is initialized)

---

## Getting Started

1. **Install Git LFS** (once per machine):
   ```bash
   git lfs install
   ```
2. **Clone the repository:**
   ```bash
   git clone https://github.com/Sorias05/team-project.git
   cd team-project
   ```
3. **Open in Unity:**
   - Open **Unity Hub** → **Add** → select the `project/` folder.
   - Only `Assets/`, `Packages/`, and `ProjectSettings/` are tracked in Git. Local caches (`Library/`, `Temp/`, `Logs/`, `Builds/`) are ignored automatically.

### Required Unity Editor Settings

Before committing scenes, prefabs, or assets, ensure these settings are enabled in **Edit → Project Settings → Editor**:
- **Version Control → Mode:** `Visible Meta Files`
- **Asset Serialization → Mode:** `Force Text`

*(Always commit `.meta` files together with their corresponding assets.)*

---

## Branching & Jira Workflow

We use a simplified Git flow integrated with **GitHub for Jira**:

| Branch | Purpose | Releases |
| :--- | :--- | :--- |
| `main` | Stable, submission-ready builds | Full Release (`v1.0.0`) |
| `dev` | Integration branch for ongoing work | Pre-release (`v0.1.0-rc.1-test`) |
| `feat/<JIRA-ID>-short-desc` | New features branched from `dev` | None (PR into `dev`) |
| `fix/<JIRA-ID>-short-desc` | Bug fixes branched from `dev` | None (PR into `dev`) |

### Naming Conventions

Include the Jira issue key (`TP-XXX`) so Jira automatically links branches, commits, and PRs:
- **Branch:** `feat/TP-12-player-movement`
- **Commit:** `TP-12: add basic WASD movement`
- **Pull Request:** `TP-12: Add player movement`

Direct pushes and force pushes to `main` and `dev` are blocked. All changes go through Pull Requests.

### Pull Request Checklist

When opening a Pull Request into `dev` or `main`, please include:
- **Jira Task:** Link or key (e.g., `TP-XXX`)
- **Summary:** Brief description of what was changed
- **How to test:** Scene name and steps to verify the changes

---

## CI/CD & Releases

The automated pipeline lives in `.github/workflows/release-build.yml` and runs only for `main` and `dev` (or tags belonging to their history).

### Triggers

- **Manual run (`Actions → Build and Release Unity Game → Run workflow`):**
  Choose the target platform (`StandaloneWindows64` or `StandaloneLinux64`). Builds the game, runs a smoke test, and uploads a `.zip` + `.sha256` checksum as a workflow artifact (14-day retention).
- **Push tag `v*`:**
  - Tag from **`dev`** (e.g., `v0.1.0-rc.1`) → creates a **Pre-release** named `<GAME_NAME> v0.1.0-rc.1-test`.
  - Tag from **`main`** (e.g., `v0.1.0`) → creates a **Latest Release** named `<GAME_NAME> v0.1.0`.

### Required Repository Configuration (for CI)

Once the Unity project is added, configure the following under **Settings → Secrets and variables → Actions**:

- **Variables:**
  - `GAME_NAME` - display/archive name for the game.
  - `GAME_FOLDER` - game folder
- **Secrets** (for Unity Personal license activation):
  - `UNITY_EMAIL` - Unity account email.
  - `UNITY_PASSWORD` - Unity account password.
  - `UNITY_LICENSE` - contents of the `.ulf` activation file.

### Creating a Release with Tags

Releases are created by pushing a Git tag starting with `v` after changes are merged into `dev` or `main`:

```bash
git checkout dev        # or main for a final build
git pull
git tag v0.1.0-rc.1     # use v0.1.0 / v1.0.0 for main
git push origin v0.1.0-rc.1
```

---

## Git LFS Tracked Assets

Large binary files are tracked via Git LFS (configured in `.gitattributes`), including:
- **3D & Design:** `.fbx`, `.obj`, `.blend`, `.psd`
- **Images:** `.png`, `.jpg`
- **Audio:** `.wav`, `.mp3`, `.ogg`
- **Fonts:** `.ttf`, `.otf`
