using Aliya_TheRemainingStars.StoryLine;
using BepInEx;
using BepInEx.Unity.Mono;
using EasySaving;
using OverallTK.Generic;
using System;
using System.IO;
using UnityEngine;

namespace Aliya_TheRemainingStars
{
    [BepInPlugin(INFO.PluginGuid, INFO.PluginName, INFO.PluginVersion)]
    public class GameLinker : BaseUnityPlugin
    {
        private FlowchartMgr flowchartMgr;
        float time_1_1 = 0;
        
        public void Awake()
        {
            new QLog(Logger);
            new ForcedMsgSender();
            DataMgrRestartInterceptor.Apply();
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, INFO.SaveFolderName);
            QLog.Log("余星存档路径:" + path, UnityEngine.LogType.Log);
            new SavingInfo(path, INFO.SaveFileExtension, transform);
            QLog.Log($"<{INFO.PluginName}> 加载完成", UnityEngine.LogType.Log);
            
            // 缓存FlowchartMgr实例
            flowchartMgr = FlowchartMgr.GetInstance();
        }

        public void Start()
        {
            QLog.Log("已初始化子组件", LogLevel.Warning);
            new GameObject("WindowNameSetter").AddComponent<WindowNameSetter>();
            var v = new GameObject("StoryLineWaitingSkipper").AddComponent<StoryLineWaitingSkipper>();
            DontDestroyOnLoad(v.gameObject);
        }

        public void Update()
        {
            // 检查flowchartMgr是否为null，如果是则尝试重新获取
            if (flowchartMgr == null)
            {
                flowchartMgr = FlowchartMgr.GetInstance();
                if (flowchartMgr != null)
                {
                    QLog.Log("重新获取FlowchartMgr实例成功", UnityEngine.LogType.Log);
                }
                return; // 如果仍然为null，直接返回
            }
            
            // 只在需要时获取流程图和区块名称
#if DEBUG
            if (Input.GetKeyDown(KeyCode.F5))
            {
                flowchartMgr.ExecuteFlowChart(INFO.FlowchartName_Daily2_4, INFO.BlockName_End);
            }
            if (Input.GetKeyDown(KeyCode.F6))
            {
                string flowchartNameDebug = flowchartMgr.NowFlowchartName;
                string blockNameDebug = flowchartMgr.NowBlockName;
                QLog.Log(flowchartNameDebug + "/" + blockNameDebug, UnityEngine.LogType.Log);
            }
#endif

            // 检查特定场景
            string flowchartName = flowchartMgr.NowFlowchartName;
            string blockName = flowchartMgr.NowBlockName;
            
            if (flowchartName == INFO.FlowchartName_Daily2_4 && blockName == INFO.BlockName_Next)
            {
                flowchartMgr.NowBlockName = INFO.BlockName_Loading;
                MyFlowchartLoader.Load(true);
            }

            bool b = 
                flowchartName == INFO.FlowchartName_1_1 ||
                flowchartName == "玩家没有即时回答" ||
                flowchartName == "RE"
                ;
            if (b)
                time_1_1 += Time.deltaTime;
            else
                time_1_1 = 0;
            if (time_1_1 > INFO.TimeThreshold_1_1)
            {
                if (MyFlowchartLoader.HaveSaving() && StoryLineBase.ExecutingStoryLine == null)
                {
                    QLog.Log("正在加载余星存档", UnityEngine.LogType.Log);
                    MyFlowchartLoader.Load(true);
                }
                time_1_1 = 0;
            }
        }
    }
}