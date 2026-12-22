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
            new ConfigDescription("Tempo que cada armadilha permanece ativa (5, 10 ou 15 segundos).",
                new AcceptableValueList<int>(5, 10, 15)));

        TrapCount = Config.Bind(
            "Claude",
            "TrapCount",
            1,
            new ConfigDescription("Quantidade de armadilhas por partida (1 a 5).",
                new AcceptableValueRange<int>(1, 5)));

        Log.LogInfo($"{PluginName} {PluginVersion} carregado.");
        Log.LogWarning("Protótipo inicial: integração com o botão de reunião e RPC de morte ainda depende das APIs exatas do EriMods/CriCri BR.");
    }
}
