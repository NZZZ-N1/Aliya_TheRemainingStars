using Aliya_TheRemainingStars.StoryLine.Example;
using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL2_UnexpectedVisitor
{
    public class SL_UnexpectedVisitor2 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_UnexpectedVisitor3);

        protected override string MusicID() => "沙滩";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 5 + 12;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_UnexpectedVisitor2), fc);

            b1.Say("得益于反抗军较为先进和完整的医疗技术",
                "Kane的伤已经基本痊愈了",
                "而且他也会参与本次行动",
                "比较他很擅长机械工程一类的方面嘛",
                "虽然只是远程指挥而已",
                "我现在把他接到频道里",
                "Kane？你在吗？");
            b1.Say("怎么了，Aliya？", Sayer.Kane);
            b1.Say("我把你接到我们的频道里了", Sayer.Aliya);
            b1.Say("什么叫\"我们的\"频道？我们不是有专用的DCF频道吗", Sayer.Kane);
            b1.Say("因为" + PlayerName + "只能用这个频道啊", Sayer.Aliya);
            b1.Say("呃……好的", Sayer.Kane);

            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "你好？", "hi?");

            b2.Say("呃……", Sayer.Kane);
            b2.Say("你就是那位突然出现，串掉COSMOS频道，来自一千年前的古人？", Sayer.Kane);

            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "我有那么显老吗");

            b3.Say("你要真是一千年前的人，现在至少也有一千多岁了", Sayer.Kane);
            b3.Say("好吧，言归正传", Sayer.Kane);
            b3.Say("那我来简单介绍一下任务信息", Sayer.Kane);
            b3.Say("就当做是任务简报吧", Sayer.Kane);
            b3.Say("首先，Penny作为驾驶员负责在接应和外部观察", Sayer.Kane);
            b3.Say("Aliya负责进入飞船搜索", Sayer.Kane);
            b3.Say("我在后方通过摄像头远程指挥", Sayer.Kane);
            b3.Say("也许你可以把COSMOS改成群聊一样的软件？", Sayer.Aliya);
            b3.Say("这样会方便得多", Sayer.Aliya);
            b3.Say("这个怕是有些复杂，而且我最近很忙耶", Sayer.Kane);
            b3.Say("他们找了一堆图纸让我改进", Sayer.Kane);
            b3.Say("总之", Sayer.Kane);
            b3.Say("任务开始时间可以随意选择", Sayer.Kane);
            b3.Say("我们需要稍微准备一下", Sayer.Kane);
            b3.Say("大约五分钟后集合", Sayer.Kane);
            b3.Say("好吧，那就五分钟后再见啦", Sayer.Aliya);

            //一定要在最后的Block上添加这个以保证正常执行
            b3.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_UnexpectedVisitor2);
        }
    }
}