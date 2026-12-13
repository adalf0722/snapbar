# P0 驗證紀錄

## 2026-12-13 命令提示字元的檔案位置

在 Windows Terminal 裡的命令提示字元，拖選輸出中的完整資料夾路徑，再從「更多動作」點「檔案位置」。修正前讀取選取成功，動作的第一輪 UI Automation 複查在焦點檢查回傳 `focus-changed`，尚未查詢路徑。對照組使用命令提示字元中的測試資料夾和記事本。

展開終端視窗的「更多動作」時保留原視窗在前景，點搜尋欄才啟用原生搜尋輸入。使用者在原視窗用同一路徑再次操作後，確認檔案總管開到原資料夾。診斷記錄顯示前後兩輪複查、路徑準備和檔案總管呼叫皆成功。重現與複驗的階段記錄存於 `artifacts/console-path-focus/`。傳統主控台視窗及混合 DPI 尚未實測。

Core 768、Keyboard 26、PathActions 11、PathWorker 17 項通過。PathActions 前兩次執行時，檔案總管未在時限內確認選中測試檔案；第三次執行通過。最後一輪的路徑測試報告位於 `artifacts/checks/desktop/20261213T140841556Z-de0b8583072d4880806ef497acde5250/report.json`。

## 2026-11-30 Chrome 首次開啟 AI 改寫

使用者回報在 Chrome 第一次選字後點擊「AI 改寫」，動作列收起但面板未出現，第二次選字才正常。以獨立 Chrome 設定檔開啟本機測試頁，用原生滑鼠拖選與點擊。Chrome 應用程式視窗搭配新控制器，以及一般 Chrome 分頁搭配完整背景初始化，首次與第二次皆通過 UI Automation 選取驗證並開啟面板。原分頁上的失敗尚待重現。

桌面 AiPanel 套件有 330 項通過。新增案例在開啟任何 AI 視窗前，用原生輸入完成第一次選字與點擊，並確認開啟面板時不會送出 AI 請求。開啟路徑的診斷只記錄點擊、來源驗證與視窗啟用狀態。報告位於 `artifacts/checks/desktop/20261129T230330861Z-607e4ecaa48c4cbbae5b64e585828ac2/report.json`。

使用者重開機後重現。開發版診斷顯示首次 UI Automation 選取成功，動作列有出現，且點擊已送達。點擊後的來源驗證回傳 `focus-changed`，面板因而沒有開啟。原生擷取先查詢滑鼠指向的元素，讓瀏覽器有機會初始化提供者，再讀取焦點。發佈選取候選前會重新確認焦點。若新舊焦點仍在同一個選取元素的祖先路徑，使用既有擷取時限重讀。切換到其他控制項、中途有新輸入或遇到密碼欄位時取消擷取。點擊後仍會驗證原本的焦點、文字及範圍。

修正後 Core 768、AiPanel 331、UiaReadiness 2、UiaDeepTree 2 項通過。整合跑中的原生剪貼簿測試因視窗未取得前景而停止，啟用測試視窗後單獨重跑 11 項通過。一般 Chrome 測試分頁以背景初始化的開發版重跑，首次與第二次都通過選取驗證並開啟面板。使用者也確認重開機後第一次選字並點擊「AI 改寫」，面板正常開啟。桌面記錄位於 `artifacts/checks/desktop/20261129T232908917Z-5364326e6fb549839b18dd52711309f9/`。

## 2026-11-29 AI 指令改為固定橫列

從選字動作列手動開啟 AI 改寫時，輸入框下方以 36 DIP 的橫列顯示最多三個釘選指令，右側保留「全部指令」。搜尋相符項目與零筆提示沿用同一列。Esc 回到釘選列並保留草稿。保留從動作列直接執行釘選的流程。

桌面 AiPanel 327、Language 69、OcrActions 91 項通過。驗證包含鍵盤左右切換、搜尋與 Esc 前後原文位置、零筆提示與執行入口、複製結果位置。首屏截圖位於 `artifacts/ai-panel/toolbar-entry-command-strip.png`，報告位於 `artifacts/checks/desktop/20261129T133045249Z-e317eb315bbf487688b0aa7d56d3f245/report.json`。首次使用者盲測尚未進行。

## 2026-11-29 從選字動作列開啟 AI 指令短清單

手動點「AI 改寫」時，輸入框取得焦點，原文上方顯示最多三個依釘選順序排列的指令及「全部指令」。短清單獨立占一區，原文與結果維持可讀。從動作列直接選擇釘選指令時，面板顯示該指令的執行進度和結果；從統一輸入框搜尋時，零筆結果會有明確提示，也能送出自訂要求。

桌面 AiPanel 326 項與 Language 69 項通過，包含手動開啟後的輸入焦點、釘選順序、未自動送出、動作列直接執行釘選、零結果仍可送出及清單與閱讀區不重疊。報告位於 `artifacts/checks/desktop/20261129T131446955Z-a715b0909af94cfdb46ae7f9bfe434cd/report.json`，首屏截圖位於 `artifacts/ai-panel/toolbar-entry-suggestions.png`。首次使用者盲測尚未進行。

OcrActions 第一次執行時測試視窗未取得前景焦點，單獨重跑並切到測試視窗後 91 項通過。報告位於 `artifacts/checks/desktop/20261129T131641508Z-67231e6c1b5d411e8efb45fa0672d3dd/report.json`。

## 2026-11-29 合併改寫輸入與指令搜尋

AI 改寫與指令庫共用視窗上方的輸入框。輸入有相符項目時，候選出現在「下次改寫」和複製列下方。從輸入框按 Enter 送出自訂文字，按向下鍵進入候選後再按 Enter，則執行已儲存的指令。精確相符也需要使用者選取候選。已儲存指令會保留欄中的草稿，Esc 可收起候選。指令庫開啟時沿用同一欄篩選。

替身 AI 服務確認「摘要」可分別送出自訂文字或對應的已儲存指令，長句無相符時仍可送出。另覆蓋中文組字 Enter、候選收合、活躍草稿及候選不遮住來源與複製操作。桌面 AiPanel 326、Language 69、OcrActions 91 項通過。報告位於 `artifacts/checks/desktop/20261129T130210255Z-4d9669e6c38141d1ae9619c40df2ce3b/report.json`。首次使用者與雙欄版本的對照盲測仍待進行。

## 2026-11-29 第一輪結果後選來源與複製

「下次改寫」選單位於自訂輸入框下方，選擇會套用到自訂改寫與指令庫。使用者在請求進行中輸入新草稿時，選單明確標示草稿原本的來源版本，即使畫面已顯示更新的結果。複製與替換放在視窗上方的共用操作列。來源無法寫入或選取失效時，複製按鈕旁顯示對應原因。

以替身 AI 服務驗證選擇原文後，指令庫確實收到原文，切回結果後，自訂改寫確實收到第一版。桌面測試也比對指令庫開合前後的複製按鈕座標，位移為零。AiPanel 317、Language 69、OcrActions 91 項通過。報告位於 `artifacts/checks/desktop/20261129T124448892Z-49e2558d1317418284576e05cab9aff1/report.json`。首次使用者盲測與實際游標動線量測仍待執行。

## 2026-11-29 AI 指令庫的釘選狀態

指令庫以切換按鈕呈現圖釘。已釘選時顯示藍色底與外框，操作後在清單下方顯示指令名稱及釘選結果。重排後保留原指令圖釘的鍵盤焦點。桌面測試逐項取消到零，確認圖釘狀態與重新載入的設定一致。另重驗懸停選單的滾輪操作，指標仍在選單內時保持開啟。

桌面 AiPanel 314、Appearance 287、Language 69 項通過。報告位於 `artifacts/checks/desktop/20261129T113004732Z-13cd2f57af704e2d81b36c5e2db16a2f/report.json`。

取消釘選後留在原圖釘的鍵盤焦點改用深灰虛線框，滑鼠懸停使用中性色。已釘選的藍底與藍框會立即消失。驗證包括取消後圖釘仍有焦點的實際樣式和畫面。AiPanel 314 與 Appearance 287 項通過，報告位於 `artifacts/checks/desktop/20261129T113526973Z-8c74acaa0d9d483c87480a05b095d973/report.json`。

## 2026-11-29 懸停選單完整顯示 AI 釘選指令

選字動作列的 AI 懸停選單依儲存順序列出所有釘選。選單內容高度上限為 240 DIP，靠近螢幕邊緣時依工作區縮短或改向。以獨立 Windows 選字視窗及替身 AI 服務驗證，實際用滾輪捲到最後一項並點擊，僅執行該指令一次，且捲動期間來源維持前景。選單重新開啟時回到頂端，方向鍵可讓選中的項目捲入可見範圍，選取失效後不執行舊指令。

桌面 AiPanel 312、Keyboard 26、Appearance 287 項通過。報告位於 `artifacts/checks/desktop/20261129T112109110Z-64ce033aa5414cedbbf6ca8e0c7639cf/report.json`。實體混合 DPI 與觸控捲動仍待驗證。

## 2026-11-29 選字動作列的 AI 釘選選單

AI 改寫放在選字動作列時，滑鼠停在按鈕約 180 毫秒，可展開前三個釘選指令。改寫面板把自訂輸入與更多動作放在同一列。點 AI 按鈕開啟面板，點選第二層的指令則在驗證來源後送出，結果仍在面板中呈現。

以獨立 Windows 選字視窗與替身 AI 服務驗證。移動真實游標從 AI 按鈕到第二層，停留 400 毫秒後選單仍可點擊，來源焦點保留。點擊只執行指定指令一次，原文保留。另驗證點箭頭、方向鍵與 Esc，以及修改同一視窗的選取後，先前顯示的指令拒絕執行。點 AI 本體會開啟面板，無需先執行指令。尚未實測多螢幕、混合 DPI 或首次使用者盲測。

Release 建置與桌面 AiPanel 307、Keyboard 26、Language 69 項通過。報告位於 `artifacts/checks/desktop/20261129T105723950Z-5d5eb12afdde41129b9ddb3307cf67b6/report.json`。

試過將箭頭縮為 22 DIP 的相接區塊後，依使用者確認移除箭頭。單一 AI 按鈕保留懸浮展開與點擊開面板，並重驗選取改變後拒絕舊指令。AiPanel 308、Appearance 287 項通過，報告位於 `artifacts/checks/desktop/20261129T111236654Z-cf3190deecf44fe5945ec5c3e48eb4a4/report.json`。

## 2026-11-29 AI 改寫命令列與按需對照

AI 改寫開啟時直接聚焦原文上方的一行自訂改寫輸入框。Enter 執行，Shift+Enter 換行。「更多動作」提供指令庫與服務設定。在指令庫點圖釘即可更新首列，工具列顯示最前面的三個釘選指令，新釘選移到最前面。舊工具列順序優先併入，額外的指令庫釘選接續保留。桌面測試使用替身 AI 服務，驗證新舊釘選儲存與載入、Alt+R 逐字複製結果、指令搜尋與改寫草稿互不覆蓋、窄窗上下與寬窗並排、前景切換與過期結果，以及寫回前重新驗證來源選取。

Release 建置及 Core 765 項通過。桌面 AiPanel 298、Language 69、OcrActions 91 項通過。跨應用路徑由獨立的 Windows 選取測試視窗驗證，另覆蓋 OCR 結果入口。已檢視首屏與釘選更新截圖。Language 測試環境為 100% DPI。實體混合 DPI、其他應用程式的人工操作及首次使用者盲測仍待驗證。

報告位於 `artifacts/checks/desktop/20261129T103807650Z-3dfd72e9342b4cefb57770784c76c003/report.json`。首屏與釘選更新截圖位於 `artifacts/ai-panel/original.png` 及 `artifacts/ai-panel/pinned-command.png`。

## 2026-11-25 跨欄拖選的動作列定位

拖選時改用放開位置附近的有效文字行；過高、過遠或無效的矩形退回放開點。快捷鍵保留文字定位。Probe 與 App 共用 Core 策略，App 的工作區選擇與離開後消失邊界使用相同錨點。未更動選取權限、前景／焦點驗證、租期或取消機制。

Release 建置成功（零錯誤，11 個既有警告），Core 757 項通過，包含新增 9 項定位回歸。Layout 267 項通過，包含真實 Popup 視窗的遠端矩形退回與快捷鍵文字定位。報告：`artifacts/checks/desktop/20261125T114408154Z-ef6410d017db45abbef10d44da017697/report.json`；該輪 Keyboard 在輸入法切換時焦點檢查失敗，不能作為整套成功報告。改以完整按鍵切換到專用測試來源後，Keyboard 26 項全數通過，報告：`artifacts/checks/desktop/20261125T114526664Z-0ade486cdc5f4297815d998789304832/report.json`。

在使用者已登入的 Chrome Zabbix 6.0.2 Dashboard 進行實際拖選：主機欄往右選到告警文字，工具列出現在告警附近；從告警往左反向選到主機欄，工具列出現在主機文字附近，兩次皆未落到頁尾。直接觀察原生桌面工具列，不以 DOM 模擬取代滑鼠拖選。驗證使用本次建置的開發版，沿用原有自動偵測設定，完成後從「關於與支援 → 結束 SnapBar」正常退出。

最後完整 `scripts/check.ps1` 通過，包含 Actionlint、版本、工具／推送契約、發布與雙語說明、祖先基準、網站檢查、Core 757 項及 ActionRunner 38 項。最終建置報告：`artifacts/checks/build/20261125T114900024Z-7f8f09bace7d4b748ebf818a358a1d05/report.json`。

負座標、DPI 比例及工作區邊緣由 Core 測試覆蓋；本次未進行實體多螢幕混合 DPI 人工測試、完整 Release 發布套件或打包。未保存選取內容至診斷日誌，未更動 Zabbix 設定或告警資料，未替換 `artifacts/p0`。

## 2026-11-21 支援診斷與意外結束回報

Release 建置、Core 709 項及完整 Release 桌面套件 1064 項通過，零失敗、零略過。SupportRecovery 14 項涵蓋跨程序的致命例外摘要、未正常結束的辨識、欄位隱私、記憶體容量及 Probe 退出與逾時後的恢復。ClipboardRaces 17 項及 AutoCopy 52 項通過。前兩輪因專用視窗未取得前景中止，最後一輪在相應視窗取得前景後完整通過。報告位於 `artifacts/checks/desktop/20261121T130506241Z-93627b2cceac47f780dba6738ee148a8/report.json`，支援頁畫面位於 `artifacts/ui-polish/settings-support-diagnostics.png`。

同機以目前 HEAD 作基線，兩版使用相同 WPF 選字 fixture 與 Probe，各跑兩輪，以基線、改動版、改動版、基線排序。從 UIA 選字請求到工具列呈現並完成，暖機各 240 筆。P50 為 58.11 → 58.40 ms，P95 為 62.43 → 63.80 ms，P99 為 64.66 → 68.22 ms。各兩筆冷樣本為 303.83／300.68 ms 與 321.24／299.23 ms。預設記錄器連續寫入 100,000 筆耗時 17.76 ms，該迴圈沒有配置受控記憶體。量測從選字請求開始，剪貼簿回退延遲、真實跨應用與混合 DPI、閒置資源及 8 小時常駐仍待實測。

隔離的 Windows x64 自含式測試套件包含 App、Windows、Core 與 Probe 的 PDB，通過 App 啟動與 Probe 協定檢查。

## 2026-11-18 一般設定分組與按需說明

一般設定以基本設定、選取與複製、文字辨識分組，共用卡片與分隔線。自動複製的操作說明和進階選項預設收合；停用功能時收起觸發方式與附屬選項，但保留模式和複製提示偏好。剪貼簿覆寫提醒、啟動位置變更與操作失敗仍直接顯示。

Release 建置、Core 688 項通過。桌面 Appearance 243、AutoCopy 32、Language 68 項通過，零失敗、零略過；另有 Preflight 1。報告：`artifacts/checks/desktop/20261117T231835783Z-6385e434dd3247e0adac87e40d69a8f7/report.json`。新增繁中與英文的預設高度完整顯示、附屬控制項展開、開關保留偏好及小視窗展開後可捲動檢查。截圖位於 `artifacts/ui-polish/general-settings-{zh-Hant,en}.png`，並保留 `expanded`、`small` 版本與完整設定視窗 `settings.png`。已目視檢查繁中與英文主畫面；未重新執行混合 DPI 或真實跨應用人工驗收，未發布套件。

## 2026-11-16 Lookup 剪貼簿佔用測試

push 前完整 Release 曾在 Lookup「複製釋義與詞典來源」失敗，原紀錄只有內容比對失敗，無法確認當次是複製忙碌、OLE 讀取失敗或其他剪貼簿變更；未改動前單獨重跑 17 項即通過。原測試點擊後立即呼叫 WPF Clipboard.GetText，沒有先確認複製按鈕回報的狀態。

僅調整 Lookup 測試，不改動實際複製功能。依輔助名稱找到複製按鈕，只在介面明確回報剪貼簿忙碌時重試（最多四次）；成功後先取得原生剪貼簿鎖再讀取 Unicode 文字，鎖被佔用時最多重試二十次。取得內容後仍須精確符合釋義與詞典來源，內容不符立即失敗，不用重複寫入掩蓋錯誤。失敗訊息只記錄狀態分類，不輸出任何剪貼簿內容；既有備份與還原保留。

新增三項回歸檢查：刻意錯誤的預期內容必須失敗、另一執行緒持有剪貼簿時必須顯示忙碌、釋放後重試必須取得完全相符的內容。Lookup 單獨 20 項通過，報告：`artifacts/checks/desktop/20261116T000509558Z-a8b2c10691a2456c965df6681faede66/report.json`。

完整 Release 八套件共 890 項通過、零失敗、零略過：ActionRunner 37、Lifecycle 141、Appearance 231、CompatibilitySlow 22、AiRuntime 117、AiPanel 254、Lookup 20、Language 68；另有 Preflight 1，建置內的 Core 568 通過。完整報告：`artifacts/checks/desktop/20261116T000621003Z-b7cf1cfc1d8e437693074ab88d4d9186/report.json`。未略過 push gate、未 push 或修改公開下載。

## 2026-11-16 精簡中英雙語發布說明

自動發布頁改為共用 Windows x64 下載置頂，明示預覽版、未簽章與手動更新；下方依序顯示繁中與英文各最多三項摘要，必要條件合併去重。超出的更新仍保留在完整說明，重要功能移除或使用提醒則在兩種語言直接顯示。完整功能、使用方式、安裝限制、來源與驗證資訊預設收合。既有 28 份繁中 JSON 保持原樣，英文及補充提醒另存於 `packaging/RELEASE-NOTE-TRANSLATIONS.json`；新說明直接包含 `en` 欄位。

`scripts/test-release-notes.ps1` 的 10 項檢查通過，涵蓋三項雙語摘要、AI 設定去重、下載及語言順序、完整內容保留、超額更新與重要提醒、優先序、確切 commit 譯文、缺少英文／欄位／必要條件與過長摘要拒絕、維護版本，以及 Git index 與工作目錄隔離。既有自動發布 20 項仍通過，包括草稿、缺漏更新說明、附件保護及公開版本重跑不改寫。

完整 `scripts/check.ps1` 通過：版本 30、工具契約 27、推送契約 11、自動發布 20、雙語說明 10、祖先基準 8、官網 9、Core 568、ActionRunner 37；actionlint 通過。預覽測試紀錄：`artifacts/checks/release-note-tests/20261115T235202255Z-222ba43b5fa34f1a99c321b702f8b4cc/`。

以截圖中的中英互譯、簡繁互轉、改善寫作三項真實說明產生本機範例，使用 CommonMark 確認中英文順序、粗體與收合區語法，再以 Edge headless 擷取並檢視畫面。產物為 `artifacts/release-notes-preview/release-preview.md`、`release-preview.html`、`release-preview.png`；確認下載與雙語重點可直接閱讀，完整內容預設收合。此為本機版型預覽，不是已發布的 rc.14 頁面。

本次未重新執行桌面 Release 或替換 `artifacts/p0`，未 push、修改公開 Release 或部署官網。後續新提交仍依既有 pre-push 流程建立自己的桌面測試證據，既有公開說明與附件保持不變。

## 2026-11-16 下載與程式版本統一

版本系列集中於 `Version.props`；main push 繼續自動產生 rc 預覽版。建置將同一版本及來源 SHA 寫入 App／Probe，設定頁與雙語官網顯示版本及通道；發布前核對 staging 與 ZIP 內的組件資訊。補上跨系列更新說明基準、正式版之後的舊 run 恢復，以及未知合法後綴歸類為預覽版的規則。

最終 `scripts/check.ps1` 通過：版本與真實組件／ZIP 30、工具契約 27、推送契約 11、自動發布 20、祖先基準 8、官網 9、Core 568、ActionRunner 37，另通過 actionlint。錯誤來源、錯誤版本、混用 App／Probe、缺漏或重複組件均拒絕；缺少更新說明的發布測試使用來源相符的真實組件，確認是更新說明門檻阻擋。

桌面 Release 八套件共 887 項通過，零失敗、零略過：ActionRunner 37、Lifecycle 141、Appearance 231、CompatibilitySlow 22、AiRuntime 117、AiPanel 254、Lookup 17、Language 68。另有 Preflight 1。報告：`artifacts/checks/desktop/20261115T232308032Z-e1d0bf847f4145e3a7805b67e30bdf6a/report.json`。中英文設定頁版本與通道均已驗證；畫面截圖：`artifacts/ui-polish/settings-version.png`，本機開發版顯示 `0.1.0-dev`／「開發版」，診斷區保留完整來源。

執行 `scripts/package-release.ps1 -Version v0.0.0-validation`，沿用上述完整桌面證據。App／Probe 自含式發布、Probe smoke 10、Startup smoke 1、Language smoke 1 與 staging 版本核對全部成功。`artifacts/p0` 已替換為這份本機測試版，原套件保留於 `artifacts/publish/239c233ccb304c93adced261b33feaa0/previous`。ZIP 與 SHA-256：`artifacts/releases/e9a26751c5014e729e39c62947c0416d/SnapBar-v0.0.0-validation-win-x64.zip` 及同名 `.sha256`。複製至獨立目錄後再次執行發布前驗證，App／Probe 均為 `0.0.0-validation+9841ff37b8aa9100413100b19c0dd1734c145323`，完整版本、來源與 checksum 相符；測試版不可公開發布的檢查亦通過。該 SHA 為本次本機演練的 HEAD，未提交實作由桌面來源指紋綁定，這份 ZIP 不代表已提交或公開的版本。

本次沒有 push、建立遠端 Release 或部署官網；GitHub CLI 在本機未安裝，GitHub 發布寫入以既有受控 gh 替身測試，尚未進行真實雲端端到端驗證。未重新進行真實跨應用程式或混合 DPI 人工驗收。

## 2026-11-15 衝突直接重錄與完整移除綁定

儲存時區分按鍵衝突與其他錯誤：SnapBar 內部重複綁定或原生註冊衝突，會保留已選項目並將焦點自動移回錄製區，可直接按下一組。磁碟寫入失敗保留儲存按鈕焦點及草稿，不要求重新輸入按鍵。「移除綁定」取代原本的清除，成功時同時移除按鍵與目標 ID，關閉編輯視窗並刷新清單；AI 命令與自訂動作定義保留。沒有按鍵但仍保存目標的舊設定也能移除綁定；主要快捷鍵仍使用恢復預設。

桌面 Lifecycle 141、Appearance 228、Language 64，共 433 項通過，零失敗、零略過；同步 Release 建置及 Core 551 通過。報告：`artifacts/checks/desktop/20261115T121312461Z-c05000069aa34580804f54e5d86f24a6/report.json`。測試會先讓儲存按鈕取得焦點，再觸發衝突，以確認焦點真的回到錄製區；涵蓋不再點擊就接受新組合、保留所選動作、AI 與自訂動作完整解除、重新開啟後沒有殘留目標，以及磁碟鎖定時移除失敗不改設定。

已檢視 `artifacts/ui-polish/settings-shortcut-conflict.png` 與 `settings-shortcuts-after-removal.png`，確認紅字提供直接重試提示，完整移除後清單不殘留執行項目。未變更來源選字與動作執行權限，未重新進行真實跨應用程式或混合 DPI 人工驗收，未執行完整 Release 套件或替換 `artifacts/p0`。

## 2026-11-15 快捷鍵輸入順序與狀態提示

AI 與自訂動作不再要求先選執行項目：錄製區始終可操作，可先輸入按鍵或先選項目，切換項目保留按鍵草稿。未取得焦點的空白錄製區顯示「點此錄製快捷鍵」，取得焦點後顯示「請按下按鍵組合」。下方提示依狀態說明還缺按鍵、還缺執行項目，或已可儲存。僅儲存操作要求按鍵有效且執行項目完整，衝突與磁碟錯誤仍以錯誤訊息呈現。

桌面 Lifecycle 131、Appearance 228、Language 64，共 423 項通過，零失敗、零略過；同步 Release 建置及 Core 551 通過。報告：`artifacts/checks/desktop/20261115T112529721Z-c78392eef66346adade9d90dc83ac574/report.json`。新增檢查涵蓋 AI 與自訂動作先錄按鍵、先選命令時的缺漏提示、切換項目保留按鍵，以及未儲存草稿不落盤。已檢視 `artifacts/ui-polish/settings-shortcut-ai-key-first.png` 與 `settings-shortcut-custom-key-first.png`，確認按鍵已錄製、尚未選項目時仍清楚顯示缺漏提示並停用儲存。

本次只調整設定視窗的輸入流程，未改變按鍵註冊、選字擷取或動作執行權限。未進行真實跨應用程式或混合 DPI 人工驗收，未執行完整 Release 套件或替換 `artifacts/p0`。

## 2026-11-15 獨立快捷鍵設定頁與編輯視窗

依使用者確認，在一般下方新增「快捷鍵」。六種動作使用一張細分隔線清單，固定顯示動作、按鍵與設定／更改入口，AI 與自訂動作另顯示已選項目。移除一般頁內的動作切換選單及常駐編輯欄位。小型編輯視窗只為需要的動作顯示目標選單；目標與按鍵皆為草稿，儲存時一起生效，取消、關閉或切換編輯項目不寫設定。空清單提供前往新增的入口，新手引導修復固定開啟顯示動作列的編輯視窗。

`scripts/check.ps1` 通過 actionlint、工具契約 26、推送契約 11、自動發布 18、Core 551 與 ActionRunner 35，零失敗且 ActionRunner 零略過。最後一次桌面報告包含後續的新手引導切換編輯目標修正：`artifacts/checks/desktop/20261115T111540118Z-1cbe3fd5bb3e401f94ec8120c74008e7/report.json`，Lifecycle 126、Appearance 228、Language 64，共 418 項通過、零失敗、零略過；同步 Release 建置及 Core 551 通過。首輪衝突提示測試比對了錯誤的訊息代碼，已更正並重跑通過。

測試涵蓋原生按鍵錄製、Escape 取消、衝突與磁碟失敗回復、項目與按鍵取消不落盤、刪除目標、空清單新增入口、失焦停止錄製，以及語言切換保留草稿。已檢視 `artifacts/ui-polish/settings-shortcuts-configured.png`、`settings-shortcut-ai-editor.png`、`settings-shortcut-recording.png`、`settings-shortcut-conflict.png`、`settings-small.png` 與 `settings-constrained-shortcuts.png`；最後一張使用模擬受限工作區，並非實際切換顯示器 DPI。本次未變更選字與動作執行流程，未重新進行真實跨應用程式或混合 DPI 人工驗收，未執行完整 Release 套件或替換 `artifacts/p0`。

## 2026-11-15 全域快捷鍵直接執行動作

新增查字典、指定 AI 命令與指定自訂動作的獨立快捷鍵。新項目預設不綁定按鍵；AI 與自訂動作使用穩定 ID，需先選定目標才能錄製按鍵。刪除或隱藏目標時不會自動選用其他項目；失敗保存會還原畫面與檔案。直接複製選字已從選單移除，舊 CopyHotkey 設定保留但不註冊、不佔用新功能的按鍵。

`scripts/check.ps1` 通過工具契約 26、推送契約 11、自動發布 18、Core 551、ActionRunner 35，零失敗、ActionRunner 零略過。最後一次桌面建置包含後續的內建自訂動作選單修正，Core 551 仍通過。桌面 Lookup 17、AiPanel 254、Actions 70、Lifecycle 123、Appearance 227、Language 63 全數通過，合計 754 項、零失敗、零略過。最終報告：`artifacts/checks/desktop/20261115T104911564Z-bc6880bf154740aa97250f2c7b1ae5cb/report.json`。較早一次 Lookup 因測試視窗未取得前景而逾時，最終重跑已通過。

專用外部 fixture 驗證直接查字典、AI 自動執行所選命令且不自動覆寫來源、網址動作重新驗證選字、無需選字的腳本不讀取來源，以及唯讀來源不能藉快捷鍵取得寫入權限。AI 測試使用假回應，自訂網址測試使用注入的啟動器，未傳送選字至外部 AI 或實際開啟搜尋網站。

已檢視 `settings-shortcut-ai.png`、`settings-shortcut-custom.png`、前輪的查字典與基本小視窗截圖；皆位於 `artifacts/ui-polish/`。未進行跨實際應用程式或混合 DPI 的人工驗收，也未執行完整 Release 套件或替換 `artifacts/p0`。

## 2026-11-15 設定清單減框與圖示操作

最終 `scripts/check.ps1 -RequireActionRuntimes` 通過 actionlint、工具契約 26、推送契約 11、自動發布 18、Core 547 與嚴格 ActionRunner 35，全部零失敗；ActionRunner 零略過。中文 Markdown 已以嚴格 UTF-8 無 BOM 讀回確認。

依使用者確認，AI 命令列統一使用圖釘、鉛筆與垃圾桶，操作目標均為 36 DIP；次要操作移除常態框線，保留懸停底色、焦點框、固定藍色與刪除紅色回饋。命令卡片收斂成名稱與用途兩行，名稱略加重，長文字可透過提示閱讀；分類篩選維持原行為。可更換圖示在懸停及鍵盤焦點時顯示小鉛筆，固定提示明示目的地為 AI 面板。

動作列的排序、其他操作、位置使用固定欄寬，搜尋編輯不再推移上下箭頭；搜尋及自訂動作使用鉛筆圖示，詞典管理使用文件圖示並保留完整提示。容量文字直接顯示例如「動作列 · 4/9 項」。新增中英文欄名及更新說明，保留預覽連動、偏好儲存及刪除復原。

Appearance 227、Language 63 通過，報告：`artifacts/checks/desktop/20261115T064419450Z-5808eedbf9df420c98b81ef7400e989d/report.json`。該次 Layout 因預期舊容量文案失敗；更新文案後，另一次執行找出使用舊「⋯」文字定位更多操作的測試，已改為固定 AutomationId。最終 Layout 265、AiPanel 253 全數通過、零略過，報告：`artifacts/checks/desktop/20261115T064557450Z-c5b475f3b9a64c60a87dbc5d2dd08caf/report.json`，同步建置及 Core 547 通過。

