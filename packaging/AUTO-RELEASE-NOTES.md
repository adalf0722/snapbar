<!-- snapbar-run: {run} -->
<!-- snapbar-source: {commit} -->

[下載 Windows x64 / Download Windows x64](https://github.com/{repository}/releases/download/{version}/SnapBar-{version}-win-x64.zip)

Windows x64 · 預覽版 / Preview · 未簽章 / Unsigned · 手動更新 / Manual updates

> **首次執行**　完整解壓縮 ZIP 後，開啟 `SnapBar.App.exe`。此預覽版尚未簽章，Windows SmartScreen 可能顯示「Windows 已保護您的電腦」。只有在確認 ZIP 來自本頁上方連結、信任此版本且公司政策允許時，才選「其他資訊」→「仍要執行」。若防毒軟體偵測到威脅或來源不明，請停止執行。
>
> **First run**　Extract the entire ZIP and open `SnapBar.App.exe`. This preview is unsigned, so SmartScreen may show “Windows protected your PC.” Choose **More info** → **Run anyway** only if you downloaded the ZIP from the link above, trust this release, and your organization allows it. Stop if your antivirus detects a threat or you’re unsure of the source.

{changes}

<details>
<summary>完整說明與技術資訊 / Full details &amp; technical information</summary>

{details}

### 安裝說明 / Installation

請將 ZIP 完整解壓縮到新的資料夾，結束舊版後執行 `SnapBar.App.exe`；既有個人設定會沿用。不需另裝 .NET。Source code ZIP 是原始碼，請使用上方 Windows 下載連結。

Extract the entire ZIP to a new folder, quit the old version, and run `SnapBar.App.exe`. Your settings are kept. No separate .NET installation is needed. Use the Windows download above; the Source code ZIP contains source files.

混合 DPI 與部分跨 App 情境仍待人工驗證。詳細使用方式與限制見套件內 `README.md`、`README.en.md` 及 `VALIDATION.md`。

Mixed-DPI and some cross-app scenarios still need manual verification. See the included `README.en.md`, `README.md` and `VALIDATION.md` for instructions and limitations.

### 驗證與來源 / Verification & source

完整變更 / Full comparison: {comparison}

來源 commit / Source commit: `{commit}`

已核對與來源相符的本機 Release 桌面測試紀錄，並通過雲端檢查、自含式建置、Probe／啟動 smoke、ZIP 與 SHA-256 核對。同名 `.zip.sha256` 附件提供校驗碼。

Verified against local Release desktop-test evidence for this source commit, with cloud checks, self-contained builds, Probe/startup smoke tests, ZIP validation and SHA-256 verification. Checksums are provided in the matching `.zip.sha256` asset.

</details>
