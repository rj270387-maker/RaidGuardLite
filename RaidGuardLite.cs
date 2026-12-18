using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oxide.Core;
using Oxide.Core.Libraries;
using UnityEngine;

namespace Oxide.Plugins
{
    [Info("RaidGuardLite", "RJohnDev", "1.0.0")]
    [Description("Lightweight Telegram Raid Alerts for Rust | Full Pro version on Boosty")]
    public class RaidGuardLite : RustPlugin
    {
        private const string ProUrl = "https://boosty.to/rjohn_dev?utm_source=raidguard_lite&utm_medium=plugin&utm_campaign=pro_upgrade";

        private PluginConfig _config;
        private StoredData _data;

        private readonly Dictionary<ulong, double> _cupboardAlertCooldowns = new Dictionary<ulong, double>();
        private readonly Dictionary<ulong, double> _testCmdCooldowns = new Dictionary<ulong, double>();

        private class PluginConfig
        {
            [JsonProperty("Telegram Bot Token")]
            public string BotToken { get; set; } = "PUT_YOUR_TELEGRAM_BOT_TOKEN_HERE";

            [JsonProperty("Telegram API Base URL")]
            public string ApiBaseUrl { get; set; } = "https://telegram.org";

            [JsonProperty("Alert Cooldown Per Cupboard (Seconds)")]
            public int AlertCooldownSeconds { get; set; } = 180;

            [JsonProperty("Notify Even When Players Are Online")]
            public bool NotifyWhenOnline { get; set; } = false;

            [JsonProperty("Show Pro Version Promo Banner")]
            public bool ShowProBanner { get; set; } = true;
        }

        protected override void LoadDefaultConfig() { _config = new PluginConfig(); SaveConfig(); }
        protected override void LoadConfig()
        {
            base.LoadConfig();
            _config = Config.ReadObject<PluginConfig>() ?? new PluginConfig();
            SaveConfig();
        }
        protected override void SaveConfig() => Config.WriteObject(_config, true);

        private class StoredData
        {
            public Dictionary<ulong, string> PlayerChatIds { get; set; } = new Dictionary<ulong, string>();
        }

        private void LoadData()
        {
            _data = Interface.Oxide.DataFileSystem.ReadObject<StoredData>(Name) ?? new StoredData();
            if (_data.PlayerChatIds == null) _data.PlayerChatIds = new Dictionary<ulong, string>();
        }

        private void SaveData() => Interface.Oxide.DataFileSystem.WriteObject(Name, _data);

        protected override void LoadDefaultMessages()
        {
            lang.RegisterMessages(new Dictionary<string, string>
            {
                ["TgUsage"] = "<color=#ffaa00>[RaidGuard Lite]</color> Telegram:\n/tg <ChatID> — Link\n/tg off — Unlink\n/tg test — Test alert\n/tg status — Status",
                ["TgLinked"] = "<color=#55ff55>[RaidGuard Lite]</color> Telegram ChatID <color=#ffffff>{0}</color> linked!",
                ["TgUnlinked"] = "<color=#ff5555>[RaidGuard Lite]</color> Telegram unlinked.",
                ["TgNotLinked"] = "<color=#ffaa00>[RaidGuard Lite]</color> Telegram is not linked.",
                ["InvalidId"] = "<color=#ff5555>[RaidGuard Lite]</color> Invalid ChatID. Get your ID from @userinfobot.",
                ["StatusMsg"] = "<color=#55ff55>[RaidGuard Lite Status]</color>\nTelegram: <color=#ffffff>{0}</color>",
                ["NotLinkedShort"] = "Not linked",
                ["TgTest"] = "✅ <b>RaidGuard Lite:</b> Rust account (<code>{0}</code>) linked successfully.",
                ["TestSent"] = "<color=#55ff55>[RaidGuard Lite]</color> Test alert sent!",
                ["TestCooldown"] = "<color=#ffaa00>[RaidGuard Lite]</color> Please wait {0}s before sending another test.",
                ["TgRaidAlert"] = "🚨 <b>RAID ALERT!</b>\nGrid: <b>{0}</b> | Attacker: <s>{1}</s>\nTarget: <code>{2}</code>",
                ["ProPromoChat"] = "<color=#88ccff>[RaidGuard Pro]</color> Need Offline Raid Protection, Discord Webhooks, CUI Menu & VIP permissions? Full version: <color=#ffaa00>{0}</color>"
            }, this, "en");

            lang.RegisterMessages(new Dictionary<string, string>
            {
                ["TgUsage"] = "<color=#ffaa00>[RaidGuard Lite]</color> Команды Telegram:\n/tg <ChatID> — Привязать\n/tg off — Отвязать\n/tg test — Тест\n/tg status — Статус",
                ["TgLinked"] = "<color=#55ff55>[RaidGuard Lite]</color> Telegram ChatID <color=#ffffff>{0}</color> привязан!",
                ["TgUnlinked"] = "<color=#ff5555>[RaidGuard Lite]</color> Telegram отвязан.",
                ["TgNotLinked"] = "<color=#ffaa00>[RaidGuard Lite]</color> Telegram не привязан.",
                ["InvalidId"] = "<color=#ff5555>[RaidGuard Lite]</color> Неверный ChatID. Узнайте ID в @userinfobot.",
                ["StatusMsg"] = "<color=#55ff55>[RaidGuard Lite Статус]</color>\nTelegram: <color=#ffffff>{0}</color>",
                ["NotLinkedShort"] = "Не привязан",
                ["TgTest"] = "✅ <b>RaidGuard Lite:</b> Аккаунт Rust (<code>{0}</code>) привязан.",
                ["TestSent"] = "<color=#55ff55>[RaidGuard Lite]</color> Тестовое уведомление отправлено!",
                ["TestCooldown"] = "<color=#ffaa00>[RaidGuard Lite]</color> Подождите {0} сек. перед повторным тестом.",
                ["TgRaidAlert"] = "🚨 <b>ВАС РЕЙДЯТ!</b>\nКвадрат: <b>{0}</b> | Атакующий: <s>{1}</s>\nОбъект: <code>{2}</code>",
                ["ProPromoChat"] = "<color=#88ccff>[RaidGuard Pro]</color> Нужна оффлайн-защита от рейдов, Discord Webhooks, CUI-меню и VIP-права? Полная версия: <color=#ffaa00>{0}</color>"
            }, this, "ru");
        }

