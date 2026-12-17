> **v1.3.0:** Close Codex / ChatGPT from Overview. Verify before Restore; JSON/JSONL syntax, SQLite integrity and project membership are checked. Restore preserves the target global JSON and imports selected project settings. Existing history is replaced, not merged. Keep your original archive and profile rollback until the app opens successfully. SHA-256 proves identity only when compared with an independently saved hash.

<div align="center">

# ◈ Codex Backup & Restore

### Your projects. Your conversations. Your next PC.

**Desktop backup and migration utility for Codex on Windows**

**Создатель: ArsNet** · [Telegram @pearwine](https://t.me/pearwine)

![Windows](https://img.shields.io/badge/Platform-Windows-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![Codex](https://img.shields.io/badge/Target-Codex-18181B?style=for-the-badge)
![Desktop](https://img.shields.io/badge/Edition-GUI%20Desktop-2563EB?style=for-the-badge)
![Automation](https://img.shields.io/badge/Automation-Auto%20Path%20Detection-0F766E?style=for-the-badge)

</div>

---

## О проекте

**Codex Backup & Restore Desktop** — графическая Windows-утилита для резервного копирования и переноса локального рабочего окружения Codex между компьютерами.

Программа объединяет автономный движок резервирования и восстановления с графическим интерфейсом. Она автоматически обнаруживает профиль Codex, собирает доступную локальную историю, сохраняет структуру проектов и связи чатов с проектами, а при восстановлении перестраивает пути рабочих каталогов под текущего пользователя Windows.

## Скачать приложение

Текущая исправленная версия: **v1.2.1** — сборка и автоматические проверки на Windows пройдены. Версия 1.2.0 заменена из-за ошибки отображения интерфейса; рекомендуется использовать v1.2.1.

<div align="center">

[![Download EXE](https://img.shields.io/badge/Download-Windows%20x64%20EXE-2563EB?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Arsenyu1/Codex-Backup-Restore/releases/download/v1.2.1/Codex-Backup-Restore.exe)
[![Releases](https://img.shields.io/badge/GitHub-Releases-18181B?style=for-the-badge&logo=github)](https://github.com/Arsenyu1/Codex-Backup-Restore/releases)

</div>

Готовые дистрибутивы размещаются в разделе [**Releases**](https://github.com/Arsenyu1/Codex-Backup-Restore/releases), в блоке **Assets**.

| Файл | Назначение |
| :--- | :--- |
| `Codex-Backup-Restore.exe` | Автономное приложение Windows x64 |
| `Codex-Backup-Restore-Desktop-v1.2.1-win-x64.zip` | EXE, инструкция и контрольная сумма |
| `Codex-Backup-Restore-Source-v1.2.1.zip` | Исходный код и файлы проекта |
| `SHA256.txt` | Контрольная сумма EXE |

Для обычного использования достаточно скачать и запустить EXE. Отдельная установка .NET Runtime не требуется.

> [!WARNING]
> EXE не подписан цифровым сертификатом издателя. Windows SmartScreen может показать предупреждение. Используйте официальный раздел Releases этого проекта и проверяйте SHA-256. В версии 1.2.1 успешно пройдены автоматическая проверка всех пяти страниц при трёх размерах окна и резервирование, проверка и восстановление искусственного профиля в Windows CI. Проверка с реальными пользовательскими данными и на конкретном ПК отдельно не подтверждена.

## Интерфейс и возможности

В версии 1.2.1 переработана компоновка страниц и сохранение состояния; добавлены авторство ArsNet и кликабельная ссылка на Telegram. [Результаты автоматических тестов](https://github.com/Arsenyu1/Codex-Backup-Restore/actions/runs/46876413481).

- **Обзор:** состояние профиля Codex, число локальных SQLite-баз, время последнего изменения и статус процессов Codex.
- **Резервная копия:** автоматическое обнаружение профиля, создание переносимого ZIP и индивидуального `Codex-Restore.bat`.
- **Восстановление:** выбор ZIP, автоматическое определение целевого профиля и сопоставление путей проектов.
- **Проверка архива:** SHA-256, структура ZIP, целостность SQLite и связи чатов с проектами без изменения профиля.
- **Журнал:** локальный журнал этапов и результатов.

## Как перенести Codex

1. Запустите EXE и откройте **Резервная копия**.
2. Проверьте обнаруженный профиль и нажмите **Создать резервную копию**.
3. Перенесите созданную папку с ZIP и `Codex-Restore.bat` на новый Windows-ПК.
4. Установите Codex Desktop и полностью закройте Codex и CLI.
5. Запустите EXE, выберите ZIP на странице **Восстановление** и выполните перенос.

При конфликте путей непустые каталоги проектов не перезаписываются. Если безопасное совпадение не найдено, копия размещается в отдельной папке `Documents\Codex-Transfers\Codex-Restored-*`.

Если в целевом профиле уже есть локальная история, приложение отдельно запросит подтверждение. Заменяемые данные сохраняются в `.codex.before-*`; истории двух компьютеров автоматически не объединяются.

## Автоматизированные возможности

| Возможность | Назначение |
| :--- | :--- |
| Автоопределение профиля | `CODEX_HOME`, стандартный `%USERPROFILE%\.codex` и ограниченный поиск профиля |
| Автоматическое резервирование | SQLite snapshot, доступная история, вложения, проекты и рабочие каталоги |
| Перенос путей | Перестроение путей под профиль нового пользователя Windows |
| Поиск папок проектов | Поиск единственной пустой папки в стандартных каталогах пользователя |
| Безопасное восстановление | Отказ от перезаписи непустых каталогов, отдельная папка переноса при конфликте |
| Контроль целостности | SHA-256, структура ZIP, SQLite quick_check и связи чатов с проектами |
| Резервирование перед заменой | Сохранение заменяемых файлов профиля в `.codex.before-*` |

## Технические требования и ограничения

- Windows 10/11 x64.
- Автономный EXE публикуется вместе с .NET 8 Runtime; установленный .NET Runtime не требуется.
- Для операций с данными используется встроенный Windows PowerShell 5.1 и системная `winsqlite3.dll`.
- Codex Desktop и CLI должны быть полностью закрыты перед восстановлением.
- Профиль за пределами каталога текущего пользователя можно указать вручную или через `CODEX_HOME`.
- Переносятся только данные, доступные в локальном профиле на момент создания копии. Отсутствующая в исходных базах история не может быть восстановлена.
- Формат локальных данных Codex может меняться; совместимость с будущими версиями требует проверки.

## Конфиденциальность

Все операции выполняются локально на компьютере пользователя. Программа не отправляет резервные копии в облако и не включает пользовательские архивы в репозиторий.

**Не публикуйте резервные ZIP-файлы.** Они могут содержать личную переписку, вложения, исходный код и другие конфиденциальные данные. Архивы, базы SQLite, журналы чатов, токены, пароли и `config.toml` не должны попадать в Git.

## Сборка из исходников

На Windows с .NET 8 SDK:

```powershell
.\Decode-Source.ps1
dotnet publish desktop/CodexBackupRestore.csproj -c Release -r win-x64 --self-contained true -o publish
```

GitHub Actions выполняет декодирование, сборку и автоматические проверки интерфейса и искусственного профиля. В декодированном архиве исходников достаточно выполнить `dotnet publish` без декодирования. Для загрузки готового приложения используйте раздел Releases.

---

<div align="center">

**Создатель: [ArsNet](https://github.com/Arsenyu1)** · [Telegram @pearwine](https://t.me/pearwine) · Automation · Developer Tools

</div>
