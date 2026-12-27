<p align="center">
  <img src="logo.png" alt="STORM RETROARCH" width="128" height="128"/>
</p>

<h1 align="center">STORM RETROARCH</h1>

<p align="center">
  <img src="https://img.shields.io/badge/%D0%9F%D0%BB%D0%B0%D1%82%D1%84%D0%BE%D1%80%D0%BC%D1%8B-Windows_%7C_Android-06b6d4?style=for-the-badge" alt="Платформы Windows | Android"/>
  <img src="https://img.shields.io/badge/%D0%AF%D0%B4%D1%80%D0%B0_Libretro-360_%D1%8F%D0%B4%D0%B5%D1%80_%2860%2B_%D1%81%D0%B8%D1%81%D1%82%D0%B5%D0%BC%29-8b5cf6?style=for-the-badge" alt="Ядра Libretro 360 ядер (60+ систем)"/>
  <img src="https://img.shields.io/badge/Desktop-C%23_%7C_.NET_WPF_%7C_SkiaSharp-3b82f6?style=for-the-badge&logo=dotnet&logoColor=white" alt="Desktop C# | .NET WPF | SkiaSharp"/>
  <img src="https://img.shields.io/badge/Android-Kotlin_%7C_Jetpack_Compose-10b981?style=for-the-badge&logo=kotlin&logoColor=white" alt="Android Kotlin | Jetpack Compose"/>
  <img src="https://img.shields.io/badge/%D0%93%D1%80%D0%B0%D1%84%D0%B8%D0%BA%D0%B0-Vulkan_%7C_D3D12_%7C_GLES_%7C_librashader-f97316?style=for-the-badge" alt="Графика Vulkan | D3D12 | GLES | librashader"/>
  <img src="https://img.shields.io/badge/%D0%A7%D0%B8%D1%82%D1%8B_%D0%B8_%D1%80%D0%B0%D0%BC%D0%BA%D0%B8-26_800%2B_%D1%87%D0%B8%D1%82%D0%BE%D0%B2_%7C_Mega_Bezel-ec4899?style=for-the-badge" alt="Читы и рамки 26 800+ читов | Mega Bezel"/>
</p>

## Описание

**STORM RETROARCH** - кроссплатформенный фронтенд и мультисистемный эмулятор на базе Libretro API для Windows Desktop и Android Mobile без рекламы, подписок и телеметрии. Обе редакции используют единый формат сохранений (`.srm`) и быстрых состояний (`.state`), поддерживают автоматическую загрузку 360 ядер из официального Buildbot Libretro в 1 клик, проверку системных BIOS по MD5, базу из 26 800+ читов со встроенным сканером оперативной памяти, шейдеры `librashader`, апскейлинг AMD FSR и рамки HSM Mega Bezel / Duimon. На десктопе клиент построен на .NET WPF, SkiaSharp, SDL2 и OpenTK с поддержкой Drag-and-Drop (с обходом UIPI) и Close-to-Tray, а мобильная редакция на Kotlin и Jetpack Compose предлагает мультитач-оверлей до 10 касаний, открытый каталог `/storage/emulated/0/STORM RETROARCH/`, интеграцию с Android Game Mode API и адаптивный интерфейс с 9 темами, 13 акцентами, 10 шрифтами и поддержкой 11 языков.

## Происхождение и форки

Единая кроссплатформенная экосистема эмуляции на базе Libretro API для Windows Desktop и Android Mobile с общими сохранениями, быстрыми состояниями и автоматическим управлением ядрами, биосами, читами и шейдерами.

## Описание технологического стека

- **Ядра и эмуляция**: Libretro API, 360 динамически загружаемых ядер Libretro (`.dll` на Windows, `.so` на Android).
- **Windows Desktop**: C#, .NET Desktop (WPF), SkiaSharp, SDL2, OpenTK, System.Text.Json.
- **Android Mobile**: Kotlin, Jetpack Compose, Android Game Mode API, Samsung Game Booster, Google Oboe.
- **Графика и шейдеры**: Vulkan, Direct3D 11/12, OpenGL ES 3.2, AMD FidelityFX FSR (EASU / RCAS), librashader, glslang, SPIRV-Cross, Slang Shaders, HSM Mega Bezel и Duimon.
- **Звук и DSP**: Google Oboe, Cubeb, WASAPI, AudioTrack Low-Latency, Xiph Opus и WSOLA DSP.
- **Архивы и онлайн-сервисы**: Zstandard, LZ4, SharpCompress, RetroAchievements, мультиплеер-релей, база читов Libretro Cheats и Libretro Thumbnails.