已檢視 `artifacts/ui-polish/settings-ai-commands-populated.png`、`feedback-ai-en.png`、`feedback-ai-small-en.png`、`feedback-actions-toolbar-en.png`、`feedback-actions-toolbar-zh-Hant.png` 及 `settings-actions-appearance.png`。新增案例確認搜尋與一般列的排序及位置對齊、圖示編輯的提示、AI 卡片兩行結構、三個等大操作目標及固定目的地說明。未呼叫真實 AI 服務，未進行混合 DPI 或完整 Release 驗證，未發布或替換套件。

## 2026-11-15 動作列與 AI 命令設定回饋

依使用者確認，強化按鈕懸停、按下、固定及鍵盤焦點狀態，降低次要操作邊框的視覺負擔。動作列項目以滑鼠與鍵盤焦點對應預覽，更多選單項目對應預覽的更多圖示；拖曳提供合法落點插入線，位置及順序變更提供訊息，排序到邊界仍保留同項目焦點。英文位置選單依內容配置寬度，容量以提示說明。

AI 命令增加本地化用途簡介、圖示提示與直接刪除，保留復原及焦點還原。未設定服務使用整合提示，背景執行提醒保留於一般頁及系統匣不可用時。編輯介面提供可展開的範例試用：明示目前服務與傳送內容，只使用使用者輸入的範例及草稿指令，不讀取選取文字或剪貼簿、不儲存命令。修改草稿、取消、服務偏好變更及關閉均取消請求並拒絕呈現舊結果。

`scripts/check.ps1 -RequireActionRuntimes` 通過：actionlint、工具契約 26、推送契約 11、自動發布 18、Core 547、ActionRunner 35，全部零失敗。之後修整預覽提示的語言切換及空白模型名稱顯示，再以目前來源完成標準桌面入口驗證：Appearance 219、Language 63、Layout 265、AiPanel 253、AiRuntime 117，共 917 項零失敗、零略過；建置及 Core 547 同步通過。最終報告：`artifacts/checks/desktop/20261115T063100781Z-5cb88fe96a834846a394fdc58e7f2048/report.json`。

已檢視 `artifacts/ui-polish/feedback-actions-en.png`、`feedback-ai-en.png`、`feedback-ai-small-zh-Hant.png`、`feedback-ai-trial.png`、`feedback-ai-editor-trial.png`，確認完整英文選項、一般及小視窗、試用表單及儲存操作可讀可達。AI 試用使用受控 client，驗證草稿內容、取消、修改及關閉後晚到結果拒絕、偏好檔不變；未呼叫真實 AI 服務。未驗證混合 DPI、跨 App 實際滑鼠拖曳手感或完整 Release 套件，未發布及替換 `artifacts/p0`。

## 2026-11-14 自訂動作多結果保留

依使用者確認，這次只處理從選取文字執行自訂動作的結果視窗。文字／Markdown 與錯誤視窗可同時保留，不因下一次查詢或來源焦點變更而關閉；個別視窗可取消置頂。明確取消、設定變更、新 capture 與結束程式仍拒絕晚到結果。每張卡的套用回呼綁定自身視窗與原 selection ticket；重新查詢後舊 Apply 即使被強制觸發，也不可寫原文或剪貼簿。既有 HUD 自動關閉與詞典生命週期保持不變。未修改地圖啟動、GeoIP 匯出腳本、1.5 秒等待或 Job Object。

Release 建置及 Core 540／0 通過。桌面 Preflight 1／0、PersistentResults 47／0、Diagnostics 28／0、Lookup 16／0、Compatibility 21／0、Language 63／0，無跳過。報告：`artifacts/checks/desktop/20261114T133127686Z-640a959eac0d457481c34ddb692a9c74/report.json`；來源指紋：`1F3B862615AA5C9A525F4174EC5B4562B81D644772FC60A660B703E5BD4C51B7`。測試包含真實 PowerShell Runner 與專用外部 fixture，確認跨前景計時器的唯讀結果、剪貼簿輸出仍取消、兩張結果獨立閱讀／複製、有效 Apply 與結束清理；未呼叫外部 API 或開地圖。

`scripts/check.ps1` 通過：UTF-8／PowerShell／差異與 workflow 檢查、工具 24／0、推送流程 fixture 11／0、自動發布 fixture 18／0、Core 540／0、ActionRunner 35／0，ActionRunner 無跳過。工具測試內的預期失敗並非整體檢查失敗；未對真實遠端推送或發布。

Actions 套件另有兩次失敗，均停在新功能執行前的「native scroll outside toolbar dismisses the old selection session」，各 9／1；保留報告於 `artifacts/checks/desktop/20261114T132409796Z-b7d10920eb8243bba8418fbc837841e0/report.json` 與 `artifacts/checks/desktop/20261114T132509014Z-fbb2548f0af4407e98acf7efe2b05339/report.json`。沒有放寬該測試，也未宣稱完整 Release 通過。新套件初期遇到 Windows 前景授權，已讓可丟棄 fixture 明確授權該 runner PID，並用 computer-use 啟用測試 fixture；正式通過的測試確認確實發生前景切換。

已檢閱 `artifacts/ui-polish/action-result-retained-zh.png` 與 `action-result-retained-en.png`，確認繁英置頂控制、文字、按鈕與提示完整可見，既有視窗維持建立時語言。尚未執行跨實體 DPI、多螢幕、長時間大量結果，以及真實 GeoIP／瀏覽器互動驗收；不保存跨重啟結果。新增使用者發布說明及 `docs/2026-11-14-persistent-action-results.md`，未替換發布套件。

後續使用者要求自行實測，另以忽略的 `artifacts/live-geoip-smoke/` 獨立測試入口載入現有 GeoIP 匯出動作，使用公開且可丟棄的 fixture，呼叫目前建置的 SelectionController、Probe 與真實 CustomActionRunner；沒有改動已匯入動作或產品原始碼。連續兩次真實 API 查詢皆成功，確認兩張結果同時保留且含查詢資訊，並以瀏覽器分頁確認兩次 Google Maps 都載入與 API 相符的座標。透過 computer-use 觀察完整結果、切換其中一張的置頂控制，來源失效後 Apply 已停用且資訊仍保留。兩張測試結果留供使用者檢閱，尚未執行瀏覽器冷啟動與不同負載條件；此單次 smoke 不代表 1.5 秒延遲已成為可靠交接機制。

## 2026-11-14 使用入門選字對象辨識

移除白卡內「試著選取這段文字」，改由區外說明明確指向下方句子。白色表面只包含真正唯讀 TextBox，鍵帽與搜尋指引移到外側；整個教材表面使用 I-beam 游標，滑入、聚焦及選取有穩定邊界回饋。真正反白後提示「現在按」，清空選取則還原。提示位置固定，選取不改 Completed、不送出協定訊息、不寫入選字內容。

Core 540／0，Appearance 193／0、Language 63／0、Lifecycle 103／0，Preflight 1／0，無跳過。報告：`artifacts/checks/desktop/20261114T030507261Z-29ba5e364b62455f8c37d24b63316993/report.json`；來源指紋：`29EEFCF61825B252D97AAD39BE1D6B95506A752B57E8B7554A154ABD4F004DCD`。新增斷言涵蓋可選區沒有其他提示、鍵帽位於區外、I-beam、真實選取／清除回饋、不誤判完成、拖曳時教材位置固定，以及英文首尾字元均在可見範圍。此次跑相關套件，未重跑完整 Release。

檢閱 `artifacts/ui-polish/onboarding-en.png`、`onboarding-zh.png`、`onboarding-selected-zh.png`、`onboarding-complete-zh.png` 與 `onboarding-small-conflict.png`。TextBox 的選取裝飾與文字重繪有 dispatcher 時序，擷取前改為等待 ApplicationIdle，避免圖片停留在重繪前而缺少反白或字元。已確認實際反白截圖包含原生選取色，沒有預畫選取。

另在實際開發版使用滑鼠拖曳教材，觀察到真正反白、聚焦邊界與「現在按」提示；Esc 返回設定，正常結束後重建並完成最終回歸。未更改使用者語言、快捷鍵或自動偵測偏好。實體多 DPI、新手盲測與真實瀏覽器載入仍未執行，不以程式化測試替代。新增唯一發布說明，未修改舊說明，未推送或替換發布套件。

## 2026-11-14 使用入門視覺精修

教學改為較緊湊的 660 × 590 DIP 原生視窗，品牌及語言置頂，可選文字與目前快捷鍵鍵帽集中在輕量練習表面，底部固定操作區。「稍後再說」為低調文字操作，仍返回設定。成功後原處顯示勾選標記、精簡教材與偏好，收起已完成的操作步驟，主要按鈕保持可見。訊息處理與實際選字流程未變更，排版獨立至 `OnboardingPracticeWindow.Presentation.cs`。

Core 540／0、Lifecycle 103／0、Appearance 188／0、Language 58／0，無跳過。Lifecycle 報告：`artifacts/checks/desktop/20261114T003956508Z-321ed11b19f14777a0435e1966807308/report.json`；Appearance／Language 報告：`artifacts/checks/desktop/20261114T004050900Z-a2ad3edde3e1445098e10d891d9a9b63/report.json`。兩份成功報告來源指紋相同：`CBD4095FE169D1278AD665FE0DA868DEADED0EEB4B079F4212FD9666AF5DF8F6`。此次執行相關桌面套件，未重跑完整 Release。

已逐張檢閱 `artifacts/ui-polish/onboarding-en.png`、`onboarding-zh.png`、`onboarding-complete-zh.png`、`onboarding-small-conflict.png`。案例覆蓋動態鍵帽、保存失敗回復、過期回應拒絕，以及小視窗捲動時底部主要操作仍在可見範圍。完成狀態會重建版面；整合測試因此在重排完成後重新取得 UIA 文字控制項，再驗證真正工具列搜尋與啟動器失敗，不沿用已替換的舊控制項。

另以正常設定入口開啟實際開發版使用入門，確認標題、真正可選教材、Ctrl／Alt／V 鍵帽與略過操作；結束時保留新版教學視窗，沿用使用者現有英文偏好。實體多 DPI 及此版的新手真人試做未執行，不以程式化尺寸測試替代。新增唯一發布說明，未改既有說明，未推送或替換發布套件。

## 2026-11-14 略過使用入門返回設定

「稍後再說」及未完成練習的關閉／Esc 現在返回原本的設定視窗；完成後「開始使用」仍回到系統匣待命。保留偏好與 Completed 進度不降級。新增兩項獨立 Lifecycle 斷言，分別驗證略過後設定可見，以及完成後設定隱藏。

重新建置後 Core 540／0、Lifecycle 103／0、Preflight 1／0，無跳過。報告：`artifacts/checks/desktop/20261114T001711944Z-d30b114367214eea9e18a3efa21bc20a/report.json`；來源指紋：`77DE9CD03739617BE37E45CC2824E4964BA1D8C8A629C7F3252114B0362DEF33`。此次為退場路由的針對性回歸，未重跑完整 Release，前一節完整回歸仍屬調整前來源。

另透過正常設定介面結束舊版、以 `scripts/run-dev.ps1` 啟動新開發版，實際點選「關於與支援 → 使用入門 → 稍後再說」，確認練習視窗消失且相同設定視窗重新顯示。結束時保留新版「關於與支援」頁供使用者重試。新增獨立發布說明，未修改先前說明，未推送或替換發布套件。

## 2026-11-14 單一畫面使用入門

新增首次手動開啟即能練習的獨立視窗。反白唯讀範例、按目前快捷鍵並從真正工具列搜尋後，原處顯示完成、自動顯示開關與系統匣說明；可略過並從「關於與支援 → 使用入門」重看。背景登入與已有設定的使用者不自動彈出。`onboarding.json` 獨立保存版本與狀態，不變更 schema 8，不保存選字或剪貼簿內容。

工程驗證使用真正的獨立練習程序、UIA 選取與工具列 Click 路徑，瀏覽器啟動器以可計數／可失敗的 fixture 注入。確認唯讀來源不可寫入、真正搜尋完成通知仍攜帶原來源、訂閱者例外不影響動作、瀏覽器失敗不算完成；錯誤 HWND／程序啟動時間與舊工作階段結果不更新教學。受限通訊拒絕未知命令、重複欄位、過長及截斷訊息；取消握手、正常完成、略過重看及關閉的程序清理已驗證。更換快捷鍵一律選工具列鍵位，偏好保存失敗保持原值，過期回應不能覆寫新狀態。

`scripts/check.ps1` 通過；Core 540／0。當前來源的完整 Release 通過 784／0，另 WebActions 21／0、Preflight 1／0，全部 skipped=0。Release 包含 ActionRunner 35、Lifecycle 101、Appearance 186、CompatibilitySlow 22、AiRuntime 117、AiPanel 251、Lookup 16、Language 56。報告：`artifacts/checks/desktop/20261113T233845203Z-29effddca9ad4a91831d072edd72bfea/report.json`；來源指紋：`EDBFC041CC47B8EF76E17651E0EF7718E49E972EC475B371B007F380A53E07B1`。Core 報告所在目錄：`artifacts/checks/build/20261113T233845765Z-5c71817423554fd481f72e79ead8aefe/`。

已逐張目視 `artifacts/ui-polish/onboarding-en.png`、`onboarding-small-conflict.png`、`onboarding-complete-zh.png`：英文起始、繁中完成及小視窗衝突畫面可讀，小視窗以捲動保留後續控制項。這些是 WPF 渲染與程式化尺寸驗證，未執行 100%、150%、200% 實體顯示器人工驗收。未安排未使用過 SnapBar 的真人試做，也未測量一分鐘目標；未以真實預設瀏覽器載入搜尋結果作端到端驗收。啟動成功只表示已交給啟動器，不能證明網頁載入。

本次完成來源、開發版、雙語 README 與新的繁中發布說明，未推送、未發布或替換 `artifacts/p0`。

## 2026-11-09 OCR 共用動作

以下保留初輪分批紀錄；最終補充驗證見文末同日小節（OcrActions 60／0、Language 50／0、Core 529／0），最終規格與品質複審通過，無剩餘程式問題。

針對開發版的個別桌面套件，Ocr 36／0、OcrActions 30／0（`artifacts/checks/desktop/20261108T132519551Z-dbbc22c2497141548fc7fa287cb4f64c/report.json`）；AiPanel 251／0、Language 50／0（`artifacts/checks/desktop/20261108T132556475Z-9ae35d62c37a45b48a480f9ed2f4d0dc/report.json`）；Appearance 174／0（`artifacts/checks/desktop/20261108T132645229Z-a5ec6822015f4798bd604ce362ec92a2/report.json`）。後續 OcrActions 36／0（`artifacts/checks/desktop/20261108T220929813Z-81b02dd7809148bf8bb865e34133e2f9/report.json`），涵蓋校正文字及反白、自訂網址、隱藏舊選單、無輸入動作、非同步取消、替換與復原，以及受控 AI 回應。這些結果來自不同次執行，並非同一次完整 Release 驗證。

最終 `scripts/check.ps1` 通過，Core 529／0；標準桌面執行 Compatibility 21／0、OcrActions 36／0，見 `artifacts/checks/desktop/20261108T221329718Z-36110741d7084d008ecb117b09d7f4fc/report.json`。先前組合執行的 AiPanel 有一次原生替換範圍失敗，之後獨立重跑通過；Compatibility 曾有剪貼簿序號檢查失敗（`artifacts/checks/desktop/20261108T220754750Z-c2b6fa4931304ad2bc56f019c76c6f41/report.json`），原因未確認，後續基準版及目前版本分別重跑通過。

以拋棄式文字的 WPF 視覺輸出檢查繁中及英文卡片和獨立的更多選單，另檢查繁中搜尋無結果、停用項目、執行中及套用後狀態，圖檔在 `artifacts/ocr-shared-actions/`。這些是個別視覺元素的渲染，並非完整桌面截圖；後續英文及模擬受限工作區驗證見文末補充。混合 DPI 和多螢幕實機仍未驗證。

## 2026-11-07 離線查詞

Core 471／0、WebActions 28／0、Appearance 167／0、Preflight 1／0。桌面測試透過唯讀文字選取觸發「查詞」，驗證未匯入時的設定入口、結果小窗、複製釋義、保留來源焦點，以及查詢中切換焦點會抑制過時結果。報告見 `artifacts/checks/desktop/20261106T233828224Z-c50d0dfedff244c8a23a3f7bb97e5b09/report.json`。

用實際的 XDICT 修正版測量單次 Release 模式的詞典處理時間。匯入 94 毫秒，寫入本機副本 8,260,104 bytes，新建詞典物件首次查詢 54.32 毫秒，載入後查詢 0.030 毫秒。數字只包含詞典處理。桌面測試使用合成詞典，混合 DPI 與檔案選擇器的完整操作尚未驗收。

小窗排版調整後，以當前已匯入的詞典做獨立 WPF 渲染。查詢 `screenshot` 時，確認「詞典未收錄。」可完整顯示。短詞條 `take off` 高 221 DIP，較長的 `running` 高 329 DIP，可讀到完整相關詞組。詞典驗收樣本包含 `screenshot` 的收錄情況和 `clipboard` 是否採台灣常用的「剪貼簿」。Release 重建後通過 Core 471／0、WebActions 30／0、Appearance 167／0、Preflight 1／0。桌面報告見 `artifacts/checks/desktop/20261107T000407788Z-23df3a10c7524cfab41c08c3a6adefeb/report.json`。

## 2026-11-07 rc.9 發佈套件 OCR 回測

從本機已下載的 rc.9 套件複製到隔離目錄，App 啟動 1／0、Probe 通訊 10／0。直接載入發佈版 OCR 組件，以預設繁中優先辨識，六項通過。涵蓋使用者投影片的完整「第五章」標題、無文字層的雙語 PDF 渲染圖、三份掃描 PDF 的英文裁切，以及空白圖回傳無文字。測試使用本機影像輸入，未經桌面框選。

目前只有一台啟用中的螢幕，本機已有 VC++ x64 執行階段。混合 DPI、乾淨 Windows 及真實 Azure 資源仍待驗收。最近的完整 Release 桌面報告另有 632／0（另 Preflight 1／0），見 `artifacts/checks/desktop/20261106T130624103Z-019f1f6fe02245819ec8f4f0ffbd782b/report.json`。

## 2026-11-06 框選 OCR

新增「OCR 語言優先順序」，預設繁中優先，也可選英文優先。使用者提供的投影片截圖在新建置的 OCR 組件中，繁中優先能辨識完整標題「第五章 CEO Checkpoint: Day 1 大檢核」，英文優先重現「第五章」誤讀。以隔離設定檔驗證切換到英文、重新開啟設定與切回繁中。標題窄裁切仍可能誤讀其他字。

重建開發版後通過 Ocr 9／0、Lifecycle 75／0、Appearance 167／0 與 Preflight 1／0。OCR 語言選項與翻譯設定共用同一列，最小視窗的一般頁不需垂直捲動。報告見 `artifacts/checks/desktop/20261106T114814256Z-e7a0647e21e04419ad07a72e4a1bb704/report.json`。

Ocr 9／0。用獨立桌面視窗驗證快捷鍵訊息啟動、Esc 取消、實體拖曳、繁中英文多行辨識，以及可編輯結果提供複製、搜尋與翻譯。Lifecycle 72／0、Appearance 167／0。報告見 `artifacts/checks/desktop/20261106T101857932Z-ee1ca8559a27492f9a5cf64109c0a679/report.json`。

本機暫存 self-contained win-x64 ZIP 通過 App 啟動與 Probe 通訊檢查，OCR 引擎、模型和授權檔只隨 App 打包。從解壓目錄載入實際 OCR 組件，PNG 和無文字層 PDF 的渲染圖都讀對繁中與英文。這台機器已有 VC++ x64 執行階段。乾淨 Windows、混合 DPI 和真實掃描文件的完整框選流程仍待驗收。

整合回歸另通過完整 Release 629／0、Ocr 9／0 與 Preflight 1／0。報告見 `artifacts/checks/desktop/20261106T102109080Z-37f081f135e946d298301e0aaa6b624f/report.json`。從暫存 ZIP 載入的 OCR 組件也讀對三份公開掃描 PDF 的英文裁切。

## 2026-11-06 原地翻譯

WebActions 31／0，涵蓋獨立加密設定、翻譯快捷鍵、明確觸發後才傳送選字、語言參數、逾時、取消、唯讀結果與選取變更後拒絕替換。Appearance 167／0。報告見 `artifacts/checks/desktop/20261106T100617304Z-b2b4e61681594536ac2f2f134e2954bd/report.json`。同一功能的前一輪另通過 Keyboard 26／0、Lifecycle 72／0、AiRuntime 117／0、AiPanel 251／0。翻譯請求走模擬 HTTP，尚未使用真實 Azure 資源驗收，也未另測混合 DPI。

## 2026-11-06 選字動作快捷鍵

WebActions 21／0。使用隔離的唯讀文字視窗，驗證搜尋熱鍵直接送出查詢、實體 Ctrl + Alt + B 直接複製、焦點切換時取消，以及無選取時不開啟瀏覽器。搜尋使用測試接收器，複製只使用測試文字並在結束後還原剪貼簿。

同一輪完整 Release 桌面套件 629／0，另 Preflight 1／0。Core 465／0。報告見 `artifacts/checks/desktop/20261106T094253261Z-323143b24f774bbab334a97d50ec147f/report.json`。獨立 Keyboard 與 Actions 套件的「更多」選單各有一項失敗，移除動作快捷鍵變更並保留既有選單改動的基線也能重現。這次未另做跨 App 或混合 DPI 人工驗收。

後續修正「更多」選單的測試預期。Keyboard 以畫面選到的項目比對 Enter 派送，26／0。Actions 驗證開啟時搜尋框取得焦點、來源選取仍保留，關閉時恢復來源焦點，單獨執行 68／0。整批腳本重跑曾在較早的滾輪案例或測試視窗未取得前景時中止，兩套件的通過結果來自個別執行。

## 2026-11-03 一般設定頁比例與可讀性

依使用者截圖審閱與「go」授權，快捷鍵改為左側用途說明、右側鍵帽／更換同排；正常模式收成與其他兩張卡片一致的高度，錄製或錯誤時才展開說明與儲存／取消。移除鍵帽群組外框，錄製焦點保留底線。登入啟動正常副標簡化為「登入後在系統匣待命。」，其餘錯誤與搬動提示保留；一般頁說明改為 14 DIP、#4F5968，頁尾文字改為 13 DIP 的「關閉設定後，SnapBar 會繼續在背景執行。」。側欄、整體視窗尺寸與配色維持原設計。

使用既有 runner 驗證，未為本次版面修改新增測試。Lifecycle 65／0、Appearance 167／0 先通過並檢查 `artifacts/ui-polish/settings.png`、`settings-small.png`、`settings-shortcut-recording.png` 與 `settings-shortcut-conflict.png`，正常、小視窗、錄製及錯誤內容均無裁切，鍵帽與更換在同排，非編輯狀態不占用編輯列空間。報告：`artifacts/checks/desktop/20261103T125427927Z-799d40e8434d4660a77eede7f28cda31/report.json`。

完整 Release 五套件共 622 項通過／0 失敗：CompatibilitySlow 22、Lifecycle 65、Appearance 167、AiRuntime 117、AiPanel 251，另 Preflight 1／0，來源指紋 `85C28234B54DCDC2448906844B65D8AEA2F4E59D052665C128CA771F05DA2F55`。報告：`artifacts/checks/desktop/20261103T125507717Z-75e8eabd826f41eb8e34e34a70a38118/report.json`。較早一輪 `125323` 的既有剪貼簿案例因讀取期間剪貼簿再次變動而安全取消，完整重跑通過，未放寬判斷。`scripts/check.ps1` exit 0，工具契約 20／0、Core 460／0、Actionlint 通過；建置報告：`artifacts/checks/build/20261103T125645961Z-3944077ba2794e5e8c96aa5a03d28e75/report.json`。

正式自含式套件依現行發布閘門更新 `artifacts/p0`，ProbeSmoke 10／0、StartupSmoke 1／0；報告：`artifacts/checks/build/20261103T125714303Z-fbfe1abc7a06469bacad1accdb0ab62b/report.json`。正常結束舊版後才發布，舊套件保留於 staging previous。清除開發環境覆寫後已開啟新版設定；使用者 settings.json 雜湊與更新前一致，登入啟動仍指向相同的完整套件位置。

## 2026-11-03 修復登入啟動依賴開發環境

使用者在新版啟用登入啟動後重開機，程式未啟動。實查 HKCU Run 的 SnapBar 項目存在且指向 `src/SnapBar.App/bin/Release/net10.0-windows/SnapBar.App.exe --background`，沒有 Windows 停用記錄，也沒有執行中的 App。系統全域只有 .NETCore 6.0.16，.NET 10 Desktop Runtime 在 repository 的 `.tools/dotnet`。先前 smoke 帶入臨時 DOTNET_ROOT，無法代表登入時的 Explorer 環境。移除該覆寫並從 Windows 系統目錄執行後，確實得到 exit -2147450730 與缺少 Microsoft.NETCore.App 10.0.0 的 host 訊息。

新增無副作用的 `--startup-check`，不讀寫偏好、不建立系統匣或通知既有執行個體；啟用登入啟動前，StartupLaunchValidator 以清除 DOTNET／COREHOST 覆寫的子程序驗證，無法獨立執行時拒絕註冊並提供完整套件提示。新增對應的隔離登錄檢查。發布新增 App StartupSmoke，ProbeSmoke 也移除環境覆寫並使用系統目錄作為工作目錄；保留原有 Release 閘門。

`scripts/check.ps1` exit 0：Actionlint 通過、工具契約 20／0、Core 460／0。Build 報告：`artifacts/checks/build/20261103T123550202Z-f3fc766e37a04ad89e9c06d9937eba31/report.json`。完整 Release 相同來源指紋 `7F5B8996E6D56D3EE74643CFD34AC5E9B71BE12FD915352A734DE8229FE69473` 的 622 項桌面檢查通過：CompatibilitySlow 22、Lifecycle 65、Appearance 167、AiRuntime 117、AiPanel 251，各 0 失敗，另 Preflight 1／0。報告：`artifacts/checks/desktop/20261103T123936452Z-e7d75cc84d2340b2837e960a6c11fa3d/report.json`。較早三輪未通過：123156 因 fixture 未取得前景；123413 因 fixture 失去前景；123841 因讀取期間剪貼簿再變動而安全取消。未放寬安全斷言；使用者暫停桌面操作後，改先跑剪貼簿套件的一次完整執行通過。

`scripts/build.ps1 -Publish` exit 0，App／Probe 自含式 win-x64 發布、無環境覆寫的 ProbeSmoke 10／0、StartupSmoke 1／0 全部通過，並以既有 staging／備份流程更新 `artifacts/p0`。發布報告：`artifacts/checks/build/20261103T124109580Z-92104f3ba18049c6ae5335dff2dd19ba/report.json`。實際從系統目錄清除環境覆寫啟動完整套件 `--background`，程序維持執行且沒有可見主視窗；背景重複啟動退出、不顯示設定；手動啟動能顯示既有設定。首次自含式冷啟動比固定 500 ms 觀察窗慢，後續確認同一程序持續存活且設定已顯示，沒有據短暫等待判為程式失效。

透過修正版一般頁重新啟用登入啟動，已驗證 Run 命令為 `"D:\codex\snapbar\artifacts\p0\SnapBar.App.exe" --background`，畫面顯示「已開啟 · 登入後在背景待命」。原項目備份：`artifacts/checks/startup-repair/20261103T124119435Z-757422c9d74f4070986dc7520b5b448b/registration-before.json`。修復前後使用者 settings.json 的 SHA-256 完全一致，沒有更改快捷鍵、自動偵測或其他偏好，也沒有修改全域 runtime 或系統環境變數。結束時執行的是完整套件，保留設定視窗；實際再次重開機後的登入驗收仍待使用者確認。

## 2026-11-03 登入啟動與快捷鍵設定

一般頁新增登入 Windows 後自動啟動開關、系統停用／讀取失敗回饋與快捷鍵錄製、取消、儲存及恢復預設。快捷鍵使用 schema 7，舊版本偏好保留；只有鍵位損壞時獨立回退，首次保存前備份原檔。快捷鍵更換先取得新註冊，保存失敗或占用時保留原鍵位。錄製期間不執行動作列快捷鍵，離頁、Esc、失焦會取消。

最終 `scripts/check.ps1` exit 0：Actionlint 通過、工具契約 20 通過／0 失敗、Core 460 通過／0 失敗。建置與 Core 報告為 `D:/codex/snapbar/artifacts/checks/build/20261103T121650966Z-b19c84f7b61142d9ae962793edc843e3/report.json`。完整重建曾顯示 3 個既有 CS4014 警告（AiIconTest.cs 與 UiAppearanceTest.cs）、0 錯誤，本次未改動那些檔案。

最終 Lifecycle 64 通過／0 失敗、Appearance 167 通過／0 失敗，含真實 WPF Ctrl+Alt+B 錄製與 Esc 取消、註冊占用、存檔鎖定回復、重啟載入、系統匣初始化失敗時顯示設定，以及隔離登錄項目的四種啟動狀態。報告：`D:/codex/snapbar/artifacts/checks/desktop/20261103T121551453Z-879395431f5046609d9a9dec49482423/report.json`，來源指紋 `CEADC594455644D38D0D2AAB25C48FCFB5D820381B888C4D8A850D702C8FC96D`。較早的 Keyboard 原生回歸 21 通過／0 失敗，報告：`D:/codex/snapbar/artifacts/checks/desktop/20261103T121220246Z-4653eece93934cfd9aa1cd580d62a506/report.json`；之後的修改為提示、測試補強與系統匣建立注入，InputMonitor／GlobalHotkey 未再更動。最初建置遭執行中的舊 App 鎖檔，使用者正常結束後重跑成功；新增原生錄製測試的第一次執行因未取得前景而中止，加入與既有原生鍵盤測試相同的有界前景等待後通過，未向其他視窗注入按鍵。

逐張目視檢查 `artifacts/ui-polish/settings-small.png`、`settings-shortcut-recording.png`、`settings-shortcut-conflict.png`、`settings-startup-disabled.png`，正常與小視窗內容可讀，錯誤與 Windows 設定入口可見。實際 `src/SnapBar.App/bin/Release/net10.0-windows/SnapBar.App.exe --background` 程序保持無可見主視窗；第二次背景啟動退出且不喚出設定，手動啟動退出重複程序並喚出原視窗，三項程序 smoke 皆通過。結束時保留新版設定視窗供使用者操作。

