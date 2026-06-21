using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL7_Departure
{
    public class SL7_Departure2 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_End);

        protected override string MusicID() => "结局";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 60 * 24;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL7_Departure2), fc);

            b1.Say("好吧，那么服务器在……", Sayer.Default);
            var b2 = CreateBlock(fc);
            var b1_1 = CreateBlock(fc);
            var b1_2 = CreateBlock(fc);
            b1.DoPlayerChoices(new string[] { "你的眼前", "在你当前位置的另一头" }, new Block[] { b1_1, b1_2 });
            //1
            {
                b1_1.Say("兔子狗呼叫MOS", Sayer.Default);
                b1_1.Say("我已抵达目标位置", Sayer.Default);
                b1_1.Say("我把你接入服务器了，请尽快下载数据", Sayer.Default);
                b1_1.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            //2
            {
                b1_2.Say("看来我要摇个耐力了", Sayer.Default);
                b1_2.Say("假设我耐力值50", Sayer.Default);
                b1_2.Say("那么本次需要数值为……", Sayer.Default);
                b1_2.Say("47，好极限", Sayer.Default);
                b1_2.Say("于是我气喘吁吁来到了服务器", Sayer.Default);
                b1_2.Say("兔子狗呼叫MOS", Sayer.Default);
                b1_2.Say("我已抵达目标位置", Sayer.Default);
                b1_2.Say("我把你接入服务器了，请尽快下载数据", Sayer.Default);
                b1_2.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            b2.Say("就在此时……", Sayer.Default);
            var b3 = CreateBlock(fc);
            var b2_1 = CreateBlock(fc);
            var b2_2 = CreateBlock(fc);
            var b2_3 = CreateBlock(fc);
            b2.DoPlayerChoices(new string[] { "无事发生", "有几个保安从旁边经过", "你被发现了，有一群安保人员开始攻击你" }, new Block[] { b2_1, b2_2, b2_3 });
            //1
            {
                b2_1.Say("居然这么顺利吗", Sayer.Default);
                b2_1.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            //2
            {
                b2_2.Say("那我摇个潜行，我的数值是30", Sayer.Default);
                b2_2.Say("嗯……16！我的运气居然这么好", Sayer.Default);
                b2_2.Say("可惜没法给你拍照看了", Sayer.Default);
                b2_2.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            //3
            {
                b2_3.Say("那我摇个潜行，我的数值是60", Sayer.Default);
                b2_3.Say("嗯……81！这次不太好哦", Sayer.Default);
                b2_3.Say("这里是兔子狗，我被安保人员压制了！", Sayer.Default);
                var b2_3_1 = CreateBlock(fc);
                b2_3.DoPlayerChoices(b2_3_1, "我的数据已经下载完成，请尽快撤离");
                b2_3.Say("你的操作可真够快的", Sayer.Default);
                b2_3.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            b3.Say("我应该如何撤离", Sayer.Default);
            var b4 = CreateBlock(fc);
            var b3_1 = CreateBlock(fc);
            var b3_2 = CreateBlock(fc);
            var b3_3 = CreateBlock(fc);
            b3.DoPlayerChoices(new string[] { "从一旁的通风管道逃之夭夭", "接应飞船已经抵达，正悬在窗边", "从正门杀出去" }, new Block[] { b3_1, b3_2, b3_3 });
            //1
            {
                b3_1.Say("呼叫MOS，我已成功逃脱！", Sayer.Default);
                b3_1.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //2
            {
                b3_2.Say("于是我从一旁的窗户飞跃到了接应的飞船上", Sayer.Default);
                b3_2.Say("飞船载着我迅速离开了这里", Sayer.Default);
                b3_2.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //3
            {
                b3_3.Say("这可真够野性的", Sayer.Default);
                b3_3.Say("那我摇个战斗，我的数值是40", Sayer.Default);
                b3_3.Say("22，看来我的战斗力更胜一筹啊", Sayer.Default);
                b3_3.Say("MOS，MOS，这里是兔子狗", Sayer.Default);
                b3_3.Say("我已从正门逃脱！", Sayer.Default);
                b3_3.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            b4.Say("于是接下来……", Sayer.Default);
            var b5 = CreateBlock(fc);
            b4.DoPlayerChoices(b5, "你把找到的罪证公之于众，世人终于了解到了真相");
            b5.Say("多么精彩的故事！", Sayer.Default);
            b5.Say("还剩一点时间，你还有什么想说的吗？", Sayer.Default);
            var b6 = CreateBlock(fc);
            b5.DoPlayerChoices(b6, "那么……");
            b6.Say("等等！", Sayer.Default);
            b6.Say("我还有话想对你说", Sayer.Default);
            b6.Say("我不希望以后再也说不出口了 ", Sayer.Default);
            b6.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(48);
            });
            var b7 = CreateBlock(fc);
            b6.DoPlayerChoices(b7, "是什么？");
            b7.Say("我……", Sayer.Default);
            b7.Say("我……", Sayer.Default);
            var b8 = CreateBlock(fc);
            b7.DoPlayerChoices(b8, "你？");
            b8.Say("我喜欢你！", Sayer.Default);
            b8.Say("虽然我从来没有亲眼见过你", Sayer.Default);
            b8.Say("但我相信你一定是个值得信赖和依靠的人！", Sayer.Default);
            var b9 = CreateBlock(fc);
            b8.DoPlayerChoices(b9, "这是……告白吗？");
            b9.Say("是的！！！", Sayer.Default);
            b9.Say("很抱歉这么突兀", Sayer.Default);
            b9.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(15);
            });
            var b10 = CreateBlock(fc);
            var b9_1 = CreateBlock(fc);
            var b9_2 = CreateBlock(fc);
            b9.DoPlayerChoices(new string[] { "我也喜欢你", "没事的" }, new Block[] { b9_1, b9_2 });
            //1
            {
                b9_1.Say("真的？", Sayer.Default);
                b9_1.Say("你这家伙……一直深藏不露啊", Sayer.Default);
                b9_1.Say("还是等到了最后一刻才说吗", Sayer.Default);
                b9_1.InvokeInEnd(() => fc.ExecuteBlock(b10));
            }
            //2
            {
                b9_1.InvokeInEnd(() => fc.ExecuteBlock(b10));
            }
            b10.Say("好了，时间到了", Sayer.Default);
            b10.Say("我该走了", Sayer.Default);
            b10.Say("其实我想说一些很浪漫的话的，但是很抱歉我想不出来了", Sayer.Default);
            b10.Say("现在我要把COSMOS扔向深空里", Sayer.Default);
            b10.Say("感谢一直以来有你陪伴", Sayer.Default);
            b10.Say("希望我们后会有期", Sayer.Default);
            var b11 = CreateBlock(fc);
            b10.DoPlayerChoices(b11, "后会有期！");
            b11.Say("谢谢你", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b11.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL7_Departure2);
        }
    }
}
