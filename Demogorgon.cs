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
            patrolPoints.Add(new UnityEngine.Vector3(-40.50f, 1.53f, 91.37f));
            patrolPoints.Add(new UnityEngine.Vector3(-33.60f, 1.49f, 87.87f));
            patrolPoints.Add(new UnityEngine.Vector3(-43.43f, 1.34f, 84.34f));


            EnemyOverworld overworld = new EnemyOverworldBuilder()
                                        .SetSceneName("Woods")
                                        .SetRotation(UnityEngine.Quaternion.Euler(0f, 90f, 0f))
                                        .SetPosition(new UnityEngine.Vector3(-40.50f, 1.53f, 91.37f))
                                        .SetIdleAnimName("idle")
                                        .SetPatrolPositions(patrolPoints)
                                        .SetAttackAnimName("idle")
                                        .SetawareSoundName("aware")
                                        .SetfootstepSoundName("footstep")
                                        .SetLeapOnPunch(true)
                                        .SetPunchSoundName("punch")
                                        .Create();

            Enemy demogorgon = new EnemyBuilder()
                               .SetLevel(1)
                               .Sethealth(100)
                               .SetCum(cum)
                               .SetPrefab(prefab)
                               .SetOverworld(overworld)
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


