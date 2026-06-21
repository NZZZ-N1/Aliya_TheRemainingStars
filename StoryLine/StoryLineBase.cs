using EasySaving;
using Fungus;
using GameUI;
using OverallTK.Generic;
using System;
using UnityEngine;

using Skipper = Aliya_TheRemainingStars.StoryLine.StoryLineWaitingSkipper;

namespace Aliya_TheRemainingStars.StoryLine
{
    public abstract class StoryLineBase
    {
        private static Flowchart currentFlowchart = FlowchartMgr.GetInstance().FlowchartIsExecuting;
        protected static FlowchartMgr flowchartMgr => FlowchartMgr.GetInstance();

        /// <summary>
        /// 需要播放的音乐的ID
        /// 为null表示不切换
        /// </summary>
        protected virtual string MusicID() => null;

        public static StoryLineBase ExecutingStoryLine { get; set; } = null;

        public StoryLineBase()
        {

        }

        protected abstract string StoryLine(Flowchart fc);

        public async void ExecuteStoryLine()
        {
            ExecutingStoryLine = this;
            QLog.Info($"开始执行故事线: {this.GetType().Name}");

            try
            {
                MyFlowchartLoader.Save(this);
                
                // 停止当前执行的流程图
                try
                {
                    if (flowchartMgr.FlowchartIsExecuting != null)
                    {
                        flowchartMgr.FlowchartIsExecuting.StopAllBlocks();
                        QLog.Info("已停止当前执行的区块");
                    }
                }
                catch (Exception ex)
                {
                    QLog.Warning($"停止区块时发生异常: {ex.Message}");
                }
                
                try
                {
                    flowchartMgr.StopNowExecutingFlowchart();
                    QLog.Info("已停止当前执行的流程图");
                }
                catch (Exception ex)
                {
                    QLog.Warning($"停止流程图时发生异常: {ex.Message}");
                }

                // 创建新的流程图对象
                try
                {
                    GameObject flowchartObj = new GameObject(this.GetType().Name);
                    Flowchart flowchart = flowchartObj.AddComponent<Flowchart>();
                    flowchart.name = "TheRemainingStars_" + this.GetType().Name;
                    
                    // 设置流程图管理器的当前执行流程图
                    try
                    {
                        System.Reflection.FieldInfo field = typeof(FlowchartMgr).GetField("flowchartIsExecuting",
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (field != null)
                        {
                            field.SetValue(flowchartMgr, flowchart);
                            flowchartMgr.NowFlowchartName = flowchart.name;
                            flowchartMgr.NowBlockName = "_";
                            flowchartMgr.NowCommandIndex = 0;
                            QLog.Info($"已设置新的流程图: {flowchart.name}");
                        }
                        else
                        {
                            QLog.Error("无法获取flowchartIsExecuting字段");
                        }
                    }
                    catch (Exception ex)
                    {
                        QLog.Error($"设置流程图时发生反射异常: {ex.ToString()}");
                    }

                    // 清除玩家选择窗口
                    try
                    {
                        var mainUI = SingletonMono<MainUI>.GetInstance();
                        if (mainUI != null && mainUI.PlayerChoiceWindow != null)
                        {
                            mainUI.PlayerChoiceWindow.Clear();
                            QLog.Info("已清除玩家选择窗口");
                        }
                    }
                    catch (Exception ex)
                    {
                        QLog.Warning($"清除玩家选择窗口时发生异常: {ex.Message}");
                    }
                    
                    // 设置基础心率
                    try
                    {
                        var playerResMgr = SingletonMono<PlayerResMgr>.GetInstance();
                        if (playerResMgr != null)
                        {
                            playerResMgr.SetHeartRateBase(INFO.BaseHeartRate);
                            QLog.Info($"已设置基础心率为{INFO.BaseHeartRate}");
                        }
                    }
                    catch (Exception ex)
                    {
                        QLog.Warning($"设置基础心率时发生异常: {ex.Message}");
                    }

                    //切换音乐
                    string musicID = MusicID();
                    if (musicID != null)
                    {
                        MusicController.ChangeBGMusic(musicID);
                        QLog.Log("已切换默认音乐:" + musicID, LogLevel.Warning);
                    }

                    //等待
                    {
                        SavingPack pack = DataSaving.Load(kFile_Wait, true);
                        if (pack != null)
                        {
                            DateTime waitToTime = pack.TryGetValue(kKey_Wait, DateTime.Now);
                            if (waitToTime.Second <= 1)
                                goto NOWAIT;
                            SingletonMono<MainUI>.GetInstance().ToggleTimerAni(true);
                            Skipper.Skip = false;
                            QLog.Info("等待开始...");
                            for (; ; )
                            {
                                await System.Threading.Tasks.Task.Delay(200);
                                if (Skipper.Skip)
                                {
                                    SavingPack _pack = new SavingPack();
                                    _pack.Add(kKey_Wait, DateTime.Now);
                                    DataSaving.Save(_pack, kFile_Wait);
                                    waitToTime = DateTime.Now;
                                    QLog.Info("已跳过等待");
                                }
                                if (DateTime.Now >= waitToTime)
                                    break;
                            }
                            QLog.Info("等待结束");
                        NOWAIT:
                            SingletonMono<MainUI>.GetInstance().ToggleTimerAni(false);
                        }
                    }

                    // 执行故事线
                    string str = StoryLine(flowchart);
                    if (!string.IsNullOrEmpty(str))
                    {
                        flowchart.ExecuteBlock(str);
                        QLog.Info($"已开始执行故事线区块: {str}");
                    }
                    else
                    {
                        QLog.Error("StoryLine方法返回空字符串，无法执行区块");
                    }
                }
                catch (Exception ex)
                {
                    QLog.Error($"创建和执行流程图时发生异常: {ex.ToString()}");
                    // 尝试清理创建的对象
                    try
                    {
                        GameObject flowchartObj = GameObject.Find(this.GetType().Name);
                        if (flowchartObj != null)
                        {
                            UnityEngine.Object.Destroy(flowchartObj);
                            QLog.Info("已清理创建的流程图对象");
                        }
                    }
                    catch { }
                }
            }
            catch(Exception ex)
            {
                QLog.Error($"故事线执行过程中发生异常: {ex.ToString()}");
            }

            for (; ; )
            {
                await System.Threading.Tasks.Task.Delay(500);
                if (ExecutingStoryLine == null)
                    break;
            }

            uint timeWait = GetWaitingTimeForNextFlowchart();
            if (timeWait > 0)
            {
                DateTime currentTime = DateTime.Now;
                DateTime futureTime = currentTime.AddSeconds(timeWait);
                SavingPack pack = new SavingPack();
                pack.Add(kKey_Wait, futureTime);
                DataSaving.Save(pack, kFile_Wait);
            }
            else
            {
                SavingPack pack = new SavingPack();
                pack.Add(kKey_Wait, DateTime.Now);
                DataSaving.Save(pack, kFile_Wait);
            }

            MessageRecorder.Save();
            Type t = GetNextStoryLineType();
            if (t != null)
            {
                MyFlowchartLoader.Save(t);
                MyFlowchartLoader.Load(false);
            }
            QLog.Info($"故事线执行结束: {this.GetType().Name}");
        }

        public const string kFile_Wait = "Waiting";
        public const string kKey_Wait = "value";

        protected abstract Type GetNextStoryLineType();

        /// <summary>
        /// 必须在StoryLine执行完成后调用它！
        /// 注：是Block执行完成后，不是方法结束时
        /// </summary>
        protected void OnStoryLineEnd()
        {
            ExecutingStoryLine = null;
        }

        /// <summary>
        /// 开启下一个流程需要等待的时间
        /// 单位:秒
        /// 该方法会在故事线结束后被调用
        /// </summary>
        protected virtual uint GetWaitingTimeForNextFlowchart() => 0;

        protected Block CreateBlock(string name, Flowchart fc)
        {
            return FlowchartBuilder.CreateBlock(fc, name);
        }

        protected Block CreateBlock(Flowchart fc) => CreateBlock("RND" + new System.Random().Next(1000000, 9999999), fc);

        protected void SetHeartRate(int value)
        {
            var playerResMgr = SingletonMono<PlayerResMgr>.GetInstance();
            if (playerResMgr != null)
                playerResMgr.SetHeartRateBase(value);
        }
        protected void SetHeartRateRelatively(int value) => SetHeartRate(INFO.BaseHeartRate + value);

        public static string PlayerName
        {
            get
            {
                var playerData = SingletonMono<DataMgr>.GetInstance().LoadPlayerData();
                if (playerData.variableArrayTable.ToDicTable().stringVariables.TryGetValue("name", out var name))
                    return name ?? "&ERROR&";
                return "PLAYER";
            }
        }
    }
}