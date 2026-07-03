using System;
using System.Linq;
using EnterpriseAPI.API;
using LabApi.Events.CustomHandlers;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;
using MEC;

namespace WebhookLogsEnterprise
{
    public class WebhookLogsEnterprise : Plugin<Config>
    {
        public override string Name => "WebhookLogsEnterprise";
        public override string Description => "Discord webhooks logs";
        public override string Author => "Cristian";
        public override Version Version => new(1, 0, 0);
        public override Version RequiredApiVersion { get; } = new(LabApiProperties.CompiledVersion);
        public override LoadPriority Priority { get; } = LoadPriority.Low;

        private EventHandlers eventsHandler;
        private CoroutineHandle _queueCoroutine;
        public static WebhookSender<LogType> logsWebhooKSender;
        
        public override void Enable()
        {
            if (Config.WebhookUrls == null || Config.WebhookUrls.Any(config => !config.Value.Contains("http")))
            {
                Logger.Warn("No se han indicado las urls de los webhook en la  configuracion");
                Disable();
            }
            else
            {
               logsWebhooKSender =  WebhookSender<LogType>.Build(Config.WebhookUrls);
               eventsHandler = new();
               CustomHandlersManager.RegisterEventsHandler(eventsHandler);
               _queueCoroutine = Timing.RunCoroutine(logsWebhooKSender.ManageQueue());
            }

        }

        public override void Disable()
        {
            if (eventsHandler != null)
                CustomHandlersManager.UnregisterEventsHandler(eventsHandler);

            if (_queueCoroutine.IsRunning)
                Timing.KillCoroutines(_queueCoroutine);
            
            eventsHandler = null;
            logsWebhooKSender = null;
        }
    }
}