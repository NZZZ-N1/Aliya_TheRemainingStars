using Aliya_TheRemainingStars.StoryLine;
using EasySaving;
using HarmonyLib;
using System;
using System.Linq;
using System.Reflection;

namespace Aliya_TheRemainingStars
{
    public static class DataMgrRestartInterceptor
    {
        public static void Apply()
        {
            Harmony.CreateAndPatchAll(typeof(DataMgrRestartInterceptor));
            QLog.Log("拦截已创建", UnityEngine.LogType.Log);
        }

        [HarmonyPrefix, HarmonyPatch(typeof(DataMgr), nameof(DataMgr.ClearPlayerDataForRuntime))]
        public static bool Prefix()
        {
            QLog.Log("游戏已重启，重置存档", UnityEngine.LogType.Log);
            MyFlowchartLoader.Remove();
            MessageRecorder.Clear();
            StoryLineBase.ExecutingStoryLine = null;

            SavingPack pack = new SavingPack();
            pack.Add(StoryLineBase.kKey_Wait, DateTime.Now);
            DataSaving.Save(pack, StoryLineBase.kFile_Wait);

            return true;
        }
    }
}