## Ключевые возможности

- **Каталог из 360 ядер Libretro и 60+ платформ**: строгая фильтрация ядер по системе и автоматическая докачка `.dll` / `.so` с официального Buildbot Libretro в 1 клик прямо при запуске игры или через менеджер ядер.
- **База из 26 800+ читов и Live RAM Scanner**: загрузка каталога Libretro Cheats, автоматическое сопоставление `.cht` с играми и живой сканер оперативной памяти (8 / 16 / 32-bit) с поиском точных и изменившихся значений, прямой записью и заморозкой адресов.
- **Графика, высокая герцовка и нулевая задержка**: рендеринг через Vulkan, Direct3D 11/12 и OpenGL ES 3.2, апскейлинг AMD FidelityFX FSR (EASU / RCAS), шейдеры `librashader` (`CRT Scanlines`, `LCD Grid`, `Pixel-Perfect`), поддержка 90 / 120 / 240 Гц и VRR (`G-Sync` / `FreeSync`), предиктивные кадры (Run-Ahead) и перемотка назад (Rewind).
- **Рамки HSM Mega Bezel / Duimon и менеджер BIOS**: проверка системных дампов BIOS по контрольной сумме MD5 и онлайн-установка коллекций HSM Mega Bezel, Duimon Mega Bezel и мобильных пресетов Duimon Mobile Lite.
- **Профили геймпадов, ИИ-помощник и RetroAchievements**: база аппаратных контроллеров с визуальным рендером кнопок, автоматические профили ввода, поддержка достижений RetroAchievements, ИИ-подсказки прохождения, онлайн-релей и генератор многодисковых плейлистов `.m3u`.
- **Сенсорный геймпад и Game Mode API (Android)**: мультитач до 10 касаний со скольжением по диагоналям крестовины, настраиваемые раскладки (двойные стики и 6-кнопочный аркадный режим), автоскрытие оверлея при подключении USB/Bluetooth-контроллера и оптимизация Samsung Game Booster.
- **Региональные обложки, умные коллекции и открытая структура данных**: загрузка боксартов (JP, US, EU, WORLD), выделение русских переводов (`MOD - M. RUS`), умные подборки и единая открытая папка данных (`roms`, `cores`, `saves`, `states`, `system`, `cheats`, `shaders`, `bezels`, `thumbnails`).
- **Тонкая настройка и оформление**: 9 визуальных тем (`MIDNIGHT` по умолчанию), 13 цветовых акцентов, 10 шрифтов, 11 языков с автоопределением, настройка аудио DSP (WSOLA, WASAPI, AudioTrack, Google Oboe, Cubeb) и горячие клавиши Windows (`Esc` пауза, `F5`/`F8` быстрые состояния, `F11` полный экран).

## Поддерживаемые платформы и форматы

- **8 / 16-битные домашние консоли**: NES, SNES, Sega Genesis / Mega Drive, PC Engine и Atari 2600 / 5200 / 7800 с автоподбором ядер, сохранениями `.srm`, состояниями `.state` и читами `.cht`.
- **Портативные системы**: Game Boy, Game Boy Color, Game Boy Advance, Nintendo DS, Nintendo 3DS и PSP с адаптивными раскладками и 10-пальцевым мультитач-оверлеем на Android.
- **3D и CD-консоли**: PlayStation 1, PlayStation 2, Nintendo 64, Dreamcast, Sega Saturn и GameCube / Wii с генератором многодисковых плейлистов `.m3u` и проверкой BIOS по MD5.
- **Аркадные автоматы и классические ПК**: Arcade (FBNeo / MAME), MS-DOS и ретро-компьютеры с региональными обложками (JP, US, EU, WORLD) и умными коллекциями.
- **Целевые ОС и редакции**: Windows 10/11 (x64) в форматах системного установщика и портативного клиента, а также Android Mobile с открытой папкой `/storage/emulated/0/STORM RETROARCH/`.