測試未變更使用者的真實登入啟動登錄項目，未執行登出登入或多 DPI 人工測試。Explorer StartupApproved 為 Windows 私有格式，只讀取已知狀態，未知格式顯示無法讀取；不覆寫系統停用記錄。本次完成來源與建置輸出，未發布或替換 `artifacts/p0` 正式套件。

## 2026-11-03 AI 服務 Provider 整合驗證

來源提交 `69374c2`（`codex/ai-providers`）；本輪驗證後只更新文件。所有建置與桌面報告的來源指紋一致：`B9160ADA5D8B4CF54FBF9F401C3BB5B802C2946660C8A590627DE7482F25775D`。

`pwsh -NoProfile -File scripts/check.ps1` exit 0：Actionlint exit 0、工具契約 20 通過／0 失敗、Core 437 通過／0 失敗，Release 建置成功（5 個既有警告、0 錯誤：AiPanelWindow CS8602，以及 AiIconTest／UiAppearanceTest CS4014）。建置與 Core 報告：`D:/codex/snapbar/artifacts/checks/build/20261102T232425817Z-5762caa59e4c44808873e01f76ec6442/report.json`；Actionlint 記錄：`D:/codex/snapbar/artifacts/checks/workflows/20261102T232419030Z-d08f19446638427bbefcd9d60643ceef/Actionlint.log`；工具契約的預期失敗 fixture 記錄位於 `D:/codex/snapbar/artifacts/checks/tooling/20261102T232419331Z-e21a900766044abcbada2445baf97770/`，其非零 fixture exit 不代表主檢查失敗。

Warnings are unchanged from plan baseline `eaaf482`: AiPanelWindow.cs(95,143) CS8602 appears twice for WPF temp/final builds; AiIconTest.cs(142,13), UiAppearanceTest.cs(312,17)/(330,17) are CS4014. Both test files have no branch diff, and App line 95 is identical. Earlier log `D:/codex/snapbar/artifacts/checks/build/20261101T141803066Z-e5246b10d5c44cce8a131da937ea7d15/Build.log` already records the App warning and AiIconTest warning (then line 115). No unrelated warning fixes made.

逐項串行執行下列命令，全部 exit 0、各 report `success=true`，每項 Preflight 另通過 1 項，沒有失敗。數字取自實際 runner 結果：

| 命令 | 通過數 | 報告絕對路徑（同目錄有 Build、Preflight 與 suite `.log`） |
| --- | ---: | --- |
| `pwsh -NoProfile -File scripts/test-desktop.ps1 -Suite AiRuntime` | 117 | `D:/codex/snapbar/artifacts/checks/desktop/20261102T232441374Z-e9c952e3fa7f44088c7e0b5905b87ac4/report.json` |
| `pwsh -NoProfile -File scripts/test-desktop.ps1 -Suite AiPanel` | 239 | `D:/codex/snapbar/artifacts/checks/desktop/20261102T232453787Z-71bceb204eec48bc8b5d3306da0320cb/report.json` |
| `pwsh -NoProfile -File scripts/test-desktop.ps1 -Suite Appearance` | 164 | `D:/codex/snapbar/artifacts/checks/desktop/20261102T232513712Z-ad714894b2314ce8b73e1c8b7ec8ac68/report.json` |

每次執行前與全部完成後均確認無 SnapBar.App／SnapBar.Probe 程序；沒有強制終止程序，也未在 suite 期間操作 UI helper。本輪無重跑。Task 6 較早一次整合執行在既有剪貼簿敏感的 `AI long Markdown copying preserves the exact raw response` 斷言失敗，先通過 223 項：`D:/codex/snapbar/artifacts/checks/desktop/20261102T232132387Z-2ed6b508101f4190853c32d667c5affd/report.json`。後續完整重跑及本輪皆通過；不能據此確定前次原因，沒有放寬前景、剪貼簿或替換斷言。

逐張目視檢查本輪更新的 `D:/codex/snapbar/artifacts/ai-panel/services-normal.png`、`services-small-advanced.png`、`services-test-success.png`、`services-test-failure.png`：正常具名服務、最小視窗進階區捲動、成功與固定失敗提示均可讀，測試區與固定儲存列可操作。最小視窗截圖位於內容捲動後的位置；suite 另驗證測試／儲存鍵盤焦點與欄位可達性。

自查涵蓋本分支變更的來源與測試：沒有新增實際金鑰、原文、剪貼簿、HTTP message 或錯誤 body 記錄；測試僅輸出固定案例名稱與結果。schema 仍為 1，協定數值維持 Responses=0、ChatCompletions=1、Messages=2；載入僅補缺少的服務，不覆寫舊模型、網址、同 ID profile 或選擇，不立即寫檔。沒有修改選取、前景、焦點、candidate、stale-result 或 action permission 政策。官方模型建議、具名服務 HTTPS 入口及 2026-11-03 查核日期均有具體資料，來源見服務 catalog 與核准設計的官方參考，沒有待補欄位。

八家具名服務 OpenAI、Gemini、Claude、DeepSeek、Groq、OpenRouter、xAI、MiniMax 只完成假的 HTTP handler／client 協定及狀態驗證；沒有使用真實金鑰、呼叫付費 API、讀寫真實使用者設定或開啟外部瀏覽器，不能宣稱真實連通性或帳號模型權限。96 DPI WPF fixture 不代表實體 125%／150%／200% 或混合 DPI、實體 IME，以及瀏覽器／Office／Sublime 的人工驗證。本輪未執行完整桌面 Release suite，未發佈、合併或建立套件；後續發佈仍須按當時來源重跑 Release 與正式發佈流程。

全分支最終審查已完成，範圍為 `eaaf482..c998db0`，結論可合併，未發現 Critical／Important 問題；此結論不代表已執行合併或發佈。審查保留兩個非阻擋的專項回歸測試建議：請求未完成時儲存應取消並拒絕晚到結果，以及測試成功後金鑰保存失敗應清除成功狀態並保留可重試草稿。實作已有對應處理，現有通過證據不宣稱涵蓋這兩個獨立情境。本段及計畫狀態更新僅修改文件，沒有改變已測試的來源指紋。

## 2026-11-02 搜尋動作編輯與顯示位置

依使用者指出的語意混淆，移除動作頁上方「動作／搜尋」分頁。搜尋引擎與網址改從「搜尋」動作旁的「編輯」進入，標題為「編輯搜尋動作」，保留明確返回入口。返回不提交、不丟棄草稿；搜尋項目顯示「尚未儲存」，重新開啟延續相同內容，真正退出仍由既有協調器處理保存、捨棄、取消與失敗定位。

側欄維持分類選取底色；動作列／更多／隱藏加上「顯示位置」標籤，以底線表示目前篩選。點擊後不再出現像第二種選取的藍框，鍵盤焦點改用標準虛線視覺，保留原有分組、排序與位置政策。已目視核對 `artifacts/ui-polish/settings-actions.png`、`settings-search-action-editor.png` 與 `settings-constrained-search-editor.png`，標準尺寸六列動作可見，480 DIP 工作區內保存與返回完整可達；實體混合 DPI 限制沿用前節。

同一原始碼的 `Actions, Release, Exclusions, Layout` 全部通過：Actions 66、Lifecycle 28、Appearance 131、CompatibilitySlow 22、AiRuntime 35、AiPanel 119、Exclusions 7、Layout 22，另 Preflight 1，合計 431 項。報告：`artifacts/checks/desktop/20261101T230158810Z-856a7b66a53d482da3bef73d7e67423c/report.json`。新增檢查涵蓋搜尋從動作列／更多／隱藏均可編輯、返回焦點、草稿標記與重開保留、小視窗保存與返回範圍；既有保存、捨棄與退出失敗定位持續通過。Core 400 項通過，使用隔離設定與受控 AI client。

日常檢查通過工具契約 12 項、Core 400 項及編碼／差異檢查。使用上述成功桌面證據更新 `artifacts/p0`，Probe smoke 10 項通過；發佈報告 `artifacts/checks/build/20261101T230422024Z-bde5f0e88850444fa751edacbddbf5ed/report.json`，前版保留於 `artifacts/publish/e168332aed534b3eae76e81f5dd1fc06/previous`。已正常開啟新版並切至動作頁，確認上方分頁移除、搜尋編輯入口及顯示位置底線；使用者 `settings.json` 與 `ai.json` 的 SHA-256 與啟動前一致。

## 2026-11-02 六頁設定視覺層級

- 一般頁移除動作列預覽、管理入口及重複待命說明，只保留自動顯示與三個快捷鍵鍵帽。正常狀態不在一般頁重複顯示，其餘頁以低調文字呈現；熱鍵不可用與啟動錯誤仍明確可見。
- 次要操作加強邊界與表面，主要操作維持藍色實心；展開入口與釘選有明確控制邊界，主要按鈕補上獨立鍵盤焦點外框。UIA 切換釘選後保存選取狀態並保留同一命令的鍵盤焦點。
- 動作頁明確標示預覽，保留六列可見範圍。搜尋子頁移除重複的展開層，直接呈現表單。AI 服務欄位標籤與輔助說明分層；相容性用兩個設定列呈現開關、保留剪貼簿與首次設定說明，排除清單增加空狀態。關於頁顯示易讀版本，完整版本在診斷區保留。
- 已目視核對六頁、搜尋表單、鍵盤焦點外框及 480 DIP 受限工作區截圖，包括展開後的診斷版本、事件與測試視窗入口。截圖位於 `artifacts/ui-polish/settings-*.png`、`search-custom.png` 及 `settings-command-keyboard-focus.png`。實體 125%／150% 縮放與混合 DPI 螢幕拖曳仍未驗證。

同一最終原始碼的 `Actions, Release, Exclusions, Layout` 回歸全部通過：Actions 66、Lifecycle 28、Appearance 123、CompatibilitySlow 22、AiRuntime 35、AiPanel 119、Exclusions 7、Layout 22，另 Preflight 1，合計 423 項。報告：`artifacts/checks/desktop/20261101T224718135Z-5730c5e144ac410084970ea6281ac51e/report.json`。Core 400 項通過；測試使用隔離設定與受控 AI 回應，沒有呼叫真實服務。既有編譯提示沿用前節紀錄。

日常檢查通過工具契約 12 項、Core 400 項及 UTF-8／差異檢查。使用上述桌面報告完成本機套件更新，Probe smoke 10 項通過；報告 `artifacts/checks/build/20261101T224952564Z-fd04020d45cf49d380f557210ac1d09a/report.json`。套件位於 `artifacts/p0`，前版保留於 `artifacts/publish/c46e7b7bbaf94e8e8ef3a9248ea346b6/previous`。已正常啟動並確認一般頁只保留自動顯示與快捷鍵，原有自動偵測仍啟用；`settings.json` 與 `ai.json` 啟動前後 SHA-256 一致。

## 2026-11-02 設定頁資訊層級精簡

- 動作頁移除「我的動作」與口號，保留單行實際排列預覽，外觀預設收起。980 × 720 DIP 下六個既有動作及排序控制完整可見，無清單垂直溢出；拖曳、上下移動與位置選單維持原操作。受限高度保留預覽展開入口，外觀與預覽互斥展開，維持至少一個完整動作列的可操作高度。
- AI 命令頁精簡服務提醒與計數，釘選改為有選取狀態、命令名稱提示與 UIA Toggle 支援的圖示開關。五個初始命令連同服務設定提醒可在標準尺寸完整顯示。全域頁尾只保留背景待命說明，原有儲存、草稿與錯誤語意維持。
- 已目視核對 `artifacts/ui-polish/settings-general.png`、`settings-actions.png`、`settings-aicommands.png`、`settings-actions-appearance.png`、`settings-constrained-actions.png` 與 `settings-constrained-actions-appearance.png`。受限工作區仍以 480 DIP 模擬，未宣稱完成實體 125%／150% 或混合 DPI 螢幕拖曳驗證；測試使用隔離設定與受控 AI 回應，沒有呼叫真實服務。

首輪完整回歸的 Layout 案例仍直接查詢預設收起的外觀欄位而失敗；已更新成先展開外觀再操作，原有「刪除復原不回滾後續主題與標籤變更」斷言維持。修正後聚焦 Layout 22 項通過。

最終相同原始碼的 `Actions, Release, Layout` 桌面回歸全部成功：Actions 66、Lifecycle 28、Appearance 117、CompatibilitySlow 22、AiRuntime 35、AiPanel 119、Layout 22，另 Preflight 1，合計 410 項。報告：`artifacts/checks/desktop/20261101T222339870Z-10e9a673f77d4ee29f0c40be54bea8ab/report.json`。Core 400 項通過。前一次完整回歸在既有原生複製點擊的剪貼簿／前景聯合斷言失敗，未改動該測試或來源保護；同原始碼最終執行通過，原因未確認，失敗報告沒有用於發佈。既有 CS8602／CS4014 建置提示不在本次範圍內。

日常檢查通過工具契約 12 項、Core 400 項與 UTF-8／差異檢查。使用上述成功桌面證據完成本機自含式套件更新，Probe smoke 10 項通過；報告 `artifacts/checks/build/20261101T222533915Z-bd95e77b70914f0ba3216b400ef0cecd/report.json`。套件位於 `artifacts/p0`，前版保留於 `artifacts/publish/e25d5f2a1a8a4726915f40b4e09c2d80/previous`。已正常啟動新版並切至動作頁，實際確認六個已釘選動作完整可見；使用者既有 `settings.json` 與 `ai.json` 的啟動前後 SHA-256 一致。

## 2026-11-01 左側設定導覽與 AI 命令管理

- 設定改為固定左側導覽的六個分類，一般頁在標準配置不需要垂直捲動；動作、命令及排除 App 使用有界清單，服務保存與排除 App 操作固定可達。動作與服務使用共享內容元件，保留既有獨立宿主及編輯器。一般頁預覽反映實際排列、主題及標籤，預覽本身不執行動作。
- AI 命令管理提供同時套用的搜尋與分類、固定儲存順序、釘選、編輯、圖示及單次刪除復原。復原合併最新集合與原釘選位置，不回復舊設定快照或最近使用。保存失敗保留復原紀錄；最後一筆分類成員刪除後保留篩選，合法 `__new` ID 與新增編輯器互不碰撞。
- 搜尋與服務顯示未儲存狀態並提供捨棄；切頁與隱藏視窗保留草稿。退出統一處理保存、捨棄、取消及重入防護；部分金鑰保存失敗保留待提交項目。原文替換仍使用嚴格 AI 面板前景驗證，明確開啟的設定視窗只擴充來源監聽範圍，不取得替換權限。原選取、焦點、過期工作及剪貼簿保護維持。

Core 400 項、工具契約 12 項通過。最終相同原始碼的桌面 Release 加額外套件全部成功：Lifecycle 28、Appearance 105、CompatibilitySlow 22（含真實 35 秒腳本）、AiRuntime 35、AiPanel 119、Actions 66、Exclusions 7、Layout 22，另 Preflight 1。報告：`artifacts/checks/desktop/20261101T142025203Z-8ddc726b1dc44165a40e3c857248de14/report.json`。建置無錯誤；完整重編仍有新復原按鈕建構閉包的 CS8602 提示（WPF 兩階段編譯各一筆），及既有 AiIconTest Dispatcher.BeginInvoke 未接收回傳值的 CS4014 提示；不記為零警告建置。

新增驗證涵蓋六頁導航、服務及搜尋草稿、金鑰保存失敗／重試／清除、未設定服務入口、命令順序／分類／復原、合法 ID、重入退出、明確設定前景下的 AI 完成、禁止離開面板寫回、重新擷取後替換，以及外部前景取消。首輪新增跨視窗測試在刻意拒絕替換後沿用失效來源而失敗，已拆分正常返回、刻意拒絕及重新擷取情境；沒有放寬既有拒絕語意。第一次審查的退出重入、編輯器 ID 與分類問題均已修正，獨立重新審查通過。

已目視核對 `artifacts/ui-polish/settings-general.png`、`settings-actions.png`、`settings-ai-commands-populated.png`、`settings-aiservices.png` 與各分類的 `settings-constrained-*.png`。以實際 WPF 視窗限制至 480 DIP 工作區，驗證含框視窗範圍、最小尺寸讓位、至少一列動作、命令清單，以及完整可見的服務保存／排除 App 按鈕。這是模擬 1366 × 768 像素與 150% 縮放時的縮小工作區，不代表已驗證實體 125%／150% 縮放或跨不同 DPI 螢幕拖曳；上述實體 DPI、跨螢幕及第三方 App 覆蓋仍有限制。本次測試使用隔離設定與受控 AI client，沒有呼叫付費服務。

已使用上述成功桌面報告完成自含式本機發佈，Core 400、Probe smoke 10 通過；新套件位於 `artifacts/p0`，舊套件保留於 `artifacts/publish/8dcf6554d1cc40388f1ee2c0baccf893/previous`。發佈報告：`artifacts/checks/build/20261101T142435868Z-0ef122823b7142c5b6445cba61b48f6a/report.json`。新版已正常啟動，透過實際視窗確認六個分類、一般頁與原有自動偵測及動作排列；使用者既有 `settings.json`、`ai.json` 在更新及啟動前後的 SHA-256 均一致。此紀錄不代表完成公開發佈或實體 DPI 驗證。

## 2026-10-31 調整：結果空白符號與輸入／輸出比較

結果標題旁新增「顯示空白符號」，預設保留原始文字。勾選只切換同一份結果的顯示，不重新執行腳本，也不修改輸入、腳本設定或實際輸出。取消勾選會完整還原原始字串，包括 Tab、CR、LF、CRLF 及 Unicode。開始新測試、修改設定或顯示失敗時會清除舊的顯示狀態；網址預覽不提供此開關。

「輸入／輸出比較」維持預設收合，字數與變更摘要移至展開內容，減少預設畫面的重複資訊。比較框及結果的符號模式關閉自動折行，長行以水平捲動查看，避免把版面折行誤認成實際換行。符號包含 `·` 空格、`⇥` Tab、`␍` CR、`↵` LF；單獨 CR 也保留實際行界。既有「使用選取文字」設定仍決定是否顯示範例與比較區；關閉後仍可檢視獨立結果的空白符號，不自動猜測或改寫使用者的動作設定。

本輪 Core **282 項**、原生介面 `--ui-appearance` **51 項**、錯誤診斷 `--action-diagnostics` **25 項**、Probe smoke **6 項**通過，共 **364 項**。Release 建置無警告／錯誤，Windows x64 自含版發布成功。新增驗證涵蓋切換不重跑、原始結果還原、CR／LF／CRLF、長行在一般與最小視窗寬度均不折行、預設收合、失敗／網址／停用選字時的顯示狀態。測試使用暫存設定與可丟棄資料，不連線查詢 IP，也不修改使用者動作或剪貼簿。

提交前補驗：`--custom-action-runner` **20 項通過**，`--action-layout` **13 項通過**。`--custom-actions` 首次因專用 fixture 未取得前景而未進入案例；重跑為 **63 項通過、1 項失敗**，失敗項目是「Apply replaces only the original selected range in disposable editor」。該次測試的退出與剪貼簿還原流程已執行；目前尚未確認失敗原因，不將這輪完整工具列整合測試列為通過。

已檢視 `artifacts/ui-polish/editor-result-compact.png`、`editor-comparison.png` 及 `editor-comparison-small.png` 的實際 WPF 渲染。因正常發布目錄的程式仍在執行，本輪新版放在 `artifacts/whitespace-review/`；保留執行中的版本，退出舊版後可開啟該目錄中的 `SnapBar.App.exe`。混合 DPI／多螢幕仍待人工驗收。

## 2026-10-31 修正：自訂動作完整錯誤與處理建議

自訂腳本失敗時，正式執行會顯示持續保留的診斷視窗；編輯器測試則留在原預覽區。先顯示簡短原因，展開「詳細資訊」後可查看與複製動作名稱、執行環境、原始錯誤、結束代碼及已產生的輸出。錯誤視窗不提供「套用至原文」，也不自動複製或寫入日誌。

PowerShell 的 CLIXML 錯誤會轉成可閱讀文字，原始內容也保留在詳細資訊。只有辨識到實際的非互動提示錯誤才顯示對應建議；對 `curl` 的建議同時核對腳本指令及錯誤來源，避免把其他指令的問題誤歸因給別名。PowerShell 有時會以結束代碼 0 回報無法互動的錯誤，現在也會呈現失敗診斷並阻止空結果替換原文。其他成功程序的 stderr 則保留為診斷訊息，不單憑 stderr 判定失敗。

逾時與輸出過大時保留已擷取內容；每個串流仍限制為 262,144 字元，並明示截斷或未完整讀取。保持原有取消、過期結果抑制、前景／選取重驗證及 Windows Job 子程序清理。

| 項目 | 通過 | 證據 |
| --- | ---: | --- |
| Core 政策與設定 | 275 | 完整既有 runner |
| 自訂腳本實際執行 | 19 | Unicode、非零結束與雙流、非互動提示、逾時前內容、雙流截斷、取消、隔離及子程序清理 |
| 診斷格式與原生介面 | 25 | 原始多行文字、中文 CLIXML、保守提示、截斷／未完成標記、預設收合、無套用、編輯器真實腳本失敗／重試 |
| 自訂動作原生整合 | 54 | 各輸出模式失敗、前景與剪貼簿未變、過期錯誤抑制、明確複製完整內容、可編輯原文未被失敗或代碼 0 的互動錯誤改寫、成功套用回歸 |
| Probe 協定與結束 | 6 | 發布腳本 smoke |

共 **379 項通過**，Release 建置與 Windows x64 自含發布均為 0 errors／0 warnings。整合測試使用專用 fixture，明確複製與成功套用測試後已還原原剪貼簿。以 WPF 實際渲染檢查收合／展開的錯誤視窗及編輯器內嵌錯誤，畫面保存在忽略目錄 `artifacts/diagnostics/`。

```powershell
pwsh -NoProfile -File ./scripts/build.ps1 -Publish
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --custom-action-runner
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --action-diagnostics
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --custom-actions
```

本輪沒有新增混合 DPI／多螢幕或第三方應用程式矩陣驗收。已辨識提示涵蓋實測英文及繁體中文訊息；其他錯誤與語系仍顯示完整原始內容，不推測修復方法。錯誤內容超過串流上限時只能提供有標記的保留部分。

## 2026-10-30 修復：搜尋欄可點入並顯示原生游標

使用者指出更多動作的搜尋欄不像可輸入，也沒有可點入的游標。原介面其實是 TextBlock，僅靠全域按鍵攔截組合字串。現改為真正的 TextBox，包含白底邊框、提示字、I 型滑鼠游標、焦點框線與文字游標；可正常選字、移動、刪除、全選、貼上與使用 Windows 輸入法。展開更多仍不取得焦點，明確點入欄位才啟用搜尋視窗。

控制器僅允許自己的搜尋視窗暫時持有焦點，不因此丟棄來源工作階段。選擇動作時檢查目前仍是自己的搜尋前景及原來源完整身分，再嘗試返回來源並重驗原焦點、範圍、原文與可編輯狀態，未通過便取消。切到第三方視窗會立即失效，不會為過期動作搶回焦點。Esc 可關閉搜尋並返回原來源；Alt+F4 只收起浮窗，不會銷毀可重用的工具列。

本輪原生 `--menu-keyboard` **21 項通過**，以實際滑鼠點擊與未標記的鍵盤事件驗證欄位焦點、游標位置、Unicode 貼上、左右／Backspace、全選／刪除、原來源文字與範圍保留、Esc、Alt+F4 後重用及不搶第三方前景；測試原剪貼簿已還原。`--custom-actions` **29 項通過**，新增跨程序搜尋焦點持有、跨過多次前景 timer tick 仍保留工作階段、點擊搜尋結果後返回來源並重驗、搜尋期間範圍被改變時拒絕，以及切到其他視窗後取消；原有實際 Apply 與剪貼簿恢復亦通過。`--action-layout` **13 項通過**，包含前兩輪的六個排序及更多項目顯示回歸。

測試使用專用視窗與可丟棄 fixture，不修改使用者文件或設定。中文貼上已驗證；不同 Windows 輸入法的候選視窗與組字細節仍列人工補驗。來源 App 若因失焦自行清除選取，返回後會拒絕執行並要求重選，保留安全取消原則。

## 2026-10-29 修復：更多選單遺漏已配置的動作

使用者指出「檔案位置」設為更多選單後，更多動作仍為空。原因有二：GetMore 依適用性直接過濾非路徑文字；選到路徑時，GetBar 又會把設為 More 的項目自動提升到工具列，再從選單移除。

現在完整遵守顯示位置：只有 Bar 項目可顯示於動作列，More 項目保留在選單，Hidden 項目不顯示。More 不依適用性隱藏項目；無法執行者顯示停用按鈕及固定原因文字，例如「請選取完整的檔案或資料夾路徑」。鍵盤只導覽可執行項目。實際執行仍使用既有來源與路徑重新驗證，不把不可用項目變成可執行。

新回歸在修改前重現四項失敗（271 通過／4 失敗），修正後 Core **275 項通過**。原生 WPF `--action-layout` **13 項通過**，新增非路徑文字仍看得見停用的檔案位置與原因、Enter 不會觸發不可用項目、有效路徑留在 More 並啟用、實際選單 routed Click 正確傳遞事件。原有搜尋／路徑工具列測試明確把動作設為 Bar，以保留兩個位置各自的驗證意義。測試不修改使用者設定或剪貼簿。

## 2026-10-27 修復：第六個動作的預覽與新增釘選順序

使用者回報超過五個動作時即時預覽順序錯誤。確認兩個原因：設定預覽使用固定的普通文字範例，讓已釘選的開啟連結／檔案位置被條件過濾；新釘選只切換 placement，會沿用原本更多清單中的舊 slot，導致第六個動作插到第五個自訂動作前面。

現將設定預覽改為完整釘選清單，與管理清單共用已保存的順序，顯示 `已釘選 n/6`。條件動作提供適用條件提示，僅真正的浮窗依選字內容過濾。新釘選一律接在既有釘選最後；六個上限與工作區寬度溢出規則不變。

Core runner **271 項通過**。新增三項驗證第六個沿用 More 舊 slot 的回歸、六個條件動作完整排序、第六個自訂動作移到兩端及重新釘選。新增 `--action-layout` 原生 WPF runner **9 項通過**：預設四個、第五／第六個新增、條件動作保持可見、實際上移按鈕、路徑第六格、第七個拒絕而不損壞狀態、磁碟 roundtrip、重開管理視窗及實際浮窗的相對順序。測試使用專用暫存設定，不改使用者設定與剪貼簿。

```powershell
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Tests -c Release
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release -- --action-layout
```

## 2026-10-27 動作列重新設計與自訂 action

依使用者確認的互動稿完成 WPF 單排動作列、深／淺色及圖示／文字外觀、可搜尋更多面板、五筆最近使用與六個釘選位置。新增動作管理與即時預覽，支援位置切換、拖曳／箭頭排序、三種類型的新增／編輯／複製／刪除復原及完整預覽後匯入／匯出。設定 schema 升至 v4，保留舊版偏好與損壞原檔防護。

自訂網址在執行前重驗來源，選取文字只作編碼替換；PowerShell／JavaScript 以環境變數取得選取。實際程序使用 UTF-8、有界輸出、逾時及取消；先加入 request-owned Windows Job Object，才由固定 bootstrap 放行腳本，主程序結束後也清除所屬子程序。輸出提供複製、結果／基本 Markdown 視窗、短暫提示及重新驗證後貼回。一般選字與載入／保存／匯入設定不會執行腳本。

本輪驗證：

| 項目 | 通過 | 證據 |
| --- | ---: | --- |
| Core 政策與設定 | 268 | 遷移、64 KiB 原檔保護、排序／隱藏／最近、URL 編碼與輸入限制；另驗證網址動作不受先前腳本輸出模式影響 |
| 自訂腳本實際執行 | 14 | 真實 Windows PowerShell 與 Node Unicode roundtrip、非零結束／stderr、雙流上限、取消／逾時、平行隔離、暫存清理及主程序先結束的子程序清理 |
| 自訂動作原生整合 | 21 | 唯讀來源、更多面板與結果視窗不搶焦點、URL 導向記錄器、過期取消、原生可編輯 fixture 實際套用僅替換選取範圍、剪貼簿結果符合後還原原剪貼簿 |
| 更多面板真實鍵盤 | 10 | 未加 InputMarker 的原生按鍵通過實際 hook，Ctrl+V 搜尋中文／英文、來源不變、Ctrl 與一般鍵平衡、長清單捲動／Enter、Esc 與關閉後 Ctrl+A；剪貼簿已還原 |
| 原有搜尋／連結回歸 | 11 | 使用記錄式啟動器，未連線外部服務，原生選取重驗與剪貼簿未變 |
| 原有檔案位置回歸 | 11 | 路徑處理、過期／取消／再次重驗及真實 Explorer 選取發布版 README |
| Probe 協定與結束 | 6 | 發布腳本檢查請求、錯誤、失效工作階段及 EOF 關閉 |

共 341 項。本輪 Core／Windows 腳本及完整整合均以 console runner 執行，並非 `dotnet test` 的空成功結果。路徑回歸首次最後一項未看到 Explorer 的預期選取；關閉同時執行的主程式並啟用專用 fixture 後，完整 11 項通過。保留此前景依賴記錄，不把桌面整合視為無條件可背景執行。

另以實際 Windows 視窗核對管理入口、完整動作清單與即時預覽、新增編輯器的雙欄版面、網址編碼預覽及儲存／取消按鈕；未為畫面檢查新增使用者動作。圖示選擇提供向量圖示與中文名稱。

審查修正兩項更多面板問題：修飾鍵保留原來源的按下／放開平衡，避免攔截 Ctrl 後無法判斷 Ctrl+V；鍵盤選取在重建清單後會捲入可視範圍。替換結果另檢查剪貼簿文字及序號，以免其他程序插入不同內容時送出貼上。結果視窗顯示的原文／stderr 只在該次 UI 內，不寫入中性診斷。

限制：更多面板維持不搶焦點，因此目前中文名稱以 Ctrl+V 貼上搜尋，不直接支援 IME 組字。Markdown 為基本本機排版。腳本主程序結束會清除子程序，不能用動作啟動常駐背景工作。實體混合 DPI、多螢幕窄工作區，以及更多第三方 App 的自訂結果寫回仍需人工驗收。舊 macOS `.snapbaraction` 格式尚未承諾相容。

## 2026-10-26 修正：資料夾直接開啟本身

