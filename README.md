<p align="center"><img src="logo.png" width="220" alt="STORM RETROARCH Logo" /></p>
<h1 align="center">STORM RETROARCH</h1>
<img src="https://img.shields.io/badge/Платформы-Android%20%7C%20Windows%20Desktop-0ea5e9" alt="Платформы" />
<img src="https://img.shields.io/badge/Ядра-360%20Libretro%20Cores%20(60%2B%20платформ)-7c3aed" alt="Ядра" />
<img src="https://img.shields.io/badge/Android-Kotlin%20%7C%20Jetpack%20Compose-16a34a" alt="Android" />
<img src="https://img.shields.io/badge/Desktop-.NET%20%7C%20WPF%20%7C%20SkiaSharp-2563eb" alt="Desktop" />
<img src="https://img.shields.io/badge/Графика-Vulkan%20%7C%20D3D11%2F12%20%7C%20OpenGL%20ES%203.2%20%7C%20librashader-ea580c" alt="Графика" />
<img src="https://img.shields.io/badge/Лицензия-GPL--3.0--or--later-475569" alt="Лицензия" />

> Кроссплатформенный бесплатный фронтенд и эмулятор Libretro для Windows Desktop и Android Mobile с каталогом из 360 ядер для 60+ платформ, базой из 26 800+ читов, живым сканером оперативной памяти, рамками HSM Mega Bezel / Duimon и адаптивным дизайном.