## Установка и запуск

- **Установщик Windows (`Setup.exe`)**: скачайте подписанный установщик `Setup.exe` со страницы релизов GitHub и следуйте мастеру установки для интеграции клиента в систему Windows 10/11 (x64).
- **Портативная сборка Windows (`Portable.zip`)**: распакуйте архив `Portable.zip` в удобную папку и запустите `STORM RETROARCH.exe` (поддерживаются портативный режим, Close-to-Tray и Drag-and-Drop файлов).
- **Мобильная версия Android (`.apk`)**: установите универсальный пакет `.apk` на устройство Android, предоставьте доступ к хранилищу для папки `/storage/emulated/0/STORM RETROARCH/` и запустите игру для автодокачки ядра `.so`.
- **Сборка из исходного кода**: клонируйте репозиторий, выполните `dotnet publish StormRetroArch.csproj -c Release -r win-x64 --self-contained true -m:2 /nr:false` для Windows Desktop или `cd android && ./gradlew :app:assembleRelease --max-workers=2 -Dorg.gradle.priority=low` для Android.

## Благодарности

- **Libretro и RetroArch Team**: кроссплатформенный интерфейс Libretro API, инфраструктура Buildbot, база читов и коллекция Libretro Thumbnails.
- **Разработчики ядер Libretro**: открытые реализации эмуляторов игровых консолей, портативных систем, аркадных автоматов и классических ПК для 60+ платформ.
- **HSM Mega Bezel и Duimon**: декоративные рамки с отражениями, коллекции HyperspaceMadness и мобильные пресеты Duimon Mobile Lite.
- **librashader, glslang, SPIRV-Cross и Slang Shaders**: компиляция и исполнение многопроходных шейдеров CRT, LCD и постобработки.
- **AMD FidelityFX Super Resolution (FSR)**: алгоритмы пространственного масштабирования EASU и повышения резкости RCAS.
- **SkiaSharp, .NET Desktop (WPF), Jetpack Compose, SDL2 и OpenTK**: фреймворки интерфейса, 2D/3D-рендеринг и унифицированная обработка геймпадов.
- **Google Oboe, Cubeb и Xiph Opus / WSOLA DSP**: низколатентный вывод звука и цифровая обработка аудиопотока.
- **Zstandard, LZ4, SharpCompress и System.Text.Json**: быстрая распаковка архивов, сжатие состояний и работа с метаданными.

## Локализация и описание на 16 языках

<details>
<summary><strong>Deutsch</strong></summary>

<div>

****Plattformübergreifendes Libretro-Frontend für Windows und Android mit 360 Kernen, 26.800+ Cheats und Mega Bezel.****

- Katalog mit 360 Libretro-Kernen für über 60 Plattformen und automatischem 1-Klick-Download.
- Datenbank mit über 26.800 Cheats und Live-RAM-Scanner (8/16/32-Bit) zum Schreiben und Einfrieren von Adressen.
- Vulkan, Direct3D 11/12 und OpenGL ES 3.2 mit AMD FSR, librashader, VRR-Unterstützung, Run-Ahead und Rewind.
- HSM Mega Bezel und Duimon Rahmen, MD5-BIOS-Prüfung, .m3u-Playlists, regionale Cover und RetroAchievements.
- 10-Punkt-Multitouch-Gamepad und Game Mode API unter Android sowie einheitliche .srm/.state-Dateien für Desktop und Mobil.

Laden Sie Setup.exe oder Portable.zip für Windows bzw. die .apk für Android aus den Releases herunter oder kompilieren Sie per dotnet publish und Gradle.

</div>

</details>

<details>
<summary><strong>English</strong></summary>

<div>

****Cross-platform Libretro frontend for Windows and Android with 360 cores, 26,800+ cheats, shaders, and Mega Bezel frames.****