使用者回報選取 `D:\codex` 會打開 `D:\`。原實作將所有項目交給 `SHOpenFolderAndSelectItems`，該 API 在此用法會開啟父目錄並選取項目，符合先前規格但不符合此次資料夾使用預期。現改為資料夾／根目錄直接開啟本身，檔案維持在父目錄選取、不執行。資料夾使用已準備的 PIDL 與明確 `explore` verb；reveal 前再次確認資料夾屬性，拒絕查詢後被替換成檔案的目標。保留隔離 worker、逾時、取消與選取重驗證。

本輪 **252 項檢查通過**：212 核心、6 probe、17 路徑 worker、11 路徑控制器及 6 實際 Shell。新版 smoke 的資料夾案例在修復前失敗，修復後確認中文／空白資料夾直接開啟、檔案與 `.cmd` 仍正確選取且不執行、磁碟根目錄及本工作區上層 `D:\codex` 直接開啟。另確認 prepare 後資料夾被替換成檔案會拒絕 reveal。Release／發布 0 errors／0 warnings。實際 UNC 分享仍待驗收，下方同日各工作包保留為歷史基線。

## 2026-10-26 修復：Sublime 剪貼簿備份暫時失敗

使用者回報「剪貼簿來源未提供格式資料」連續出現，之後表示已恢復。已以 Win32 延遲格式重現相同錯誤類型，補上不持鎖的 40／80 ms 有限重試、前景／輸入／剪貼簿序號重驗證、部分備份清理，以及未完成／已消耗備份禁止還原。永久不可用仍保留內容並拒絕讀取，不強行覆寫。原截圖所對應的精確格式未捕捉，未宣稱已唯一定位其來源。

本輪重跑 **250 項檢查**：212 核心、13 剪貼簿往返、17 競態、6 probe 及 2 真實 Sublime；Release／發布 0 errors／0 warnings。四項新增競態修復前失敗、修復後通過，另新增兩項備份還原保護。真實 Sublime fixture 已驗證延遲備份恢復、完整還原與 Copy，檔案未修改。完整證據、指令與界線見 [備份恢復紀錄](2026-10-26-clipboard-backup-recovery.md)。下方 310 項為前輪功能基線，非本輪全部重跑。

## 2026-10-26 續作：在檔案總管中顯示

已加入條件式「檔案位置」動作。整段路徑格式有效時才顯示；選字時不查詢檔案或網路。支援磁碟機絕對路徑、UNC、開頭的 `%USERPROFILE%`／`~`、中文、emoji、空白、逗號及成對外層雙引號。相對／磁碟機相對／裝置路徑、URI、資料流、萬用字元、其他環境變數、控制字元、保留裝置名稱及超長輸入拒絕。設計見 [路徑設計](superpowers/specs/2026-10-26-path-reveal-design.md)。

點擊先重新驗證選取，再由獨立 path worker 檢查存在性並準備 Shell PIDL；完成後控制器再次驗證原目標與範圍，才要求顯示。每個 worker 請求最多 1.5 秒，取消或逾時終止該 worker，下次操作建立新程序。worker 最終呼叫前另檢查前景身分；不以清理 worker 為由終止 Explorer。路徑透過私有 stdin 管線傳入，不放在程序參數、回應或中性操作紀錄。Shell API 開啟父資料夾並選取項目，不執行檔案。

### 自動驗證與實際 Shell 結果

Release／自含式發布建置 0 errors／0 warnings，共 **310 項檢查通過**：212 項核心、15 項常駐／設定生命週期、7 項排除 App、11 項剪貼簿往返、13 項競態、6 項 probe 協定／結束、4 項 UIA 就緒／深層、11 項搜尋／連結事件、1 項瀏覽器本機啟動、15 項路徑 worker、11 項路徑動作整合及 4 項實際 Shell 選取。

- 新增 48 項核心案例，直接驗證路徑格式與正規化；未掛載磁碟的合法字串仍接受，證明此層不以存在性決定按鈕。
- 15 項 worker 檢查確認中文／空白／逗號／ampersand 檔案、資料夾及磁碟根目錄可準備 PIDL；無目標身分拒絕 reveal；準備結果只能使用一次；缺檔／錯誤路徑清除舊項目。測試專用停滯子程序確認取消、逾時、原 PID 結束、下次新程序、預先取消不送請求，以及 Dispose 清理。
- 11 項 WPF／控制器檢查確認唯讀路徑按鈕啟用、寫入停用、網址按鈕隱藏、不搶前景、真正 routed Click 事件傳遞正確路徑、查詢期間失效取消、取消 token 傳遞、資源釋放、無原始路徑的錯誤提示、逾時不 reveal、剪貼簿不變。另透過 UIA 程式化縮短原選取、不發出鍵盤事件，證明查詢後第二次選取驗證會阻止顯示。
- 上述 11 項最後一項使用產品的真實 worker，從唯讀發布版 README 路徑讀取至實際 Explorer，透過 Shell `SelectedItems()` 核對正確項目及中性成功狀態，剪貼簿序號未變。
- 獨立 Shell smoke 在忽略的 `artifacts/path-shell-smoke-*` 目錄建立中文／空白／逗號／emoji 檔名、資料夾和 `.cmd`，三者均由真實 Shell 選取並以 `SelectedItems()` 核對。腳本若執行會建立 marker；marker 未出現，確認只選取未執行。桌面畫面亦確認腳本為選取狀態。測試資料與視窗留於 artifacts，方便回看，未操作使用者文件。

```powershell
./scripts/build.ps1 -Publish
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --path-worker-tests
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --path-actions
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --path-shell-smoke
# 人工路徑 fixture；需另有主程式執行，選取預設已完成
./artifacts/p0/SnapBar.App.exe --fixture --path-fixture
```

既有核心、搜尋／連結、常駐、排除 App、剪貼簿往返／競態及 UIA 檢查均回歸通過。深層 UIA 初次未取得專用 fixture 前景，改以明確啟用專用視窗重跑後冷／暖皆通過；未讀取其 automation tree 預熱。延遲 provider 冷／暖亦通過，瀏覽器仍僅用 loopback 頁驗證。

### 界線

整合測試覆蓋 WPF routed Click 及真實控制器／Shell，未宣稱已用實體滑鼠點擊不搶焦點的浮窗。UNC 僅驗證格式，未連線實際分享或測試權限／離線伺服器；逾時／取消由可控制的停滯 worker 驗證。根目錄僅驗證 PIDL 準備，不承諾不同 Shell 版本的畫面呈現。檢查與 OS 呼叫非原子操作，Shell 已接收的動作無法撤回；回報交由檔案總管不代表所有網路載入已完成。混合 DPI、窄工作區、跨 App 實體按鈕及長時間常駐仍待補齊。動作管理、改鍵、AI、自訂動作與 macOS 未新增。

## 2026-10-26：搜尋與開啟連結

已完成 P1 的 Search／Open Link。搜尋預設使用 Google，可保存 HTTP／HTTPS 範本及恢復預設；`{query}` 必須只有一個且位於查詢參數值。開啟連結只接受整段完整 HTTP／HTTPS 網址，拒絕帳密、原始空白、錯誤百分比跳脫及其他協定。兩者可用於唯讀文字，均沿用動作前的目標／焦點／選取重新驗證，並經 Windows 預設瀏覽器開啟。沒有自動連線搜尋服務，操作紀錄不包含選取內容或目的網址。

設計見 [網頁動作設計](superpowers/specs/2026-10-26-web-actions-design.md)。設定升至 v3，v1／v2 保留自動偵測與排除清單；損壞或未知版本仍保留原檔。工具列新增搜尋與條件式連結按鈕，寬度不足時換行；來源視窗不因顯示工具列失去前景。

### 自動驗證

Release／自含式發布建置 0 errors／0 warnings，共 **232 項檢查通過**：164 項核心、15 項常駐／設定生命週期、7 項排除 App、11 項剪貼簿往返、13 項競態、6 項 helper 協定／結束、4 項 UIA 就緒／深層、11 項搜尋／連結 WPF 動作事件、1 項實際預設瀏覽器本機啟動。

新增核心案例涵蓋中文、emoji、換行、保留符號編碼、查詢參數注入、固定參數與片段保留、IDN、原始／跳脫 emoji、錯誤／重複／錯位範本、空白／超長輸入、禁止的協定及帳密、v1／v2 升級、搜尋設定往返及錯誤設定原檔保留。曾發現此 SDK 的 `Uri.IsWellFormedOriginalString()` 拒絕有效的百分比編碼 emoji；現以明確字元及跳脫驗證取代，原始及跳脫 emoji 回歸均通過。

11 項 WPF 測試透過真正的工具列按鈕 routed Click 事件及記錄式瀏覽器啟動器，確認唯讀搜尋啟用而寫入停用、非網址隱藏連結、工具列不取得前景、預設及自訂搜尋編碼、連結保留參數／片段、無效連結不啟動、過期選取與未知動作拒絕、剪貼簿序號不變，以及啟動失敗時中性提示。另使用產品 `BrowserLauncher` 開啟 `127.0.0.1` 暫存 HTTP listener，確認預設瀏覽器實際送達正確含跳脫參數的 GET。測試未將選取送至 Google 或其他搜尋服務。

```powershell
./scripts/build.ps1 -Publish
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --web-actions
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --browser-launch-smoke
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --tray-lifecycle
```

既有剪貼簿測試結束後還原原桌面剪貼簿。兩項 UIA runner 初次因專用 fixture 未取得前景而停止；改以隱藏的測試父程序啟動後，專用視窗正常取得前景，深層冷／暖與延遲冷／暖共 4 項均通過。

### 設定介面操作與界線

已在自含式新版實際展開搜尋設定，保存缺少 `{query}` 的網址後顯示錯誤，設定檔 SHA-256 完全不變。保存 `https://example.com/search?q={query}` 後，JSON 為 v3；完整結束、重新啟動及展開後，文字框仍顯示自訂範本。實際點擊「恢復 Google 預設」後，介面及 JSON 均回到預設，自動偵測仍為原本的關閉狀態，排除清單仍為空。測試自訂值已清理。

WPF routed Click 覆蓋按鈕至控制器的事件串接，未宣稱已用實體滑鼠點擊不搶焦點的浮窗。跨 App 實際搜尋／開啟連結、混合 DPI、窄工作區及長時間效能仍待人工驗收。瀏覽器接受啟動只表示已交由瀏覽器處理，不宣稱遠端網站載入成功。檔案總管、AI、自訂動作、Electron 通用回退及 macOS 未新增。

## 2026-10-24 續作：排除 App 與設定升級

使用者明確回報「系統匣測試 OK」，登錄為系統匣人工驗收補充；下方前輪「待人工補驗」保留為歷史紀錄。本輪接續原 P1 的排除 App，設計見 [排除設計](superpowers/specs/2026-10-24-excluded-apps-design.md)。

已加入可收合的清單、原生 EXE 選擇器、友善名稱、完整路徑及移除。排除只影響自動讀取與浮窗；Ctrl+Alt+V 仍可用，未改動密碼／權限／有效性與寫入驗證。設定從 v1 升級到 v2，保留原自動偵測偏好；清單立即保存、重啟載入，大小寫不敏感精確比對完整路徑，不以同名程式或前綴代替。

### 自動驗證

Release 建置 0 errors／0 warnings，共 **166 項檢查通過**：114 項核心、11 項常駐與清單生命週期、7 項排除 App 原生整合、11 項剪貼簿往返、13 項剪貼簿競態、6 項 helper 協定／結束及 4 項 UIA 就緒／深層檢查。

新增核心檢查涵蓋同路徑／不同大小寫、同名不同安裝位置、前綴與子目錄不誤排除、未知路徑、slash／dot segments、延伸 DOS／UNC 路徑、相對路徑／萬用字元拒絕、重複／null／超量清單、友善名稱、v1 升級、Unicode 往返，以及保存上限不覆蓋原檔。生命週期新增清單保存、重複項目不改檔、重新載入及移除。

原生整合直接使用產品控制器與獨立 fixture，7 項確認：

1. 程序啟動身分不同時不接受其執行檔路徑。
2. 已排除的自動手勢不新增 helper、不產生文字快照、不變動剪貼簿。
3. 已排除目標仍能經 UIA 手動取得 7 字可編輯選取。
4. 清單變更立即使已存在的快照失效。
5. 移除排除後，自動 capture 恢復。
6. 同時暫停自動偵測與排除 App 時，手動 capture 仍可用。
7. 讀取尚未完成時變更清單，晚到結果不會被發布。

```powershell
./scripts/build.ps1 -Publish
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --app-exclusions
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --tray-lifecycle
```

原生整合若未取得前景會等候專用 fixture 啟用，最多 60 秒；不操作使用者文件。

### 桌面操作與界線

已在自含式發布版展開清單，從原生檔案選擇器加入本專案的 `SnapBar.App.exe`，顯示 `SnapBar.App` 及正確完整路徑。完整結束後再啟動，清單數量仍為 1；移除按鈕實際點擊後畫面及設定檔均回到 0。測試項目已清理，原保存的手動模式未變更。螢幕閱讀器的清單名稱也使用友善名稱，避免暴露 C# record 表示法。

另在檔案選擇器手動輸入既有 `README.md`，確認原生對話框確實接受非 EXE 副檔名；產品會顯示「請選擇有效的 .exe 程式檔案，排除清單未變更」，主程式持續運作、清單維持 0，沒有執行或新增該檔案。

此原生整合測試呼叫與手勢／快捷鍵相同的控制器入口，不宣稱測遍所有實體滑鼠操作或 App。權限不足而無法取得執行檔路徑時，有排除項目的自動讀取採保守停止；手動仍依原權限限制。符號連結、啟動器、不同安裝位置不保證視為同一 App；應選實際承載視窗的 EXE。Search、Open Link、AI、自訂動作與 macOS 未新增。

## 2026-10-24：系統匣與基本設定保存

使用者回報「我手動測試應該 OK」，隨後同意先完成系統匣與基本設定保存。此回報登錄為人工整體操作正常的補充，未推定每個 App／版本／異常情境均通過。設計見 [常駐設計](superpowers/specs/2026-10-24-tray-settings-design.md)。

已實作：關閉設定視窗隱藏到系統匣、圖示／選單的開啟設定與自動偵測切換、明確結束、重複啟動叫回既有視窗。自動偵測偏好保存到 `%LOCALAPPDATA%/SnapBar/settings.json`；Sublime 相容模式不持久化。損壞、無法讀取、超量或不相容版本的設定保留原檔，不自動覆寫。

### 自動檢查

Release 建置 0 errors／0 warnings。共 **128 項檢查通過**：87 項核心（新增 12 項設定檢查）、7 項常駐生命週期、11 項原生剪貼簿往返、13 項協調器競態、6 項 helper 協定／結束及 4 項深層／延遲 UIA 檢查。設定及生命週期測試使用專用暫存目錄，未改寫使用者設定。

設定檢查涵蓋缺檔預設、不含 BOM 與選取內容的 JSON、重新載入、暫停保存、損壞／null／錯誤型別、未知版本、超量、錯誤 UTF-8、檔案鎖造成替換失敗時原檔保留及暫存檔清理。生命週期檢查涵蓋關閉後仍存活、同一視窗重新開啟、控制器狀態與保存一致、新視窗工作階段載入偏好，以及明確結束後可重新註冊同一全域快捷鍵。

```powershell
./scripts/build.ps1 -Publish
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --tray-lifecycle
```

### 已發布套件的桌面檢查

| 案例 | 實際結果 |
| --- | --- |
| 視窗按鈕啟用／暫停 | 畫面模式與 JSON 同步；結束並重新啟動後載入啟用狀態；測試結束已恢復手動模式 |
| 右上角關閉 | 設定視窗消失，原程序仍存活 |
| 再執行 EXE | 回到同一個 HWND／PID，第二程序結束，未新增控制器 |
| 先執行 fixture 再啟動主程式 | 兩個獨立程序正常共存；fixture 不再佔用主程式鎖 |
| 主視窗隱藏後按 Ctrl+Alt+V | 實際 fixture 的 7 字選取顯示工具列；診斷 203 ms（helper 69 ms），單次樣本 |
| 設定中的「結束 SnapBar」 | 主程式與 helper 均結束；fixture 保留至另行關閉 |
| 預設視窗大小 | 調整為 700×720，完整顯示關閉規則及結束按鈕；小視窗仍可捲動 |

深層 UIA 冷／暖單次樣本 287／147 ms；延遲 provider 649 ms、3 次查詢，暖樣本 59 ms。不作 P95 推論。

界線：本輪確認了主視窗實際點擊與程序生命週期；電腦操作工具未提供可用的工作列視窗，因此系統匣圖示的實際滑鼠左鍵／右鍵選單操作仍待人工補驗。明確結束等待交易的程式路徑已實作，但未新增「Sublime 真實讀取途中結束」端到端案例。Windows 強制終止、工作階段結束時的剪貼簿還原仍無保證。Search、Open Link、路徑、排除清單、AI、自訂動作及 macOS 未新增。

## 2026-10-23 續作：剪貼簿取消與來源關閉

接續交接文件的未驗證競態項目，新增 `tests/SnapBar.Windows.Tests/ClipboardRaceTest.cs`，直接呼叫產品的 `ClipboardSelectionReader`。資料來自專用 WPF 視窗及獨立子程序；不操作 Sublime 或使用者文件、不修改快捷鍵設定。子程序有自己的 HWND 與訊息迴圈，作為真實不同程序的剪貼簿擁有者。

新增測試重現來源 HWND 在複製後關閉時回報 `no-response`：原先等待迴圈只在剪貼簿開啟成功後檢查目標／輸入；已銷毀的 owner HWND 無法開啟剪貼簿，因此持續等到無回應。沒有複製結果時，輸入失效也可能被報為無回應。現在每次輪詢及穩定等待後先檢查輸入代次與前景身分，分別回報 `clipboard-input-changed`／`target-changed`，不繼續觸發下一次複製。

13 項新增整合測試全部通過：

| 案例 | 實際確認 |
| --- | --- |
| 正常 Unicode 選取與註冊格式 | 取得文字及能力；還原原始文字、註冊格式逐位元組及回傳還原後序號 |
| 延遲 150 ms 回應 | 同次交易成功，只送出一次複製請求 |
| 同時第二次讀取 | 回報 busy，未再次注入；第一筆正常完成 |
| 可編輯條件無回應、一般條件有回應 | 讀取成功，Editable 保持未知 |
| 完全無回應 | 原剪貼簿與序號不變 |
| 輸入失效後 100 ms 才回應 | 拒絕選取，保留晚到資料，不用舊備份覆蓋 |
| 輸入失效且沒有回應 | 回報輸入失效，原剪貼簿保留 |
| 穩定等待期間再次寫入 | 回報 clipboard-changed，保留新版本 |
| 空字串／超過 32,768 字元 | 分別拒絕並還原原剪貼簿（兩項） |
| 送出複製失敗 | 回報 input-blocked，原資料／序號保留且解除 busy |
| 真實其他程序寫入 | 回報 clipboard-other-owner，保留外部資料 |
| 來源視窗關閉 | 回報 target-changed，拒絕選取，未用舊備份覆蓋現有資料 |

每個案例後確認協調器解除 busy；整組結束後已還原測試前的桌面剪貼簿，並結束專用子程序。

本輪最終回歸：Release 建置 0 errors／0 warnings，75 項核心測試、11 項剪貼簿往返測試、6 項 helper 協定／結束檢查及 4 項 UIA 深層／延遲檢查全部通過；連同新增 13 項，共 109 項。UIA 深層 fixture 冷／暖樣本 294／81 ms；延遲 provider 同次 capture 成功，1167 ms、4 次查詢，暖樣本 59 ms；均未變更剪貼簿，不作 P95 推論。已重新發布 Windows x64 自含式套件。

```powershell
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release -- --clipboard-races
```

此命令會暫時使用真實剪貼簿；Windows 若阻止自動取得前景，請在 60 秒內啟用「SnapBar clipboard race fixture」。測試期間不要複製、切換視窗或持續按住修飾鍵。未取得前景就中止，不會改寫剪貼簿。

界線：這些是協調器的原生整合測試，不是實際浮窗按鈕或 Sublime 快捷鍵端到端測試。延遲案例只覆蓋可控制的時序，不代表剪貼簿管理器、所有晚到回應或來源不明寫入均已通過。失效後的晚到複製仍可能留在剪貼簿；取消不能撤回已送出的命令，也不保證還原。Electron 通用回退與 macOS 未新增。

## 2026-10-23 續作：ChatGPT 桌面選字間歇不支援

使用者確認 Sublime 已正常，回報 ChatGPT 桌面 App 一開始不顯示工具列、之後能取得唯讀選取。完整 SnapBar 狀態紀錄還有成功之後再次不支援的情況，因此不能將所有失敗歸因於冷啟動。未自動操作 ChatGPT 對話介面，ChatGPT 實際冷啟動首筆仍待使用者回測。

本次修正兩個原生探測弱點：

1. 原先只查詢一次；現在僅 `unsupported` 會於 120／250／500 ms 後重新查詢，最多四次、整組原生請求共用 2 秒預算。第一次不支援時讀取目標視窗的直接子節點一次，讓按需公開的 provider 有機會就緒；不掃描整個對話。新輸入／前景切換立即失效；空選取、密碼、逾時、provider 錯誤立即停止。Sublime 不增加這段等待，ChatGPT 不新增剪貼簿回退。
2. 原先只向上找 16 層祖先；32 層控制項 fixture 已重現「明明有 TextPattern 卻因尚未確認視窗歸屬而丟棄整個分支」的失敗。上限改為 64 層，保留目標歸屬與 helper 逾時防護。這是已確認的程式限制，未證明 ChatGPT 實際選取節點正好超過 16 層。

驗證：Release 建置 0 errors / 0 warnings；75 項核心測試、11 項原生剪貼簿測試、6 項 helper 協定檢查通過。新增的 4 項桌面整合檢查如下，均走實際 helper／控制器且無剪貼簿變動：

| 案例 | 結果 |
| --- | --- |
| 32 層控制項，原 16 層邊界 | 重現失敗，重試後仍 unsupported |
| 32 層控制項，64 層邊界 | 首次查詢即成功，283 ms（helper 101 ms） |
| 同一深層 provider 再次選取 | 直接成功，168 ms，無就緒等待 |
| 首次查詢後延後 600 ms 公開 TextPattern | 同次 capture 成功；樣本 648 ms／3 次、1430 ms／4 次查詢 |
| provider 就緒後再次選取 | 直接成功，56～58 ms，無重試等待 |

核心測試另涵蓋重試上限、總預算、傳給 helper 的剩餘時間、取消、前景失效、晚到結果丟棄，以及禁止對終止狀態重試。以上單次樣本不代表 P95。

可重跑：

```powershell
./scripts/build.ps1 -Publish
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --uia-deep-tree
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release --no-build -- --uia-readiness
```

兩個整合驅動只開啟／關閉各自的獨立測試視窗，不修改使用者文件。設計見 `docs/superpowers/specs/2026-10-23-uia-readiness-design.md`。錯誤訊息已改為「目前未取得介面，可能尚未就緒」，成功診斷在重試時記錄查詢次數；唯讀 ChatGPT 回覆僅提供複製是預期行為。

## 2026-10-23 續作：共用回退與 Sublime 寫入

本節為最新結果；後續 2026-10-22 紀錄保留作歷史基線。

- 路由已改為 UIA 優先；有選取介面但空選取、密碼、逾時、失效不回退。只有不支援且符合已啟用 Sublime 適配器的目標才用剪貼簿。
- 共用協調器負責備份、串行、失效檢查、讀取／還原；Sublime 適配器負責條件快捷鍵與可編輯能力。
- 快捷鍵：Ctrl+Alt+Shift+F12 一般條件讀取、F11 可編輯條件讀取、F10 剪下、F9 貼上。每個鍵均有 noop 預設；寫入要求單段非空、非面板／覆蓋介面及 `read_only not_equal true`。
- Build 4180 的 `read_only equal false` 實測落到 noop；改用明確 `not_equal true` 後，可編輯與唯讀正反案例均通過。未推定其他版本的表現。
- 完整符合舊版 F12 綁定的設定可升級，保留原文並備份；新鍵位、別名／修飾鍵不同順序衝突及遭修改的防護條件均拒絕。
- 自動驗證：56 項核心測試、11 項 Win32 剪貼簿測試、6 項 helper 協定／結束檢查通過；Release 建置 0 errors / 0 warnings。
- 最終自含式發布版的原生 UIA fixture 回歸通過：可編輯 7 字時三個按鈕可用、唯讀 7 字時僅 Copy 可用、密碼欄位明確拒絕讀取。UIA 冷啟動樣本 712 ms（helper 69 ms），暖啟動樣本 60 ms（helper 4 ms）；不作 P95 推論。

### 本機 Sublime Build 4180 實測

僅操作 `tests/fixtures/sublime-actions.txt`；原有使用者文件未儲存、未關閉。診斷使用內建 console 查詢／暫設 fixture 的唯讀狀態，未安裝外掛；已恢復可編輯並關閉暫時輸入／命令記錄。

| 案例 | 結果與證據 |
| --- | --- |
| 手動讀取／可編輯判定 | 9 字 `selection`；工具列三個按鈕可用；探測後原剪貼簿哨兵保留 |
| 自動雙擊／拖曳 | 9 字／20 字選取均顯示可編輯工具列 |
| 空選取 | 等候完整探測後無工具列，文件完整 |
| 複製 | 整合驅動呼叫工具列相同的控制器入口，重新驗證後剪貼簿為 `selection` |
| 剪下 | 同一控制器路徑，剪貼簿為 `selection`；畫面核對第 2 行由 `LEFT selection RIGHT` 變成 `LEFT  RIGHT`，其他行完整 |
| 貼上 | 同一控制器路徑，重新探測前的 `replacement` 保留；畫面核對只變成 `LEFT replacement RIGHT`，其他行完整 |
| 唯讀 | console 確認 `view.is_read_only()` 為 True；F11 不複製，F10／F9 不修改文件，剪貼簿哨兵保留；之後恢復 False |
| 多游標 | 2 selection regions，F10／F9 不修改文件，剪貼簿哨兵保留 |
| 搜尋面板焦點 | F10／F9 未修改搜尋字串或文件，剪貼簿哨兵保留 |
| 移到相同文字的另一範圍 | 整合驅動等待期間，以滑鼠把第 2 行選取移至第 4 行 `selection`；原剪下被失效代次拒絕，文件與預期剪貼簿保留 |
| 動作前切換視窗 | 整合驅動等待期間切到主視窗，原貼上被拒絕；返回 fixture 核對文件完整 |

測試修改均以 Undo 還原，fixture 沒有未儲存修改。整合驅動在讀取前備份原剪貼簿；Copy／Cut 驗證其輸出後才還原測試前內容，Paste 驗證模式需人工核對緩衝區後發出檔案訊號才允許還原，以免測試清理搶在 App 消費貼上資料前發生。產品剪下流程本身不還原剪下結果。

整合驅動是 `tests/SnapBar.Windows.Tests/SublimeActionTest.cs`，呼叫和按鈕相同的 `CaptureAsync`／`ExecuteAsync`。**未自動點擊實際浮窗按鈕**：Computer Use 沒有把不搶焦點的浮窗列為獨立可操作視窗，因此按鈕點擊端到端仍需人工補驗。

可重跑命令（先在 Sublime 開啟上述 fixture、選取單段 `selection`，並啟用目前設定；暫停另一份 SnapBar 的自動偵測）：

```powershell
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release -- --sublime-action Copy
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release -- --sublime-action Cut
# Paste 必須使用新的訊號檔；驅動顯示 READY 後核對文件，再建立該檔以允許清理。
./.tools/dotnet/dotnet.exe run --project tests/SnapBar.Windows.Tests -c Release -- --sublime-action Paste --after-action-file D:/codex/snapbar/artifacts/paste-verified.signal
```

每個寫入案例後先復原 fixture；驅動拒絕其他檔名／程序，並只接受 `selection` 的可編輯快照。移動選取／切換視窗測試可加 `--expect-rejected --continue-file <尚不存在的訊號檔>`，READY 後改變目標，再建立訊號檔。

### 效能與驗證界線

本輪冷啟動控制器讀取樣本 386、334、309、325、324 ms；主程式自動雙擊 359 ms、拖曳 200 ms。每次整合驅動都新建 helper，不能把這些當作暖啟動或 P95。唯讀需等待可編輯探測無回應後才進行一般讀取；空選取最多兩個 800 ms 等候窗口，另有 UIA／排程成本。

仍需補驗：實際按鈕點擊、修飾鍵持續按住、讀取中關閉來源、極慢／晚到複製、剪貼簿管理器在探測中競爭、Chrome／Edge／記事本新版逐動作回歸、Word／VS Code／Obsidian 能力矩陣、混合 DPI、多螢幕及長時間效能。注入前序號變更已有原生測試，但不等於所有並行寫入競態通過。

相同內容被背景程式改到另一範圍且未產生監聽到的輸入，仍無法識別。無擁有者剪貼簿寫入不能證明來源；檢查與指令處理間仍有競態。還原目前剪貼簿不清除歷史／同步資料。Electron 未新增通用回退；macOS 本輪未修改。

---

日期：2026-10-22。結論：**Sublime 已實測手動、雙擊與拖曳顯示工具列；空選取不顯示，讀取後原剪貼簿文字可貼出。使用者先前回報 Chrome、Edge、記事本實測正常。** 完整動作覆蓋、異常情境與多螢幕驗收仍依下方紀錄追蹤。

## 使用者實測回報

2026-10-22，使用者回報：「chrome,edge,記事本測試正常」。三個 App 均登錄為使用者實測正常，作為跨 App 相容性的人工測試證據。

回報未列 App 版本、測試控制項及各動作的個別結果，因此不額外推定所有版本、所有控制項或每個異常情境皆通過。先前工具中止的紀錄僅代表自動化測試限制，不影響本次使用者回報。

## 環境與建置

- Windows x64；系統登錄顯示版本 25H2，組建 26200.9711。
- 專案 SDK：10.0.402，位於 `.tools/dotnet`；系統原本只有 .NET 6 runtime。
- Release build：0 errors、0 warnings。
- x64 自含式發布：`artifacts/p0`；UIA helper 位於 `Probe/`。
- 沒有 Git repository，未建立 commit。

## 自動驗證

Sublime 修正版本：Release build 0 errors / 0 warnings，36 項核心測試、7 項原生剪貼簿整合測試與 6 項 helper 協定／結束檢查通過。核心測試涵蓋快捷鍵設定及來源判定；原生測試實際呼叫 Win32 備份、覆寫、還原，逐位元組或像素比對。

| 項目 | 狀態 | 證據／涵蓋範圍 |
| --- | --- | --- |
| 核心政策、位置與 Sublime 設定測試 | 36 項全部通過 | 原有 21 項、8 項設定測試與 7 項來源／競態判斷回歸 |
| Win32 剪貼簿往返測試 | 7 項全部通過 | Unicode、複合格式、零值 metadata、檔案清單、GDI bitmap、超過 4 MiB 的 DIB、空剪貼簿 |
| helper ping | 通過 | 收到 ok，無選取資料 |
| 不支援操作／錯誤 JSON | 通過 | 回傳 invalid-request，不終止程序 |
| 無效目標 HWND | 通過 | 回傳 target-changed，不讀取文字 |
| 過期 session | 通過 | 回傳 expired |
| stdin EOF | 通過 | helper 正常退出，exit code 0 |

