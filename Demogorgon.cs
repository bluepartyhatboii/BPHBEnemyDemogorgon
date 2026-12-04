using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using BPHBEnemyLoader;
using BPHBEnemyLoader.EnemyData;
using BPHBEnemyLoader.Builders;
using System.Numerics;

namespace BPHBEnemyDemigorgon
{
    [BepInPlugin(PluginGuid, PluginName,PluginVersion)]
    [BepInDependency("com.bphb.enemyloader", BepInDependency.DependencyFlags.HardDependency)]
    public class Demogorgon : BaseUnityPlugin
    {
        public const string PluginGuid = "com.bphb.demigorgon";
        public const string PluginName = "BPHBDemogorgon";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource? Log;
        internal static Harmony? Harmony;

#pragma warning disable IDE0051
        private void Awake()
        {
            Log = Logger;


            Log.LogInfo($"{PluginName} initializing...");

            Harmony = new Harmony(PluginGuid);
            Harmony.PatchAll();
            try
            {
                LoadDemogorgon(Log);
            }catch(Exception e)
            {
                Log.LogInfo(e.Message);
            }

            Log.LogInfo($"{PluginName} initialized!");
        }

        private void LoadDemogorgon(ManualLogSource log)
        {
            EnemyCum cum = new EnemyCumBuilder()
                            .SetCumReductionPerEjaculation(1)
                            .SetDamagePerEjaculation(1)
                            .SetDelayBetweenEjaculationsMs(1)
                            .SetLustGainPerEjaculation(1)
                            .SetMaxCum(1)
                            .Create();

            EnemyPrefab prefab = new EnemyPrefabBuilder()
                                   .SetAssetBundle("BPHBEnemyDemogorgon/demogorgon")
                                   .SetPrefabName("assets/demogorgon.prefab")
                                   .Create(log);

            List<UnityEngine.Vector3> patrolPoints = new List<UnityEngine.Vector3>();
            patrolPoints.Add(new UnityEngine.Vector3(-4.65f, 0f, 17.17f));
            patrolPoints.Add(new UnityEngine.Vector3(-3.65f, 0f, 17.17f));

            EnemyOverworld overworld = new EnemyOverworldBuilder()
                                        .SetSceneName("PoliceBasement")
                                        .SetRotation(UnityEngine.Quaternion.Euler(0f, 90f, 0f))
                                        .SetPosition(new UnityEngine.Vector3(-4.65f, 0f, 17.17f))
                                        .SetIdleAnimName("idle")
                                        .SetPatrolPositions(patrolPoints)
                                        .Create();

            Enemy demogorgon = new EnemyBuilder()
                               .SetLevel(1)
                               .Sethealth(100)
                               .SetCum(cum)
                               .SetPrefab(prefab)
                               .Create();

            EnemyLoaderAPI.LoadEnemy(demogorgon);
            
        }

        private void OnDestroy()
        {
            Harmony?.UnpatchSelf();

            Log.LogInfo($"{PluginName} unloaded.");
        }
    }
}


