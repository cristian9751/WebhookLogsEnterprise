using System.Collections.Generic;
using System.ComponentModel;

namespace WebhookLogsEnterprise
{
    public class Config
    {
        [Description("Debug: ")] public bool Debug { get; set; } = false;

        public Dictionary<LogType, string> WebhookUrls { get; set; } = new()
        {
            [LogType.CommandLogs] = "Url Webhook para logs de comandos",
            [LogType.GameLogs] = "Url Webhook para logs del juego",
            [LogType.ConsoleCommandLogs] = "Url Webhook para logs de commandos de consola",
            [LogType.KillLogs] = "Url Webhook para logs de kill y danyo",
            [LogType.JoinLogs] = "Url para logs de servidor y rondas",
            [LogType.BanLogs] = "Url del webhook para mostrar los bans del servidor"
        };
    }
}