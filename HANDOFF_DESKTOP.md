# Handoff Instructions for Desktop Agent (Unity project transfer)

## Why this handoff is needed
The Web agent environment cannot operate files on your Windows local disk directly. It can only edit the workspace repo in this session. In addition, GitHub connectivity from this environment may fail depending on network policy. Therefore, changes may exist only in this session workspace and not in your intended remote repository.

## Current state (source of truth)
- Local repo path in cloud: `/workspace/codex_rpggame`
- Current branch: `work`
- Latest commit:
  - `478bb39 Implement one-scene Unity prototype for TimeShift Love RPG`
- Files added in that commit:
  - `Assets/Scripts/GameManager.cs`
  - `Assets/Scripts/UIManager.cs`
  - `Assets/Scripts/DataManager.cs`
  - `Assets/Scripts/LogData.cs`
  - `README.md`

## What the Desktop agent should do
Run these commands on a machine that can access GitHub:

```bash
# 1) Clone your target repo
 git clone https://github.com/yo-star0/My-project-2026-05-04_17-47-30.git
 cd My-project-2026-05-04_17-47-30

# 2) Create a working branch (replace if you already have one)
 git checkout -b feat/timeshift-prototype

# 3) Copy the 5 files from the source package/workspace into this repo
#    Required paths:
#    Assets/Scripts/GameManager.cs
#    Assets/Scripts/UIManager.cs
#    Assets/Scripts/DataManager.cs
#    Assets/Scripts/LogData.cs
#    README.md

# 4) Commit
 git add Assets/Scripts/GameManager.cs Assets/Scripts/UIManager.cs Assets/Scripts/DataManager.cs Assets/Scripts/LogData.cs README.md
 git commit -m "Implement one-scene Unity prototype for TimeShift Love RPG"

# 5) Push to your target branch (example: main)
 git push -u origin feat/timeshift-prototype
```

## Unity-side import checklist
1. Open Unity project `My project`.
2. Ensure these scripts exist under `Assets/Scripts/`:
   - `GameManager.cs`
   - `UIManager.cs`
   - `DataManager.cs`
   - `LogData.cs`
3. Create/open `MainScene`.
4. Create empty GameObject (e.g. `Bootstrap`) and attach:
   - `GameManager`
   - `UIManager`
   - `DataManager`
5. Press Play and verify:
   - UI appears (map/log/dialog/choices/affection/intervene)
   - choice flow progresses to END
   - affection updates and branch behavior changes

## If user wants strict repo-to-repo transfer
Alternative: export this commit as patch and apply on desktop.

```bash
# in source repo with commit 478bb39
git format-patch -1 478bb39 --stdout > timeshift.patch

# in target repo (desktop)
git apply timeshift.patch
```

## Notes for follow-up fixes
The user reported dissatisfaction with final behavior and wants additional fixes based on inline comments. Those comments were not available in this environment context, so desktop agent should gather concrete issue list and patch logic/UI accordingly.

## Clarification
If repository mismatch happened, it is usually because the Web agent worked in a different workspace repo than the user-intended GitHub target. Always verify target remote URL before commit/push on desktop.
