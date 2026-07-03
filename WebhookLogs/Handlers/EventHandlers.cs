using System;
using System.Linq;
using System.Text;
using EnterpriseAPI.API;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp079Events;
using LabApi.Events.Arguments.Scp106Events;
using LabApi.Events.Arguments.Scp914Events;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Arguments.WarheadEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Extensions;
using PlayerStatsSystem;
using CommandType = LabApi.Features.Enums.CommandType;


namespace WebhookLogsEnterprise
{
    class EventHandlers : CustomEventsHandler
    {
        public override void OnServerLczDecontaminationStarting(LczDecontaminationStartingEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                "DESCONTAMINCACION: Se ha activado la descontaminacion",
                LogType.GameLogs);
        }

        public override void OnPlayerActivatingGenerator(PlayerActivatingGeneratorEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"GENERADORES: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha activado un generador en {ev.Generator.Room.Name}",
                LogType.GameLogs);
        }

        public override void OnWarheadStarting(WarheadStartingEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"WARHEAD: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha activado la warhead y va a detonar en {ev.WarheadState.StartTime}",
                LogType.GameLogs);
        }

        public override void OnWarheadStopping(WarheadStoppingEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"WARHEAD: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha desactivado la warhead con {ev.WarheadState.StartTime}",
                LogType.GameLogs);
        }

        public override void OnWarheadDetonated(WarheadDetonatedEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                "WARHEAD: Se ha detonado la Alpha Warhead",
                LogType.GameLogs);
        }

        public override void OnServerWaitingForPlayers()
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                "SERVIDOR: Iniciando ronda...",
                LogType.JoinLogs);
        }

        public override void OnServerRoundStarted()
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                "SERVIDOR: Se ha iniciado una ronda.",
                LogType.JoinLogs);
        }

        public override void OnServerRoundEnded(RoundEndedEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"GANADOR: Ha finalizado una ronda y ha ganado {ev.LeadingTeam}",
                LogType.JoinLogs);
        }

        public override void OnServerWaveRespawning(WaveRespawningEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"SPAWN: Han spawneado {ev.Wave.Faction}",
                LogType.GameLogs);
        }

        public override void OnScp914KnobChanging(Scp914KnobChangingEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"914: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha cambiado el switch de la 914 a {ev.KnobSetting}",
                LogType.GameLogs);
        }
        public override void OnPlayerUsingItem(PlayerUsingItemEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"ITEM: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha cogido {ev.UsableItem.Base.Name}",
                LogType.GameLogs);
          
        }
        public override void OnPlayerTriggeringTesla(PlayerTriggeringTeslaEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"SCP079: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha activado un tesla en {ev.Tesla.Room.Name}",
                LogType.GameLogs);
        }

        public override void OnPlayerPickingUpItem(PlayerPickingUpItemEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"ITEMS: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha cogido {ev.Pickup.Type}",
                LogType.GameLogs);
        }

        public override void OnScp079LevelingUp(Scp079LevelingUpEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"SCP079: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha subido de nivel a {ev.Tier}",
                LogType.GameLogs);
        }

        public override void OnPlayerLeavingPocketDimension(PlayerLeavingPocketDimensionEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"DIMENSION: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha escapado de la dimension de bolsillo",
                LogType.GameLogs);
        }

        public override void OnPlayerEnteringPocketDimension(PlayerEnteringPocketDimensionEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"DIMENSION: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha entrado en la dimension de bolsillo",
                LogType.GameLogs);
        }

        public override void OnPlayerUnlockingWarheadButton(PlayerUnlockingWarheadButtonEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"WARHEAD: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha abierto el cover del boton de detonacion de la warhead",
                LogType.GameLogs);
        }

        public override void OnPlayerTriggeredTesla(PlayerTriggeredTeslaEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"TESLA: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha pasado un tesla en {ev.Tesla.Room.Name}",
                LogType.GameLogs);
        }

        public override void OnPlayerThrowingProjectile(PlayerThrowingProjectileEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"ITEMS: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha lanzado {ev.ThrowableItem.Base.Name}",
                LogType.GameLogs);
        }
        

        public override void OnPlayerHurting(PlayerHurtingEventArgs ev)
        {
            if (ev.Attacker is null)
                return;

            float damage = 0;

            if (ev.DamageHandler is StandardDamageHandler handler)
            {
                damage = handler.Damage;
            }
            
            
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"HERIDA: {ev.Attacker.Nickname} - {ev.Attacker.UserId} ({ev.Attacker.Role.GetFullName()}) ha dañado a {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) por { damage }  con {Functions.GetDamageHandlerBaseWeaponName(ev.DamageHandler)}",
                LogType.KillLogs);
        }

        public override void OnServerCommandExecuted(CommandExecutedEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"{ev.Sender.Nickname} ha utilizado el comando ${ev.CommandName} en ${ev.CommandType.ToString()}", ev.CommandType == CommandType.Client  ? LogType.ConsoleCommandLogs : LogType.CommandLogs);
        }

        public override void OnPlayerDying(PlayerDyingEventArgs ev)
        {
            if (ev.Attacker is null) return;
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(
                $"MUERTE: {ev.Attacker.Nickname} - {ev.Attacker.UserId} ({ev.Attacker.Role.GetFullName()}) ha matado a {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) con {Functions.GetDamageHandlerBaseWeaponName(ev.DamageHandler)}",
                LogType.KillLogs);
        }

        public override void OnPlayerInteractedDoor(PlayerInteractedDoorEventArgs ev)
        {
            string accion = ev.Door.IsOpened ? "ha abierto" : ev.CanOpen ? "ha cerrado" : "ha tratado de abrir";
            string doorName = ev.Door.Rooms.Select(room => room.Name.ToString()).FirstOrDefault(roomName => roomName != "Unnamed") ?? ev.Player.Zone.ToString();
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"PUERTAS: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) {accion}  ({ev.Door.NameTag}) en {doorName}", LogType.GameLogs);
        }
        

        public override void OnPlayerInteractingElevator(PlayerInteractingElevatorEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"ASCENSORES: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha usado un ascensor", LogType.GameLogs);
        }

        public override void OnPlayerInteractedElevator(PlayerInteractedElevatorEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"ASCENSORES: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha usado un ascensor", LogType.GameLogs);

        }

        public override void OnPlayerInteractingLocker(PlayerInteractingLockerEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"TAQULLAS: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha abierto una taquilla", LogType.GameLogs);

        }

        public override void OnPlayerUsingIntercom(PlayerUsingIntercomEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"INTERCOM: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha comenzado a hablar por intercom", LogType.GameLogs);

        }

        public override void OnPlayerCuffing(PlayerCuffingEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"ESPOSAR: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha esposado a {ev.Target.Nickname} - {ev.Target.UserId} ({ev.Target.Role.GetFullName()})", LogType.GameLogs);
        }

        public override void OnPlayerUncuffing(PlayerUncuffingEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"ESPOSAR: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha desesposado a {ev.Target.Nickname} - {ev.Target.UserId} ({ev.Target.Role.GetFullName()})", LogType.GameLogs);
        }

        public override void OnScp106TeleportingPlayer(Scp106TeleportingPlayerEvent ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"SCP106: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()} se ha teletransportado como 106)", LogType.GameLogs);
        }

        public override void OnPlayerDroppedItem(PlayerDroppedItemEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"ITEMS: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha tirado {ev.GetType()}", LogType.GameLogs);
        }

        public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"UNIDO: {ev.Player.Nickname} - {ev.Player.UserId} con la ip {ev.Player.IpAddress} se ha unido al servidor", LogType.JoinLogs);
        }

        public override void OnPlayerLeft(PlayerLeftEventArgs ev)
        {
            string tipoDesconexion = ev.Player.IsAlive ? "DESCONECTADO EN PARTIDA" : "DESCONECTADO MUERTO";
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"{tipoDesconexion}: {ev.Player.Nickname} - {ev.Player.UserId} ha abandanoda el servidor como {ev.Player.Role.GetFullName()}", LogType.JoinLogs);
        }

        public override void OnPlayerChangingRole(PlayerChangingRoleEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"{ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha cambiado de rol a {ev.NewRole.GetFullName()}", LogType.GameLogs);
        }

        public override void OnPlayerChangingItem(PlayerChangingItemEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"{ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha  cambiado el item de su mano a {ev.NewItem} ", LogType.GameLogs);
        }
        
        public override void OnScp914Activating(Scp914ActivatingEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"{ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha activado la 914", LogType.GameLogs);
        }

        public override void OnPlayerDroppingAmmo(PlayerDroppingAmmoEventArgs ev)
        {
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage($"ITEMS: {ev.Player.Nickname} - {ev.Player.UserId} ({ev.Player.Role.GetFullName()}) ha tirado {ev.Amount} municion de tipo {ev.GetType()}", LogType.GameLogs);
        }

        public override void OnPlayerBanning(PlayerBanningEventArgs ev)
        {   
            TimeSpan time = TimeSpan.FromSeconds(ev.Duration);
            String duracion = $"{time.Days} dias, " + $"{time.Hours} horas, " + $"{time.Minutes}minutos.";
            Functions.BroadcastToAll(5, $"<color=red>{ev.Issuer.Nickname}</color> ha baneado a <color=orange>{ev.Player.Nickname}</color> por <color=red>{ev.Reason}</color> durante <color=orange>{duracion}</color> ");
            String logMessage = "----------BAN----------" + "\n" +
                                $"**Usuario baneado: **" + ev.Player.Nickname + "\n" +
                                 "**Baneado por: **" + ev.Issuer.Nickname + "\n" +
                                "**Razón del baneo: **" + ev.Reason + "\n" +
                                "**Duración: ** "  + duracion;
            WebhookLogsEnterprise.logsWebhooKSender.AddMessage(logMessage, LogType.BanLogs);
            
        }
    }
}   