        private string Msg(string key, string userId = null, params object[] args)
        {
            string format = lang.GetMessage(key, this, userId);
            return args == null || args.Length == 0 ? format : string.Format(format, args);
        }

        private void Init() => LoadData();

        private void OnServerInitialized()
        {
            Puts("==============================================================");
            Puts(" RaidGuard Lite v1.0.0 loaded (Free Telegram Raid Alerts)");
            Puts(" Want Offline Protection, Discord Webhooks, CUI Menu & VIP?");
            Puts($" Get RaidGuard Pro: {ProUrl}");
            Puts("==============================================================");
        }

        private void Unload() => SaveData();

        private object OnEntityTakeDamage(BaseCombatEntity entity, HitInfo info)
        {
            if (entity == null || info == null) return null;
            if (!(entity is BuildingBlock) && !(entity is Door) && !(entity is StorageContainer)) return null;

            BasePlayer attacker = info.InitiatorPlayer;
            if (attacker == null || attacker.IsNpc) return null;

            BuildingPrivlidge tc = entity.GetBuildingPrivilege();
            if (tc == null || tc.authorizedPlayers == null || tc.authorizedPlayers.Count == 0) return null;
            if (tc.IsAuthed(attacker)) return null;

            bool anyOwnerOnline = IsAnyAuthorizedPlayerOnline(tc);
            if (!anyOwnerOnline || _config.NotifyWhenOnline)
                TrySendRaidAlert(tc, attacker, entity);

            return null;
        }

        [ChatCommand("tg")]
        private void CmdTelegram(BasePlayer player, string command, string[] args)
        {
            if (player == null) return;
            if (args == null || args.Length == 0)
            {
                SendReply(player, Msg("TgUsage", player.UserIDString));
                SendProPromoIfEnabled(player);
                return;
            }

            string sub = args[0].Trim();
            string subLower = sub.ToLower();

            if (subLower == "off" || subLower == "unlink")
            {
                bool removed = _data.PlayerChatIds.Remove(player.UserID);
                SaveData();
                SendReply(player, Msg(removed ? "TgUnlinked" : "TgNotLinked", player.UserIDString));
                return;
            }

            if (subLower == "test")
            {
                if (!_data.PlayerChatIds.TryGetValue(player.UserID, out string testChatId)) { SendReply(player, Msg("TgNotLinked", player.UserIDString)); return; }
                if (!CheckAndSetTestCooldown(player)) return;
                SendTelegramMessage(testChatId, Msg("TgTest", player.UserIDString, player.displayName));
                SendReply(player, Msg("TestSent", player.UserIDString));
                return;
            }

            if (subLower == "status")
            {
                string tgStatus = _data.PlayerChatIds.TryGetValue(player.UserID, out string chatId) ? chatId : Msg("NotLinkedShort", player.UserIDString);
                SendReply(player, Msg("StatusMsg", player.UserIDString, tgStatus));
                SendProPromoIfEnabled(player);
                return;
            }

            if (!long.TryParse(sub, out _)) { SendReply(player, Msg("InvalidId", player.UserIDString)); return; }

            _data.PlayerChatIds[player.UserID] = sub;
            SaveData();
            SendReply(player, Msg("TgLinked", player.UserIDString, sub));
            SendTelegramMessage(sub, Msg("TgTest", player.UserIDString, player.displayName));
            SendProPromoIfEnabled(player);
        }

