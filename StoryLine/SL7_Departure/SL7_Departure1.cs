using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL7_Departure
{
    public class SL7_Departure1 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL7_Departure2);

        protected override string MusicID() => "结局";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL7_Departure1), fc);

            b1.Say("好了，我到逃生艇上了", Sayer.Default);
            b1.Say("没想到我们居然是这样离开的", Sayer.Default);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "至少你现在还活着，没有被那群疯子宰了");
            b2.Say("是啊", Sayer.Default);
            b2.Say("我跟Penny道了别", Sayer.Default);
            b2.Say("她是个好女孩", Sayer.Default);
            b2.Say("以及有个天大的好消息！", Sayer.Default);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "怎么了？", "什么？");
            b3.Say("你还记得那个加密U盘吗？", Sayer.Default);
            var b4 = CreateBlock(fc);
            b3.DoPlayerChoices(b4, "就是那个“医疗”数据盘？");
            b4.Say("是的", Sayer.Default);
            b4.Say("关于它为什么叫医疗数据盘", Sayer.Default);
            b4.Say("因为它里面的内容是治疗克隆早衰等等抑制剂！", Sayer.Default);
            b4.Say("而且材料不难获取", Sayer.Default);
            b4.Say("Kane说这个数据是之后添加的", Sayer.Default);
            b4.Say("估计是那个叫EnzeraLeo的人的帮助", Sayer.Default);
            var b5 = CreateBlock(fc);
            b4.DoPlayerChoices(b5, "也就是说你可以活下去了？");
            b5.Say("是的！", Sayer.Default);
            b5.Say("而且还有Kane和Ryoko", Sayer.Default);
            b5.Say("我还托Leon帮我把我父亲的真相交给他说的记者", Sayer.Default);
            b5.Say("她会帮我公之于众的", Sayer.Default);
            b5.Say("相信我们不就就可以看到泰瑞的崩溃了", Sayer.Default);
            var b6 = CreateBlock(fc);
            b5.DoPlayerChoices(b6, "听上去像是大团圆结局");
            b6.Say("也不完全是啦", Sayer.Default);
            b6.Say("我得抛弃你……", Sayer.Default);
            var b7 = CreateBlock(fc);
            b6.DoPlayerChoices(b7, "别难过嘛");
            var b8 = CreateBlock(fc);
            b7.DoPlayerChoices(b8, "我看到了你的希望，这就足够了");
            b8.Say("谢谢你", Sayer.Default);
            b8.Say("一直以来都是", Sayer.Default);
            b8.Say("还剩些时间，聊点什么呢", Sayer.Default);
            b8.Say("对了！", Sayer.Default);
            b8.Say("你还记得两个多月前那次没跑完的团吗？", Sayer.Default);
            var b9 = CreateBlock(fc);
            var b8_1 = CreateBlock(fc);
            var b8_2 = CreateBlock(fc);
            b8.DoPlayerChoices(new string[] { "当然记得", "就是你代号兔子狗的那次？" }, new Block[] { b8_1, b8_2 });
            //1
            {
                b8_1.Say("好吧", Sayer.Default);
                b8_1.Say("那我们继续吧！", Sayer.Default);
                b8_1.InvokeInEnd(() => fc.ExecuteBlock(b9));
            }
            //2
            {
                b8_2.Say("没错！", Sayer.Default);
                b8_2.Say("不过我记不清细节了", Sayer.Default);
                b8_2.Say("那我们继续跑团吧！", Sayer.Default);
                b8_2.InvokeInEnd(() => fc.ExecuteBlock(b9));
            }
            b9.Say("刚好我顺走了一个骰子", Sayer.Default);
            var b10 = CreateBlock(fc);
            b9.DoPlayerChoices(b10, "看起来你对TRPG的热情不小呢");
            b10.Say("当时的情节是啥来着？", Sayer.Default);
            var b11 = CreateBlock(fc);
            b10.DoPlayerChoices(b11, "你是一位特工，潜入了敌对公司，正在搜寻服务器位置，准备下载公司的罪证");
            b11.Say("好的！", Sayer.Default);
            var b12 = CreateBlock(fc);
            b11.DoPlayerChoices(b12, "我是你的助手，黑客MOS");
            b12.Say("嗯哼", Sayer.Default);
            var b13 = CreateBlock(fc);
            b12.DoPlayerChoices(b13, "然后Penny递过来一杯茶");
            b13.Say("你这都记得啊", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b13.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL7_Departure1);
        }
    }
}