最初用 PowerShell pipeline 作 smoke test 時，第一行的 BOM 導致 JSON 解析失敗。已允許行首 BOM，並改以明確 UTF-8 無 BOM 的程序管線執行可重現測試；這不影響 App 本來使用的無 BOM 管線。

## Windows UI 實測

使用 computer-use 技能操作本專案獨立 fixture。所有文字都是專門建立的測試資料。

| 案例 | 結果 | 觀察 |
| --- | --- | --- |
| 自含式 App 啟動 | 通過 | 控制視窗與快捷鍵初始化完成 |
| Ctrl+Alt+V 讀取可編輯欄位 | 通過 | 取得選取的 7 字；可編輯狀態正確 |
| 顯示動作列 | 通過 | 浮窗出現在選取文字附近，來源選取仍保留 |
| 切換至主視窗 | 通過 | 浮窗在前景檢查週期後關閉 |
| 自動雙擊唯讀文字 | 通過 | 取得 7 字，顯示唯讀，剪下／貼上呈停用 |
| 密碼欄位快捷鍵 | 通過 | 主視窗回報「密碼欄位不提供選字動作」 |
| Copy／Cut／Paste 按鈕端到端 | 自動化未完成；已有使用者整體正常回報 | 工具未將不搶焦點的動作列列為可操作 target；使用者未分別列出三種動作的結果 |
| Chrome | 使用者實測正常 | 2026-10-22 人工回報；先前自動化因工具無法可靠確認目前瀏覽器 URL 而中止，App 版本與控制項尚未記錄 |
| Edge | 使用者實測正常 | 2026-10-22 人工回報；App 版本與控制項尚未記錄 |
| 記事本 | 使用者實測正常 | 2026-10-22 人工回報；App 版本與控制項尚未記錄 |
| Word／VS Code | 未驗證 | 仍需逐項測試與記錄 App 版本 |
| 混合 DPI／多螢幕實體環境 | 未驗證 | 目前只驗證純邏輯邊界計算 |
| 卡住的第三方 UIA provider | 未驗證 | 已實作 helper 逾時回收，但尚未實際注入 provider 卡死案例 |
| 8 小時常駐與效能 P95 | 未驗證 | 不以單次量測推論長時間穩定性 |

自動化 UI 測試後的小幅修正包含更保守的非焦點 provider 寫入條件及通訊 BOM 容忍。最終版本已重新建置與執行自動測試，之後收到上述三個 App 的使用者正常回報；完整 UI 回歸仍未全部記錄。

## Sublime 問題定位與修正驗收

- 本機 Sublime Text Build 4180，在獨立開啟的 `tests/fixtures/selection.txt` 選取 Windows 七個字元，畫面顯示選取，但 UIA 樹沒有編輯器文字或 selected_text。
- 使用者選擇不裝外掛的有條件剪貼簿模式。新增明確啟用開關、內建 copy 的條件快捷鍵設定、格式備份／還原、空選取與多游標限制。僅開放 Copy。
- 上一輪因 Esc 中止而未完成實機驗證。使用者要求繼續修正後，本輪恢復測試並成功重現失敗。
- 根因一：Sublime 複製成功後 GetClipboardOwner() 回傳 NULL，舊版誤判成其他程序寫入。診斷版畫面確認「剪貼簿已更新，但 Windows 沒有回報擁有者視窗」。新版接受無擁有者情況，但仍檢查序號穩定、前景身分與輸入代次。
- 根因二：舊版拒絕圖片格式且備份上限 4 MiB。新版用原生格式對應的複製／釋放方式保存圖片、檔案清單等，備份上限 64 MiB，錯誤訊息區分過大、格式不支援、來源無資料、輸入變更與其他程序擁有者。
- 已關閉 Downloads 舊版，改執行 `D:/codex/snapbar/artifacts/p0/SnapBar.App.exe`，啟用相容模式及自動偵測。保留使用者原始 Sublime 文件，只在獨立 fixture 視窗操作。
- 手動 Ctrl+Alt+V：Windows 單字 7 字，工具列實際顯示。
- 自動雙擊：selection 單字 9 字，工具列實際顯示，選取仍保留。
- 拖曳：SnapBar Windows 共 15 字，工具列實際顯示。
- 剪貼簿還原：先前剪貼簿是 Windows，偵測 selection 後移到 fixture 空行貼上，結果仍為 Windows，而非暫存的 selection。
- 空選取：在有文字的行尾只有游標時按 Ctrl+Alt+V，等待後不顯示工具列，沒有誤觸整行選字。
- 工具列上 Copy 可用、Cut/Paste 停用。Copy 按鈕端到端尚未由電腦操作工具驗證：不搶焦點浮窗未列入工具可操作視窗，不能把顯示成功當成按鈕端到端成功。
- 尚待實機驗收：多游標與搜尋面板條件、並行剪貼簿管理器、極慢回應、讀取中切換／關閉。核心政策測試已涵蓋已知其他擁有者、序號再次變動、焦點及輸入失效，但不等同所有實際競態都已覆蓋。
- Chrome、Edge、記事本的正常回報來自修正前版本；本次只完成建置與自動邏輯回歸，未再操作三個 App。

## 原 UIA 路徑已觀察的延遲

- 冷啟動手動讀取：主程式 961ms，其中 UIA 519ms；超過原規劃的 350ms 目標。
- helper 暖啟動後的自動雙擊：主程式 144ms，其中 UIA 8ms，包含約 120ms 的 debounce。
- 以上均為單次觀察，不是 P95、平均或所有 App 的保證。需加入多樣本量測，並評估啟動時預熱 helper 的成本。

## 人工驗收步驟

只使用 fixture 內的可丟棄文字，避免把尚未驗證的剪下／貼上套用到重要文件。

1. 啟動主程式，開啟測試視窗；保持自動偵測關閉。
2. 選取 `SnapBar`，按 Ctrl+Alt+V，點「複製」。在另外一個空白測試欄位按 Ctrl+V，確認只有 `SnapBar`。
3. 回到 fixture 選取 `SnapBar`，按 Ctrl+Alt+V，點「剪下」。確認只刪除該字，周圍文字完整；檢查剪貼簿後以 Ctrl+Z 復原測試文字。
4. 先複製固定測試字串，再選取 fixture 的一個字，叫出動作列並點「貼上」。確認只取代選取範圍。
5. 選取後切換視窗、移動選取或關閉來源視窗，確認舊動作列消失且不發送到其他 App。
6. 選取唯讀文字與密碼欄位，確認前者不提供寫回、後者不讀取。
7. 分別將文字、圖片、檔案清單放在剪貼簿，只選字叫出動作列而不點動作；確認剪貼簿不改變。
8. 啟用自動偵測，測試拖曳、雙擊、三擊、一般單擊、捲動與按鍵關閉；停用後確認只剩快捷鍵觸發。
9. 在 Chrome／Edge 本機 HTML fixture、記事本文字 fixture 中重複以上步驟，依讀取、定位、Copy、Cut、Paste 分欄記錄，不把讀取成功視為整個 App 支援。

## 後續驗證項目

- Chrome、Edge、記事本已有使用者實測正常回報；後續補齊 App 版本、控制項及 Copy／Cut／Paste 的逐項結果。
- 補上原目標變動與 UIA provider 卡住的整合測試證據。
- 量測冷啟動及暖啟動的多樣本延遲，決定是否需要預熱。
- 補實際多螢幕／混合 DPI 驗證；目前不發布「所有 App 都支援」的說明。

這份紀錄保留實際限制，沒有把 UI 工具的中止推定為 App 本身相容或不相容。

## 2026-10-31 UI 精修驗證

使用者已同意「安靜的 Windows 工具」方向。共用 WPF 樣式統一中性灰白、藍色主操作、中文字體、圓角與控制項狀態；設定改為分區卡片及自動偵測開關，紀錄收進診斷；動作管理改為緊湊預覽；編輯器保留雙欄並固定儲存頁尾。AI panel 不在此次實作範圍。

| 驗證 | 結果 | 證據 |
| --- | --- | --- |
| Release 建置／自含式發佈 | 通過 | `scripts/build.ps1 -Publish`，0 warnings、0 errors；輸出 `artifacts/p0` |
| Core runner | 275 通過 | 沿用選取、寫入、設定與動作政策檢查 |
| `--action-layout` | 13 通過 | 六個釘選上限、排序、預覽與更多選單 |
| `--action-diagnostics` | 25 通過 | 完整診斷、唯讀詳情、編輯器失敗及重試 |
| `--tray-lifecycle` | 15 通過 | 自動偵測保存、關閉隱藏、重開、退出與快捷鍵釋放 |
| `--menu-keyboard` | 21 通過 | 原生輸入游標、Unicode 貼上、鍵盤捲動、焦點返回與不搶其他 App 焦點；結束還原剪貼簿 |
| `--custom-actions` | 54 通過 | 使用可丟棄 fixture 驗證執行、結果、失效取消及原選取替換；結束還原剪貼簿 |
| `--ui-appearance` | 8 通過 | 最小視窗捲動、固定儲存頁尾、類型對應按鈕、執行中停止及取消後復原 |
| Probe protocol smoke | 6 通過 | ok、invalid-request、target-changed、expired、EOF |
| 原生下拉選單 | 通過 | computer-use 實際開啟類型選單並切換至 PowerShell，確認表單及測試按鈕更新 |
| 實體混合 DPI／第三方 App 全套重驗 | 未執行 | 本輪不以 WPF 截圖或 fixture 推論實體多螢幕及所有 App 相容性 |

測試計數共 411 項，另有 6 項 Probe smoke。`--ui-preview` 可開啟使用暫存設定的可丟棄預覽，關閉編輯器後結束。

截圖位於忽略的 `artifacts/ui-polish/`：`settings.png`、`actions.png`、`actions-light.png`、`editor.png`、`editor-url.png`、`toolbar-dark.png`、`toolbar-light.png`、`more-dark.png`、`more-light.png`，以及三個小視窗版本。截圖由實際 WPF 視覺樹輸出，非設計示意圖。

## 2026-10-31 第二輪：密度與測試結果

依使用者對實際畫面的確認，縮短搜尋／診斷的收合列、動作列預覽及清單間距，清單列最小高度 56 DIP。移除可操作按鈕的淡化，保留真正停用狀態。主設定視窗高度由 850 改為 760 DIP；正常紀錄移進診斷，設定錯誤與初始化問題仍提供可見回饋。

編輯器使用較小的待測試區、提高測試按鈕對比。成功後保留精確原始輸出，另顯示依 Unicode 文字元素計算的輸入／輸出字元數及內容是否相同。可展開並排空白比較，空格、Tab、CR、LF 僅在比較區轉成可見符號，沒有改寫實際範例或輸出。執行中修改任何相關欄位後，舊結果不會成為新內容的測試結果。新腳本預設終端機圖示，已保存及明確選擇的圖示保留。

| 驗證 | 結果 |
| --- | --- |
| Core | 275 通過 |
| UI appearance | 20 通過，含原始 Unicode／空白保留、相同內容、空輸出、編輯失效、圖示預設與使用者選擇保留 |
| Action layout | 13 通過 |
| Action diagnostics | 25 通過 |
| Tray lifecycle | 15 通過 |
| Release／自含式發佈 | 通過，最終建置 0 warnings、0 errors |
| Probe protocol | 6 通過 |
| 原生新版啟動 | computer-use 確認已保存的自動偵測恢復，頂部顯示自動偵測中，設定頁正常顯示 |

本輪共 348 個相關檢查，另有 6 個 Probe smoke；未重複未變更的 keyboard-menu／custom-actions runner。預覽程序曾造成一次 DLL 複製鎖定，正常關閉後重建成功。已先確認舊版沒有開啟的動作編輯器，再透過「結束 SnapBar」正常退出並更新。

`artifacts/ui-polish/` 的截圖已更新，新增 `editor-comparison.png`，並使用六個釘選及兩個自訂動作的可丟棄資料產生動作管理畫面。一般及最小視窗均已檢視；實體混合 DPI 與第三方 App 全套重驗仍屬未執行項目。重啟後 Sublime 相容模式依既有設計需使用者再次明確勾選。

## 2026-10-31 收斂：展開可見性與工具列實測

- 進階設定在 WPF layout 完成後，把第一個欄位連同標籤捲入視野；只做 BringIntoView，不呼叫 Focus。排程執行前確認仍展開且可見，避免收合或關閉後捲動。最小 880 × 640 視窗內已確認欄位完整可見，截圖 `artifacts/ui-polish/editor-advanced-small.png`。
- 空的隱藏群組不顯示；移入動作後重新顯示並標示正確數量。
- 透過獨立程序 WPF fixture 的真實 UIA 選取，確認工具列位於工作區內且沒有遮住選取行。
- 真實滑鼠移入複製按鈕，確認 hover 高亮、浮窗仍開啟、前景仍屬於來源程序。截圖 `toolbar-native.png`／`toolbar-native-hover.png` 來自此實際工作階段。
- 透過原生滑鼠按下／放開點擊 Copy，確認剪貼簿等於 fixture 原選取內容、浮窗關閉且來源前景保留。測試在第一次 Copy 前備份剪貼簿，於完成後還原。
- 真實來源捲動會關閉浮窗並使工作階段失效。既有 keyboard／custom-action runner 另確認 Esc、Alt+F4、搜尋焦點返回及切換其他視窗後不搶回焦點。

本輪 Core 275、UI appearance 23、action layout 13、action diagnostics 25、custom actions 61、menu keyboard 21，共 418 項通過；自含式發佈另通過 6 項 Probe smoke。最終 Release 建置零警告、零錯誤。原生 hover／Copy 驗證以可丟棄 WPF fixture 為範圍，不能推論所有第三方 App 或實體混合 DPI 均已驗證。

## 2026-10-31 情境設定與動作查找

- 結果說明依六種輸出模式更新；短暫提示不再顯示替換原文的說明。測試不套用結果的契約保留。
- 管理動作新增動作列／更多分頁，隱藏分頁僅在有項目時出現，預覽不隨分頁切換。切換不保存設定；位置調整、六項上限與排序仍通過既有驗證。`actions-more.png` 顯示可直接到達自訂動作的檢視。
- 搜尋提供 Google、Bing、自訂；只有自訂顯示範本欄位，切換後仍需明確儲存。測試確認未保存的自訂草稿保留，Bing／自訂網址能保存、讀回與重設。原生已開啟選單確認三個選項可用，未修改使用者的實際搜尋設定。
- 腳本提供預設勾選的使用選取文字選項。關閉後隱藏範例與比較、停用插入變數，編輯器及正式控制器都傳空字串；執行器亦確保 POPCLIP_TEXT 為空。獨立 fixture 驗證關閉輸入仍不能繞過唯讀來源的替換拒絕。
- 設定 schema 升為 5，動作檔 envelope 升為 2；讀取舊設定和舊動作時缺少旗標預設 true，保留既有行為。舊設定僅在記憶體遷移，正常明確保存時才寫入新版。版本 1 動作檔若含 false 旗標會拒絕，以避免降級語意。網址動作不能停用輸入。

| 驗證 | 通過數 |
| --- | --- |
| Core（含遷移、預設值、版本與設定往返） | 282 |
| UI appearance（含分頁、搜尋、六種說明、輸入關閉與儲存） | 40 |
| Action layout | 13 |
| Action diagnostics | 25 |
| 原生 PowerShell／Node runner | 20 |
| Custom action 整合（含原生滑鼠與 no-input 分派） | 65 |
| Tray lifecycle | 15 |

本輪共 460 項，另有 6 項 Probe smoke；最終 Release 與自含式發佈零警告、零錯誤。已重新啟動 `artifacts/p0/SnapBar.App.exe`，原有自動偵測載入正常，並用 computer-use 點擊更多分頁確認自訂動作可直接到達；沒有自動改寫既有動作的輸入選項。實體混合 DPI／第三方 App 全套重驗仍未執行。

## 2026-10-31 編輯頁與動作清單收尾

- 編輯區預設由 184 改為 120 DIP，提供可見的調整把手；滑鼠拖曳與上下鍵限制在 96–480 DIP，Home 還原預設。自動化確認調整不修改腳本與選取範圍，原生滑鼠亦確認高度確實改變。
- 收斂表單間距，保留字級與按鈕大小。1080 × 850、1024 × 800 視窗的基本設定與進階入口完整可見；880 × 640 仍可捲動，儲存列固定，展開進階後第一個欄位可見。已檢視 `artifacts/ui-polish/editor.png`、`editor-compact.png`、`editor-small.png` 與 `editor-advanced-small.png`。
- 清單移除重複群組標題與內建動作副標，自訂動作保留類型。每個釘選動作提供六點把手，名稱仍可拖曳，上下移按鈕保留。排序把手及名稱使用手形游標；上下雙箭頭僅用於編輯框的高度調整。滑鼠捕捉維持至系統拖曳門檻，避免快速跨列時遺失起點；放在原位置不保存。
- 使用 computer-use 在可丟棄的 UI preview 實際把複製從第一列拖到第三列，清單及預覽同步成為剪下、貼上、複製。此操作只改暫存資料，未改使用者的動作順序。既有 layout runner 另確認箭頭排序、設定保存與重新開啟後順序、六項上限及情境篩選。

Core 282、UI appearance 58、action layout 13、action diagnostics 25，共 378 項通過；發佈另通過 6 項 Probe smoke。Release 建置零警告、零錯誤。原生拖曳及調整高度已實測；實體混合 DPI 與第三方 App 全套重驗未在本輪執行。

## 2026-10-31 自動選字相容讀取與偏好保存

本節取代先前「Sublime 每次啟動需重新勾選」的產品規則。使用者已同意實作預設自動相容與偏好保存。

- 新增預設啟用的「選字相容模式」，關閉亦保存；Sublime 支援改為持久偏好。舊版有效的受保護快捷鍵綁定用來恢復過去已啟用的選擇，明確 false 不會因綁定仍存在而重開。schema 6 支援舊版 1–5 的記憶體遷移，錯誤／未來版本保留原檔並停用相容讀取。
- UIA 仍優先，延遲 provider 重試與 64 層祖先界線保留。只有 unsupported 且 Probe 可驗證非密碼的文字焦點、祖先歸屬與啟用狀態，才建立候選 token；明確空選取、逾時及其他失敗不回退。自動觸發還要求滑鼠位置位於焦點控制項內。候選 30 秒有效；Ctrl+C 前及讀取後確認原焦點 runtime ID、前景及程序身分。終端機／主控台排除一般 Ctrl+C 回退。
- 通用讀取重用原生剪貼簿備份、格式保存、串行與擁有者／序號穩定檢查。讀取後還原原內容，再提供複製、搜尋／開啟或不寫入原文的腳本。通用快照的可編輯狀態未知，Core 另明確拒絕通用來源的寫入，即使將來錯誤帶有 editable 旗標亦不能授權。Sublime 仍走原有條件快捷鍵適配器。
- 拒絕 MSDEVLineSelect、Visual Studio 整行標記、直接 VS Code metadata 的空選取旗標；亦解析 Chromium Web Custom MIME Data Format 的對齊 UTF-16 Pickle 封裝。截斷、過大、重複或不明編輯器資料拒絕。已知 VS Code 衍生程式需要明確中繼資料。
- 獨立 WPF 子程序刻意不公開 TextPattern，經真正 Ctrl+C 驗證 Unicode、原剪貼簿還原、Copy／Search、腳本輸入、禁止 Apply／Replace／Cut、同視窗焦點變更、不同選取內容、空選取、三類整行標記、Chromium 封裝、密碼與非文字焦點。此為通用讀取協定驗證，不能等同全部 Electron App 實測。
- 以 computer-use 實際關閉並再啟用模式，確認 schema 6 保存對應布林值；正常結束後重新啟動，模式與 Sublime 支援均自動恢復。Sublime keymap 的 SHA-256 在前後一致，確認啟動及恢復未改寫快捷鍵。現行發佈版已啟動，原有自動偵測維持開啟。

| 驗證 | 通過數 |
| --- | --- |
| Core（遷移、偏好、寫入政策與中繼資料） | 292 |
| UI appearance（含錯誤設定停用與新介面） | 60 |
| Tray lifecycle（偏好保存／重啟／快捷鍵釋放） | 20 |
| Action layout | 13 |
| Clipboard roundtrip | 13 |
| Clipboard races | 17 |
| Generic clipboard compatibility | 20 |
| Native UIA readiness／deep tree | 4 |
| Custom action 整合與原生滑鼠 | 65 |

共 504 項通過，另有 6 項 Probe smoke；最終 Release 建置與發佈零警告、零錯誤。第一次 lifecycle 回歸因既有 SnapBar 占用快捷鍵失敗，正常結束舊版後通過。測試 fixture 需前景，透過 computer-use 啟用；原生 readiness 的 45 秒等待僅供取得前景，未放寬實際選字讀取預算。截圖更新於 `artifacts/ui-polish/settings.png`。

範圍限制：未逐一測試真實 Electron App、實體混合 DPI 或全套 Sublime 寫入。未知 App 可能自行改寫複製行為，沒有完整可移植的選取範圍證明；內容相同的不同範圍不能以重複複製區分。剪貼簿歷程可能觀察到暫存複製，已在設定頁說明；失效後晚到的複製仍依既有競態規則保留不確定的新內容，不宣稱還原具有原子性。

## 2026-10-31 Review 修正：UIA 開關與長時間腳本

- 相容與 Sublime 開關改由 Checked／Unchecked 同步，實際呼叫 IToggleProvider.Toggle() 可更新控制器及保存偏好。初始化先設定值再訂閱，程式化同步／安裝失敗回復有重入保護。Sublime 安裝與就緒檢查可注入；測試不修改使用者 keymap，並驗證初始載入與有效綁定重新啟用時不執行安裝。
- 一般候選仍預設 30 秒，僅通用來源的腳本在初始來源及文字比對通過後，申請逾時秒數加 10 秒的期限（最多 310 秒）。延長請求先驗證尚未過期的 token、焦點、密碼與來源；腳本後仍重新複製比對。finally 釋放期限，清理僅縮短且不復活過期或替換的候選。通用來源仍無寫入權限。
- 獨立不公開 TextPattern 的 WPF 來源，經完整 SelectionController／Probe 流程，以注入 runner 實際等待 35 秒（動作逾時設為 60 秒），確認原本 30 秒後仍顯示精確結果並還原剪貼簿。另確認腳本執行中程式化切換同視窗焦點，延長資格仍無法繞過最終來源驗證。
- 擴充 Probe smoke：過期 token 無法延長、超出 1–310 秒範圍拒絕、未知候選無法釋放；原協定與 EOF 關閉案例保留。

本輪 Core 292、tray lifecycle 28、generic compatibility 22、UI appearance 60、action diagnostics 25，共 427 項通過；另有 10 項 Probe smoke。最終 Release 建置與自含式發佈零警告、零錯誤。舊版已正常結束，修正版重新啟動。此次未重跑前節的全部跨 App、原生滑鼠或實體 DPI 驗證，不以測試合計取代這些尚存的覆蓋界線。

## 2026-10-31 開發檢查與發佈護欄

- 新增共同 check、CI workflow 與本 checkout 的 pre-commit hook。完整檢查已通過 UTF-8 無 BOM、PowerShell 語法、差異空白、12 項工具契約與 298 項 Core 測試；最後建置零警告、零錯誤。另通過 17 項 PathWorker 與 10 項 Probe 協定 smoke。
- Core 使用注入的 TimeProvider 測試 30 秒精確邊界、延長上限、不縮短延長期限、清理縮短、不復活及候選替換。一般相容性 suite 略過真正 35 秒等待；慢速 suite 保留完整流程。
- 實測系統匣無視窗的舊 App／Probe 會在發佈建置前被攔截，套件 DLL 雜湊不變；缺少桌面報告亦被攔截。工具契約涵蓋報告過期、失敗、缺必要 suite、非法成功值、路徑越界、切換失敗回復舊目錄，以及成功切換保留備份。另一個桌面 runner 持有互斥鎖時，新執行在建置及剪貼簿操作前失敗。
- 使用獨立 Git index 驗證 staged BOM／語法錯誤即使工作目錄已修好仍被拒絕，正確 staged 內容可通過；沒有改變使用者實際 index。安裝後另以 `git hook run pre-commit` 確認 hook 可執行。
- 本輪曾分別通過 lifecycle 28、appearance 60，以及含真實 35 秒等待的 compatibility 22。後續整合重跑多次觀察到外部 click 或焦點變動，按既有安全規則取消。測試另加 fixture 前景檢查，拒絕對其他 App 發起新 capture；診斷只記錄輸入種類與布林狀態。最終原始碼尚無完整且一致的 Release 桌面報告，因此本輪未更新 `artifacts/p0`，未以較早版本的成功報告繞過新門檻。

最後快速檢查日誌：`artifacts/checks/final-check.log`；獨立 PathWorker：`artifacts/checks/independent/20261031T134035013Z-c4a7f9a125db4a49adfe906e23d04137/PathWorker.log`；Probe：`artifacts/checks/independent/20261031T134231078Z-cb1cffd5274f4b40941ec1aa22e68bf1/ProbeSmoke.log`。測試入口與重跑方式見 `docs/development.md`。GitHub Actions 尚未在遠端執行；真實跨 App／實體 DPI 沒有新增覆蓋。

使用者隨後同意暫停鍵盤滑鼠；最終同一份原始碼的 Release 桌面回歸已全部通過：lifecycle 28、appearance 60、compatibility slow 22（含真實 35 秒等待），另有前置檢查 1 項。原始碼指紋在執行前後一致，完整報告為 `artifacts/checks/desktop/20261031T134518370Z-4ab6e2f624d94879afedaf1966241b4c/report.json`。此結果取代上段尚未取得最終報告的待驗證狀態。

接續使用該份報告完成自含式 staging 發佈，Core 298 與 Probe smoke 10 再次通過，切換前重新確認原始碼指紋與程序狀態。成功更新 `artifacts/p0`；前一套件保留於 `artifacts/publish/f78cd4a213c848669498e47f53625ab9/previous`，確認新舊 Core DLL 雜湊不同且舊套件完整存在。發佈報告為 `artifacts/checks/build/20261031T134654585Z-5b0117aece944f3aabc508f69d61b1e2/report.json`。新版正常啟動，自動偵測、選字相容模式與 Sublime 支援維持既有開啟偏好，設定視窗已關閉並回到系統匣待命。本節最終狀態為已驗證並發佈；遠端 CI、真實跨 App／實體 DPI 的覆蓋限制仍維持上述說明。

## 2026-11-01 刪除後直接復原自訂動作

- 「我的動作」刪除自訂動作後，底部直接顯示動作名稱及「復原」按鈕；上方選單移除「復原刪除」。提示保留到復原、下一次刪除或關閉視窗。
- 復原只合併該動作及原顯示位置，不回退整份設定。動作列後來已滿六個時改放更多選單並說明原因；自訂動作滿額或識別碼衝突時拒絕復原。刪除及復原都保留儲存失敗警告。
- `scripts/check.ps1` 通過 12 項工具契約及 303 項 Core 測試；Release 建置零警告、零錯誤。Core 新增五項回歸涵蓋保留後續修改、位置、滿額、身分及連續刪除。
- 同一原始碼的桌面 Layout 22、Lifecycle 28、Appearance 60、CompatibilitySlow 22 全數通過，另有 Preflight 1；慢速案例包含真正 35 秒腳本。正常結束既有 SnapBar 後執行，測試使用隔離設定檔。報告：`artifacts/checks/desktop/20261031T222658814Z-e803354f53924fc4b0cdeabd0bb038e9/report.json`。
- Layout 原生 WPF 事件驗證刪除後顯示提示、復原與保存、保留主題及標籤修改、動作列滿額回退、只復原最近一次、關閉視窗清除提示及儲存失敗。截圖 `artifacts/ui-polish/actions-deleted.png` 已目視確認；既有 Appearance 另覆蓋最小視窗。此次沒有新增實體混合 DPI 或真實跨 App 驗證。

使用上述同一份桌面報告完成本機自含式 staging 發佈；Core 303 及 Probe smoke 10 通過，`artifacts/p0` 已更新，舊套件保留於 `artifacts/publish/c0b6979cea494614818bbec0f61ba395/previous`。發佈報告為 `artifacts/checks/build/20261031T222847693Z-6d5a903ef2b84523a6e1c306000057c5/report.json`。

## 2026-11-01 匯入按鈕直接顯示

移除「我的動作」頂部僅剩匯入的「⋯」選單，直接顯示「匯入…」次要按鈕，位於藍色「＋ 新增動作」左側。沿用既有檔案選擇及匯入預覽流程。更新既有 Layout 斷言，確認直接入口可見且沒有上層選單。`scripts/check.ps1` 的 12 項工具契約、303 項 Core 測試及零警告／零錯誤建置均通過；Layout 22、Lifecycle 28、Appearance 60 通過。已目視確認一般及窄視窗截圖（`artifacts/ui-polish/actions.png`、`actions-small.png`）；此次沒有新增實體混合 DPI 或真實跨 App 驗證。

同一份原始碼的 CompatibilitySlow 22（包含真實 35 秒腳本）與 Preflight 1 亦通過，完整桌面報告為 `artifacts/checks/desktop/20261031T223343209Z-ad5565a679544884bfa670e30aaeba80/report.json`。使用該報告更新 `artifacts/p0`，發佈時 Core 303、Probe smoke 10 通過；舊套件保留於 `artifacts/publish/21610ed8dd8a4c6eac664afab838c7d0/previous`。發佈報告為 `artifacts/checks/build/20261031T223516035Z-9fa76b6613ee457fbb3593aba0261f03/report.json`。

新版正常啟動，原有自動偵測及相容性偏好恢復。以 computer-use 點擊「匯入…」，確認直接開啟含 SnapBar 動作檔案篩選器的原生檔案選擇對話框；取消後回到「我的動作」，未選取或匯入任何檔案。

## 2026-11-01 AI 改寫面板

- 新增「AI 改寫」內建動作，預設位於更多選單。面板開啟先顯示原文，原文與結果共用閱讀區；同一輸入框支援全指令搜尋與直接下指令，分類只限制空白時的瀏覽。支援釘選、最近使用、指令管理、接續版本與從原文重做。
- 執行中編輯的新要求及手動切換的閱讀分頁不被完成事件覆蓋。停止、來源失效及關閉會取消請求；不合作的晚到結果亦不能回填。長指令以單行省略顯示，完整內容在面板所屬的可捲動視窗閱讀，避免擠掉結果區。
- 真實 HTTP client 支援 OpenAI Responses 與自訂 Chat Completions 網址，具逾時、取消、回應大小限制及固定錯誤訊息。AI 設定獨立保存；API Key 依服務、協定及網址以 CurrentUser DPAPI 保護。原文、自由指令、結果與最多 20 版歷史只留於記憶體，不寫入設定或記錄。
- 結果僅以本機安全 Markdown 排版，複製與替換使用原始結果文字。替換前返回原來源並重驗前景、程序、焦點、選取身分、範圍、文字與寫入權限；沿用既有剪貼簿序號與貼上防護。唯讀或來源失效保留結果及複製功能。

