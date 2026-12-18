<p align="center"><img src="icon_lite.png" alt="RaidGuard Lite" width="120"></p>

# RaidGuard Lite — Free Telegram Raid Alerts for Rust (Oxide / Carbon)

Lightweight, zero-overhead Rust server plugin that sends instant **Telegram** notifications when a player's base is under attack.

> 🚀 **Want Offline Raid Protection, Discord Webhook Embeds, In-Game CUI Menu & VIP Permissions?**
> Get **[RaidGuard Pro v2.0.0 on Boosty](https://boosty.to/rjohn_dev?utm_source=github&utm_medium=readme&utm_campaign=raidguard_lite_repo)**

---

## ✨ Features (Lite vs Pro)

| Feature | RaidGuard Lite (Free) | RaidGuard Pro (Boosty) |
| :--- | :---: | :---: |
| Instant Telegram Raid Alerts (HTML format, grid, attacker, target) | ✅ | ✅ |
| In-game `/tg` commands (`link`, `off`, `test`, `status`) | ✅ | ✅ |
| Multi-language support (EN / RU) | ✅ | ✅ |
| Anti-spam cooldown per Tool Cupboard | ✅ | ✅ |
| **Offline Raid Protection** (damage scaling + configurable delay & duration) | ❌ | ✅ |
| **Prime Time Window** (disable protection during peak hours) | ❌ | ✅ |
| **Discord Webhook Embeds** (/dc commands + rich embeds) | ❌ | ✅ |
| **In-Game CUI Menu** (/raidguard, /alert) | ❌ | ✅ |
| **VIP Oxide Permissions** (`raidguardtg.use`, `raidguardtg.offline`) | ❌ | ✅ |

---

## ⚙️ Installation & Setup

1. Create a Telegram bot via **@BotFather** and copy your **Bot Token**.
2. Drop RaidGuardLite.cs into your server's oxide/plugins/ (or carbon/plugins/) folder.
3. Open oxide/config/RaidGuardLite.json and paste your token:
   ```json
   {
     "Telegram Bot Token": "YOUR_BOT_TOKEN_HERE",
     "Telegram API Base URL": "https://telegram.org",
     "Alert Cooldown Per Cupboard (Seconds)": 180,
     "Notify Even When Players Are Online": false,
     "Show Pro Version Promo Banner": true
   }
   ```
4. Reload the plugin: o.reload RaidGuardLite

## 💬 Player & Admin Commands

* `/tg <ChatID>` — Link your Telegram account (get your numeric ID from **@userinfobot**).
* `/tg test` — Send a test notification.
* `/tg status` — Check current link status.
* `/tg off` — Unlink Telegram.
* `raidguardlite.test <ChatID>` — Server console test message.
* `raidguardlite.sim <ChatID>` — Server console simulated raid alert.

---
# 🇷🇺 RaidGuard Lite — Бесплатные уведомления о рейде в Telegram для Rust

Лёгкий плагин для серверов Rust (Oxide / Carbon), который мгновенно отправляет уведомление в **Telegram**, когда базу игрока начинают рейдить.

> 🚀 **Нужна оффлайн-защита от рейдов, уведомления в Discord (Embed), CUI-меню и VIP-права?**
> Полная версия доступна на **[Boosty (RaidGuard Pro v2.0.0)](https://boosty.to/rjohn_dev?utm_source=github&utm_medium=readme&utm_campaign=raidguard_lite_repo)**

---

## ⚙️ Установка и настройка

1. Создайте бота в Telegram через **@BotFather** и скопируйте его **токен**.
2. Загрузите файл RaidGuardLite.cs в папку oxide/plugins/ (или carbon/plugins/).
3. Откройте oxide/config/RaidGuardLite.json и вставьте токен бота:
   ```json
   {
     "Telegram Bot Token": "ВАШ_ТОКЕН_БОТА",
     "Telegram API Base URL": "https://telegram.org",
     "Alert Cooldown Per Cupboard (Seconds)": 180,
     "Notify Even When Players Are Online": false,
     "Show Pro Version Promo Banner": true
   }
   ```
4. Перезагрузите плагин командой: o.reload RaidGuardLite

## 💬 Команды игроков и консоли

* `/tg <ChatID>` — Привязать свой Telegram (узнать числовой ID можно у **@userinfobot**).
* `/tg test` — Отправить тестовое сообщение.
* `/tg status` — Проверить статус привязки.
* `/tg off` — Отвязать Telegram.
* `raidguardlite.test <ChatID>` — Тест отправки из консоли сервера.
* `raidguardlite.sim <ChatID>` — Симуляция рейд-уведомления из консоли сервера.

## 📄 License

Copyright (c) 2026 RJohnDev. Free for personal server use. Redistribution or resale of modified versions is prohibited. Official Pro version: **[Boosty](https://boosty.to/rjohn_dev?utm_source=github&utm_medium=readme&utm_campaign=raidguard_lite_repo)**.









