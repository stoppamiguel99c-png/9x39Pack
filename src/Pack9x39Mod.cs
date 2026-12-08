// 9x39 Pack (AK-9, AK-9-01 2004 prototype, AK-12 9x39 & OTs-12 "Tiss") for SPT 4.1 (WTT-ServerCommonLib 3).
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace Pack9x39
{
    public record ModMetadata : IModMetadata
    {
        public string ModGuid { get; init; } = "com.miguer33.9x39pack";
        public string Name { get; init; } = "9x39 Pack";
        public string Author { get; init; } = "MigueR33";
        public List<string>? Contributors { get; init; } = new List<string>();
        public SemanticVersioning.Version Version { get; init; } = new SemanticVersioning.Version("1.1.0");
        public SemanticVersioning.Range SptVersion { get; init; } = new SemanticVersioning.Range("~4.1.0");
        public bool HasPrepatcher { get; init; } = false;
        public List<string>? Incompatibilities { get; init; } = new List<string>();
        public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } =
            new Dictionary<string, SemanticVersioning.Range>
            {
                { "com.wtt.commonlib", new SemanticVersioning.Range("~3.0.0") }
            };
        public string? Url { get; init; } = "";
        public string License { get; init; } = "MIT";
    }

    [Injectable(TypePriority = OnLoadOrder.Preload + 2)]
    public class Pack9x39Mod : IOnLoad
    {
        static readonly string[] CustomItemIds =
        {
            "6c28b080c2995ea61a125c1a", // OTs-12 "Tiss"
            "6cd0a3b408379919001a7358", // Kalashnikov AK-9
            "6c6c5064a224385abf4a1f20", // AK-9 20-rd magazine
            "6c88482f1ce66338d26790c7", // OTs-12 20-rd magazine
            "6ce69a15396a39603a9ecf1d", // OTs-12 muzzle brake
            "6c769b955c4a9f6f6eb8e91a", // OTs-12 dust cover with rear sight
            "6cc7550b295c3d009e7d4223", // SR3M.130 30-rd magazine (Black)
            "6cb0bc3dd6673e06aafa6dd3", // Izhmash AK-9-01 (2004 prototype)
            "6ce5cfedc343cef026feae5f", // AK-9-01 long barrel extension
            "6cf700153b59b600f1a22a9b", // AK-9-01 slotted flash hider
            "6c491c38908c41ce1243944e", // AK-9 QD sound suppressor
            "6ca682f10e1cd7541eea6087", // AK-9 gas tube
            "6ceba62bbe7102936abdfb13", // AK-9 polymer handguard with rail
            "6c528325173868020df5f224", // AK-9-01 sound suppressor
            "6cf2c14a41922795ebb4cb42", // Kalashnikov AK-12 9x39
            "6c1c0b8d5b14936ad03c106d", // AK-12 9x39 short gas tube
            "6cd201f237af3aa8e6ebb773", // AK-12 9x39 polymer handguard
            "6cb6ef03507287c524c2e2ee", // AK-12 9x39 cylindrical flash hider
            "6c264132229fde1634054941", // AK-12 9x39 sound suppressor
            "6cec3df37ba0c4968302e5bc", // AK-12 9x39 30-rd polymer magazine
        };

        readonly WTTServerCommonLib.WTTServerCommonLib wttCommon;
        readonly TemplateTable templates;
        readonly ISptLogger<Pack9x39Mod> log;

        public Pack9x39Mod(
            WTTServerCommonLib.WTTServerCommonLib wttCommon,
            TemplateTable templates,
            ISptLogger<Pack9x39Mod> log)
        {
            this.wttCommon = wttCommon;
            this.templates = templates;
            this.log = log;
        }

        public async Task OnLoadAsync(CancellationToken cancellationToken)
        {
            var asm = Assembly.GetExecutingAssembly();
            await wttCommon.CustomItemServiceExtended.CreateCustomItems(asm);
            await wttCommon.CustomAssortSchemeService.CreateCustomAssortSchemes(asm);

            int loaded = 0;
            foreach (var id in CustomItemIds)
            {
                if (templates.Items.ContainsKey(new MongoId(id)))
                    loaded++;
            }

            var message = $"[9x39 Pack] Loaded {loaded}/{CustomItemIds.Length} custom items.";
            if (loaded < CustomItemIds.Length)
                log.Error(message, null);
            else
                log.Info(message, null);
        }
    }
}
