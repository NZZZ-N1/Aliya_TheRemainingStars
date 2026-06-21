using System;

namespace Aliya_TheRemainingStars
{
    /// <summary>
    /// 常量定义类
    /// </summary>
    public static class INFO
    {
        #region 插件信息
        public const string PluginGuid = "1.0";
        public const string PluginName = "彼方的她：余星";
        public const string PluginVersion = "1.0.0";
        #endregion

        #region 存档相关
        public const string SaveFileName = "StoryLine";
        public const string SaveKey = "Value";
        public const string SaveFolderName = "TheRemainingStarsSavings";
        public const string SaveFileExtension = "rsd";
        #endregion

        #region 流程图相关
        public const string FlowchartName_Daily2_4 = "Daily_2-4";
        public const string BlockName_End = "END";
        public const string BlockName_Next = "NEXT";
        public const string BlockName_Loading = "Loading________";
        public const string FlowchartName_1_1 = "1-1";
        #endregion

        #region 时间阈值
        public const float TimeThreshold_1_1 = 3f;
        #endregion

        #region 心率设置
        public const int BaseHeartRate = 60;
        #endregion
    }
}