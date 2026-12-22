using System.Reflection;
using System.Runtime.InteropServices;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;

namespace ClaudeMod;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BasePlugin
{
    public const string PluginGuid = "br.mkoficial.claudemod";
    public const string PluginName = "Claude Mod";
    public const string PluginVersion = "0.2.0";

    internal static ConfigEntry<int> TrapDuration = null!;
    internal static ConfigEntry<int> TrapCount = null!;
    private Harmony? _harmony;
    private static ManualLogSource? PluginLog;

    public override void Load()
    {
        TrapDuration = Config.Bind(
            "Claude",
            "TrapDurationSeconds",
            10,
            new ConfigDescription("Tempo pretendido de cada armadilha (5, 10 ou 15 segundos).",
                new AcceptableValueList<int>(5, 10, 15)));

        TrapCount = Config.Bind(
            "Claude",
            "TrapCount",
            1,
            new ConfigDescription("Quantidade pretendida de armadilhas por partida (1 a 5).",
                new AcceptableValueRange<int>(1, 5)));

        PluginLog = Log;
        Log.LogInfo($"{PluginName} {PluginVersion}: plugin inicializado.");
        Log.LogInfo($"Diagnóstico: framework={AppContext.TargetFrameworkName}; runtime={Environment.Version}; arquitetura={RuntimeInformation.ProcessArchitecture}; SO={RuntimeInformation.OSDescription}.");
        Log.LogInfo($"Configuração carregada: duração={TrapDuration.Value}s; quantidade={TrapCount.Value}.");

        InstallMeetingProbe();
    }

    private void InstallMeetingProbe()
    {
        try
        {
            var meetingHudType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("MeetingHud", throwOnError: false))
                .FirstOrDefault(type => type is not null);

            if (meetingHudType is null)
            {
                Log.LogWarning("Claude: tipo MeetingHud ainda não foi encontrado nos assemblies carregados. A sonda de reunião não foi instalada.");
                return;
            }

            var startMethod = AccessTools.Method(meetingHudType, "Start");
            if (startMethod is null)
            {
                Log.LogWarning("Claude: MeetingHud foi encontrado, mas o método Start não foi localizado. A sonda de reunião não foi instalada.");
                return;
            }

            _harmony = new Harmony(PluginGuid);
            var prefix = typeof(Plugin).GetMethod(
                nameof(MeetingHudStartPrefix),
                BindingFlags.Static | BindingFlags.NonPublic);

            if (prefix is null)
            {
                Log.LogError("Claude: método interno da sonda não foi localizado.");
                return;
            }

            _harmony.Patch(startMethod, prefix: new HarmonyMethod(prefix));
            Log.LogInfo($"Claude: sonda instalada em {meetingHudType.FullName}.Start().");

            var playerControlType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PlayerControl", throwOnError: false))
                .FirstOrDefault(type => type is not null);

            var reportMethod = playerControlType is null
                ? null
                : AccessTools.Method(playerControlType, "ReportDeadBody");

            var reportPrefix = typeof(Plugin).GetMethod(
                nameof(ReportDeadBodyPrefix),
                BindingFlags.Static | BindingFlags.NonPublic);

            if (reportMethod is null || reportPrefix is null)
            {
                Log.LogWarning("Claude: PlayerControl.ReportDeadBody não foi localizado. A detecção do jogador que solicita reunião não foi instalada.");
                return;
            }

            _harmony.Patch(reportMethod, prefix: new HarmonyMethod(reportPrefix));
            Log.LogInfo($"Claude: sonda instalada em {playerControlType!.FullName}.ReportDeadBody(). Esta sonda apenas registra o evento; não bloqueia nem altera a reunião.");
        }
        catch (Exception exception)
        {
            Log.LogError($"Claude: não foi possível instalar a sonda de MeetingHud: {exception}");
        }
    }

    private static void MeetingHudStartPrefix()
    {
        try
        {
            PluginLog?.LogInfo("SONDA: MeetingHud.Start() foi chamado; uma reunião começou.");
        }
        catch
        {
            // A sonda nunca deve interromper a inicialização normal de uma reunião.
        }
    }

    private static void ReportDeadBodyPrefix(object __instance)
    {
        try
        {
            var playerType = __instance.GetType();
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var playerId = playerType.GetProperty("PlayerId", flags)?.GetValue(__instance)
                ?? playerType.GetField("PlayerId", flags)?.GetValue(__instance);

            PluginLog?.LogInfo(
                $"SONDA: PlayerControl.ReportDeadBody() chamado; tipo={playerType.FullName}; PlayerId={playerId ?? "não identificado"}.");
        }
        catch (Exception exception)
        {
            PluginLog?.LogWarning($"SONDA: ReportDeadBody foi chamado, mas não foi possível ler o jogador: {exception.GetType().Name}.");
        }
    }
}
