using BepInEx;
using BepInEx.Logging;
using BPHBEnemyLoader;
using BPHBEnemyLoader.Battle;
using BPHBEnemyLoader.EnemyData;
using HarmonyLib;
using System.Drawing.Text;
using System.Numerics;
using UnityEngine;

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
                Log.LogInfo(e.StackTrace);
            }

            Log.LogInfo($"{PluginName} initialized!");
        }

        private void LoadDemogorgon(ManualLogSource log)
        {

            string absPath = Path.Combine(BepInEx.Paths.PluginPath, "BPHBEnemyDemogorgon/demogorgon");
            AssetBundle bundle = AssetBundle.LoadFromFile(absPath);
            if (bundle == null)
            {
                throw new Exception("Could not find asset bundle: " + "BPHBEnemyDemogorgon/demogorgon");
            }
            EnemyPrefab prefab = new EnemyPrefab(bundle, "assets/demo1.prefab");
            EnemyOverworld overworld = GetOverworldConfig(bundle);

            RuntimeAnimatorController luciAnimator = bundle.LoadAsset<RuntimeAnimatorController>("LuciBattleAnim");


            EnemyBattle battle = new EnemyBattle(new EnemyAttackSequences(GetAttackSequencesConfig()), "Run", luciAnimator);

            Enemy demogorgon = new Enemy(1, 100, prefab, overworld, battle);

            EnemyLoaderAPI.LoadEnemy(demogorgon);
        }

        private Dictionary<EnemyBattleState, List<EnemyBattleAttack>> GetAttackSequencesConfig()
        {
            Dictionary<EnemyBattleState, List<EnemyBattleAttack>> sequences = new Dictionary<EnemyBattleState, List<EnemyBattleAttack>>();

            List<EnemyBattleAttack> attackList = new List<EnemyBattleAttack>();
            attackList.Add(GetAttack1());

            sequences.Add(EnemyBattleState.IDLE, attackList);

            return sequences;
        }

        private EnemyBattleAttack GetAttack1()
        {
            EnemyBattleAttack attack = new EnemyBattleAttack();
            attack.source = EnemyBattleState.IDLE;
            attack.target = EnemyBattleState.IDLE;
            attack.probability = 100f;
            attack.isAllowedWhenPlayerVulnerable = true;
            attack.isPriorityAttackWhenPlayerVulnerable = false;
            attack.name = "Claw!";
            attack.animName = "Run";
            attack.battleLogActionText = "uses claw";
            attack.animSpeed = 1;
            attack.duration = 1;
            attack.lustDamagePerThrust = 0;
            attack.cumAnimName = "idle";
            attack.cumDuration = 5;
            attack.grab = false;

            return attack;
        }

        private EnemyOverworld GetOverworldConfig(AssetBundle bundle)
        {
            List<UnityEngine.Vector3> patrolPoints = new List<UnityEngine.Vector3>();
            patrolPoints.Add(new UnityEngine.Vector3(-46.91f, 0.09f, 84.74f));
            patrolPoints.Add(new UnityEngine.Vector3(-39.23f, 0.21f, 80.06f));
            patrolPoints.Add(new UnityEngine.Vector3(-34.85f, 0.44f, 88.73f));

            List<string> footsteps = new List<string>();
            footsteps.Add("assets/sounds/footstep1.ogg");
            footsteps.Add("assets/sounds/footstep2.ogg");
            footsteps.Add("assets/sounds/footstep3.ogg");
            footsteps.Add("assets/sounds/footstep4.ogg");

            return new EnemyOverworld(bundle, "Woods", new UnityEngine.Vector3(-46.91f, 0.09f, 84.74f), UnityEngine.Quaternion.Euler(0f, 90f, 0f), "Idle", patrolPoints, "Idle", footsteps, "aware", "punch", true);
        }

        private void OnDestroy()
        {
            Harmony?.UnpatchSelf();

            Log.LogInfo($"{PluginName} unloaded.");
        }
    }
}


