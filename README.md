# 時景 ChronoWall 0.3.1

Windows 11 x64 主螢幕動態桌布，繁體中文介面。此為可安裝的預覽版，尚未簽章。隨附 .NET 11 Windows Desktop 執行環境，核心功能可離線使用。

## 安裝與使用

1. 執行 [ChronoWall-0.3.1-win-x64.msi](dist/ChronoWall-0.3.1-win-x64.msi)，安裝至目前使用者的 `%LOCALAPPDATA%\Programs\ChronoWall`。
2. 從開始功能表開啟 ChronoWall。在「今日」選擇台灣節慶、國際日、節氣與登入啟動偏好，按「套用桌布」啟用智慧模式。首次開啟只預覽。
3. 在「桌布庫」點選作品，可套用並固定、僅套用到今天，或加入收藏。今天限定的桌布在本機日期變動後失效。桌布庫有 49 組情境插畫動畫、一段無聲循環極光影片及一張靜態備援。
4. 「行事曆」可點選任一天預覽智慧主題與時景日題。點「套用並固定此場景」會保留該場景構圖。若要重新每日輪替，在「今日」按「套用智慧模式」。
5. 在「效能」選擇節能 8 FPS（新版預設）、15 或 30 FPS 的 2D 動畫上限，設定全螢幕和電池暫停。影片依來源幀率播放。「設定」可調整顏色、縮放及智慧桌布上的文字。
6. 關閉主視窗後常駐系統匣，雙擊圖示可喚回。暫停會保留畫面，停用會卸下桌布視窗，結束會關閉程式。需要移除時，在 Windows 設定的「已安裝的應用程式」找到 ChronoWall。

## 每日內容

- 所有月日都有一則原創日題與一個可做的小行動，2 月 29 日也有專屬內容。日題依月日固定，採用含閏日的 366 個編號。日題編號與非閏年的年內天數可能不同。
- 內建智慧動畫依日期改變山巒、光源位置及其他細節，並隨本機時間變化。一般日使用季節基底與日題。台灣及傳統節日優先於節氣，節氣優先於一般國際日。同一題材的國際日會共用對應插畫。台灣節慶、農曆節日、規則型節日、國際日及節氣可以同日呈現，按內建權重及 ID 穩定選擇。
- 2026–2035 的農曆及節氣資料由[香港天文台曆表](https://www.hko.gov.hk/tc/gts/time/conversion.htm)的 UTC+8 日期整理。事件依電腦本地民用日期比對。超出範圍，保留時景日題與季節主題，停止推算曆表事件。
- 另選錄 104 個[聯合國國際日](https://www.un.org/zh/observances/list-days-weeks)的固定日期，中文名稱使用本地譯名或簡稱。原創日題與實際節日分開顯示。行事曆不提供官方放假、補班或補假資訊。
- 內建插畫搭配楷體、明體、宋體及黑體等系統字型，視電腦已安裝的字型遞補。智慧模式呈現日期、題字和節令短句，固定模式顯示作品名稱。可從「設定」關閉題字。匯入素材與影片不另疊字。完整日題可在今日頁及月曆閱讀。
- [查看節慶實例](qa/v0.3.1/showcase.jpg) · [二十四節氣圖錄](qa/v0.3.1/terms.jpg) · [效能比較](QA.md)

## 匯入與資料保護

支援 PNG、JPEG、WebP、MP4/H.264 及 `.chronowall`。WebP 及影片解碼依賴 Windows 上可用的編解碼器。匯入會複製檔案至本機資料夾，從桌布庫刪除只移除副本。建議使用自己擁有或獲授權的作品。

設定在 `%LOCALAPPDATA%\ChronoWall\config\settings.json`，SQLite 索引與收藏在 `data\chronowall.db`。桌布副本、診斷及啟動標記分別放在同根目錄的 library、logs、recovery。解除安裝預設保留本機資料。備份請先從系統匣結束程式，再複製整個資料目錄。

本程式不重寫 Windows 桌布設定，使用 Explorer 圖示後方的獨立視窗。宿主連續失敗後保留 Windows 原桌布，在「今日」可手動重試。若開機後連續發生異常退出，會停用桌布。使用「設定 → 匯出紀錄」可取得本機診斷。

## 場景套件

將 manifest.json、預覽圖及 assets 資料夾放在 ZIP 根目錄，改副檔名為 `.chronowall`。參考 [範例套件](examples/aurora.chronowall) 和 [manifest](examples/manifest.json)。逐層以 1600 × 900 座標呈現，motion 為水平振幅、rotation 為角度、zoom 為倍率增量、opacity 為透明度、seconds 為週期秒數。支援 none、snow、rain、leaves 效果及 day_night 遮色。套件匯入後需在詳情按「套用至對應節日」才加入智慧模式。

- schema_version 為 1。scene_type 可為 layered、image、video。後兩者用 image 或 video 指定 assets 陣列中的檔名，影片 render 必須同時設定 loop 和 muted 為 true。
- theme_tags 對應事件 ID，例如 moon 中秋、dragon 端午、lantern 元宵、springfest 春節、christmas 聖誕、term24 冬至。完整清單在 src/Context.cs。
- 限制為 512 MiB、32 個項目、16 筆素材及 8 層，單張圖片上限 48 MiB 及 4000 萬像素。檔名使用英數、底線、連字號及小寫副檔名。只接受根目錄或 assets/ 一層，拒絕絕對路徑、路徑穿越、連結、可執行檔及未知欄位。

## 建置與驗證

使用 PowerShell 7、.NET SDK 11 及 WiX CLI 5.0.2。於專案根目錄執行 `./build.ps1`，可用 -Dotnet、-Wix、-Feed 指定 SDK 執行檔、WiX 執行檔及 NuGet 來源。MSI 與 SHA-256 在 dist。原創媒體與曆表已隨原始碼附上，無須重新產生。49 張插畫原始繪圖程式位於 tools/Studio.cs 與 tools/Seasons.cs，在專案根目錄執行 `dotnet run --project tools/Studio.csproj -c Release` 即可重建 assets/plates。調整設計時同步檢查 src/Design.cs 及 src/Verses.cs。若需重建其他內容，tools/dates.py 使用香港天文台英文文字表，tools/art.py 使用 Pillow 及 imageio-ffmpeg。

`ChronoWall.exe --test <測試目錄>` 使用隔離資料並短暫掛載桌布，目錄須事先放入 in.png 和 in.webp。請使用空白測試資料夾，測試輸出會覆寫同名檔案。詳細結果見 [QA 紀錄](QA.md)。
