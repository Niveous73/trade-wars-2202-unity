# Trade Wars 2202

Trade Wars 2202 is a space trading game in the spirit of the classic BBS game Trade Wars 2002. You command a freighter with limited cargo holds, credits, and turns, move through a web of warp-linked sectors, and buy and sell fuel ore, organics, and equipment at ports that follow the original eight-class pattern.

## Open in Unity Hub

1. Install [Unity Hub](https://unity.com/download) and, from the Hub archive list, install editor **6000.3.29f1** (Unity 6.3 LTS).
2. In Unity Hub, choose **Add** → **Add project from disk**.
3. Select this repository's root folder, the one that contains `Assets`, `Packages`, and `ProjectSettings`.
4. Open the project and let the first import finish. Unity writes `.meta` files and the rest of `ProjectSettings`. Commit those generated files. `UserSettings/`, `Library/`, `Temp/`, and `Logs/` stay untracked.

## CI license secrets

EditMode tests run on pull requests and pushes with [game-ci/unity-test-runner](https://game.ci/docs/github/test-runner/). Until the three secrets below exist, the workflow fails in its first step and names the missing secrets. These steps are for a free Personal license. Follow the [game-ci activation guide](https://game.ci/docs/github/activation/) if you use a Professional serial (`UNITY_SERIAL` in place of `UNITY_LICENSE`).

1. Sign in to Unity Hub with the Unity account CI should use.
2. Open **Unity Hub → Preferences → Licenses**, click **Add**, and choose **Get a free personal license**. Finish Add even when a license is already listed. That writes the `.ulf` file.
3. Copy the whole file at `C:\ProgramData\Unity\Unity_lic.ulf`. `ProgramData` is hidden; paste the path into Explorer if you do not see the folder.
4. On GitHub, open this repository's **Settings → Secrets and variables → Actions → New repository secret** and create:
   - `UNITY_LICENSE` — the full text of `Unity_lic.ulf`
   - `UNITY_EMAIL` — the Unity account email
   - `UNITY_PASSWORD` — the Unity account password
5. Sign out of Unity Hub. Hub 3.7.0 and later has no Return license action for a Personal seat, and signing out releases the seat so CI can use it.
