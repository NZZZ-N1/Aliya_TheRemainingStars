using Aliya_TheRemainingStars.StoryLine.SL6_Tragedy;
using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL5_Patriotism
{
    public class SL5_Patriotism5 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL6_Tragedy1);

        protected override string MusicID() => "休憩";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 4 + 12;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL5_Patriotism5), fc);

            b1.Say("我感觉如果一直抓不到凶手Leon会选一只替罪羊来平息众怒的", Sayer.Default);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "不至于吧");
            b2.Say("但愿不会", Sayer.Default);
            b2.Say("咳咳咳……", Sayer.Default);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "你还好吗");
            b3.Say("我很好", Sayer.Default);
            b3.Say("好吧其实不太好", Sayer.Default);
            b3.Say("咳咳……", Sayer.Default);
            b3.Say("等我一会儿", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b3.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL5_Patriotism5);
        }
    }
}