**Версия:** `2.8.1` | **GitHub:** [ReiKatari/STORM_RETROARCH](https://github.com/ReiKatari/STORM_RETROARCH) | **Релизы:** [STORM RETROARCH 2.8.1](https://github.com/ReiKatari/STORM_RETROARCH/releases/tag/2.8.1) | **STORM GAMES WORLD:** [Страница проекта](https://stormgamesworld.ru/programs?repo=STORM_RETROARCH) | **Конфиденциальность:** [PRIVACY_POLICY.md](PRIVACY_POLICY.md) | **Лицензии:** [THIRD_PARTY_LICENSES.md](THIRD_PARTY_LICENSES.md)

---

## О проекте

**STORM RETROARCH** - это 100% бесплатный фронтенд и мультисистемный эмулятор с открытым исходным кодом (`GPL-3.0-or-later`, без рекламы, подписок и телеметрии) на базе **Libretro API** для **Windows Desktop** и **Android Mobile**.

Обе редакции разделяют единый формат сохранений (`.srm`) и быстрых состояний (`.state`), поддерживают автоматическую загрузку ядер из официального Buildbot Libretro в 1 клик, оснащены единой файловой структурой `/storage/emulated/0/STORM RETROARCH/` на Android и интерфейсом с 9 темами, 13 акцентами, 10 шрифтами и полной локализацией на 11 языков.

---

## Технологический стек

- **Ядра и эмуляция**: Libretro API, 360 динамически загружаемых ядер Libretro (`.dll` на Windows, `.so` на Android)
- **Android**: Kotlin, Jetpack Compose, Android Game Mode API, Samsung Game Booster, Google Oboe
- **Windows Desktop**: C#, .NET Desktop (WPF), SkiaSharp, SDL2, OpenTK, System.Text.Json
- **Графика и шейдеры**: Vulkan, Direct3D 11-12, OpenGL ES 3.2, AMD FidelityFX FSR 3.1 (EASU / RCAS), librashader, glslang, SPIRV-Cross, Slang Shaders, HSM Mega Bezel, Duimon
- **Звук и DSP**: Google Oboe, Cubeb, WASAPI, AudioTrack Low-Latency, Xiph Opus, WSOLA DSP
- **Архивы и сервисы**: Zstandard, LZ4, SharpCompress, RetroAchievements, мультиплеер-релей, Libretro Cheats (26 800+) и Thumbnails

---

## Поддерживаемые платформы и форматы

### Каталог платформ (60+ систем)

| Категория | Основные платформы | Ядра Libretro | Форматы и особенности |
| --- | --- | --- | --- |
| **8 / 16-бит консоли** | NES, SNES, Genesis / Mega Drive, PC Engine, Atari 2600 / 5200 / 7800 | Автоподбор из каталога (360 ядер) | Автодокачка `.dll`/`.so`, `.srm`, `.state`, `.cht` |
| **Портативные системы** | Game Boy, GBC, GBA, Nintendo DS, Nintendo 3DS, PSP | Автоподбор из каталога | Сенсорный мультитач-геймпад (10 касаний), адаптивные раскладки |
| **3D и CD-консоли** | PlayStation 1, PlayStation 2, N64, Dreamcast, Saturn, GameCube / Wii | Автоподбор из каталога | Генератор `.m3u` плейлистов, проверка BIOS по MD5 |
| **Аркады и ПК** | Arcade (FBNeo / MAME), MS-DOS и классические ПК | Автоподбор из каталога | Региональные обложки (JP/US/EU/WORLD), умные коллекции |

### Пакеты релизов

| Артефакт | Платформа | Назначение |
| --- | --- | --- |
| **Windows Desktop** (`StormRetroArch`) | Windows 10/11 (x64) | Клиент WPF + SkiaSharp, портативный или системный режим, Close-to-Tray и Drag-and-Drop (с обходом UIPI) |
| **Windows Setup EXE** (`StormInstaller`) | Windows 10/11 (x64) | Подписанный установщик STORM INSTALLER |
| **Android APK** | Android Mobile | Универсальная сборка с мультитач-оверлеем, Game Mode API и `/storage/emulated/0/STORM RETROARCH/` |

---

## Ключевые возможности

- **Каталог из 360 ядер Libretro и 60+ платформ**: строгая фильтрация ядер по выбранной системе, автоматическая докачка `.dll` / `.so` с официального Buildbot Libretro в 1 клик прямо при запуске игры или через менеджер ядер.
- **База из 26 800+ читов и живой сканер памяти (Live RAM Scanner)**: загрузка полной базы Libretro Cheats, автоматическое сопоставление с играми, переключение `.cht` на лету и нативный сканер памяти (`8 / 16 / 32-bit`, поиск точных и изменившихся значений, прямая запись и заморозка адресов).
- **Графика, высокая герцовка и нулевая задержка**: Vulkan, Direct3D 11-12, OpenGL ES 3.2, AMD FSR 3.1 (`EASU` / `RCAS`), `librashader` (`CRT Scanlines`, `LCD Grid`, `Pixel-Perfect`), поддержка `90 / 120 / 240 Гц` и VRR (`G-Sync` / `FreeSync`), предиктивные кадры (Run-Ahead), перемотка назад (Rewind) и низколатентный звук (WASAPI / AudioTrack / Oboe / Cubeb).
- **Рамки HSM Mega Bezel и Duimon + менеджер BIOS**: проверка системных файлов BIOS по MD5 и онлайн-установка коллекций HSM Mega Bezel, Duimon Mega Bezel и мобильных пресетов Duimon Mobile Lite.
- **Сенсорный геймпад и Samsung Game Booster (Android)**: мультитач до 10 касаний с плавным скольжением по диагоналям крестовины, адаптивные раскладки (включая двойные стики и 6-кнопочный аркадный режим), визуальный редактор позиций/масштаба/прозрачности, автоскрытие при USB/Bluetooth геймпаде и Android Game Mode API.
- **Региональные обложки, умные коллекции и RetroAchievements**: загрузка боксартов (JP, US, EU, WORLD), распознавание русских переводов (`MOD - M. RUS`), умные коллекции (Избранное, Русские переводы, Классика 8/16-бит, 3D и CD, MS-DOS, Недавние), многодисковые `.m3u` и опциональные онлайн-комнаты.
- **Единая папка данных `/storage/emulated/0/STORM RETROARCH/`**: открытая структура каталогов (`roms`, `cores`, `saves`, `states`, `system`, `cheats`, `shaders`, `bezels`, `thumbnails`, `screenshots`, `settings`), 9 тем (`MIDNIGHT` по умолчанию), 13 акцентов, 10 шрифтов и 11 языков с автоопределением системного языка ОС.

---

## Инструкция по использованию и горячие клавиши

### Быстрый старт (Android и Windows)

1. Запустите **STORM RETROARCH** и укажите каталог с играми (на Android данные хранятся в открытой папке `/storage/emulated/0/STORM RETROARCH/`).
2. Выберите платформу и запустите игру - при отсутствии нужного ядра `.dll` / `.so` оно автоматически загрузится из Buildbot Libretro в 1 клик.
3. При необходимости откройте менеджер BIOS (проверка MD5), каталог рамок HSM Mega Bezel / Duimon или базу читов (26 800+ `.cht`).
4. На Windows поддерживается повсеместный Drag-and-Drop (с обходом UIPI) и фоновый режим Close-to-Tray.

### Горячие клавиши (Windows)

- **`Esc`** - Открыть / закрыть меню паузы
- **`F5` / `F8`** - Быстрое сохранение / Быстрая загрузка (`.state`)
- **`F11`** - Полноэкранный режим
- **Геймпады**: полная поддержка контроллеров через SDL2 / XInput

---

## Сборка из исходного кода

### Требования

- **Windows Desktop**: `.NET SDK`, Visual Studio 2022 / MSBuild (WPF), Windows SDK 10.0.
- **Android**: JDK 21, Android SDK, Gradle (`android/`).

### Команды сборки

```bash
git clone https://github.com/ReiKatari/STORM_RETROARCH.git
cd STORM_RETROARCH

# 1. Клиент Windows Desktop (.NET WPF, низконагруженная сборка)
dotnet publish StormRetroArch.csproj -c Release -r win-x64 --self-contained true -m:2 /nr:false

# 2. Установщик Windows (низконагруженная сборка)
dotnet publish Installer/StormInstaller.csproj -c Release -r win-x64 --self-contained true -m:2 /nr:false

# 3. Android APK (низконагруженная сборка)
cd android && ./gradlew :app:assembleRelease --max-workers=2 -Dorg.gradle.priority=low
```

---

## Благодарности и открытые проекты (Credits)

Проект **STORM RETROARCH** создан благодаря выдающейся работе авторов следующих открытых проектов и сообществ:

- **[Libretro и RetroArch Team](https://github.com/libretro/RetroArch)** - кроссплатформенный интерфейс **Libretro API**, инфраструктура Buildbot, база читов и коллекция **[Libretro Thumbnails](https://github.com/libretro-thumbnails)**.
- **Разработчики ядер Libretro** - открытые реализации игровых систем для 60+ платформ (`GPL` / `MIT` / `BSD`).
- **[HSM Mega Bezel](https://github.com/HyperspaceMadness/Mega_Bezel)** (**HyperspaceMadness**) и **[Duimon Mega Bezel](https://github.com/Duimon/Duimon-Mega-Bezel)** (**Duimon**) - декоративные рамки, отражения и мобильные пресеты Duimon Mobile Lite.
- **[librashader](https://github.com/SnowflakePowered/librashader)** (**Ronny Chan / SnowflakePowered**), **glslang**, **SPIRV-Cross** и **[Slang Shaders](https://github.com/libretro/slang-shaders)** - компиляция и исполнение многопроходных шейдеров RetroArch (`GPL-3.0` / `MPL-2.0` / `Apache-2.0`).
- **[AMD FidelityFX Super Resolution (FSR 3.1 / EASU / RCAS)](https://github.com/GPUOpen-Effects/FidelityFX-FSR)** - алгоритмы пространственно-временного масштабирования и повышения резкости (`MIT`).
- **[SkiaSharp](https://github.com/mono/SkiaSharp)**, **.NET Desktop (WPF)**, **Jetpack Compose**, **[SDL2](https://www.libsdl.org/)** и **OpenTK / Vulkan** - UI-фреймворки, рендеринг и ввод геймпадов (`MIT` / `Zlib`).
- **[Google Oboe](https://github.com/google/oboe)**, **Cubeb** и **Xiph Opus / WSOLA DSP** - низколатентный вывод звука и обработка аудиопотока (`Apache-2.0` / `ISC` / `BSD`).
- **Zstandard**, **LZ4**, **SharpCompress** и **System.Text.Json** - работа с архивами, сжатыми состояниями и метаданными.

---

## Лицензия, конфиденциальность и информация о бесплатности

- **Полная бесплатность:** **STORM RETROARCH** полностью бесплатен и распространяется с открытым исходным кодом (`GPL-3.0-or-later`) - без рекламы, без встроенных покупок, без подписок и без телеметрии.
- **Лицензия проекта:** [LICENSE](LICENSE) (`GPL-3.0-or-later`).
- **Политика конфиденциальности:** [PRIVACY_POLICY.md](PRIVACY_POLICY.md) (все ROM, ядра, BIOS, сохранения, состояния, шейдеры и настройки хранятся локально на устройстве пользователя).
- **Лицензии сторонних компонентов:** [THIRD_PARTY_LICENSES.md](THIRD_PARTY_LICENSES.md).
- **Официальная страница:** [stormgamesworld.ru](https://stormgamesworld.ru/programs?repo=STORM_RETROARCH).
