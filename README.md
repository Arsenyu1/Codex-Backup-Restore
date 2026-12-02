<div align="center">

# ◈ Codex Backup & Restore

### Your projects. Your conversations. Your next PC.

**Переносимое резервное копирование проектов и истории Codex для Windows**

![Windows](https://img.shields.io/badge/Platform-Windows-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![Codex](https://img.shields.io/badge/Target-Codex-18181B?style=for-the-badge)
![BAT](https://img.shields.io/badge/Automation-BAT-475569?style=for-the-badge)
![ZIP](https://img.shields.io/badge/Archive-ZIP-0F766E?style=for-the-badge)
![Prototype](https://img.shields.io/badge/Status-Prototype-EAB308?style=for-the-badge)

[Возможности](#-возможности) · [Как это работает](#-как-это-работает) · [Тестирование](#-тестирование) · [English](#english)

</div>

---

## О проекте

**Codex Backup & Restore** — локальный инструмент автоматизации резервного копирования и миграции рабочего окружения Codex между компьютерами под управлением Windows.

Цель проекта — сохранить не только файлы, но и доступную локальную историю диалогов, структуру проектов и привязки чатов при смене компьютера или расположения рабочих папок.

## ✦ Возможности

| | Функция | Описание |
| :---: | :--- | :--- |
| 📦 | **One-click backup** | Запуск резервного копирования с рабочего стола через BAT-файл |
| 💬 | **Chat history** | Сохранение доступной локальной истории чатов |
| 🗂️ | **Project structure** | Сохранение проектов и связей с диалогами |
| 🔄 | **Portable restore** | Восстановление на другом Windows-ПК с выбором путей |
| 🛡️ | **Safety checks** | Проверка архива и отдельное сохранение существующей истории перед её заменой с подтверждением |
| 📁 | **Versioned backups** | Новая папка для каждого запуска резервного копирования |

## ⚙️ Как это работает

```mermaid
flowchart TD
    A["Исходный ПК · Windows"] --> B["Codex-Backup.bat"]
    B --> C["Codex-Backup.zip"]
    B --> D["Codex-Restore.bat"]
    C --> E["Новый ПК · Windows"]
    D --> E
    E --> F["Проверка архива и выбор пути"]
    F --> G["Восстановление проектов"]
    F --> H["Восстановление истории"]
    G --> I["Связи проектов и чатов"]
    H --> I
```

### 01 / Backup

Запустить `Codex-Backup.bat` на исходном компьютере. Каждый запуск создаёт новый комплект восстановления:

```text
Desktop/
└── Codex Backups/
    └── Codex-<timestamp>/
        ├── Codex-Backup.zip
        └── Codex-Restore.bat
```

### 02 / Transfer

Перенести два файла на новый компьютер в одну папку. Войти в тот же аккаунт Codex и полностью закрыть приложение перед восстановлением.

### 03 / Restore

Запустить `Codex-Restore.bat`, выбрать расположение проектов и следовать инструкциям. Если на новом компьютере уже существует локальная история, инструмент запрашивает подтверждение перед её заменой и сохраняет отдельную резервную копию.

## 🧪 Тестирование

<div align="center">

| **3** | **15** | **2** |
| :---: | :---: | :---: |
| проекта | чатов с сохранёнными привязками | файла в комплекте |

</div>

**Контрольное восстановление: 2 декабря 2026 г.**

Согласно журналу разработки, тест проводился в отдельном локальном профиле с изменёнными путями к проектам. Привязки всех 15 чатов к трём проектам сохранились.

Это результат конкретного теста, а не гарантия совместимости со всеми версиями приложения.

## 🔒 Безопасность и ограничения

- Архив может содержать конфиденциальную информацию, исходный код и историю переписки. Храните его в защищённом месте.
- У шести старых архивных чатов в исходных данных сохранились только метаданные. Инструмент не может восстановить отсутствующее содержимое.
- Перед восстановлением рекомендуется сохранить независимую копию существующих данных.
- Совместимость с будущими версиями и изменениями внутренних форматов Codex отдельно не проверена.
- Это независимый пользовательский проект, не официальный инструмент OpenAI.

> [!IMPORTANT]
> Репозиторий пока содержит документацию проекта. Оригинальные BAT-файлы не опубликованы. Пользовательские архивы и приватная история не входят в репозиторий.

---

## English

**Codex Backup & Restore** is an independent Windows automation prototype for backing up and migrating local Codex projects, available chat history, and project-to-chat associations.

The workflow generates a portable ZIP archive and a restoration script. The destination directory can be selected on the target PC. Existing local history is backed up separately before replacement, subject to confirmation.

A development test recorded on December 2, 2026 reported successful preservation of three projects and 15 associated chats in a separate local profile using different paths. Some older archived chats retained metadata only.

**Status:** Documentation showcase. Original scripts are not included yet.

---

<div align="center">

**Developed by [Arsenyu1](https://github.com/Arsenyu1)**

Automation · Developer Tools · Data Portability

2026

</div>
