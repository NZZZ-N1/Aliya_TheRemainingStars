using Aliya_TheRemainingStars.StoryLine;
using Aliya_TheRemainingStars.StoryLine.Example;
using EasySaving;
using OverallTK.Generic;
using System;

namespace Aliya_TheRemainingStars
{
    /// <summary>
    /// 从此处加载余星的流程
    /// </summary>
    public class MyFlowchartLoader
    {

        public static void Save(StoryLineBase sl)
        {
            Save(sl != null ? sl.GetType() : typeof(StoryLine.SL0.SL_Prologue));
        }

        public static void Save(Type type)
        {
            if (!type.IsSubclassOf(typeof(StoryLineBase)))
                throw new System.TypeAccessException("None accessible type");
            SavingPack pack = new SavingPack();
            pack.Add(INFO.SaveKey, type == null ? null : type.FullName);
            DataSaving.Save(pack, INFO.SaveFileName);
            QLog.Log("存档已保存:" + type.Name, UnityEngine.LogType.Log);
        }

        public static void Remove()
        {
            SavingPack pack = new SavingPack();
            pack.Add(INFO.SaveKey, (string)null);
            DataSaving.Save(pack, INFO.SaveFileName);
        }

        //是否存在余星存档
        public static bool HaveSaving()
        {
            SavingPack pack = DataSaving.Load(INFO.SaveFileName, true);
            if (pack == null)
                return false;
            var typeName = pack.TryGetValue<string>(INFO.SaveKey, null);
            if (string.IsNullOrEmpty(typeName))
                return false;
            QLog.Log("S:" + typeName, UnityEngine.LogType.Log);
            return true;
        }

        public static void Load(bool loadForFirstTime)
        {
            if (loadForFirstTime)
            {
                try
                {
                    SingletonMono<MessageMgr>.GetInstance().ClearAllMessages();
                }
                catch
                {

                }
            }

            if (loadForFirstTime)
            {
                MessageRecorder.Dump();
                QLog.Log("<余星>故事线已启动", UnityEngine.LogType.Log);
                QLog.Log("作者:Bilibili-奈盏TrAnslucEnt (.Aka Enzera)", UnityEngine.LogType.Log);
            }

            SavingPack pack = DataSaving.Load(INFO.SaveFileName, true);
            Type type = null;
            string typeName = null;
            if (pack == null)
            {
                Save(null as StoryLineBase);
                typeName = null;
            }
            else
            {
                typeName = pack.TryGetValue<string>(INFO.SaveKey, null);
            }
            if (string.IsNullOrEmpty(typeName))
            {
                type = typeof(StoryLine.SL0.SL_Prologue);
            }
            else
            {
                type = Type.GetType(typeName);
                if (type == null)
                {
                    var currentAssembly = System.Reflection.Assembly.GetExecutingAssembly();
                    type = currentAssembly.GetType(typeName);
                    
                    if (type == null)
                    {
                        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                        {
                            if (!asm.FullName.StartsWith("System") && !asm.IsDynamic)
                            {
                                type = asm.GetType(typeName);
                                if (type != null) break;
                            }
                        }
                    }
                }
                if (type == null)
                {
                    QLog.Log($"无法从名称加载类型: {typeName}", UnityEngine.LogType.Error);
                    return;
                }
            }
            try
            {
                if (!typeof(StoryLineBase).IsAssignableFrom(type))
                {
                    QLog.Log($"类型 {type.FullName} 不是 StoryLineBase 的子类，无法实例化", UnityEngine.LogType.Error);
                    return;
                }

                var instance = Activator.CreateInstance(type) as StoryLineBase;
                if (instance == null)
                {
                    QLog.Log($"无法创建类型 {type.FullName} 的实例", UnityEngine.LogType.Error);
                    return;
                }

                instance.ExecuteStoryLine();
            }
            catch (Exception ex)
            {
                QLog.Log($"创建或执行故事线时发生异常: {ex}", UnityEngine.LogType.Error);
            }
        }
    }
}