`scripts/check.ps1` 通過 12 項工具契約、389 項 Core 測試，Release 建置零警告、零錯誤。同一份原始碼的完整桌面回歸通過 Lifecycle 28、Appearance 60、CompatibilitySlow 22（含實際 35 秒腳本）、AiRuntime 35、AiPanel 24、Layout 22、Keyboard 21、Actions 66 及 Preflight 1。報告：`artifacts/checks/desktop/20261031T235510121Z-105607034a174e93bcbedc4635200722/report.json`。既有原生滾輪案例曾間歇未收到輸入；最終完整重跑在移除診斷訂閱後通過，未改用直接呼叫取消來替代真實滾輪。

AI runtime 使用注入 HTTP handler 驗證請求、錯誤、取消及邊界；原生 panel/controller 使用受控 client 驗證成功、失敗、連續改寫、過期完成、唯讀、來源變更及實際原選取替換，測試後還原剪貼簿。已目視核對 `artifacts/ai-panel/original.png`、`editable-result.png`、`small.png`、`service-settings.png` 及 `long-instruction.png`；獨立規格與品質審查通過。

本輪未填入真實服務金鑰、未呼叫付費模型；服務與模型相容性需使用實際設定確認。IME 測試涵蓋組字中 Enter 不提交的模擬事件，尚未等同實體繁中輸入法驗收；實體混合 DPI 與第三方 App 全套驗證仍未新增。

使用同一份桌面報告完成自含式 staging 發佈，Core 389 與 Probe smoke 10 再次通過；`artifacts/p0` 已更新，舊套件保留於 `artifacts/publish/4f3220d17447405d8378f9f610b34dcd/previous`。發佈報告：`artifacts/checks/build/20261031T235652632Z-6ea95c9c0bb34334a15a5d51bf82633c/report.json`。以 computer-use 啟動新版，確認原有自動偵測、選字相容模式及 Sublime 支援恢復；點擊「設定 AI 服務」正常開啟服務、網址、模型及金鑰表單，未儲存測試值。AI 設定視窗保留開啟供使用者填入。

## 2026-11-01 AI panel 視覺整合

- 依使用者確認的方向，統一 24 DIP 外側留白、標題與淺灰指令區／白色閱讀卡片。原文及結果分頁沿用既有動作管理的選取樣式；正文增為 15 DIP、Markdown 行高 24 DIP、閱讀內距 20 DIP。透明閱讀背景保留卡片圓角。
- 指令名稱維持直接顯示；釘選與選項改用共用線條圖示，滑鼠移入或鍵盤聚焦該列時顯示管理按鈕，已釘選的狀態另有小圖示。按鈕保留鍵盤焦點與原位置，開啟選單後仍顯示選項入口。服務入口縮成供應商名稱與設定圖示，完整模型名稱保留在提示及設定內。
- 移除重複的結果標題，版本、基準與指令整合成一條有界資訊列；完整指令仍可開啟所屬的捲動視窗。來源狀態與操作並列；唯讀／失效來源的結果複製採藍底白字，可替換時保留「替換原文」為主按鈕。AI 請求、session、控制器與選取安全流程未修改。
- 目視核對一般、唯讀、可替換、最小尺寸及長指令畫面（`artifacts/ai-panel/`）。截圖改為直接繪製視窗 client 根視覺，避免外側留白被 VisualBrush 再次縮放。新增鍵盤聚焦揭露管理按鈕及唯讀複製對比檢查。

快速檢查通過工具契約 12、Core 389，建置零警告／零錯誤；最終相同原始碼的 Release + Layout 通過 Lifecycle 28、Appearance 60、CompatibilitySlow 22（實際 35 秒腳本）、AiRuntime 35、AiPanel 26、Layout 22 與 Preflight 1。桌面報告：`artifacts/checks/desktop/20261101T004222963Z-3a975a9064d245efaa2e1831d7d984be/report.json`。專用 fixture 的前景啟用由 computer-use 協助；最終指紋相符。較早一次前置檢查因舊 App 尚未退出而拒絕，正常結束後重跑；開發中的聚焦測試曾因截圖修正而變更指紋，沒有使用該份報告發佈。

本輪未呼叫真實模型、未修改使用者服務／模型／金鑰設定；實體 IME、混合 DPI 與第三方 App 完整回歸的覆蓋限制沿用前節。

使用上述相同原始碼報告完成 staging 發佈，Core 389、Probe smoke 10 再次通過，`artifacts/p0` 已更新。舊套件保留於 `artifacts/publish/7a47359908864a80bfa691b417ac3b42/previous`；發佈報告：`artifacts/checks/build/20261101T004531328Z-01681e5d77ee47d3a7dd9b2138abcf6b/report.json`。以 computer-use 正常啟動新套件，確認自動偵測、選字相容及 Sublime 偏好恢復，再關閉設定視窗回到系統匣待命。

## 2026-11-01 AI panel layout 精修

- 輸入框由固定 84 DIP 改為兩行起始、最小 60 DIP，多行及自動換行可增高至 120 DIP 後捲動。收斂分類及列間距，保留 40 DIP 指令按鈕；標準 800 × 650 視窗完整顯示五個預設指令，不需要捲動。
- 基準列保留 28 DIP，進度列保留 2 DIP；顯示「從原文重做」、停止與進度時不再推動輸入框。原文／結果分頁、搜尋與直接輸入的流程維持。
- 結果摘要顯示已執行的指令名稱或「自訂指令」，不再露出截斷的英文 prompt。名稱在送出時取快照，只在記憶體與版本一起保留，分支或淘汰舊版本時清理；最多對應 20 個版本。基準與完整指令保留於所屬詳情視窗，只有一版時隱藏歷史箭頭。
- 唯讀及來源失效狀態的文案，依目前原文／結果分頁對應複製內容。未放寬前景、焦點或選取失效規則；既有面板持有焦點與外部焦點取消的原生案例仍通過。

快速檢查通過工具契約 12、Core 389，Release 建置零警告／零錯誤。相同最終原始碼的 Release + Layout 報告通過 Lifecycle 28、Appearance 60、CompatibilitySlow 22（含真實 35 秒腳本）、AiRuntime 35、AiPanel 35、Layout 22 與 Preflight 1：`artifacts/checks/desktop/20261101T010246578Z-1bd685290c6a406891bcf68d03d61288/report.json`。AI 幾何檢查確認五個按鈕完全位於 viewport、沒有可捲動高度，以及送出前／執行中／完成後輸入框 Y 座標一致。另確認多行增高有界、指令名稱、歷史箭頭及原文／結果文案。

已目視核對 `artifacts/ai-panel/original.png`、`saved-command-result.png`、`multiline-input.png`、`long-instruction.png` 與可替換結果。測試使用隔離設定及受控 client，未呼叫真實模型或改動使用者 AI 設定；實體 IME、混合 DPI 與第三方 App 全套驗證限制仍沿用前節。

同一份成功桌面報告已用於自含式 staging 發佈；Core 389、Probe smoke 10 再次通過，`artifacts/p0` 已更新。發佈報告：`artifacts/checks/build/20261101T010418548Z-31b119044c86459281a74c7dc17f4c36/report.json`；舊套件保留於 `artifacts/publish/2693486129b84493ac23b16abcde38e3/previous`。以 computer-use 確認新版正常啟動與既有偏好載入，關閉設定頁後回到系統匣待命。

## 2026-11-01 AI panel copy 操作辨識

依使用者同意的收尾方向，將「基於」明確標示為「下次改寫」，切換來源改為「改用第 n 版」及「改用原文」。基準文字保持單行並保留完整提示，避免兩個來源切換按鈕同時顯示時換行。右上改成「指令詳情」文字入口，唯讀結果提示改為「此處無法直接替換，請複製結果。」；原文分頁保留對應文案。未修改 session、來源失效或安全政策。

快速檢查通過工具契約 12、Core 389，建置零警告／零錯誤；相同最終原始碼的 Release + Layout 通過 Lifecycle 28、Appearance 60、CompatibilitySlow 22、AiRuntime 35、AiPanel 35、Layout 22 及 Preflight 1。報告：`artifacts/checks/desktop/20261101T011146025Z-bd7406a6d29c4ad498c725224e3bf671/report.json`。已目視核對一般結果與最小尺寸長指令截圖，並沿用既有幾何、完整指令、原文／結果文案與實際原選取替換案例。沒有呼叫真實模型或改動使用者 AI 設定；實體 IME、混合 DPI 及第三方 App 覆蓋限制維持。

同一份成功報告已完成自含式發佈，Core 389、Probe smoke 10 通過；新版 `artifacts/p0` 已正常啟動並回到系統匣。發佈報告：`artifacts/checks/build/20261101T011323176Z-42196545ee6540a68da67182f477c68d/report.json`；舊套件：`artifacts/publish/46674e352623415daa3093934b54e96b/previous`。原有偏好及 AI 設定保留。

## 2026-11-01 AI panel reading 長文對齊

明確設定 AI FlowDocument 的靠左對齊，避免閱讀元件初始化將未設定的對齊改為左右撐滿，造成英文單字間距不自然。保留既有字級、行高、段落處理與面板配置；複製／替換仍使用原始回應。未擴大修改其他自訂動作的結果視窗。

新增實際載入後的長英文、中文、多段 Markdown 對齊檢查，逐一確認捲動到底後最末行的幾何範圍位於 viewport 內；另驗證最小尺寸與 Markdown 原始內容複製。修正前確實在新對齊斷言失敗（30 項先前檢查通過）：`artifacts/checks/desktop/20261101T012336984Z-85b5045b12d34956abb2eb9ab0bf17bb/report.json`。修正後聚焦執行的長文檢查全部通過，後續來源 fixture 未取得前景而中止；未使用該報告發佈。

最終相同原始碼的 Release + Layout 完整通過：Lifecycle 28、Appearance 60、CompatibilitySlow 22、AiRuntime 35、AiPanel 43、Layout 22 與 Preflight 1；報告 `artifacts/checks/desktop/20261101T012704605Z-2f7f45be29074b0db6f748754e01732d/report.json`。快速檢查另通過工具契約 12、Core 389，建置零警告／零錯誤。專用 fixture 以 computer-use 帶到前景，沒有放寬來源安全檢查。

已目視核對 `artifacts/ai-panel/long-english.png`、`long-chinese.png`、`long-markdown.png`、各自的 `-bottom.png` 及 `long-markdown-small-bottom.png`；包含原本完整可捲動長段落與最末行。長文 fixture 含額外的隔離測試指令，不修改使用者設定；沒有呼叫真實模型。實體 IME、混合 DPI 與第三方 App 覆蓋限制維持。

已使用相同成功桌面報告完成自含式發佈，Core 389、Probe smoke 10 通過；`artifacts/p0` 已更新，正常啟動後回到系統匣，原有偏好與 AI 設定保留。發佈報告：`artifacts/checks/build/20261101T012929892Z-34f1dfe3b6eb46a68f70ba563fe682f9/report.json`；舊套件保留於 `artifacts/publish/1c1ee87613f84d7ebe602e11abad7fea/previous`。

## 2026-11-01 AI prompt editor 新增指令表單

- 名稱與指令內容優先顯示，補上選取文字會自動帶入的提示。分類、搜尋關鍵字及圖示改放預設收合的「更多設定（選填）」。新指令沿用自訂分類及預設圖示，編輯既有指令保留收合欄位及未知圖示識別碼。
- 指令框隨正常視窗可用空間伸縮，最小 140 DIP，長內容在框內捲動。表單最小高度依主欄位及選填區實測高度決定；小視窗或展開選填項目時才需要外層捲動，儲存列固定。開啟時聚焦名稱，空名稱／空指令不呼叫保存，保存失敗保留草稿。
- 圖示採共用線條圖形及中文名稱，使用資料範本建立選單與選取預覽，修正收合／小視窗下重用 UIElement 預覽可能空白的問題。正常、小視窗、展開選填的截圖 `artifacts/ai-panel/prompt-editor.png`、`prompt-editor-advanced.png`、`prompt-editor-small-advanced.png` 已目視核對。

新增 13 項原生編輯器檢查，涵蓋預設收合、正常尺寸無須捲動、隨視窗增高、必填驗證、完整指令保存、隱藏值與未知圖示保留、小視窗儲存列、實際圖示預覽、選填項目可達性、保存後重新載入仍保留服務與模型、失敗及取消。快速檢查通過工具契約 12、Core 389，建置零警告／零錯誤；同一原始碼 Release + Layout 通過 Lifecycle 28、Appearance 60、CompatibilitySlow 22、AiRuntime 35、AiPanel 56、Layout 22、Preflight 1。報告：`artifacts/checks/desktop/20261101T090419652Z-740faa08365e49839f48bf707ac05ec4/report.json`。

服務狀態另以唯讀方式檢查實際 ai.json：透過正式 AiSettingsStore 成功載入、所選服務具有模型 ID，本輪前後檔案雜湊一致。沒有重設或改寫使用者服務設定，亦未輸出網址、模型值、指令內容或金鑰。不能用目前狀態回推先前截圖顯示「設定 AI 服務」時的原因。所有新增保存測試都使用隔離目錄，沒有呼叫真實模型；既有實體 IME、混合 DPI 及第三方 App 覆蓋限制維持。

已使用上述成功桌面報告完成自含式發佈，Core 389、Probe smoke 10 通過；新版 `artifacts/p0` 正常啟動後回到系統匣。啟動後再次確認 ai.json 載入成功、模型存在及檔案雜湊不變。發佈報告：`artifacts/checks/build/20261101T090622366Z-6b0da336a4394582825c5b03856a206f/report.json`；舊套件保留於 `artifacts/publish/b5b33983b43e4f4ca70b48b1dcdc79ef/previous`。

## 2026-11-01 AI toolbox 雙區工具箱與鍵盤操作

依使用者選定的雙區工具箱方案，左右改為等高白底細框區域，保留 18 DIP 間距；右側閱讀區移除重複內框。左側標示「AI 指令」，改為雙欄中性按鈕格，常態即有底色與外框，滑入及鍵盤焦點提供回饋。沿用釘選／最近使用排序及分類／搜尋，移除打斷格線的群組標題。長名稱最多顯示兩行，完整名稱保留於提示與輔助資訊。釘選、編輯、刪除仍可使用；五個預設指令在正常尺寸完整顯示。

指令框結尾按 Down 進入第一個指令，Up／Down 依欄移動、Left／Right 依列移動，列邊界不環繞，末列缺格時 Down 可到最後一個指令。Up 從首列回輸入框，Enter 執行，Esc 從指令或管理按鈕回到輸入框且保留草稿。鍵盤焦點自動捲入可視區，釘選改變排序後以指令識別碼恢復焦點；處理中的指令顯示「處理中…」並暫停重複執行。原有 IME、Ctrl+Enter、原文／結果切換及來源安全規則維持。

新增 24 項工具箱檢查，涵蓋分區幾何、雙欄排列、方向鍵及缺格邊界、Esc 草稿保留、釘選焦點、單一／空搜尋、分類、Enter 單次執行、忙碌狀態、長名稱、32 個指令捲動到末項與最小視窗控制項。相同最終原始碼的 Release + Layout 全部通過：Lifecycle 28、Appearance 60、CompatibilitySlow 22（含真實 35 秒腳本）、AiRuntime 35、AiPanel 80、Layout 22、Preflight 1。報告：`artifacts/checks/desktop/20261101T093324360Z-d9e82a3240434b87b48144809bbe5e80/report.json`。快速檢查另通過工具契約 12、Core 389，建置零警告／零錯誤。

已目視核對 `artifacts/ai-panel/original.png`、`readonly-result.png`、`toolbox-long-name.png`、`toolbox-many-small.png` 及長文閱讀截圖。測試使用隔離設定與模擬回應，沒有呼叫真實模型；實體 IME、混合 DPI 與第三方 App 覆蓋限制仍沿用前節。發佈前使用者 ai.json 雜湊與前輪記錄一致，未改寫服務或指令設定。

已使用上述成功桌面報告完成自含式 staging 發佈，Core 389、Probe smoke 10 通過。新版 `artifacts/p0` 正常啟動，確認既有偏好後回到系統匣，ai.json 雜湊保持不變。發佈報告：`artifacts/checks/build/20261101T093502525Z-dcf12795ad3c4a3f90605e842dad04a4/report.json`；舊套件保留於 `artifacts/publish/a97826e1fb644b90852a6dfa52f90468/previous`。

## 2026-11-01 AI Fluent icons 圖庫與名稱輸入

新增離線 Fluent UI System Icons Regular 圖庫，固定使用微軟上游 commit `9eb184e96268d3293462f9d9d19225b4c7b07774` 的字型與名稱表，隨套件附帶 MIT LICENSE、NOTICE 與來源記錄。字型 SHA-256：`AF1B71AB7BB475AE30B8C87172551503F8DE6CF733548FE7DDBDA15FC08DEA34`。不是依賴系統安裝的 Segoe 字型，執行時不連網下載。完整 10,265 個尺寸變體都經字型 glyph 對照驗證；瀏覽時合併為 3,015 種圖形，另保留 13 個原有圖示。圖庫、字型、授權及來源檔合計 3,261,374 bytes。

新增／編輯指令的選填設定改為名稱輸入、即時預覽與「選擇圖示」。接受 `translate`、`translate_20_regular`、`ic_fluent_` 前綴及 SVG 檔名，保存時使用正式識別碼；可搜尋常用中文字詞、英文名稱，或依用途分類。輸入錯誤時不保存，修正後清除舊錯誤；取消圖庫不改動草稿。保留未知舊識別碼與已修改指令；只有仍完整符合出廠定義且使用舊星芒的五個指令，套用不同的顯示預設。明確選擇 `legacy:spark` 可以覆蓋預設，無須重設其他資料。

六欄選擇網格按列虛擬化，支援方向鍵、Enter、Esc 與 IME 確認保護。最終原始碼同機 fixture 量測：首次讀取 catalog 約 31.52 ms、保留的 managed 記憶體增量 3,375,496 bytes、25 次暖搜尋平均 0.76 ms、首次圖庫視窗完成 layout 約 221.43 ms；全部 505 列中只實現 5 列，含標頭共 31 個可見 preview。記憶體數值僅為 managed heap 增量，不是整個程序或原生字型快取；這些是單機樣本，非跨硬體保證。

新增 23 項圖庫／編輯器檢查，包含所有變體 glyph、補充平面碼點、字型實際來源、中文搜尋、名稱正規化、無效輸入、五個預設與自訂保留、可見列數、跨 viewport 鍵盤移動、IME、取消、最小尺寸及保存重載。最終相同原始碼通過 AiPanel 103、Lifecycle 28、Appearance 60、CompatibilitySlow 22（含真實 35 秒腳本）、AiRuntime 35、Layout 22、Preflight 1；報告 `artifacts/checks/desktop/20261101T100034035Z-1709ab6994c14ecf8d7230398e315160/report.json`，使用 `AiPanel, Release, Layout` 的完整必需套件順序。快速檢查另通過工具契約 12、Core 389，建置零警告／零錯誤。

前兩次完整回歸分別在既有 Markdown 複製及原選取替換檢查失敗（`20261101T095556846Z-38821df4969b454c8dd835357f6f8679`、`20261101T095759495Z-47507b3347c447a99ece30830c1531fd`），未用於發佈。增加不含文字內容的布林診斷後，聚焦執行 103 項及上述完整套件皆通過；未重現失敗，因此不能斷言先前原因，亦未放寬任何來源、前景、剪貼簿或替換斷言。

已目視核對 `artifacts/ai-panel/original.png`、`icon-picker-common.png`、`icon-picker-all.png`、`icon-picker-search.png`、`icon-picker-small.png`、`prompt-editor-fluent.png` 與小視窗截圖。實體 IME、混合 DPI 與第三方 App 覆蓋限制仍沿用前節。所有新測試使用隔離設定，沒有呼叫付費服務；真實 ai.json 發佈前的雜湊與前輪一致，未自動改寫使用者設定。

已用成功的完整桌面報告完成自含式發佈，Core 389、Probe smoke 10 通過；新版正常啟動後回到系統匣，ai.json 雜湊仍保持不變。發佈報告：`artifacts/checks/build/20261101T100303622Z-85ed9b180420424cbe957933161d0393/report.json`；舊套件保留於 `artifacts/publish/74a2023432d744aab6fdfa48318b80ea/previous`。更新後套件於附加本段前為 330,039,963 bytes，比基準 326,747,611 bytes 增加 3,292,352 bytes，約 1.01%；包含程式、圖庫、符號與驗證文件的整體差異，非壓縮下載大小。
## 2026-11-02 自訂動作圖示選擇驗證

自訂動作使用名稱旁的圖示按鈕開啟共用模態圖庫。已驗證選擇更新草稿、關閉／取消／Escape 不改原選擇、返回焦點、類型切換保留選擇，以及表單尺寸與內容位置不被圖庫推移。僅儲存動作才產生正式變更；內建動作及 AI 指令沿用原有行為。

最終程式與測試原始碼通過 `pwsh -NoProfile -File scripts/check.ps1`：工具契約 12、Core 420，Release 建置零警告／零錯誤。報告：`artifacts/checks/build/20261101T235143564Z-90194d98ae39410c9f946c1f87c5d45e/report.json`。隨後以 PowerShell 陣列直接執行 `& ./scripts/test-desktop.ps1 -Suite Appearance,Actions,Layout,Keyboard,AiPanel`，依序通過 Appearance 164、Actions 66、Layout 262、Keyboard 21、AiPanel 130、Preflight 1，全部零失敗；報告：`artifacts/checks/desktop/20261101T235148947Z-a6dfa7ac9fac4b9e831d7bfb543c08e1/report.json`。該報告記錄來源指紋 `78D7131655ACA2C15C7957E01400BEC811670C4BAF6EE7F58EF4A30B093EA567`；之後僅更新驗證文件與計畫狀態。

Core 新增直接序列化外部 JSON envelope 的匯入案例，不先經 Export 清理：未知合法及 legacy ID 保留；空值、空白、路徑、中文、控制字元及超過 128 字元退回 spark。桌面測試使用正式 `SettingsStore`／`ApplicationSettings.Actions`（專案沒有 `ActionPreferences` 類別）及可丟棄目錄，驗證所選 Fluent ID 保存／重新載入／Export／Import 一致，實際選圖後取消編輯不寫入設定，其他動作相等，AI 設定檔 bytes 完全一致。未修改使用者偏好；測試前後均無 SnapBar.App／SnapBar.Probe 程序殘留。

以既有 snapshot helper 保存並逐張目視檢查 `artifacts/ui-polish/editor-custom-icon.png`、`editor-custom-icon-small.png`、`editor-custom-icon-picker.png`，以及 `action-icons-{settings,popup}-{Dark,Light}-{Bar,More}.png` 共八張：名稱與圖示對齊，最小視窗仍能操作儲存／取消，圖庫搜尋與取消可見，清單 Accent 與深淺色動作列／更多選單前景色一致，未知合法 ID 顯示星芒且資料保留。Layout 另涵蓋僅圖示模式、停用動作及內建圖示。

本輪為同機 WPF fixture 與離線圖庫驗證；96 DPI snapshot 不等同實體多螢幕測試。未新增 125%／150%／200% 或混合 DPI、實體 IME、瀏覽器／Office／Sublime 等第三方 App 的人工覆蓋；既有來源安全限制維持。本輪未發佈套件。

## 2026-11-02 App 品牌圖示 C

依使用者選定的幾何 S 定稿，新增 App 藍底主圖示及透明底深、淺色系統匣資產。EXE 透過 `ApplicationIcon` 套用；系統匣自動偵測開啟時使用藍底，僅使用快捷鍵時依 Windows 系統主題使用單色 S，並監聽外觀偏好變更。保留現有選單、提示文字與偵測偏好。

三份 ICO 共 27 個圖框，已檢查各自包含 16、20、24、32、40、48、64、128、256 px 與透明通道。Repository checks 通過工具契約 12、Core 420 及 Release 建置。建置仍有既有 AiPanelWindow nullability 與桌面測試未 await 的警告；本次圖示程式碼沒有新增警告。

完整桌面 Release 通過 Preflight 1、Lifecycle 28、Appearance 164、CompatibilitySlow 22（含真實 35 秒腳本）、AiRuntime 35、AiPanel 130。成功報告：`artifacts/checks/desktop/20261102T122233645Z-b9dc5deea5e948c685b005c98012571e/report.json`。先前一次 preflight 因舊版尚未結束而拒絕，另一次慢速相容測試因 fixture 未取得前景失敗；均未用於發布，正常結束舊版並啟用 fixture 後完整重跑通過。

本輪未切換使用者 Windows 主題或高對比設定，亦未新增混合 DPI 人工覆蓋；上述情境仍需人工驗證。

已完成 staging 發布與 Probe smoke 10 項檢查，更新 `artifacts/p0`。發布報告：`artifacts/checks/build/20261102T122423869Z-24998e31c1e7452085014c4a9873fca0/report.json`；舊套件保留於 `artifacts/publish/496ee2f7b12348589e0584386ea50166/previous`。重新啟動新版後，目視確認設定視窗標題列顯示藍底 S，自動偵測沿用開啟狀態，介面顯示關閉後繼續待命。另從發布 EXE 擷取關聯圖示並確認為新圖示（`artifacts/branding/published-exe-icon.png`）。系統匣深淺主題的概念預覽不視為實際切換驗證。

## 2026-11-02 設定頁品牌圖示

依使用者確認的配置，左側品牌名稱前加入 24 DIP 藍底 S；關於頁以 48 DIP 圖示搭配產品名稱與版本。兩處使用共用的內嵌 PNG，保留功能選單圖示與原有設定行為。

已目視檢查 `artifacts/ui-polish/settings-about-brand.png` 與 `settings-about-brand-small.png`：標準 980×720 及最小 860×600 視窗的品牌文字、版本、診斷區與結束按鈕均完整可見。這些為 96 DPI fixture 截圖，不代表混合 DPI 人工驗證。

Repository checks 通過工具契約 12、Core 420 與 Release 建置；完整 Release 桌面套件通過 Preflight 1、Lifecycle 28、Appearance 164、CompatibilitySlow 22、AiRuntime 35、AiPanel 130。報告：`artifacts/checks/desktop/20261102T123024953Z-35471bb9173c4b539e5dbb93e05ae283/report.json`。

已透過 staging 更新 `artifacts/p0`，Probe smoke 10 通過。發布報告：`artifacts/checks/build/20261102T123154282Z-6cd89208c8064dabb34c0486adb7b5b6/report.json`。正常啟動新版並開啟關於頁，確認左側與關於頁的品牌圖示均正常顯示，既有自動偵測仍為開啟；保留關於頁供使用者直接檢視。

## 2026-11-03 AI 服務設定頁體驗

依核准規格改為白色卡片、欄位標題旁的官方文字連結、低干擾進階展開列，以及固定底部的草稿狀態與儲存／捨棄操作。卡片水平內距 24 DIP、垂直內距 16 DIP；依實際截圖收緊間距，980×720 標準設定視窗的基本欄位、測試連線及費用提示全部完整顯示，無須捲動。最小及工作區受限視窗可捲動至完整網址、移除金鑰、測試列，底部儲存列保持可達。

已存金鑰改呈現摘要與更換按鈕；更換才顯示並聚焦空白密碼框，不預填已存秘密。驗證待更換／待移除狀態、切換服務保留草稿、切換網址不顯示其他 scope 的已存金鑰、捨棄恢復摘要、無變更時停用操作，以及部分保存失敗後重試。測試請求仍由使用者明確發起；取消僅在執行中出現，成功與已儲存狀態分開，修改後取消及過期結果拒絕維持原行為。

新增鍵盤回歸檢查曾抓到外層 ContentControl 及底部操作列搶先取得焦點；已移除純容器的焦點停留，明確設定內容區與 footer 的導覽順序。最終檢查確認有未儲存草稿時第一個焦點為服務選單，從測試連線按 Tab 進入捨棄變更，再可達儲存設定。最終桌面報告為 `artifacts/checks/desktop/20261103T113652492Z-276c789d75a74d3f984aa03f89704e48/report.json`，來源指紋 `DDB4E996F79405A22915D48FE83E438331DF2D92197242445D564D4B123EFF91`：Preflight 1、AiPanel 251、Appearance 167、AiRuntime 117、Lifecycle 28，全部零失敗。先前鍵盤檢查失敗的報告不作為通過證據。

已目視檢查 `artifacts/ui-polish/settings-ai-services.png`、`settings-ai-services-advanced.png`、`settings-ai-services-constrained.png` 與 `artifacts/ai-panel/services-saved-key.png`、`services-small-advanced.png`：連結、標題、金鑰摘要與操作列對齊，進階內容及測試在窄小視窗可透過捲動到達。這些是同機 96 DPI 的 WPF fixture 截圖；未變更 Windows 縮放，150%／混合 DPI 的實體桌面人工驗證仍未完成。

本輪使用隔離設定與受控 AI 回應，不呼叫真實付費 AI 服務；測試前已從舊版設定頁正常結束 App，未強制終止程序。既有 AiPanelWindow nullability 與桌面測試未 await 的建置警告不在本次範圍。本輪僅提供本機建置，未更新發佈套件。

最終 `scripts/check.ps1` 通過 actionlint、工具契約 20、Core 437 與 Release 建置。建置報告：`artifacts/checks/build/20261103T113830873Z-852c8e1e626d4ff5b727fcd99241b2e7/report.json`；修改後的中文 Markdown 已以嚴格 UTF-8 無 BOM 重新讀取確認，差異空白檢查通過。

## 2026-11-07 多本離線詞典管理

管理頁改為每本詞典獨立一列，持續顯示名稱、實際可查詢的去重詞條數與啟用狀態，提供啟用／停用及移除。新增詞典不覆蓋其他來源；同名匯入先詢問更新，更新保留原有識別、順序及啟用偏好。既有單本快照自動遷入詞典清單並保留原檔備份；移除後不會因備份而自動恢復。清單以原子替換方式保存，匯入或保存失敗保留原有資料。

查詞先搜尋所有已啟用來源的精確詞條，無精確結果才嘗試英文詞形。結果依來源分組，複製包含來源名稱與各本釋義；停用來源不參與查詢，全部停用時提供管理入口，缺少或損毀的來源不妨礙其他詞典。原有前景／焦點重驗證、過期結果取消與釘住行為保持。