- Catalog of 360 Libretro cores across 60+ platforms with automatic 1-click Buildbot core downloads.
- Database of 26,800+ cheats paired with a native 8/16/32-bit Live RAM Scanner to search, edit, and freeze addresses.
- Vulkan, Direct3D 11/12, and OpenGL ES 3.2 rendering with AMD FSR, librashader shaders, VRR, Run-Ahead, and Rewind.
- HSM Mega Bezel and Duimon bezels, MD5 BIOS verification, .m3u multi-disc playlists, regional covers, and RetroAchievements.
- Android 10-point multitouch overlay with Game Mode API and shared .srm / .state saves across Windows and Android.

Download Setup.exe or Portable.zip for Windows, or the .apk for Android from Releases, or build from source with dotnet publish and Gradle.

</div>

</details>

<details>
<summary><strong>Español</strong></summary>

<div>

****Frontend Libretro multiplataforma para Windows y Android con 360 núcleos, más de 26.800 trucos y marcos Mega Bezel.****

- Catálogo de 360 núcleos Libretro para más de 60 plataformas con descarga automática en 1 clic.
- Base de más de 26.800 trucos y escáner de memoria RAM en vivo (8/16/32 bits) con congelación de direcciones.
- Renderizado Vulkan, Direct3D 11/12 y OpenGL ES 3.2 con AMD FSR, librashader, VRR, Run-Ahead y Rewind.
- Marcos HSM Mega Bezel y Duimon, verificación BIOS por MD5, listas .m3u, carátulas regionales y RetroAchievements.
- Controles multitáctiles de hasta 10 toques en Android, Game Mode API y guardados compartidos .srm y .state.

Descarga Setup.exe o Portable.zip para Windows o el paquete .apk para Android desde Releases, o compila desde el código fuente con dotnet y Gradle.

</div>

</details>

<details>
<summary><strong>Français</strong></summary>

<div>

****Interface Libretro multiplateforme pour Windows et Android avec 360 cœurs, plus de 26 800 codes et Mega Bezel.****

- Catalogue de 360 cœurs Libretro pour plus de 60 plateformes avec téléchargement automatique en 1 clic.
- Base de plus de 26 800 codes de triche et scanner RAM en direct (8/16/32 bits) avec gel d'adresses.
- Rendu Vulkan, Direct3D 11/12 et OpenGL ES 3.2 avec AMD FSR, librashader, VRR, Run-Ahead et Rewind.
- Bordures HSM Mega Bezel et Duimon, vérification BIOS MD5, listes .m3u, jaquettes régionales et RetroAchievements.
- Overlay tactile 10 points et Game Mode API sur Android avec sauvegardes unifiées .srm et .state.

Téléchargez Setup.exe ou Portable.zip pour Windows ou le fichier .apk pour Android depuis les Releases, ou compilez via dotnet publish et Gradle.

</div>

</details>

<details>
<summary><strong>Italiano</strong></summary>

<div>

****Frontend Libretro multipiattaforma per Windows e Android con 360 core, oltre 26.800 trucchi e cornici Mega Bezel.****

- Catalogo di 360 core Libretro per oltre 60 piattaforme con download automatico in 1 clic.
- Database con oltre 26.800 trucchi e scanner RAM dal vivo (8/16/32-bit) per modifica e blocco degli indirizzi.
- Rendering Vulkan, Direct3D 11/12 e OpenGL ES 3.2 con AMD FSR, librashader, VRR, Run-Ahead e Rewind.
- Cornici HSM Mega Bezel e Duimon, verifica BIOS MD5, playlist .m3u, copertine regionali e RetroAchievements.
- Controlli multitouch fino a 10 tocchi su Android, Game Mode API e salvataggi unificati .srm e .state.

Scarica Setup.exe o Portable.zip per Windows oppure il pacchetto .apk per Android dalle Release, o compila dai sorgenti con dotnet e Gradle.

</div>

</details>

<details>
<summary><strong>Português (Brasil)</strong></summary>

<div>

****Frontend Libretro multiplataforma para Windows e Android com 360 núcleos, mais de 26.800 códigos e molduras Mega Bezel.****

- Catálogo com 360 núcleos Libretro para mais de 60 plataformas com download automático em 1 clique.
- Banco com mais de 26.800 códigos e scanner de memória RAM ao vivo (8/16/32 bits) com congelamento de endereços.
- Renderização Vulkan, Direct3D 11/12 e OpenGL ES 3.2 com AMD FSR, librashader, VRR, Run-Ahead e Rewind.
- Molduras HSM Mega Bezel e Duimon, verificação de BIOS via MD5, playlists .m3u, capas regionais e RetroAchievements.
- Controles multitoque de até 10 pontos no Android, Game Mode API e saves compartilhados .srm e .state.

