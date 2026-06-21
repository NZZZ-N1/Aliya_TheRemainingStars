using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL7_Departure
{
    public class SL_End : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_End);

        protected override string MusicID() => "结局";

        protected override uint GetWaitingTimeForNextFlowchart() => 30;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_End), fc);

            b1.Say("接收到来自用户的消息：未知", Sayer.System);
            b1.Say("已启用循环播放", Sayer.System);
            b1.Say("你好啊COSMOS", Sayer.Default);
            b1.Say("好了不开玩笑了", Sayer.Default);
            b1.Say("感谢你游玩本模组！", Sayer.Default);
            b1.Say("本人语文功底极差，代码水平一般，游玩过程中的BUG、OOC等请原谅qwq", Sayer.Default);
            b1.Say("总之还是感谢你愿意看看我写的模组", Sayer.Default);
            b1.Say("感谢你的支持和谅解", Sayer.Default);
            b1.Say("以及感谢瞳电游工作室为我们呈现的如此精彩的作品", Sayer.Default);
            b1.Say("还有就是二代来了，希望你也可以去支持二代！", Sayer.Default);
            b1.Say("敬上：奈盏TrAnslucEnt", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b1.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_End);
        }
    }
}