最終 `scripts/check.ps1` 通過 actionlint、工具契約 21、push 契約 10、自動發布契約 11、Core 485 及 Release 建置。建置報告：`artifacts/checks/build/20261107T120124606Z-c6866936a481474b997be8f8df1527d7/report.json`。新增案例涵蓋多來源、詞條去重、停用後重載、同名更新、失敗替換、缺少／損毀來源、清單寫入失敗、路徑驗證與舊資料遷移。

桌面 `Lookup,Appearance` 最終通過 Preflight 1、Lookup 16、Appearance 174，全部零失敗。報告：`artifacts/checks/desktop/20261107T120144549Z-cd02fc5b470f4c61a0db0341245364f8/report.json`。第一輪在切換焦點 fixture 時被 Windows 拒絕前景切換；專用 fixture 改為僅在自己持有前景時續授 runner 原有的切換權限，重跑通過釘住、失焦關閉與過期結果取消。

已目視檢查 `artifacts/ui-polish/settings-multiple-dictionaries.png` 與 `artifacts/ui-polish/lookup-multiple-dictionaries.png`，名稱、詞條數、啟用狀態、移除按鈕及來源分組均完整可見。本輪使用隔離資料與同機 WPF fixture，未新增第三方 App 或混合 DPI 人工驗證；沒有更新發布套件。

## 2026-11-08 繁中與英文介面

新增跟隨系統、繁體中文與 English，使用 868 組對應資源。新安裝跟隨獨立讀取的 Windows 顯示語言，未支援文化回退英文；既有設定升級至 schema 8 後保留繁中與其他偏好。設定及系統匣立即更新，已開啟的編輯／結果視窗保留開啟時語言。隨附動作及 AI 命令僅在原名未修改時本地化顯示，不改寫使用者內容、AI 指令或 OCR 語言優先順序。

獨立審查修正舊編輯器儲存回呼影響主設定頁語言、詞典完成訊息遺失翻譯來源，以及進階展開控制項的輔助名稱。雙語桌面 48 項涵蓋資源鍵與格式參數、系統語言回復、保存失敗回復、控制器與草稿保留、隨附名稱及搜尋、舊視窗後續提示、詞典訊息與輔助名稱切換。外部腳本、詞典釋義、OCR 結果及 AI 內容保持原文。

最終 `scripts/check.ps1` 通過 actionlint、工具契約 22、push 契約 10、自動發布契約 18、Core 510 及 Release 建置。建置報告：`artifacts/checks/build/20261108T074013602Z-a5ae3eca81094dccbc9239cc8f0ff9b8/report.json`。

最終完整 Release 通過 Preflight 1、Lifecycle 75、Appearance 174、CompatibilitySlow 22、AiRuntime 117、AiPanel 251、Lookup 16、Language 48，全部零失敗。報告：`artifacts/checks/desktop/20261108T074029566Z-0b52b626b1b1452192b848559128466d/report.json`；來源指紋 `A3C692F8B99EDF3419B7F65728584D1FB84CF9421AC4D20252E52B5E22E9895D`。Language 已納入發布與推送證據的必要套件，未弱化既有檢查。

初輪曾出現空行標記的剪貼簿復原檢查失敗、另輪查詞複製檢查失敗；重跑期間亦遇到背景執行的下載版 rc.9 與測試視窗未取得前景。使用者正常結束舊版後，以 computer-use 啟用專用 fixture，查詞單獨 16 項及最終完整 Release 均通過。剪貼簿／選取安全邏輯及失敗斷言未更動；初輪剪貼簿失敗原因未確認，失敗報告不作為發布通過證據。

已目視檢查同機 96 DPI 的 `artifacts/ui-polish/language-settings-en.png`、`language-settings-zh-Hant.png`、`language-editor-en.png`、`language-editor-zh-Hant.png`、`language-toolbar-en.png`、`language-toolbar-zh-Hant.png`、`language-more-en.png`、`language-ai-result-en.png` 與 `language-ocr-en.png`。英文側欄裁切已修正。英文網站以 1280 與 390 CSS px 檢查圖片、語言入口、頁內連結與下載解析，未見水平溢出；網站使用實際英文工具列截圖。未新增第三方 App、混合 DPI 或不同 Windows 顯示語言環境的人工驗證，文化分支以隔離注入測試。

已經正式 staging 流程更新本機 `artifacts/p0`，舊套件保留於 `artifacts/publish/a96611a7f6dd4d23a57b7b5e940ec001/previous`。發布報告：`artifacts/checks/build/20261108T074205274Z-c91e28b3e3c246f6868fca245d83513c/report.json`，Probe smoke 10、獨立啟動及雙語資源 smoke 各 1 項通過。

本機驗證 ZIP：`artifacts/releases/1f00aaa76b5347839f63c78bea15fb81/SnapBar-v0.0.0-validation-win-x64.zip`，SHA-256 為 `3a15e1ff23294ce9b99723c3f5b8bca7aaf44be294bc8a6213610ad103f81174`。實際解壓後確認英文 README、獨立啟動及兩種資源載入；暫移繁中 satellite 時檢查拒絕通過，還原後再次通過。結果存於同目錄 `verification.json`。此為本機驗證版本，未推送或公開發布。

## 2026-11-08 OCR 凍結框選、辨識狀態與復原

OCR 使用進入框選時的螢幕快照，框選與辨識共用同一張影像；成功後就近顯示可編輯卡片，提供複製全部／所選文字、重新框選與搜尋。獨立工作程序有 15 秒總逾時及擁有者生命週期保護。保留既有繁中／英文優先偏好，不自動改寫剪貼簿。

`scripts/check.ps1` 通過 actionlint、工具契約 22、push 契約 10、自動發布契約 18、Release 建置與 Core 510。最終建置報告：`artifacts/checks/build/20261108T121211756Z-7f0e7f56838d47318a16a141eece7098/report.json`。最終 OCR 測試補上拖曳中的選框截圖，並改用既有 `ClipboardBackup` 完整備份／復原剪貼簿；備份不完整時不開始複製測試。修改後再經桌面腳本重建與 Core 檢查。桌面 `Ocr,Language,Appearance` 通過 Preflight 1、OCR 29、Language 50、Appearance 174，全部零失敗；最終報告：`artifacts/checks/desktop/20261108T121224570Z-4073521e0c8343eb9a0c2fb8919819a9/report.json`。這是指定套件驗證，不是完整 Release 證據。

實際 fixture 在框選就緒後改變來源，仍辨識到快照原文；按重新框選則辨識到更新後來源。涵蓋處理狀態原地轉成結果、重複觸發不排隊、關閉取消與晚到結果丟棄、逾時／執行階段缺少／空結果的 UI 復原、下一次真實辨識、所選文字複製、空白停用、剪貼簿占用失敗保留結果及復原原剪貼簿。`--ocr-backend` 再次通過 21 項，包含裁切限制、凍結像素、傳輸與停滯取消、逾時後所擁有 PID 已退出、父程序退出清理、後續工作成功與語言偏好。UI 逾時案例使用辨識委派回傳錯誤狀態；真實工作程序逾時與清理由 backend 測試分開驗證。

最終整體審查通過規格與程式品質，未發現 Critical／Important 問題，並指出兩項輕微測試缺口。已補上過小選區維持框選、滑鼠擷取遺失後清除選框、右鍵取消所有遮罩，以及反向拖曳的真實辨識；逾時／缺少執行階段／空結果均斷言正確本地化訊息與可見、可操作的重選按鈕，並實際點擊驗證新框選就緒。覆蓋上述修正後的針對性 OCR 重跑通過 Preflight 1、OCR 36、重建與 Core 510，報告：`artifacts/checks/desktop/20261108T121607638Z-3233ef83179a4726a07cd47621e6737d/report.json`。此輪僅增強測試，產品程式與前述 Language／Appearance 整合通過版本相同。

同機只有 1920 × 1080、96 DPI（100%）單螢幕，選區 660 × 178 實體像素。Stopwatch 加上 overlay ready／處理卡／結果卡狀態量測，首個框選到就緒 119.1 ms，首次真實辨識放開到回應 25.6 ms、到結果 311.5 ms；兩個冷指標分別取本次測試的首次框選與首次引擎呼叫，中間有一次取消框選檢查。五次暖執行框選到就緒 99.0–122.8 ms、放開到回應 16.3–20.2 ms、放開到結果 268.4–283.3 ms。沒有以固定等待作為量測終點，也沒有為量測加入辨識延遲。冷執行包含截圖與記憶體取樣成本；工作程序每次重新啟動，暖執行代表父程序與作業系統快取暖機。

父程序累積尖峰工作集冷 253,833,216 bytes、暖 276,578,304 bytes；僅透過父 PID 確認本次所擁有子程序後取樣的工作程序尖峰冷 105,594,880 bytes、暖 104,849,408–105,046,016 bytes。子程序離開前最後一次取樣後的短暫尖峰可能未捕捉。數值只記錄 fixture ID、尺寸與效能，不記錄辨識文字或畫面。原版 desktop OCR 9 項基準報告：`artifacts/checks/desktop/20261108T114249750Z-ba37de31b6f24d619bd44e1424711f49/report.json`；原版未有 UI 耗時儀表，不宣稱 UI 加速比例。原生引擎單獨基準為冷 141.7 ms、五次暖 85.6–88.0 ms，與隔離工作程序的端到端時間不可直接比較。

已目視檢查 `artifacts/ui-polish/ocr-frozen-overlay.png`、`ocr-selection.png`、`ocr-processing-card.png`、`ocr-result-card.png`、`ocr-empty-card.png`、`ocr-timeout-card.png`、`ocr-runtime-card.png` 與 `ocr-result-restricted.png`。全螢幕證據先以拋棄式白色視窗遮住使用者桌面，僅保留 fixture；拖曳時框內原亮度、框外暗幕與細選框清楚可見，固定提示已隱藏。處理、空結果與成功卡的文字／按鈕完整，成功編輯器有焦點框，受限 360 × 240 DIP 工作區仍可操作。實際卡片位置另由螢幕工作區邊界約束；受限工作區使用現有注入 seam，不等同第二台實體顯示器。

4K／8K、150% DPI、混合 DPI、負座標與多螢幕實機未量測；負座標裁切由 backend 隔離案例驗證。未新增外部 App 人工相容性驗證，未發布、推送、安裝或替換 `artifacts/p0`。新增更新說明 `release-notes/2026-11-08-ocr-capture-experience.json`。

## 2026-11-09 OCR 共用動作補充驗證

針對 OCR 動作輸出與生命週期，桌面 `OcrActions` 60 項通過，報告為 `artifacts/checks/desktop/20261108T222402508Z-43b6982f1f624fddacf80b241efef3d0/report.json`；`Language` 50 項通過，報告為 `artifacts/checks/desktop/20261108T222031433Z-438697e41eda4353b362625dfbbf2cb4/report.json`。涵蓋剪貼簿成功與占用時保留輸出、無輸入工作在編輯後完成、關閉後晚到輸出、AI 重選後舊目標、路徑準備後重新驗證、兩個暫存詞典的分組查詢，以及同一自訂網址經原生選字與 OCR 執行。剪貼簿測試使用既有備份／復原機制。OCR 結果視窗的套用提示改為說明本機文字範圍，並保留原選字提示。`scripts/check.ps1` 通過，Core 529 項通過；建置報告 `artifacts/checks/build/20261108T222444977Z-e9766ff076724d07a8f611bf7e8165c6/report.json`。

已檢查 `artifacts/ocr-shared-actions/` 的英文執行中、套用後、空搜尋與受限工作區影像；受限案例使用模擬 360 × 240 DIP 工作區，不代表混合 DPI 或多螢幕實機。三次 `Actions` 均在既有的原生捲動關閉檢查失敗（各 9 項通過、1 項失敗）；隔離的整合前基準 `42cfc23` 也在相同檢查得到 9 通過、1 失敗，記錄於 `artifacts/ocr-actions-baseline-42cfc23-native-actions.log`。原因未確認，未修改原測試或原生政策，亦不宣稱完整 Release 驗證通過。


### 2026-11-09 OCR「更多」選單呈現

- `pwsh -NoProfile -File scripts/check.ps1` 通過。審查修正後的合跑重建與 Core 529/0 記錄於 `artifacts/checks/build/20261109T122050795Z-0bab4e6615bb482199d3111c7449c26f/report.json`。
- `$env:SNAPBAR_OCR_MENU_CAPTURE='1'; pwsh -NoProfile -Command "& ./scripts/test-desktop.ps1 -Suite OcrActions,Language,Appearance,Ocr"`：OcrActions 76/0、Language 50/0、Appearance 174/0；報告 `artifacts/checks/desktop/20261109T120910776Z-6c3b310d38c74aa38c168dbe5f972896/report.json`。此輪 Ocr 在複製選取文字斷言得到 16/1，原因未確認。
- 不啟用截圖選項，單獨執行 `pwsh -NoProfile -Command "& ./scripts/test-desktop.ps1 -Suite Ocr"`：36/0，報告 `artifacts/checks/desktop/20261109T121034847Z-94758265b7ab4b0285242f91ecd3bcb4/report.json`；此前完整桌面輪次亦有 Ocr 36/0。保留原斷言，未將間歇失敗視為已解決。
- 中英文選單分別渲染，以及搜尋結果及空狀態、最近與其他群組、受限長清單的測試圖片在 `artifacts/ocr-shared-actions/`；其中 `zh-expanded-fixture.png` 是拋棄式背景與辨識卡實際展開畫面。已檢視卡片與選單相對位置、停用原因、捲動區和固定入口；實體鍵盤 Down、Enter 與管理入口 Enter 在專用測試卡通過。
- 受限工作區採模擬尺寸；實體混合 DPI 與多螢幕未驗證。原生 Actions 滾輪測試的既有基準失敗未重跑或宣稱修復；不宣稱完整 Release 通過。

- 審查修正後的完整桌面輪次：`$env:SNAPBAR_OCR_MENU_CAPTURE='1'; pwsh -NoProfile -Command "& ./scripts/test-desktop.ps1 -Suite OcrActions,Language,Appearance,Ocr"`，OcrActions 86/0、Language 50/0、Appearance 174/0、Ocr 36/0，報告 `artifacts/checks/desktop/20261109T122050219Z-7ea32b6d38374afc9c6f3944bcf47231/report.json`。此選項現在只啟用受前景檢查保護的實體鍵盤測試，不再擷取桌面像素。
- 新增英文分組、搜尋結果與受限長清單的控制項渲染：`en-recent-other.png`、`en-search-results.png`、`en-long-constrained.png`。`zh-expanded-fixture.png` 為先前已檢視的實際展開截圖，非此次重新擷取；目前測試以實際卡片及選單位置斷言取代桌面擷取。工作區限制由視窗既有的模擬工作區接點提供。
- 另一審查修正前輪次 `artifacts/checks/desktop/20261109T121841139Z-b7a5766d1c0d4209adeab455f48aef6b/report.json` 的 Ocr 複製選取文字斷言再次得到 16/1；其原因仍未確認，後續兩次完整輪次均為 36/0。
- 獨立複審通過規格、程式品質與整合檢查。測試中的 Down 和 Enter 改用與 Tab、Up 相同的前景檢查。啟用實體鍵盤後單獨重跑 OcrActions，86 項全數通過。報告位於 `artifacts/checks/desktop/20261109T122333192Z-d2b9efcbf3e743b99ad107107093ded3/report.json`。

### 2026-11-09 OCR「更多」鍵盤反白

動作列與管理入口依目前焦點顯示反白。桌面測試把游標留在上一列，按向下鍵後確認只有新焦點列反白，再按向上鍵確認反白返回上一列。測試視窗渲染位於 `artifacts/ocr-shared-actions/zh-keyboard-highlight.png`。

OcrActions 87 項全數通過，報告位於 `artifacts/checks/desktop/20261109T130226077Z-e7fbf2937cbf42c6a12ccfeccdf85978/report.json`。相同產品程式的合跑也通過 Language 50 項與 Appearance 174 項，報告位於 `artifacts/checks/desktop/20261109T130107476Z-14c07e2c16004b17ad01e012d7807875/report.json`。

### 2026-11-13 擷取文字結果卡與動作面板

結果卡改為白色表面、16 DIP 文字與明確的複製主按鈕。「更多」改為「動作」，選單以按鈕為定位基準，提供結果卡下、右、左、上四種候選方向。最近動作最多三筆，其他動作與完整搜尋仍保留。原有動作票證、焦點、文字範圍與過期結果拒絕保持不變。

最終桌面報告為 `artifacts/checks/desktop/20261113T130556905Z-b6ab4e12e82e405387974e376bd8d4b7/report.json`，Build、Preflight、OcrActions 95、Ocr 36、Language 50、Appearance 174 全數通過；該次 Build 亦通過 Core 529 項。OcrActions 啟用實體鍵盤，驗證 Tab、Shift-Tab、方向鍵與 Enter；在目前螢幕四角確認動作面板完整位於工作區且未覆蓋文字編輯區。受限 360 × 240 DIP 的英文結果卡另驗證至少能完整顯示一行文字，200 × 240 DIP 的動作面板仍可捲動並操作管理入口。

已檢視 `artifacts/ocr-shared-actions/zh-polished-card.png`、`zh-polished-actions.png` 及 `en-restricted.png`。環境為 1920 × 1080、96 DPI（100%）單螢幕；尚未執行 125%／150%／200% 與跨螢幕實機組合。本次沒有改變跨應用選取流程，沒有新增真實外部應用 smoke 驗證。尚未發布或替換發行套件。

### 2026-11-13 Python 自訂動作

新增 Python 類型，使用 PATH 中的 python.exe 或使用者指定的完整路徑，包含虛擬環境。輸入沿用 POPCLIP_TEXT，結果沿用既有輸出模式；逾時、取消、輸出上限與 Job Object 子程序清理共用原有 runner。編輯器提供整理空白範例、Python 變數插入及雙語環境提示，切換語言時分別保留解譯器路徑。缺模組顯示環境修復建議並保留 traceback。

Core 通過 530 項。原生 ActionRunner 33、Diagnostics 28 通過，報告為 `artifacts/checks/desktop/20261113T132720526Z-88453e85facf48ca913afb51148b3783/report.json`；該報告整體因後續 Actions 的原生 Copy 點擊檢查失敗而未通過，不能作為發布證據。Actions 重跑 68、Language 50 通過，報告為 `artifacts/checks/desktop/20261113T132850849Z-110424c217e7491b9bcbca1d888faf9b/report.json`。最終 Appearance 180 通過，報告為 `artifacts/checks/desktop/20261113T132958452Z-6426c957cc8e40f3bd8c258cf3761daf/report.json`。

實際使用本機 Python 3.10，驗證中文、emoji、特殊字元與 CRLF 原樣輸出、不傳入選取、非零結束與 Unicode stderr、缺模組、逾時、取消、雙流輸出上限，以及正常結束／逾時／取消後的子程序清理。另建立含中文及空白路徑的暫存虛擬環境，載入該環境 site-packages 的 fixture 模組，確認完整解譯器路徑及套件來源有效。最初 roundtrip 發現 Windows 換行轉換造成 CRCRLF，修正 stdout／stderr 換行設定後通過。

已檢視 `artifacts/ui-polish/editor-python.png`，確認 Python 範例、執行結果、環境說明與進階設定入口排版正常。此輪未執行混合 DPI 或額外外部 App 的 Python 替換 smoke；未跑完整 Release 套件，也未發布或替換 artifacts/p0。

### 2026-11-13 ActionRunner 發布門檻與診斷

Release／All 新增必跑 ActionRunner，嚴格模式要求 Node 與 Python 都實際執行。check.ps1 也加入不需前景視窗的 runner，CI 與發布 workflow 明確設定 Python 3.13、Node 24 並啟用 RequireActionRuntimes。原始測試報告及精簡 Git note 保留 skipped 與 runtimesRequired；本機發布、receipt 驗證與雲端匯入拒絕缺少執行環境、可選模式、有略過或缺少新欄位的 ActionRunner 證據。這些是開發／發布驗證變更，未改動 App 行為。

嚴格桌面入口 `scripts/test-desktop.ps1 -Suite ActionRunner -RequireActionRuntimes` 通過 Build、Core 530、Preflight 1、ActionRunner 35，零失敗、零略過。報告：`artifacts/checks/desktop/20261113T134219853Z-0cfff3a12acd41a29874f05beb678eef/report.json`。新增斷言的自我驗證故意製造非零退出、CRCRLF 與 EOF 差異，確認訊息包含狀態、退出碼、串流長度、第一個差異的 UTF-16 索引及可讀字元標記，不傾倒整段 fixture 輸出。

另以空 PATH 實測缺少 Node／Python：日常模式 22 通過、2 則 SKIP、退出 0；嚴格模式 22 通過、2 個預期失敗、零略過、退出 1。整體政策驗證成功，且 PATH 已復原。紀錄：`artifacts/checks/runtime-policy/20261113T134258874Z-1bbde52eef594090b87ec7f4132ff8a1/report.json`。未執行完整 Release 桌面套件或雲端 workflow，未發布套件。

最終 `scripts/check.ps1 -RequireActionRuntimes` 通過 actionlint、工具契約 24、push／receipt 11、自動發布工具 18、Core 530 與嚴格 ActionRunner 35，全部零失敗；runner 零略過。runner 報告：`artifacts/checks/action-runner/20261113T134417786Z-5e722fc426774beca63a72ee988f5822/report.json`。修改的中文 Markdown 已以嚴格 UTF-8 無 BOM 讀回確認。

### 2026-11-14 自訂動作結果視窗排版

結果視窗改為 560 DIP 預設寬度、依內容縮排；七行欄位 fixture 的視窗高度為 457 DIP。位置值優先呈現，次要欄位保留完整文字；複製仍取得原始順序與換行。置頂改為標頭右側圖釘，失效套用按鈕隱藏且停用。已檢視 `artifacts/ui-polish/action-result-layout-zh.png` 與 `action-result-layout-narrow.png`，確認一般及 320 DIP 窄版文字可讀、按鈕未裁切。長文與手動縮短至 280 DIP 的視窗仍可捲動。

Release 建置成功（11 項既有測試程式警告），Core 540 項通過。原生 `--persistent-results` 最終 55 項全數通過，涵蓋完整原文複製、長文捲動、原選取失效、強制舊按鈕事件拒絕寫回、正常套用、多結果保留、置頂與英／繁中語言保留。日誌為 `artifacts/result-layout-tests.log`。原生 `--clipboard-compatibility` 首次在結果視窗顯示前遇到剪貼簿讀取競態；重跑 21 項全數通過，日誌為 `artifacts/result-layout-compatibility-retry.log`。以隨附 SDK 執行 App DLL 的 `--language-resources-check` 通過。

標準桌面腳本入口被先前 GeoIP smoke host 所持有的 Probe 程序擋下，故以上為直接執行原生 runner 的局部回歸證據，不是完整 Release 發布報告。未強制終止舊程序。乾淨環境的 standalone 開發版啟動檢查因系統未安裝 .NET 10 而失敗；開發版需沿用隨附 SDK／`run-dev.ps1`，發行版需另外執行自含式打包。此輪未執行完整 Release、35 秒慢速相容性案例、跨 App 或混合 DPI 驗證，未發布或替換 `artifacts/p0`。

### 2026-11-16 企業微信相容複製與快速路由

企業微信新增限定程序／原生視窗來源的相容候選，保留已知密碼拒絕、程序與焦點重驗、取消與剪貼簿還原。有效候選不再等待 870 ms 的原生重試間隔；原生輸入框每次仍優先直接讀取。連續兩次自動相容無文字後退避十秒，不阻擋原生或手動快捷鍵。

使用者實體回測企業微信訊息、企業微信輸入框、一般微信訊息各 3/3 成功。企業微信成功紀錄約 221–254 ms，一般相容讀取約 384–412 ms；原生約 140–187 ms。企業微信同一行反白內重選會拖曳，關閉 SnapBar 後仍可重現，未用額外點擊干預。

完整 check 通過：Core 587、ActionRunner 37，零略過。Compatibility／UiaReadiness／UiaDeepTree／Clipboard／ClipboardRaces 共 55 項與 Preflight 1 通過；報告為 `artifacts/checks/desktop/20261116T132431851Z-4761faf80f0543728165112bb554d8cc/report.json`。最終自含式 Probe smoke 11 項通過。實機證據、測試 fixture 的占用／時序修正及安全界線見 [本輪驗證紀錄](2026-11-16-chat-clipboard-validation.md)。未執行完整 Release 或混合 DPI，未發布套件；開發版沿用 run-dev.ps1 啟動。

### 2026-11-17 統一 UIA／Ctrl+C 流程與未知 App 能力驗證

共用 Core 協調器處理原生讀取及剪貼簿備援，保留來源適配。未知 App 可依同一原生控制項、MSAA 文字角色與焦點狀態正向取得資格；缺少證據的未知自繪視窗仍拒絕。UIA 成功及無選取／密碼／焦點失效等終止狀態均不會觸發複製。

Core 605、嚴格 ActionRunner 37、自含式 Probe smoke 11 通過；桌面 NativeClipboard／Compatibility／UiaReadiness／UiaDeepTree／Clipboard／ClipboardRaces 共 64 項與 Preflight 1。完整報告、途中失敗及範圍見 [統一流程驗證](2026-11-17-unified-selection-validation.md)。本輪未發布自含式 App，未執行完整 Release 或混合 DPI。

### 2026-11-17 相容輸入框單次寫入資格

在共用讀取流程加入候選 token 綁定的寫入資格，支援明確可寫的 UIA Edit 及通過原生 caret 驗證的企業微信來源。貼上／剪下／替換重驗原文、焦點、游標位置、generation 與剪貼簿序號；普通相容來源維持唯讀，撤銷資格不能恢復。

Core 619、嚴格 ActionRunner 37、Probe smoke 11 通過；相關選字桌面分組 77 項，以及獨立重跑的 AiPanel 254、Language 68 通過。使用者確認企業微信顯示可編輯，並完成工具列貼上／剪下與復原。剪貼簿完整備份已還原。詳細報告、兩次 AI 複製檢查的未明根因失敗及實機界線見 [本輪驗證](2026-11-17-clipboard-write-validation.md)。未執行完整 Release、混合 DPI 或正式發布。

### 2026-11-17 Sublime 專用設定可替代性

本機 Sublime build 4180 的獨立 fixture 實測未提供 UIA TextPattern／ValuePattern，MSAA 角色為 client（10），直接執行通用原生來源驗證仍回傳 `clipboard-unavailable`。普通 Ctrl+C 可讀單段選字，但空選取會複製整行，多選取會合併文字；專用快捷鍵成功讀取單段選字並拒絕空選取／多選取。有效複製觀測皆還原完整剪貼簿備份。未修改 Sublime 綁定、產品程式或偏好，未驗證剪下／貼上、唯讀、混合 DPI 或完整 Release。方法、重測與界線見 [Sublime 驗證紀錄](2026-11-17-sublime-generic-flow-verification.md)。

### 2026-11-17 可控制的自動複製

新增與工具列獨立的自動複製，預設關閉，預設按 Ctrl 選取才觸發；選取即複製模式則用 Ctrl 略過。可獨立關閉約 900 毫秒的成功提示。滑鼠完成時記錄修飾鍵狀態，放鍵等待最多 600 毫秒，完成擷取及重驗後才寫入。最終剪貼簿序號與請求有效性檢查在同一個剪貼簿鎖內執行；手動複製共用此寫入機制。選取擷取排到低階輸入回呼返回後執行，保留世代與前景檢查，避免舊的排隊請求重新取得資格。

Release 建置與 Core 688 通過。自動複製 29 項、Lifecycle 144 項通過，報告：`artifacts/checks/desktop/20261117T135409215Z-6f3503aee7cf49ec8062c90ac28ffeb0/report.json`。覆蓋唯讀 UIA 複製、工具列獨立、手動複製、提示不搶焦點及逾時、密碼拒絕、排除程式、設定改變與互動取消、剪貼簿外部更新及真正的 Ctrl／普通雙擊。Lifecycle 另驗證設定保存、重新開窗恢復及控制項狀態。截圖：`artifacts/ui-polish/settings-auto-copy.png`，已檢視繁中設定卡片、控制項與捲動邊界。

最後一次 `scripts/check.ps1` 通過，包含編碼／腳本／workflow／工具契約、Release 建置、Core 688 及 ActionRunner 37，零略過。建置報告：`artifacts/checks/build/20261117T135626494Z-4973563693194d1d9b977baba16d65e7/report.json`；動作執行報告：`artifacts/checks/action-runner/20261117T135635367Z-407206ab7ce5456dac9a23681372eee1/report.json`。

相關套件分開執行且零略過：Language 68（`artifacts/checks/desktop/20261117T135102155Z-9ca410ad0c574be8bf3de5e4ba8da535/report.json`）、ClipboardRaces 17（`artifacts/checks/desktop/20261117T135114254Z-f5bfeb6de6d64893985409e4f6d0c876/report.json`）、WebActions 21（`artifacts/checks/desktop/20261117T135128730Z-9746065dd83449018f7c14270e8ed855/report.json`）、Compatibility 33（`artifacts/checks/desktop/20261117T135141703Z-e6f51a927d244eb584a23a4ba9f3c547/report.json`）。相容性新增驗證：停用相容性不注入複製，以及相容來源經擷取、備份還原、重驗後能自動複製。合計六個桌面套件 312 項；各次 Preflight 另計。

中途曾遇到 fixture 無法取得前景、OLE 讀取斷言及實體滑鼠事件間歇失敗；測試改採原生剪貼簿讀取、在 MTA 建立及使用 UIA 代理、先清除舊反白並成批插入雙擊。新設定測試提前建立設定檔，也使原快捷鍵測試的「檔案不存在」前提失效，已將保存測試移到其後；沒有放寬斷言。最終 AutoCopy／Lifecycle 以上述報告為準，不以途中失敗報告作為通過證據。

本輪未完成真實第三方 App 的自動複製回測、混合 DPI／多螢幕人工驗收、Sublime 自動複製實機驗收或完整 Release 套件；不據此發布或替換 `artifacts/p0`。既有相容性與 Sublime 偏好均保持原值。

### 2026-11-17 按住 Ctrl 重複事件取消選取修正

使用者回報 Chrome／Sublime 按 Ctrl 拖選後既不複製也不顯示工具列。以不含按鍵值或選取文字的 opt-in 本機事件診斷重現：滑鼠完成後已進入 `auto-copy-wait`，之後連續的 `input-key` 事件使同一請求失效，沒有進入原生擷取。新增注入重複 Ctrl-down 的回歸案例，在修正前明確失敗：`artifacts/checks/desktop/20261117T141055282Z-30a8fb0fc98e4ac0b2e43f9d78927e91/report.json`。

