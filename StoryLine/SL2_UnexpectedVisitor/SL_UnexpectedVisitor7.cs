using Aliya_TheRemainingStars.StoryLine.SL3_FamilyAgain;
using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL2_UnexpectedVisitor
{
    public class SL_UnexpectedVisitor7 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL3_FamilyAgain1);

        protected override string MusicID() => "沙滩";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 21 - 5;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_UnexpectedVisitor7), fc);

            b1.Say("好了，我进来了", Sayer.Aliya);
            b1.Say("这里面看着还听完整", Sayer.Aliya);
            b1.Say("也没有缺口，密封性应该依然完好", Sayer.Aliya);
            b1.Say("这里边居然还有氧气浓度", Sayer.Aliya);
            b1.Say("等等，Aliya，你看看你左手边那个是什么", Sayer.Kane);
            b1.Say("怎么了？", Sayer.Aliya);
            b1.Say("这是……", Sayer.Aliya);
            b1.Say("食品袋……", Sayer.Aliya);
            b1.Say("而且切口很完整", Sayer.Kane);
            b1.Say("也就是说……", Sayer.Aliya);
            var bi = CreateBlock(fc);
            var b1_2 = CreateBlock(fc);
            var b1_3 = CreateBlock(fc);
            b1.DoPlayerChoices(new string[] { "有人在这里！", "说明什么？", "也没什么吧" }, new Block[] { bi, b1_2, b1_3 });
            //1
            {
                //bi
            }
            //2
            {
                b1_2.Say("说明有人在这里", Sayer.Aliya);
                b1_2.Say("而且很可能就在我旁边", Sayer.Aliya);
                b1_2.InvokeInEnd(() => fc.ExecuteBlock(bi));
            }
            //3
            {
                b1_3.Say("我感觉很不好", Sayer.Aliya);
                b1_3.InvokeInEnd(() => fc.ExecuteBlock(bi));
            }
            bi.Say("有种不好的预感", Sayer.Aliya);
            var b2 = CreateBlock(fc);
            bi.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(20);
                MusicController.ChangeBGMusic("追逐");
                fc.ExecuteBlock(b2);
            });
            b2.Say("不许动！放下武器，举起手来！我可是拿着枪的！", Sayer.Unkown, true);
            b2.Say("等等，那是……", Sayer.Aliya);
            b2.Say("不许动！我要开枪了！", Sayer.Unkown, true);
            b2.Say("等等，是我！", Sayer.Aliya);
            b2.Say("(检测到无法读取的高分贝音源)", Sayer.Default);
            bi = CreateBlock(fc);
            var ba = CreateBlock(fc);
            b2.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(40);
                fc.ExecuteBlock(ba);
            });
            ba.Say("啊啊！", Sayer.Aliya);
            ba.Say("Aliya！", Sayer.Kane);
            ba.InvokeInEnd(delegate
            {
                MusicController.ChangeBGMusic("沙滩");
            });
            var b3 = CreateBlock(fc);
            ba.DoPlayerChoices(b3, "你还好吗！？", "危险！", "……");
            b3.Say("我还好", Sayer.Aliya);
            b3.Say("你怎么见到人就开枪啊！", Sayer.Aliya);
            b3.Say("Aliya？你怎么在这里？", Sayer.Unkown, true);
            b3.Say("你不是和Kane去找你父亲了吗？", Sayer.Unkown, true);
            b3.Say("那是……", Sayer.Kane);
            b3.Say("这个说来话长了，待会我再向你解释", Sayer.Aliya);
            b3.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(5);
            });
            var b4 = CreateBlock(fc);
            b3.DoPlayerChoices(b4, "那是谁？", "怎么回事？");
            b4.Say(PlayerName + "，现在我向你介绍我们的船长，或者是前船长", Sayer.Aliya);
            b4.Say("Ryoko！", Sayer.Aliya);
            var b5 = CreateBlock(fc);
            var b4_1 = CreateBlock(fc);
            var b4_2 = CreateBlock(fc);
            var b4_3 = CreateBlock(fc);
            b4.DoPlayerChoices(new string[] { "就是那个古板的矮个船长？", "幸好她枪法很烂", "谁来着？" }, new Block[] { b4_1, b4_2, b4_3 });
            //1
            {
                b4_1.Say("看来你都对她有刻板印象了", Sayer.Aliya);
                b4_1.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            //2
            {
                b4_2.Say("确实", Sayer.Aliya);
                b4_2.Say("但凡武器训练我们都认真练习了，我可能就得跟这艘船待一块了", Sayer.Aliya);
                b4_2.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            //3
            {
                b4_3.Say("那我再简单介绍一下", Sayer.Aliya);
                b4_3.Say("这位是我们的前船长", Sayer.Aliya);
                b4_3.Say("我们从泰瑞逃跑的时候她独自驾驶货船把追兵引开了", Sayer.Aliya);
                b4_3.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            b5.Say("我先回去整理报告了", Sayer.Kane);
            b5.Say(PlayerName + "，我先把Ryoko带回去，还要整理一下这里的东西", Sayer.Aliya);
            b5.Say("看来没法和你待一块了", Sayer.Aliya);
            var b6 = CreateBlock(fc);
            b5.DoPlayerChoices(b6, "没事的，你去吧", "那一会见");
            b6.Say("一会见！", Sayer.Aliya);

            //一定要在最后的Block上添加这个以保证正常执行
            b6.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_UnexpectedVisitor7);
        }
    }
}