Baixe Setup.exe ou Portable.zip para Windows ou o arquivo .apk para Android em Releases, ou compile com dotnet publish e Gradle.

</div>

</details>

<details>
<summary><strong>Tiếng Việt</strong></summary>

<div>

****Giao diện Libretro đa nền tảng cho Windows và Android với 360 lõi, hơn 26.800 cheat và khung viền Mega Bezel.****

- Danh mục 360 lõi Libretro cho hơn 60 hệ máy với tính năng tự động tải về chỉ bằng 1 cú nhấp.
- Kho hơn 26.800 mã cheat cùng trình quét RAM trực tiếp (8/16/32-bit) hỗ trợ ghi và đóng băng địa chỉ.
- Đồ họa Vulkan, Direct3D 11/12 và OpenGL ES 3.2 kết hợp AMD FSR, librashader, VRR, Run-Ahead và Rewind.
- Khung viền HSM Mega Bezel / Duimon, kiểm tra BIOS bằng MD5, danh sách .m3u và RetroAchievements.
- Tay cầm cảm ứng đa điểm 10 ngón trên Android, Game Mode API và định dạng lưu .srm / .state dùng chung.

Tải Setup.exe hoặc Portable.zip cho Windows hay tệp .apk cho Android tại mục Releases, hoặc biên dịch từ mã nguồn bằng dotnet và Gradle.

</div>

</details>

<details>
<summary><strong>Беларуская</strong></summary>

<div>

****Кросплатформавы фронтэнд і эмулятар Libretro для Windows і Android з 360 ядрамі, 26 800+ чытамі і шэйдарамі.****

- Каталог з 360 ядраў Libretro для 60+ платформаў з аўтаматычнай загрузкай у 1 клік.
- База на 26 800+ чытаў і жывы сканер аператыўнай памяці (8 / 16 / 32-bit) з замарозкай адрасоў.
- Графіка Vulkan, Direct3D 11/12 і OpenGL ES 3.2, апскейлінг AMD FSR, шэйдары librashader і Run-Ahead.
- Рамкі HSM Mega Bezel / Duimon, праверка BIOS па MD5, плэйлісты .m3u і RetroAchievements.
- Сенсарны геймпад да 10 дотыкаў на Android, 9 тэм, 13 акцэнтаў і адзіны фармат .srm / .state.

Спампуйце Setup.exe або Portable.zip для Windows ці .apk для Android са старонкі рэлізаў, альбо збярыце з крыніц праз dotnet publish і Gradle.

</div>

</details>

<details>
<summary><strong>Русский</strong></summary>

<div>

****Кроссплатформенный фронтенд и эмулятор Libretro для Windows и Android с 360 ядрами, 26 800+ читами и рамками Mega Bezel.****

- Каталог из 360 ядер Libretro для 60+ платформ с автоматической загрузкой в 1 клик.
- База из 26 800+ читов и живой сканер оперативной памяти (8 / 16 / 32-bit) с заморозкой адресов.
- Рендеринг Vulkan, Direct3D 11/12 и OpenGL ES 3.2, апскейлинг AMD FSR, шейдеры librashader, VRR и Run-Ahead.
- Рамки HSM Mega Bezel / Duimon, проверка BIOS по MD5, плейлисты .m3u, региональные обложки и RetroAchievements.
- Мультитач-геймпад до 10 касаний на Android, Game Mode API и общий формат сохранений .srm / .state.

Скачайте Setup.exe или Portable.zip для Windows либо .apk для Android со страницы релизов, или соберите из исходного кода через dotnet publish и Gradle.

</div>

</details>

<details>
<summary><strong>Українська</strong></summary>

<div>

****Кросплатформний фронтенд і емулятор Libretro для Windows та Android із 360 ядрами, 26 800+ читами та рамками Mega Bezel.****

