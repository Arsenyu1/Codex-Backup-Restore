<div align="center">

# ◈ Codex Backup & Restore

### Your projects. Your conversations. Your next PC.

**Portable backup and migration utility for Codex on Windows**

![Windows](https://img.shields.io/badge/Platform-Windows-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![Codex](https://img.shields.io/badge/Target-Codex-18181B?style=for-the-badge)
![Automation](https://img.shields.io/badge/Automation-BAT-475569?style=for-the-badge)
![Archive](https://img.shields.io/badge/Archive-ZIP-0F766E?style=for-the-badge)

</div>

---

## О проекте

**Codex Backup & Restore** — проект утилиты для резервного копирования и переноса локального рабочего окружения Codex между компьютерами под управлением Windows.

Основная задача — упростить перенос проектов, доступной локальной истории чатов и связей между ними при смене компьютера или расположения рабочих папок.

## Возможности проекта

| | Возможность | Назначение |
| :---: | :--- | :--- |
| 📦 | **Backup** | Создание переносимого архива локальных данных |
| 💬 | **Chat history** | Сохранение доступной локальной истории диалогов |
| 🗂️ | **Project structure** | Перенос структуры проектов и связей с чатами |
| 🔄 | **Restore** | Восстановление на другом Windows-ПК с выбором расположения |
| 🛡️ | **Safety checks** | Проверка архива и защита существующих данных перед восстановлением |
| ⚙️ | **Automation** | Запуск операций с помощью BAT-файлов |

## Как устроен процесс

```mermaid
flowchart TD
    A["Исходный ПК · Windows"] --> B["Backup script"]
    B --> C["Portable archive"]
    C --> D["Новый ПК · Windows"]
    E["Restore script"] --> D
    D --> F["Выбор расположения"]
    F --> G["Восстановление рабочего окружения"]
```

### Резервное копирование

Пользователь запускает BAT-файл. Утилита формирует архив, предназначенный для переноса на другой компьютер.

### Перенос

Архив и скрипт восстановления копируются на целевой Windows-ПК.

### Восстановление

После закрытия Codex запускается скрипт восстановления. Пользователь выбирает расположение данных и выполняет предложенные шаги.

## Технические принципы

- Локальная обработка данных без публикации пользовательской истории в репозитории.
- Переносимость между компьютерами с различающимися путями к рабочим папкам.
- Проверка целостности архива перед восстановлением.
- Осторожная работа с уже существующими локальными данными.
- Отсутствие привязки к конкретному имени пользователя Windows.

## Статус

Репозиторий предназначен для описания и развития проекта. Перед использованием конкретной версии необходимо ознакомиться с составом файлов, инструкцией и ограничениями этой версии.

Совместимость с будущими версиями Codex и изменениями форматов локальных данных требует отдельной проверки.

> [!IMPORTANT]
> Не загружайте в этот репозиторий резервные архивы, локальные базы данных Codex, переписку, исходный код частных проектов, токены, пароли или другие персональные и конфиденциальные данные. Репозиторий содержит только материалы самого инструмента и общую документацию.

## English

**Codex Backup & Restore** is a Windows utility project designed to simplify backup and migration of a local Codex workspace, including available chat history, project folders, and their associations.

The intended workflow uses a backup script to create a portable archive and a restore script to help migrate the workspace to another Windows computer with different folder paths.

The repository is for the utility's source code and general documentation only. Personal backups, local databases, conversations, credentials, and private project files must not be committed.

---

<div align="center">

**[Arsenyu1](https://github.com/Arsenyu1)** · Automation · Developer Tools

</div>
