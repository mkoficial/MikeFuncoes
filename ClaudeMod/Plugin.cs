using System.Runtime.InteropServices;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;

namespace ClaudeMod;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BasePlugin
{
    public const string PluginGuid = "br.mkoficial.claudemod";
    public const string PluginName = "Claude Mod";
    public const string PluginVersion = "0.1.0";

    internal static ConfigEntry<int> TrapDuration = null!;
    internal static ConfigEntry<int> TrapCount = null!;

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

        Log.LogInfo($"{PluginName} {PluginVersion}: plugin inicializado.");
        Log.LogInfo($"Diagnóstico: framework={AppContext.TargetFrameworkName}; runtime={Environment.Version}; arquitetura={RuntimeInformation.ProcessArchitecture}; SO={RuntimeInformation.OSDescription}.");
        Log.LogInfo($"Configuração carregada: duração={TrapDuration.Value}s; quantidade={TrapCount.Value}.");
        Log.LogWarning("Build de diagnóstico: nenhuma mecânica de jogo foi ativada. Integração com Among Us/EriMods ainda não validada.");
    }
}