- Каталог із 360 ядер Libretro для 60+ платформ з автоматичним завантаженням в 1 клік.
- База на 26 800+ читів і живий сканер оперативної пам'яті (8 / 16 / 32-bit) із заморожуванням адрес.
- Рендеринг Vulkan, Direct3D 11/12 і OpenGL ES 3.2, апскейлінг AMD FSR, шейдери librashader, VRR і Run-Ahead.
- Рамки HSM Mega Bezel / Duimon, перевірка BIOS за MD5, плейлисти .m3u, регіональні обкладинки та RetroAchievements.
- Сенсорний геймпад до 10 дотиків на Android, Game Mode API та спільний формат збережень .srm / .state.

Завантажте Setup.exe або Portable.zip для Windows чи .apk для Android зі сторінки релізів, або зберіть із вихідного коду через dotnet publish і Gradle.

</div>

</details>

<details>
<summary><strong>اردو</strong></summary>

<div dir="rtl">

****360 کورز، 26,800+ چیٹس، شیڈرز اور Mega Bezel فریمز کے ساتھ Windows اور Android کے لیے کراس پلیٹ فارم Libretro فرنٹ اینڈ۔****

- 60 سے زائد پلیٹ فارمز کے لیے 360 Libretro کورز کا کیٹلاگ اور ایک کلک میں خودکار ڈاؤن لوڈ۔
- 26,800 سے زیادہ چیٹس کا ڈیٹا بیس اور ایڈریس فریز کرنے کی سہولت کے ساتھ لائیو RAM اسکینر۔
- Vulkan، Direct3D 11/12 اور OpenGL ES 3.2 رینڈرنگ مع AMD FSR، librashader، VRR اور Run-Ahead۔
- HSM Mega Bezel اور Duimon فریمز، MD5 کے ذریعے BIOS کی تصدیق، .m3u پلے لسٹس اور RetroAchievements۔
- Android پر 10 پوائنٹس تک ملٹی ٹچ اوورلے، Game Mode API اور ونڈوز و اینڈرائیڈ کے لیے یکساں .srm/.state فارمیٹ۔

ریلیز پیج سے Windows کے لیے Setup.exe یا Portable.zip اور Android کے لیے .apk ڈاؤن لوڈ کریں یا dotnet اور Gradle سے سورس کوڈ بلڈ کریں۔

</div>

</details>

<details>
<summary><strong>العربية</strong></summary>

<div dir="rtl">

****واجهة Libretro متعددة المنصات لنظامي Windows وAndroid مع 360 نواة وأكثر من 26,800 غش ومظللات وإطارات احترافية.****

- كتالوج يضم 360 نواة Libretro لأكثر من 60 منصة مع تنزيل تلقائي بنقرة واحدة.
- قاعدة بيانات تضم أكثر من 26,800 غش مع ماسح ذاكرة RAM مباشر (8/16/32 بت).
- رسوميات Vulkan وDirect3D 11/12 وOpenGL ES 3.2 وتقنية AMD FSR ومظللات librashader.
- إطارات HSM Mega Bezel وDuimon وفحص ملفات BIOS عبر MD5 ودعم RetroAchievements.
- تحكم لمسي متعدد النقاط حتى 10 لمسات على Android ومجلد بيانات مفتوح وتخزين موحد.

قم بتنزيل ملف Setup.exe أو Portable.zip لنظام Windows أو حزمة .apk لنظام Android من صفحة الإصدارات أو قم بالبناء من المصدر عبر .NET وGradle.

</div>

</details>

<details>
<summary><strong>हिन्दी</strong></summary>

<div>

****360 कोर, 26,800+ चीट्स, शेडर्स और Mega Bezel फ्रेम के साथ Windows और Android के लिए क्रॉस-प्लेटफॉर्म Libretro फ्रंटएंड।****

- 60+ प्लेटफॉर्म के लिए 360 Libretro कोर का कैटलॉग और 1-क्लिक में ऑटोमैटिक कोर डाउनलोड।
- 26,800+ चीट्स का डेटाबेस और एड्रेस फ्रीज़ करने की सुविधा के साथ लाइव RAM स्कैनर (8/16/32-बिट)।
- Vulkan, Direct3D 11/12, OpenGL ES 3.2, AMD FSR, librashader, VRR, Run-Ahead और Rewind सपोर्ट।
- HSM Mega Bezel और Duimon फ्रेम, MD5 BIOS जांच, .m3u प्लेलिस्ट और RetroAchievements इंटीग्रेशन।
- Android पर 10-पॉइंट मल्टीटच ओवरले, Game Mode API और Windows-Android के बीच साझा .srm/.state सेव।

