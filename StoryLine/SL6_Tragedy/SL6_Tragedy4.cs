using Aliya_TheRemainingStars.StoryLine.SL7_Departure;
using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL6_Tragedy
{
    public class SL6_Tragedy4 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL7_Departure1);

        protected override string MusicID() => "八音盒";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 5 + 12;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL6_Tragedy4), fc);

            b1.Say("我现在尝试拉取然后解密服务器的数据", Sayer.Kane);
            b1.Say("居然顺利解开了", Sayer.Kane);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "里面有什么？");
            b2.Say("呃……", Sayer.Kane);
            b2.Say("我下载了一份到我自己的硬盘里", Sayer.Kane);
            b2.Say("这里面的东西……", Sayer.Kane);
            b2.Say("全是泰瑞公司的各种罪行还有证据", Sayer.Kane);
            b2.Say("以及……", Sayer.Kane);
            b2.Say("我知道谁是内鬼了", Sayer.Kane);
            b2.Say("是谁？", Sayer.Aliya);
            b2.Say("是你手上的COSMOS", Sayer.Kane);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "我吗？", "我都不知道我是内鬼");
            b3.Say("不完全是", Sayer.Kane);
            b3.Say("COSMOS自带一个追踪系统", Sayer.Kane);
            b3.Say("自COSMOS频道被你截断之后追踪就自动启动了", Sayer.Kane);
            b3.Say("那能拆除吗", Sayer.Aliya);
            b3.Say("很遗憾不行，这个系统是“焊”在核心上的", Sayer.Kane);
            b3.Say("但……", Sayer.Aliya);
            b3.Say("我知道这个对你很重要，但……", Sayer.Kane);
            b3.Say("抱歉打扰到你们", Sayer.Leon, true);
            b3.Say("但是你们可能得走了", Sayer.Leon, true);
            b3.Say("什么？", Sayer.Ryoko);
            b3.Say("现在飞船上的舆情都认为是你们在暗中作祟", Sayer.Leon, true);
            b3.Say("我相信你们不是泰瑞的间谍", Sayer.Leon, true);
            b3.Say("但是你们继续留在这里迟早会被这里的其他人……", Sayer.Leon, true);
            b3.Say("我给你们准备好了一艘小型逃生艇", Sayer.Leon, true);
            b3.Say("你们可以去这个坐标，这里暂时很平静", Sayer.Leon, true);
            b3.Say("我只能做这么多了", Sayer.Leon, true);
            b3.Say("你为什么帮我们", Sayer.Aliya);
            b3.Say("因为Kane给了我们很大帮助", Sayer.Leon, true);
            b3.Say("这艘飞船有很多地方都是Kane负责改进的", Sayer.Leon, true);
            b3.Say("对了Leon，我把这些东西送到服务器了", Sayer.Kane);
            b3.Say("这是什么？", Sayer.Leon, true);
            b3.Say("泰瑞公司的各种罪行，希望你能好好利用", Sayer.Kane);
            b3.Say("这是扳倒泰瑞的利器", Sayer.Kane);
            b3.Say("我会好好利用的", Sayer.Leon, true);
            b3.Say("我认识一个叫Windy的记者，她知道该怎么办", Sayer.Leon, true);
            b3.Say("趁那几个疯子还没冲过来找你们理论，你们快走吧", Sayer.Leon, true);
            b3.Say("我会说你们逃走了", Sayer.Leon, true);
            b3.Say("抱歉我不能把实情告诉他们", Sayer.Leon, true);
            b3.Say("以及，谢谢你的给的罪证", Sayer.Leon, true);
            b3.Say("你们才是真正的英雄", Sayer.Kane);
            b3.Say("我们走吧", Sayer.Ryoko);
            b3.Say("我这里情况有些危急", Sayer.Aliya);
            b3.Say("我马上回来", Sayer.Aliya);
            var b4 = CreateBlock(fc);
            b3.DoPlayerChoices(b4, "去吧，我等你");
            b4.Say("谢谢你", Sayer.Aliya);

            //一定要在最后的Block上添加这个以保证正常执行
            b4.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL6_Tragedy4);
        }
    }
}