InputMonitor 現在追蹤左右輔助鍵的按住狀態，只以第一次按下判定新操作；同一鍵的重複按下照常傳給來源程式，不重新取消選取，放開後再次按下仍會取消。放鍵等待由 600 毫秒增為兩秒，涵蓋實機超過一秒才放開 Ctrl 的操作；等待後才建立擷取候選，因此 Core／Probe 的擷取預算、候選 lease、焦點、密碼與剪貼簿序號保護不變。

修正後 AutoCopy 32、Compatibility 33、Keyboard 26、Lifecycle 144 通過：`artifacts/checks/desktop/20261117T141308240Z-0d685b36c07143918eeec78e7b25b20a/report.json`。延長放鍵等待後另跑 AutoCopy 32 通過：`artifacts/checks/desktop/20261117T141424560Z-24dc528a2910416198bfb0556a0fdfd9/report.json`，新增案例包含完成選取後繼續按住 Ctrl 1.1 秒並注入三次重複按下，確認複製及工具列同時成功。中途一次實體雙擊注入漏接而失敗，未作為通過證據。

最終完整 `scripts/check.ps1` 通過：Core 688、ActionRunner 37，零略過；報告為 `artifacts/checks/build/20261117T141608594Z-2d48ff6ace164a26a8daf27d4c259401/report.json` 及 `artifacts/checks/action-runner/20261117T141616892Z-fafee33dcd204c08a569a950fd47610e/report.json`。以原偏好重新啟動正常開發版，未啟用持續事件診斷，未發布套件。

後續使用者確認 Chrome 可以，但 Sublime 按 Ctrl 選取時動作列仍經常不出現；因此 Sublime 實機問題仍未完成。2026-11-17 依使用者要求停止功能處理，整理至 [交接文件](2026-11-17-auto-copy-sublime-handoff.md)，預計隔日繼續。fixture 通過不能取代此項實機驗收。

### 2026-11-18 Sublime Ctrl 選取定位與操作說明

正常結束下載目錄中的舊版 SnapBar，以工作區的 SelectionController 與真實 Sublime `tests/fixtures/sublime-actions.txt` 對照。先按 Ctrl 再拖選的失敗可重現，畫面狀態列顯示 `2 selection regions`；診斷確認放鍵等待、原生 Probe 已完成，而 Sublime 專用讀取送出兩種安全快捷鍵後無回應。這符合現有單段非空選取綁定拒絕多重選取的行為，不能靠加大 timeout 或改用普通 Ctrl+C 解決。

新增 opt-in Sublime 手勢 driver，座標從實際 fixture 畫面取得，僅操作該前景測試文件，保存及還原剪貼簿，不寫文件、偏好或 keymap。測試注入移到背景 worker，避免阻塞安裝 hook 的 dispatcher。最終紀錄 `artifacts/checks/sublime-auto-copy/20261118-ctrl-timing-characterization.log`，54 項檢查通過：

| 手勢 | 樣本與結果 |
| --- | --- |
| 一般拖選 | 6/6 顯示工具列，不自動複製 |
| 先按 Ctrl 再拖選 | 1/6 顯示並複製；5/6 拒絕且剪貼簿不變 |
| 拖選途中才按 Ctrl | 6/6 顯示並複製，50／1100 毫秒放鍵延遲各三次 |

首輪重現為 `19 passed, 1 failed`，失敗就是 Ctrl-before 無工具列；另有普通拖選注入漏接與誤將所有 Ctrl-before 都視為必定拒絕的測試假設失敗，均不作為通過證據。最終 driver 對 Ctrl-before 的無結果只檢查沒有候選且剪貼簿不變，不把這些案例當成支援成功，也不以整份測試通過宣稱原始手勢已修復。

使用者選擇保留安全限制並說明可行操作。一般設定的英文與繁中說明新增：先開始拖選，在放開滑鼠前按住 Ctrl，再放開 Ctrl；多重選取會略過動作列與複製。沿用現有綁定、偏好及兩秒等待，不支援多重選取。新增不含文字的 opt-in 擷取／重驗／寫入／呈現診斷，以及雙語 release note。這是本機樣本，仍未做混合 DPI／多螢幕或完整 Release，不發布套件。

相關桌面回歸 AutoCopy 32、Compatibility 33、Keyboard 26、Lifecycle 144 全數通過，無略過：`artifacts/checks/desktop/20261117T225237529Z-a0707475f1634fc08b4c82a0cd9c8079/report.json`。前一輪 AutoCopy 在 Ctrl 雙擊注入時觀測器只收到 click、缺少 selection 而失敗；將該 fixture 的輸入注入移至背景 worker 後通過，未修改產品 hook 或放寬驗證。失敗報告保留於 `artifacts/checks/desktop/20261117T225155232Z-7de3c5d6b5864af494728c6882d97490/report.json`。

最終 `scripts/check.ps1` 通過：Core 688、ActionRunner 37，無略過。建置報告 `artifacts/checks/build/20261117T225358060Z-c3e78aac51654d029ac80f6a1ff645d2/report.json`；動作報告 `artifacts/checks/action-runner/20261117T225406605Z-3c5757fffa1b4a3c86dcc87b3aaaa400/report.json`；完整文字紀錄 `artifacts/checks/sublime-auto-copy/20261118-final-check.log`。確認本機自動偵測、自動複製 RequireControl、提示關閉及兩種相容性開關維持原值，以一般 `run-dev.ps1` 重新啟動工作區版，未啟用持續診斷。

2026-11-18 使用者進一步確認保留「先按 Ctrl 再拖選」及「拖選途中按 Ctrl」兩種操作。查核 `InputMonitor` 的 mouse-up 快照與 `AutoCopySettings.ShouldCopy`，兩者原本即共用同一條件，不需新增開關或更改取消／驗證規則。中英文設定說明已明列兩種操作、滑鼠與 Ctrl 的放開順序，以及一般拖選仍遵循原動作列開關；Sublime 多重選取仍拒絕。新增雙語 `2026-11-18-auto-copy-ctrl-timing.json`。行為證據沿用上述 WPF Ctrl-held 回歸與真實 Sublime before／during 對照，不將 Sublime Ctrl-before 的拒絕算作成功。

說明更新後 `scripts/check.ps1` 通過：Core 688、ActionRunner 37，無略過。建置報告 `artifacts/checks/build/20261117T230411572Z-895d21cc2c87424290f711e9c44975a8/report.json`；動作報告 `artifacts/checks/action-runner/20261117T230420907Z-7fcf4bbba10c45e6afbea369b4d0a613/report.json`。以 `run-dev.ps1` 載入新版說明，未更改使用者偏好，未提交或發布。

### 2026-11-18 自訂動作列出現延遲

一般設定可用滑桿或輸入框選擇 0 至 2,000 毫秒，預設 120 毫秒。自動顯示從滑鼠選取事件起計時，讀取及自動複製計入期限。0 毫秒保留原有的讀取前等待。雙語最小視窗測試檢查控制項水平邊界、固定導覽與文字辨識設定可垂直捲動到達。設定截圖位於 `artifacts/ui-polish/settings-appearance-delay.png`、`artifacts/ui-polish/settings-appearance-delay-en.png` 與 `artifacts/ui-polish/settings-appearance-delay-zh-hant.png`。

桌面 fixture 涵蓋保存失敗回復、精確值重開、拖曳與鍵盤步進，以及長延遲期間的複製提示及候選失效。UIA 使用既有 session、來源焦點、選取範圍及文字驗證。依使用者審查決定，延遲顯示時以原 Probe 候選、期限、焦點及寫入綁定檢查一般相容來源。Sublime 使用原生焦點視窗與可取得的原始 caret，沿用既有明確啟用及安全快捷鍵設定。兩者皆不為延遲顯示再送出複製。若無法從來源觀察範圍及文字，同一控制項內由程式更改選取後可能短暫顯示原候選的動作列，執行動作仍會重驗。此輪使用本機單一桌面環境，未進行混合 DPI、多螢幕或真實 Sublime 延遲操作驗收。

`scripts/check.ps1` 通過，Core 694 與 ActionRunner 37，無略過。報告位於 `artifacts/checks/build/20261118T120805406Z-c2acb6cb63d946258fbfefdea1a504ac/report.json` 與 `artifacts/checks/action-runner/20261118T120814736Z-dcadd2f9045e431e8abed6c057f8f46e/report.json`。

同一份產品程式通過 Appearance 243、Lifecycle 170、AutoCopy 47、Language 68、Keyboard 26、Compatibility 39、NativeClipboard 11、ClipboardRaces 17，以及 Preflight 1，無略過。報告位於 `artifacts/checks/desktop/20261118T120451268Z-91605546909546cf8b841bb156dea41a/report.json`。加強計時斷言後重跑 Lifecycle 170、AutoCopy 49、Preflight 1，均通過。2,000 毫秒案例在 161 毫秒完成複製及提示，總共 2,019 毫秒顯示動作列。慢速案例維持 Ctrl 1.1 秒，超過設定的 900 毫秒，放鍵後 181 毫秒完成呈現。重跑報告位於 `artifacts/checks/desktop/20261118T120856448Z-ecbd428c85144eb18074e20d777ce8f7/report.json`。

初次驗證遇到舊版緊湊版面斷言禁止垂直捲動，以及滑桿測試使用了不同的 WPF 路由事件。新版版面測試確認在最小視窗可捲動到 OCR 設定，滑桿測試則使用產品所接收的路由事件。上述通過報告以修正後的測試為準。本輪未執行完整 Release 或發布套件。

審查後修正延遲呈現使用重驗取得的 UIA 可編輯狀態。fixture 在相同視窗、焦點、文字及範圍下，確認擷取時可寫，並在等待中切換唯讀，最後呈現的動作列採用唯讀資格。AutoCopy 52 與 Preflight 1 通過，無略過。報告位於 `artifacts/checks/desktop/20261118T121602342Z-4fb22d9ce2b247079a10e11897cfe703/report.json`。

相容來源改為只在延遲後檢查原候選後，Release 建置及 Core 694 通過。最終桌面驗證 Compatibility 42、ClipboardRaces 17、AutoCopy 52 與 Preflight 1 通過，無略過。確認一般相容來源不再於顯示時送出第二次複製，原剪貼簿序號或等待期間的外部更新均保留，同視窗切換欄位會取消呈現，程式自行變更選取後的動作會重驗並拒絕。首次 AutoCopy 因 fixture 未取得前景而停止，最終重跑以測試專用視窗取得前景後通過。報告位於 `artifacts/checks/desktop/20261118T123536841Z-36d2ee4807524a08b8379224a4007ec9/report.json`。

整體審查後，加入實際滑鼠回歸。按住滑桿軌道時預覽以 10 毫秒為單位，移出滑桿後放開會保存預覽值，接著用鍵盤仍可保存。初次測試發現 WPF 會先移動滑桿才交給控制項處理輸入，補上首次預覽的步進正規化。也驗證超過 Int32 的正、負整數與 1,024 位整數會限制在 0 至 2,000 毫秒，保存及重載後保留其他偏好，型別錯誤仍保護原檔。Release 建置、Core 698、Lifecycle 171 與 Preflight 1 全數通過，無略過。最終報告位於 `artifacts/checks/desktop/20261118T124515409Z-cb535ba9c31a4a5dab09058cc114a2c7/report.json`。

### 2026-11-18 AI 原文與結果對照

移除原文／結果分頁與重複大標題，閱讀區寬度達 620 DIP 時左右並排，否則上下排列；上下配置將較多高度留給含版本資訊的結果區。指令區可手動收合，保留草稿、篩選及版本，展開時恢復輸入焦點。管理指令與服務設定改為文字入口。原文與結果具有獨立複製操作，寫回繼續使用原本的來源與焦點驗證。

AI 面板 261、語言 69 與 Preflight 1 全數通過，無略過。報告位於 `artifacts/checks/desktop/20261118T134538699Z-f1155c5f886a42f3b3600f9a92d1aedb/report.json`。涵蓋等待、完成、失敗及取消、版本續改、原文與結果精確複製、收合／展開後草稿保留、最小視窗、長文捲動及外部前景造成來源失效後拒絕寫回。服務使用假回應，寫回使用可丟棄的 WPF fixture，不呼叫外部 AI。

已檢視 `artifacts/ai-panel/saved-command-result.png`、`small.png`、`comparison-wide.png`、`comparison-collapsed.png`、`long-instruction.png`，標準及最小尺寸均能同時閱讀兩區。首輪因最小尺寸結果閱讀高度不足而停止，調整上下比例後通過原有可用高度斷言。未重新驗證真實第三方應用或混合 DPI／多螢幕；未執行完整 Release 或發布套件。

最終 `scripts/check.ps1` 通過，Core 698、ActionRunner 37，無略過。完整日誌位於 `artifacts/checks/ai-comparison-final-check.log`；建置報告 `artifacts/checks/build/20261118T134703535Z-56fdd0b891d947d993c22d0fa4cb1f5e/report.json`，動作報告 `artifacts/checks/action-runner/20261118T134712470Z-9af0df6612ce4a06a1a3756140188182/report.json`。

### 2026-11-19 AI 閱讀排版、指令瀏覽與差異模式

原文改用保留字面內容的文件閱讀器，與結果統一字型、行高、標題／資訊列及正文起點；超長原文保留原有純文字框退路。分隔線以細線呈現，保留 12 DIP 操作範圍，可拖曳及鍵盤調整，左右／上下比例分別保存至既有 AI 設定檔。無結果的上下配置給原文較多空間。指令改為緊湊單欄，預設七項在標準視窗不用捲動；超過 12 項顯示全部／固定／最近入口及數量，搜尋跨檢視與分類。原圖釘設定保留，目前結果使用的指令另以淡藍底與側線呈現。

差異模式固定對照最初選取，以刪除線、底線及底色區分變動，完整閱讀仍為所有新結果的預設。兩份文字各限 12,000 字元，計算超過一百萬格或中段過長時採整個變更區段標示，保留全文並避免切斷 Unicode 文字元素。複製與替換不帶差異裝飾，原選取失效只在動作旁顯示一次，寫回安全條件不變。

最終 AI 面板 272、語言 69、ActionRunner 37 與 Preflight 1 通過，無略過：`artifacts/checks/desktop/20261118T233448359Z-4652864256674f90a1ac0b755fb4341b/report.json`。新增驗證正文首行精確對齊、預設指令無需捲動、32 項指令的固定／最近／搜尋及最後一項鍵盤到達性、差異完整文字與裝飾、原始複製、兩個方向比例獨立保存，以及長文停用差異時仍保留完整結果。服務採假回應、寫回使用可丟棄 WPF fixture；未呼叫真實 AI 或重新測試第三方應用。

已檢視 `artifacts/ai-panel/reading-ready.png`、`reading-polished-wide.png`、`reading-polished-stacked.png`、`reading-differences.png` 與 `toolbox-many-small.png`。首輪直接建置因舊 App 鎖檔而失敗，從設定正常退出後建置與桌面測試成功。未執行混合 DPI／多螢幕或完整 Release，未發布套件。

`scripts/check.ps1` 通過，完整日誌 `artifacts/checks/ai-reading-polish-final-check.log`。差異文字合併再改用線性 StringBuilder，避免大量連續變更造成反覆字串複製；最後桌面入口重新建置並跑 Core 708、上述三個套件，均成功。設計與發布說明以 UTF-8 無 BOM 讀回驗證。

### 2026-11-21 自訂動作啟動程式

Windows 桌面使用 Everything 1.4.1.1024 的獨立具名實例驗證。從完全關閉的實例啟動並帶入中文及空格，實例已開啟時則接收新搜尋並保留同一程序。`-search` 會改寫雙引號與反斜線，改用 `-url` 搭配 `es:{selection:url}` 後，搜尋欄可完整呈現包含雙引號與反斜線的測試文字。自動測試另以獨立測試執行檔核對參數邊界、空參數和子程序在動作結束後仍能執行。原先使用的 Everything 與 SnapBar 設定保持原樣。

Core 709、編輯器診斷 32、介面語言 69、OCR 動作 91、腳本及啟動執行器 38、桌面預檢 1 通過，無略過。OCR 套件也驗證選字工具列傳入重驗後的文字，以及獨立動作可直接執行。報告位於 `artifacts/checks/desktop/20261121T105729452Z-2f44a29f161c43068853eb03109f9751/report.json`。選字動作套件第一次在既有滑鼠滾輪消失檢查失敗，重跑 70 項全部通過，報告位於 `artifacts/checks/desktop/20261121T105830797Z-b530d37865f041b2848e2af42eb13eb7/report.json`。編輯器擷取 `artifacts/diagnostics/editor-launch.png`。本次使用目前顯示縮放，未測混合 DPI 或多螢幕，未執行完整桌面 Release 或發佈套件。

### 2026-11-24 視窗自由移動與最小救援

移除共用視窗工作區輔助程式對一般移動／縮放的全視窗邊界限制。放開滑鼠不要求救援；位置或 DPI 變更只更新可手動縮放的最小尺寸，不額外移動或縮小既有視窗。初次顯示保留適合工作區的初始尺寸。重新顯示、由最小化還原或顯示配置／工作區變更時，只有原生標題列無足夠可拖曳區段才做最小位移；顯示配置事件若在原生移動期間到達，延後至操作結束檢查。未知螢幕資訊不使用固定邊界猜測。

單螢幕環境下，Core 748 項通過，新增幾何案例涵蓋左右／上下配置、負座標、螢幕空隙、部分跨屏、斷開螢幕後的最小位移、極小工作區、無效／缺少配置，以及 100%、125%、150%、200% 的標題列可操作寬度。這些是注入矩形的模擬配置，並非實體多螢幕驗證。

首輪桌面測試：外觀 284、版面 265、語言 69、保留結果 55、OCR 動作 91 與預檢 1 全數通過，無略過。報告：`artifacts/checks/desktop/20261124T135427284Z-0c28c0c82db84b08be154b017998bbed/report.json`。隨後補上同 DPI 跨螢幕位置改變時更新最小尺寸，以及螢幕清單不完整時略過救援；最終重新建置，Core 748、外觀 284、版面 265 與預檢 1 再次通過，無略過。最終桌面報告：`artifacts/checks/desktop/20261124T135641954Z-f13c31d3dce14e50bc689ba981d98ef2/report.json`。

新增 WPF 案例以真實 HWND 移動與縮放，以及對測試視窗送出原生移動／顯示事件，確認部分移出邊界不回彈、移動結束不拉回、DPI 通知不附加工作區校正、隱藏後重現做最小救援且不縮小、配置變更延後處理、無關設定通知不搬動視窗，以及明確 override 仍支援既有緊湊版面。DPI 案例使用目前 DPI 的有效建議矩形，不改變作業系統設定，不代表真實混合 DPI 切換。已檢視 `artifacts/ui-polish/settings-small.png`，小尺寸導覽與內容正常。

完整 `scripts/check.ps1` 通過，Core 748、ActionRunner 38，無略過。完整日誌：`artifacts/checks/window-movement-check.log`。

本輪測試前透過舊版設定介面的「結束 SnapBar」正常退出既有程序，測試後以原版本的 `--background` 恢復背景執行。尚未驗證實體多螢幕拖曳、不同縮放比例間切換或實際拔除螢幕；未執行完整桌面 Release，也未發布或替換使用者安裝的套件。

### 2026-11-25 自訂動作結果選字複製

一般文字及 Markdown 結果保留既有排版；點入文字時才啟用視窗並取得閱讀器焦點。底部按鈕依選取狀態顯示「複製所選文字」或「複製全部」，全文複製保留原始順序與 Markdown 語法。視窗初次出現及直接操作底部按鈕仍維持不搶焦點；點入結果後，既有來源失效與回填重驗規則繼續生效。

Release 建置、Core 757、保留結果 69 與桌面預檢 1 通過，無略過。報告位於 `artifacts/checks/desktop/20261125T122835981Z-897504af080841e4b5ddd6e5723d61ee/report.json`；其中後續 Actions 套件因 fixture 未取得前景而停止，因此整份多套件報告不是成功的 Release 證據。單獨重跑 Actions 仍在相同前景前提停止，未執行功能斷言，後排的 Language 套件亦未開始。

新增案例涵蓋實際滑鼠拖選及底部按鈕點擊、Ctrl+A／Ctrl+C、清除選取後恢復全文複製、Markdown 標題排版及原始語法、繁中／英文動態按鈕，以及點入結果後強制觸發舊回填仍不能修改來源或剪貼簿。原有有效回填、多結果保留與長文捲動測試也通過。已檢視 `artifacts/ui-polish/action-result-selection-zh.png`，選取反白與按鈕標籤正常。測試使用可丟棄 fixture；未重新驗證第三方應用、實體多螢幕或混合 DPI，未發布套件。

完整 `scripts/check.ps1` 通過，Core 757、ActionRunner 38，無略過；日誌位於 `artifacts/checks/action-result-selection-check.log`。新增雙語更新說明與設計文件，繁中 Markdown 已以嚴格 UTF-8 讀回驗證。

### 2026-11-25 字典釋義選字複製

詞典來源與釋義改以同一文件閱讀器呈現，保留來源分組、詞性強調與重複詞頭省略，支援跨詞典選取。點入釋義才啟用視窗；底部按鈕依選取狀態切換複製部分文字或完整原始查詢結果。英文操作文字較長時，底部按鈕換行以避免裁切。

未釘住的結果在自身取得前景時保留，但來源候選與寫回權限仍由既有失效流程清除。候選清除後，切離結果仍會自動關閉；釘住結果、離線詞典設定入口與查詢過程的過期結果拒絕規則維持原有行為。

最終 Release 建置、Core 757、字典 32、保留結果 69 與桌面預檢 1 通過，無略過。報告位於 `artifacts/checks/desktop/20261125T124628058Z-5f7eb4eab88a46aaa07deb8f1f1dd380/report.json`。新增案例以可丟棄詞典及真實滑鼠輸入驗證拖選、底部按鈕保留選取、Ctrl+A／Ctrl+C、跨詞典選取、清除選取後精確複製所有來源與原文，以及未釘住視窗在閱讀中保留、離開後關閉。另確認英文選取標籤與底部操作版面。已檢視 `artifacts/ui-polish/lookup-text-selection.png` 與 `lookup-text-selection-en.png`。

測試前從既有開發版設定的「結束 SnapBar」正常退出。未重新驗證第三方應用、實體多螢幕或混合 DPI，未執行完整桌面 Release 或發布套件。

最終 `scripts/check.ps1` 通過，Core 757、ActionRunner 38，無略過；日誌位於 `artifacts/checks/dictionary-selection-final-check.log`。繁中 Markdown 與雙語更新說明以嚴格 UTF-8 無 BOM 讀回驗證。測試後以本次建置的開發版恢復背景執行。

### 2026-11-28 動作統一清單與顯示開關

動作列、更多改為同頁分區清單，移除位置分頁及隱藏選項。每列使用膠囊形顯示開關，關閉後仍保留位置與排序、留在原區域並淡化名稱；預覽和實際選單只顯示開啟項目。舊 Hidden 設定轉成更多位置且保持關閉。動作列上限依已顯示項目計算，滿九項時拒絕重新開啟並保留關閉狀態。既有隱藏動作的執行限制同步改讀顯示狀態。

`scripts/check.ps1` 通過，Core 763、ActionRunner 38，無略過。最後來源重新建置與 Core 通過：`artifacts/checks/build/20261128T065323361Z-45b186daf71e474cba7feab797d14fdc/report.json`。驗證包含舊設定遷移、儲存重讀、顯示切換保留位置與排序、九項容量拒絕、刪除復原、隱藏項目不進入選單。

桌面 Layout 270、Appearance 286、Language 69 通過，日誌位於 `artifacts/checks/desktop/20261128T065149947Z-610447906c3b4d2188b1bf17b4d300f9/`；Keyboard 26 通過，日誌位於 `artifacts/checks/desktop/20261128T065322329Z-0b1cec6b4c5b425cb0fb22cbf29c48ee/`。包含開關焦點、滿額後重新開啟拒絕、32 個自訂動作加內建與隨附共 42 項的搜尋及關閉、繁中／英文與受限視窗。

首輪額外 Actions 套件在原生滑鼠滾動未關閉舊工具列斷言停止（9 通過、1 失敗）；OcrActions 的兩個詞典來源分組顯示斷言失敗（90 通過、1 失敗），其共用動作重新命名、隱藏及移除案例均通過。這兩份首輪報告均不是成功的完整 Release 證據。首輪 Actions 測試等待期間以電腦操作啟用專用 fixture，未操作使用者文件。

已檢視 `artifacts/ui-polish/settings-actions.png`、`settings-constrained-actions.png`、`actions-hidden.png` 與 `actions-many-search.png`，確認開關、位置選單、淡化名稱及搜尋結果可讀。未重新驗證第三方應用、實體多螢幕或混合 DPI；未發布套件。

#### 額外失敗點追查與補測

OCR 失敗確認為過時測試：詞典來源與釋義已由 `FlowDocumentScrollViewer` 呈現，測試仍搜尋舊的 `TextBlock`。改成核對文件內兩個來源段落的順序及兩份完整釋義，保留實際匯入與 OCR 動作執行流程，沒有放寬產品結果斷言。

原生滾動保留原斷言與兩秒期限，沒有修改產品輸入監聽或關閉邏輯。Actions 獨立重跑、與 OCR 連跑、六套件按原順序整合重跑，連續三次各 70 項通過。先前暫發失敗的根因尚未確認，這些結果只證明本次重跑成功，不代表已修復未知的暫發原因。

最終六套件整合報告 `artifacts/checks/desktop/20261128T070622810Z-4f6acd1c86c942b9a6b103a110a7e319/report.json` 成功：Layout 270、Appearance 286、Language 69、Actions 70、Keyboard 26、OcrActions 91，加 Preflight 1，共 813 項通過、零失敗、零略過；該次建置與 Core 763 亦通過。這是六個相關套件的成功證據，並非完整 Release 套件。

### 2026-11-28 動作拖曳與右鍵選單

新增動作列與更多之間雙向拖曳、張開與握住手掌游標、區域與插入落點提示，以及項目右鍵選單。名稱與把手可拖曳；長清單靠近邊緣時捲動。搜尋期間停用拖曳，位置下拉選單與右鍵仍可搬移。顯示開關與九項容量限制沿用既有政策。

最終報告 `artifacts/checks/desktop/20261128T114716717Z-6488fcfb73894999ab6aa75bb3d088d6/report.json` 成功：Layout 289、Appearance 286、Language 69、Keyboard 26，加 Preflight 1，共 671 項通過；建置與 Core 763 通過。新增案例涵蓋前後插入、雙向搬移、空白分區、滿額拒絕、隱藏動作不占顯示容量、儲存重讀、來源隔離、離開落點不儲存、搜尋與選單後的鍵盤焦點。`scripts/check.ps1 -SkipDesktop` 亦通過。

已檢視 `artifacts/ui-polish/actions-drag-groups.png`、`actions-drag-small.png`。以 `--ui-preview` 拋棄式測試視窗實測名稱從更多拖入動作列、把手從動作列拖回更多、項目右鍵搬移，以及搬移後以 Shift+F10 開啟該動作選單。選單關閉後的焦點改為延後恢復，避免 WPF 的原焦點還原覆蓋。實際右鍵與鍵盤選單截圖為 `actions-native-context-menu.jpg`、`actions-native-keyboard-menu.jpg`。

測試前已從設定正常結束使用者執行的舊版；手動拖曳僅操作拋棄式視窗。未重新驗證第三方應用、實體多螢幕與混合 DPI，亦未執行完整 Release 或發布套件。

#### 自訂動作右鍵退出修復

使用者實測自訂動作右鍵造成程式退出。Windows 的 .NET Runtime 事件確認例外為 `InvalidOperationException`：`MenuItem` 專用樣式被套用到 `Separator`。原驗證只實際開啟內建動作選單；自訂動作測試直接觸發指令，未讓選單產生容器與排版，因此漏掉此問題。

新增回歸案例實際開啟每個隨附自訂動作的右鍵與「⋯」選單，執行選單排版並確認六個指令與分隔線皆可顯示。修復前報告 `artifacts/checks/desktop/20261128T115229570Z-db500e8440b844cf86467486bf2dfeb6/report.json` 以同一個樣式例外失敗。修復將分隔線的 Style 明確設為 null，避免套用選單的 MenuItem 容器樣式。

修復後報告 `artifacts/checks/desktop/20261128T115259214Z-2bbb6bfcddb340d7a58be84c3366ce28/report.json` 成功：Layout 293、Appearance 286、Language 69、Keyboard 26，加 Preflight 1，共 675 項通過；建置與 Core 763 通過。重新啟動修正版後，以原生滑鼠實際開啟並關閉「搜尋 Gmail」的右鍵與「⋯」選單，六個指令及分隔線正常呈現，程式持續執行；未變更動作設定。保留動作列設定頁供使用者試用。

### 2026-11-30 AI 改寫對照區按鈕

原文複製改為直接點擊圖示，成功時短暫顯示勾號。「標示差異」提供固定標籤和選取外觀，可由 UI Automation 切換。指令詳情改用版本資訊旁的圖示。兩欄欄頭與正文起點對齊，窄窗保留至少 100 DIP 的結果閱讀高度。已檢視 `artifacts/ai-panel/reading-first-result.png`、`reading-polished-stacked.png` 和 `reading-differences.png`。

Release 建置、Core 768、桌面預檢 1 和 AiPanel 331 項通過，報告為 `artifacts/checks/desktop/20261130T121157141Z-8cf46a5dd41040d9a6cda525c443b823/report.json`。同一來源的 Language 69 與 OcrActions 91 項通過，見 `artifacts/checks/desktop/20261130T120950063Z-f002d60c2a654cca9d92920fe6662d37/report.json`。該次 AiPanel 在最初原生選字未顯示工具列時停止，後續標準套件重跑通過。完整桌面 Release、第三方應用與實體混合 DPI 尚未驗證。

### 2026-11-30 AI 改寫執行狀態

執行中以輸入框下方的狀態列顯示正在改寫或指令名稱。該列取代原本的指令橫列，輸入框顯示唯讀，原文與上一版仍可讀取和複製。停止後立即恢復編輯並保留草稿與結果。服務失敗時，同一處顯示原因及「重試」。

Release 建置與桌面預檢通過，AiPanel 334、Language 69、OcrActions 91 項通過，零失敗、零略過。報告為 `artifacts/checks/desktop/20261130T132326601Z-1172681a661a478f86148468aef0460a/report.json`。驗證涵蓋等待時維持閱讀位置與防止重複送出、停止時不等待服務、舊回應不覆蓋後續狀態，以及從原本來源重試。已檢視 `artifacts/ai-panel/rewrite-running.png`、`rewrite-stopped.png`、`rewrite-failed.png`。首次使用者盲測、實體混合 DPI 與完整桌面 Release 尚未驗證。