        private void SendProPromoIfEnabled(BasePlayer player) { if (_config.ShowProBanner) SendReply(player, Msg("ProPromoChat", player.UserIDString, ProUrl)); }

        private bool CheckAndSetTestCooldown(BasePlayer player)
        {
            double now = CurrentUnixTime();
            if (_testCmdCooldowns.TryGetValue(player.UserID, out double lastTest) && (now - lastTest) < 30) { SendReply(player, Msg("TestCooldown", player.UserIDString, Mathf.CeilToInt((float)(30 - (now - lastTest))))); return false; }
            _testCmdCooldowns[player.UserID] = now;
            return true;
        }

        [ConsoleCommand("raidguardlite.test")]
        private void CmdConsoleTest(ConsoleSystem.Arg arg) { if (arg.Connection == null && arg.Args != null && arg.Args.Length > 0) SendTelegramMessage(arg.Args[0].Trim(), Msg("TgTest", null, "ServerConsole")); }

        [ConsoleCommand("raidguardlite.sim")]
        private void CmdConsoleSim(ConsoleSystem.Arg arg) { if (arg.Connection == null && arg.Args != null && arg.Args.Length > 0) SendTelegramMessage(arg.Args[0].Trim(), Msg("TgRaidAlert", null, "K14", "TestRaider", "wall.external.high.stone")); }

        private bool IsAnyAuthorizedPlayerOnline(BuildingPrivlidge tc)
        {
            foreach (var auth in tc.authorizedPlayers) { BasePlayer p = BasePlayer.FindByID(auth); if (p != null && p.IsConnected) return true; }
            return false;
        }

        private void TrySendRaidAlert(BuildingPrivlidge tc, BasePlayer attacker, BaseCombatEntity target)
        {
            ulong tcId = tc.net.ID.Value;
            double now = CurrentUnixTime();
            if (_cupboardAlertCooldowns.TryGetValue(tcId, out double last) && (now - last) < _config.AlertCooldownSeconds) return;
            if (string.IsNullOrWhiteSpace(_config.BotToken) || _config.BotToken == "PUT_YOUR_TELEGRAM_BOT_TOKEN_HERE") return;

            HashSet<string> tgChats = new HashSet<string>();
            string langUser = null;
            foreach (var auth in tc.authorizedPlayers)
                if (_data.PlayerChatIds.TryGetValue(auth, out string chatId) && !string.IsNullOrWhiteSpace(chatId)) { tgChats.Add(chatId); if (langUser == null) langUser = auth.ToString(); }

            if (tgChats.Count == 0) return;
            _cupboardAlertCooldowns[tcId] = now;
            string text = Msg("TgRaidAlert", langUser, PositionToGrid(tc.transform.position), attacker.displayName, target.ShortPrefabName);
            foreach (string chatId in tgChats) SendTelegramMessage(chatId, text);
        }

        private void SendTelegramMessage(string chatId, string text)
        {
            string baseUrl = string.IsNullOrWhiteSpace(_config.ApiBaseUrl) ? "https://telegram.org" : _config.ApiBaseUrl.TrimEnd('/');
            string payload = JsonConvert.SerializeObject(new { chat_id = chatId, text = text, parse_mode = "HTML" });
            webrequest.Enqueue($"{baseUrl}/bot{_config.BotToken}/sendMessage", payload, (code, resp) => { if (code < 200 || code >= 300) PrintWarning($"Telegram API ({code}): {resp}"); }, this, RequestMethod.POST, new Dictionary<string, string> { ["Content-Type"] = "application/json" }, 10f);
        }

        private static string PositionToGrid(Vector3 pos)
        {
            const float cellSize = 146.3f;
            float half = World.Size / 2f;
            int x = Mathf.FloorToInt((pos.x + half) / cellSize), z = Mathf.FloorToInt((half - pos.z) / cellSize);
            string letters = "";
            while (x >= 0) { letters = (char)('A' + (x % 26)) + letters; x = (x / 26) - 1; }
            return $"{(letters == "" ? "A" : letters)}{Mathf.Max(0, z)}";
        }

        private static double CurrentUnixTime() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }
}

