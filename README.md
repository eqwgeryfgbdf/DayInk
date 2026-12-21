<div align="center">

# 時景 DayInk

**隨節氣與節慶換景的 Windows 11 水彩動態桌布**

Watercolor live wallpapers for Windows 11, timed to the seasons and solar terms.

<p>
  <img src="https://img.shields.io/badge/version-0.8.0%20preview-0B7A66" alt="版本 0.8.0 預覽版">
  <img src="https://img.shields.io/badge/Windows%2011-x64-0B7A66" alt="Windows 11 x64">
  <img src="https://img.shields.io/badge/.NET%2011-WPF-0B7A66" alt=".NET 11 WPF">
  <img src="https://img.shields.io/badge/language-%E7%B9%81%20%7C%20%E7%AE%80%20%7C%20EN-0B7A66" alt="繁體中文、簡體中文、英文">
</p>

[官網與四季預覽](https://eqwgeryfgbdf.github.io/DayInk/) · [下載安裝檔](https://github.com/eqwgeryfgbdf/DayInk/releases/tag/v0.8.0) · [QA 紀錄](QA.md)

</div>

<table>
<tr><td width="33%"><img src="docs/images/term01-640.webp" alt="小寒：雪中紅梅與綠繡眼"></td><td width="33%"><img src="docs/images/term04-640.webp" alt="雨水：湖畔紅色紙傘"></td><td width="33%"><img src="docs/images/term12-640.webp" alt="夏至：陽光下的海岸"></td></tr>
<tr><td width="33%"><img src="docs/images/term18-640.webp" alt="秋分：楓樹與湖上小舟"></td><td width="33%"><img src="docs/images/term23-640.webp" alt="大雪：月夜雪屋"></td><td width="33%"><img src="docs/images/moon-640.webp" alt="中秋：賞月的兔子"></td></tr>
</table>

## 特色

| | |
| --- | --- |
| **依日期換景** | 二十四節氣、常見節慶與國際日自動對應主題，每天都有一則原創日題。 |
| **49 組插畫動畫** | 每組都有水彩與幾何兩種畫風，另附一段循環極光影片。 |
| **四級動態** | 靜止、8、15、30 FPS，可在全螢幕或使用電池時暫停。 |
| **本機運作** | 核心功能可離線使用，播放與換日不呼叫 AI 服務。 |
| **可匯入素材** | 支援 PNG、JPEG、WebP、MP4 與 `.dayink` 場景套件。 |

> [!NOTE]
> 0.8.0 是可安裝的預覽版，安裝檔尚未簽章。已隨附 .NET 11 Windows Desktop 執行環境。

**目錄**：[安裝與使用](#安裝與使用) · [從舊版升級](#從舊版升級) · [切換語言](#切換語言) · [瀏覽與預覽](#瀏覽與預覽) · [每日內容](#每日內容) · [匯入與資料保護](#匯入與資料保護) · [場景套件](#場景套件) · [建置與驗證](#建置與驗證)

## 安裝與使用

1. 執行 [DayInk-0.8.0-win-x64.msi](https://github.com/eqwgeryfgbdf/DayInk/releases/download/v0.8.0/DayInk-0.8.0-win-x64.msi)，安裝至目前使用者的 `%LOCALAPPDATA%\Programs\DayInk`。
2. 從開始功能表開啟 DayInk。在「今日」依喜好勾選「常見節慶」、「國際日」、「二十四節氣」及「登入時啟動」，按「套用桌布」啟用智慧模式。首次開啟只預覽。
3. 在「桌布庫」點選作品，可套用並固定、僅套用到今天，或加入收藏。今天限定的桌布在本機日期變動後失效。桌布庫有 49 組情境插畫動畫、一段無聲循環極光影片及一張靜態備援。
4. 「行事曆」可點選任一天預覽智慧主題。點「套用並固定此場景」會保留該場景構圖。若要重新每日輪替，在「今日」按「套用智慧模式」。
5. 在「效能 → 播放模式」選擇靜止、節能 8 FPS（預設）、均衡 15 FPS 或細緻 30 FPS。可另外設定全螢幕和電池暫停。「設定」可調整顏色、縮放及智慧桌布上的文字。
6. 關閉主視窗後常駐系統匣，雙擊圖示可喚回。暫停會保留畫面，停用會卸下桌布視窗，結束會關閉程式。需要移除時，在 Windows 設定的「已安裝的應用程式」找到 DayInk。

## 從舊版升級

先從系統匣結束舊版，再執行新版 MSI。SeasonWisp 和 ChronoWall 已更名為 DayInk，中文名稱仍為「時景」。安裝程式沿用舊版升級識別碼。

首次啟動時，若尚未建立 `%LOCALAPPDATA%\DayInk`，程式會先尋找 `%LOCALAPPDATA%\SeasonWisp\data\seasonwisp.db`，再尋找 `%LOCALAPPDATA%\ChronoWall\data\chronowall.db`。找到後會複製資料庫、設定和匯入的桌布，並調整圖片、預覽和圖層的檔案路徑。舊資料夾會保留，請預留一份桌布庫所需的磁碟空間。已建立的新資料夾不會被覆寫。

## 切換語言

按 `Ctrl+5` 開啟設定，在第一列選擇語言。切換後立即生效，重新開啟程式仍會保留選擇。首次使用或從沒有語言設定的版本升級時，預設為繁體中文。

| 語言 | 設定位置 | 畫面範例 |
| --- | --- | --- |
| 繁體中文 | 設定 → 外觀與桌布 → 語言 | [設定](qa/v0.8.0/settings.png) |
| 简体中文 | 设置 → 外观与壁纸 → 语言 | [设置](qa/v0.8.0/zh-Hans-settings.png) · [今天](qa/v0.8.0/zh-Hans-today.png) |
| English | Settings → Appearance & wallpaper → Language | [Settings](qa/v0.8.0/en-settings.png) · [Today](qa/v0.8.0/en-today.png) · [Calendar](qa/v0.8.0/en-calendar.png) |

介面、系統匣選單、日期格式、內建作品名稱、節日、日題與桌布題字會隨語言切換。可用目前語言搜尋作品，例如「驚蟄」、「惊蛰」或「Awakening of Insects」。英文月曆部分格子使用簡稱，滑鼠移到日期上或選取日期可查看完整名稱。使用者匯入的作品名稱、收藏、節日日期與排程不變。Windows 原生對話框的按鈕可能沿用系統語言。

## 瀏覽與預覽

![淺色首頁與桌布預覽](qa/v0.8.0/today.png)

- 左側依序為「今日」、「桌布庫」、「行事曆」、「效能」和「設定」。按 `Ctrl+1` 到 `Ctrl+5` 可切換頁面。播放狀態可在「效能」查看。
- 「今日」與[作品詳情](qa/v0.8.0/detail.png)的右上角可收藏或全螢幕預覽。按 `Esc` 離開預覽。單純預覽不會變更桌布。
- 桌布庫能依名稱、作者或標籤搜尋，也能搭配分類與收藏篩選。搜尋框內按 `Esc` 清除文字。從詳情返回時，會保留搜尋、分類和捲動位置。
- [行事曆](qa/v0.8.0/calendar.png)在[窄視窗](qa/v0.8.0/compact-calendar.png)以圓點提示節日與節氣。選取日期後，右側會列出當天的節日、節氣或插畫主題及對應桌布。
- 「設定 → 介面外觀」可跟隨系統，或指定淺色與深色。可先查看[深色首頁](qa/v0.8.0/dark.png)與[深色桌布庫](qa/v0.8.0/dark-gallery.png)。

## 切換水彩與幾何插畫

在「設定 → 內建桌布畫風」選擇「水彩插畫」（預設）或「幾何插畫」。也可從桌布庫的單張作品詳情切換。選擇會立即套用到全部 49 款內建插畫並儲存。匯入素材、影片和靜態備援不受影響。

- 水彩版採用 49 張預先生成的原畫，光暈、薄霧、花瓣、雨雪、水面反光和煙火由程式依主題分層繪製。原畫中的山林、建築、船和人物保持原姿。播放及換日均在本機完成，不呼叫 AI 服務。讀不到水彩圖時回到同主題的幾何版。
- 幾何版保留原有透明圖層與動畫。兩種畫風都使用「林間微光」、無特定地標的河畔與煙花場景。首頁、行事曆及桌布題字共用同一個主題名稱。例如 2 月 28 日顯示「白鴿與橄欖枝」，10 月 10 日顯示「煙花映城」，12 月 14 日顯示「林間微光」。
- 智慧模式保留 104 個國際日的日期與插畫排程，其中 10 個日期以作品名稱顯示，行事曆將這些作品標為「插畫主題」。
- [設定畫面](qa/v0.8.0/settings.png) · [桌布庫](qa/v0.8.0/gallery.png) · [水彩插畫生成提示](docs/WATERCOLOR-PROMPTS.md)

### 題字選用

| 題材 | 標題字型與 Adobe Fonts 目錄 | 原始發行 |
| --- | --- | --- |
| 梅花、紙傘、元宵與櫻花 | [LXGW WenKai TC Regular](https://fonts.adobe.com/fonts/lxgw-wenkai-tc) | [霞鶩文楷 TC](https://github.com/lxgw/LxgwWenkaiTC/releases/tag/v1.530) |
| 山景、月色與書頁 | [Source Han Serif TC Regular](https://fonts.adobe.com/fonts/source-han-serif-traditional-chinese) | [思源宋體](https://github.com/adobe-fonts/source-han-serif) |
| 城市、煙花與星際 | [Source Han Sans TC Bold](https://fonts.adobe.com/fonts/source-han-sans-cjk-traditional-chinese) | [思源黑體](https://github.com/adobe-fonts/source-han-sans) |

作品使用上游公開的三款原始字檔。各自的著作權及 [SIL Open Font License 1.1](https://openfontlicense.org/open-font-license-official-text/) 隨附於 [assets/fonts](assets/fonts)。不需要 Adobe 帳號或將字型裝入 Windows。若字型未能載入，中文改用微軟正黑體 UI。短句以思源宋體排版，印章用文楷。

## 選擇背景的動態程度

49 款內建插畫都有自己的靜態構圖。四個級別保留相同的底圖材質和解析度，依播放模式調整動作。例如「雨水」的紙傘、遠亭與湖面在四個級別都看得到。

| 播放模式 | 畫面 |
| --- | --- |
| 靜止 | 水珠和水紋有固定位置，光影全天一致。智慧模式跨日會更新每日內容。 |
| 節能 8 FPS | 疏雨和水紋持續變化。 |
| 均衡 15 FPS | 增加水滴和漣漪，遠處的霧氣更有層次。 |
| 細緻 30 FPS | 雨絲更密，水彩版另有飄落的花瓣。 |

要長期靜止，可在「效能」直接選擇，也能從系統匣切換。舊版「低動態模式」會沿用為「靜止」。從「今日」、「效能」或系統匣按「恢復動態」，會回到上次使用的動態級別。全螢幕和電池暫停設定仍有效。

暫時想停在某一刻時，使用「暫停」。選「靜止」會重新顯示該作品的專屬構圖。「套用並固定」只決定要顯示哪一款，跨日不換作品。「僅套用到今天」於午夜恢復智慧選圖，保留播放模式。連續兩天可能共用同款插畫，題字與構圖會依日期更新。

桌布庫縮圖固定顯示靜態姿態，視窗預覽最高 15 FPS。影片在動態模式使用來源幀率，靜止時優先使用封面，沒有封面時停在開頭。匯入的分層套件沿用其原始動畫設定。

[節氣圖錄](qa/v0.5.0/terms.jpg) · [其他 25 款](qa/v0.5.0/occasions.jpg) · [逐格對照](qa/v0.5.0/motion.jpg) · [直向範例](qa/v0.5.0/term04-360.png) · [效能設定](qa/v0.8.0/performance.png)

## 每日內容

- 所有月日都有一則原創日題與一個可做的小行動，2 月 29 日也有專屬內容。日題依月日固定，採用含閏日的 366 個編號。日題編號與非閏年的年內天數可能不同。
- 智慧桌布會依日期調整構圖。動態播放時還會依電腦時間疊加夕照和夜色。一般日使用季節基底與日題。常見節慶優先於節氣，節氣優先於一般國際日。同一天有多個主題時，行事曆會全部列出，智慧模式依內建權重與 ID 選擇桌布。
- 2026–2035 的農曆及節氣資料由[香港天文台曆表](https://www.hko.gov.hk/tc/gts/time/conversion.htm)的 UTC+8 日期整理。事件依電腦本地民用日期比對。超出範圍，保留時景日題與季節主題，停止推算曆表事件。
- 國際日的日期參考[聯合國國際日清單](https://www.un.org/zh/observances/list-days-weeks)。各地慶祝日期可能不同，系統地區設定不會改變內建節日日期。行事曆不提供官方放假、補班或補假資訊。
- 智慧模式呈現日期、題字和節令短句，固定模式顯示作品名稱。可從「設定」關閉題字。匯入素材與影片不另疊字。
- [查看節慶實例](qa/v0.5.0/showcase.jpg) · [二十四節氣圖錄](qa/v0.5.0/terms.jpg) · [效能比較](QA.md)

## 匯入與資料保護

支援 PNG、JPEG、WebP、MP4/H.264 及 `.dayink`，也可匯入舊版 `.seasonwisp` 和 `.chronowall` 套件。WebP 及影片解碼依賴 Windows 上可用的編解碼器。匯入會複製檔案至本機資料夾，從桌布庫刪除只移除副本。建議使用自己擁有或獲授權的作品。

設定在 `%LOCALAPPDATA%\DayInk\config\settings.json`，SQLite 索引與收藏在 `data\dayink.db`。桌布副本、診斷及啟動標記分別放在同根目錄的 library、logs、recovery。解除安裝預設保留本機資料。備份請先從系統匣結束程式，再複製整個資料目錄。

本程式不重寫 Windows 桌布設定，使用 Explorer 圖示後方的獨立視窗。宿主連續失敗後保留 Windows 原桌布，在「今日」可手動重試。若開機後連續發生異常退出，會停用桌布。使用「設定 → 匯出紀錄」可取得本機診斷。

## 場景套件

將 manifest.json、預覽圖及 assets 資料夾放在 ZIP 根目錄，改副檔名為 `.dayink`。參考 [範例套件](examples/aurora.dayink) 和 [manifest](examples/manifest.json)。逐層以 1600 × 900 座標呈現，motion 為水平振幅、rotation 為角度、zoom 為倍率增量、opacity 為透明度、seconds 為週期秒數。支援 none、snow、rain、leaves 效果及 day_night 遮色。套件匯入後需在詳情按「套用至對應節日」才加入智慧模式。

- schema_version 為 1。scene_type 可為 layered、image、video。後兩者用 image 或 video 指定 assets 陣列中的檔名，影片 render 必須同時設定 loop 和 muted 為 true。
- theme_tags 對應事件 ID，例如 moon 中秋、dragon 端午、lantern 元宵、springfest 春節、christmas 聖誕、term24 冬至。完整清單在 src/Context.cs。
- 限制為 512 MiB、32 個項目、16 筆素材及 8 層，單張圖片上限 48 MiB 及 4000 萬像素。檔名使用英數、底線、連字號及小寫副檔名。只接受根目錄或 assets/ 一層，拒絕絕對路徑、路徑穿越、連結、可執行檔及未知欄位。

## 建置與驗證

主程式專案為 [DayInk.csproj](src/DayInk.csproj)。使用 PowerShell 7、.NET SDK 11 及 WiX CLI 5.0.2。於專案根目錄執行 `./build.ps1`，可用 -Dotnet、-Wix、-Feed 指定 SDK 執行檔、WiX 執行檔及 NuGet 來源。MSI 與 SHA-256 在 dist。媒體、字型與曆表已隨原始碼附上。水彩原圖位於 assets/paintings，動效在 src/Watercolor.cs。幾何版繪圖程式位於 tools 的 Studio、Seasons、Details、Landscape 和 Parts。從專案根目錄執行 `dotnet run --project tools/Studio.csproj -c Release` 重建 assets/plates 與 assets/parts。末尾加上 `-- term04` 可只產生「雨水」。透明圖層檔名含作品編號、物件序號與座標。改動圖層邊界後請核對同一物件是否留下舊座標檔，建置時會檢查重複圖層。調整設計時同步檢查 src/Design.cs 及 src/Verses.cs。若需重建其他內容，tools/dates.py 使用香港天文台英文文字表，tools/art.py 使用 Pillow 及 imageio-ffmpeg。

翻譯資源隨程式離線提供。`assets/strings.tsv` 前三欄依序為繁體中文原文、簡體中文及英文，選填的第四欄是英文月曆簡稱。`assets/topics.txt`、`assets/topics.zh-Hans.txt` 和 `assets/topics.en.txt` 依閏年日期排列，每份 366 行，每行以「／」分隔標題及短句。

`DayInk.exe --ui <測試目錄>` 使用模擬日期與隔離資料，檢查曆表、日題、題字及舊版偏好，並在螢幕外繪製五頁、測試操作及輸出截圖與 test.txt。請指定已建立的空白目錄。

`DayInk.exe --test <測試目錄>` 使用隔離資料並短暫掛載桌布，目錄須事先放入 in.png 和 in.webp。請使用空白測試資料夾，測試輸出會覆寫同名檔案。詳細結果見 [QA 紀錄](QA.md)。

`--proof` 與 `--matrix` 接受已存在的輸出目錄。前者輸出靜態圖錄，後者在 WPF 離屏繪製兩種畫風的四種模式，驗證動作、循環與排版。使用 `tools/sweep.ps1 -Exe <程式路徑> -OutDir <測試目錄>` 會將七款背景依序掛載在主螢幕，測試期間可看見桌布更換。這些測試使用獨立資料目錄。