Releases से Windows के लिए Setup.exe या Portable.zip और Android के लिए .apk डाउनलोड करें, या dotnet और Gradle से सोर्स से बिल्ड करें।

</div>

</details>

<details>
<summary><strong>বাংলা</strong></summary>

<div>

****Windows এবং Android-এর জন্য ৩৬০টি কোর, ২৬,৮০০+ চিট, শেডার এবং Mega Bezel ফ্রেমসমৃদ্ধ Libretro ফ্রন্টএন্ড।****

- ৬০টির বেশি প্ল্যাটফর্মের জন্য ৩৬০টি Libretro কোর এবং এক-ক্লিকে স্বয়ংক্রিয় কোর ডাউনলোড।
- ২৬,৮০০+ চিট ডেটাবেস এবং সরাসরি মান পরিবর্তন ও ফ্রিজ সুবিধাসহ লাইভ RAM স্ক্যানার।
- Vulkan, Direct3D 11/12, OpenGL ES 3.2, AMD FSR এবং librashader মাল্টি-পাস শেডার সাপোর্ট।
- HSM Mega Bezel ও Duimon ফ্রেম, MD5 BIOS যাচাইকরণ, .m3u প্লেলিস্ট এবং RetroAchievements।
- Android-এ ১০-পয়েন্ট মাল্টিটাচ ওভারলে, Game Mode API এবং Windows ও Android-এর জন্য অভিন্ন .srm/.state ফরম্যাট।

রিলিজ পেজ থেকে Windows-এর জন্য Setup.exe বা Portable.zip এবং Android-এর জন্য .apk ডাউনলোড করুন অথবা dotnet ও Gradle দিয়ে সোর্স থেকে বিল্ড করুন।

</div>

</details>

<details>
<summary><strong>日本語</strong></summary>

<div>

****360種のコア、26,800件以上のチート、シェーダー、Mega Bezelを備えたWindows/Android向けLibretroフロントエンド。****

- 60以上のプラットフォームに対応する360種のLibretroコアとワンクリック自動ダウンロード。
- 26,800件以上のチートデータベースと8/16/32ビット対応のライブRAMスキャナーを搭載。
- Vulkan、Direct3D 11/12、OpenGL ES 3.2に加え、AMD FSR、librashader、VRR、Run-Aheadに対応。
- HSM Mega Bezel / Duimonベゼル、MD5によるBIOS検証、.m3uプレイリスト、RetroAchievementsに対応。
- Android向け10点マルチタッチオーバーレイ、Game Mode API、WindowsとAndroid共通の.srm/.state形式。

ReleasesからWindows用のSetup.exeまたはPortable.zip、Android用の.apkをダウンロードするか、dotnetおよびGradleでソースからビルドしてください。

</div>

</details>

<details>
<summary><strong>简体中文</strong></summary>

<div>

****面向 Windows 与 Android 的跨平台 Libretro 前端，集成 360 个核心、26,800+ 金手指与 Mega Bezel 边框。****

- 内置涵盖 60 多个平台的 360 个 Libretro 核心目录，支持一键自动下载安装。
- 集成 26,800+ 金手指数据库与实时内存扫描器（8/16/32 位），支持数值修改与锁定。
- 支持 Vulkan、Direct3D 11/12 与 OpenGL ES 3.2，集成 AMD FSR、librashader 着色器、VRR 与 Run-Ahead。
- 支持 HSM Mega Bezel / Duimon 边框、MD5 BIOS 校验、.m3u 多碟列表、区域封面与 RetroAchievements。
- Android 版提供 10 点多点触控按键与 Game Mode API，与 Windows 共享 .srm / .state 存档格式。

从 Releases 下载 Windows 版 Setup.exe 或 Portable.zip 以及 Android 版 .apk，或使用 dotnet 与 Gradle 从源码构建。

</div>

</details>
