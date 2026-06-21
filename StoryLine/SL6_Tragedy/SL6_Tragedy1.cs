using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL6_Tragedy
{
    public class SL6_Tragedy1 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL6_Tragedy2);

        protected override string MusicID() => "八音盒";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL6_Tragedy1), fc);

            b1.Say("语音转录已启用", Sayer.System);
            b1.Say("你看起来不太好", Sayer.Penny, true);
            b1.Say("不论是诊断结果还是你的脸色……", Sayer.Penny, true);
            b1.Say("克隆早衰对吗", Sayer.Aliya, true);
            b1.Say("是的", Sayer.Penny, true);
            b1.Say("而且你的肺部衰竭已经开始了", Sayer.Penny, true);
            b1.Say("我们还没有根治的办法", Sayer.Penny, true);
            b1.Say("真的没有办法了吗……", Sayer.Aliya, true);
            b1.Say("早衰治愈剂只对早起衰竭有效果", Sayer.Penny, true);
            b1.Say("而且肺部损伤本来就难以根治", Sayer.Penny, true);
            b1.Say("这里有些缓解药物，能让你好受些", Sayer.Penny, true);
            b1.Say("谢谢你", Sayer.Aliya, true);
            b1.Say("对了，Penny，我还有一个问题", Sayer.Aliya, true);
            b1.Say("什么？", Sayer.Penny, true);
            b1.Say("我还剩多久？", Sayer.Aliya, true);
            b1.Say("按现在的情况……", Sayer.Penny, true);
            b1.Say("你还能自由活动的时间也许……", Sayer.Penny, true);
            b1.Say("还有两周", Sayer.Penny, true);
            b1.Say("……", Sayer.Aliya, true);
            b1.Say("抱歉……", Sayer.Penny, true);
            b1.Say("没关系，谢谢你的帮助", Sayer.Aliya, true);
            b1.Say("我想独自静静", Sayer.Aliya, true);
            b1.Say("好的", Sayer.Penny, true);
            b1.Say("语音转录已关闭", Sayer.System);
            b1.Say("你们俩听见了吧", Sayer.Aliya);
            b1.Say("听见了", Sayer.Kane);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "很抱歉事情会变成这样");
            b2.Say("需要我现在过去找你吗", Sayer.Kane);
            b2.Say("也许面对面交流你会好些", Sayer.Kane);
            b2.Say("不用了", Sayer.Aliya);
            b2.Say("其实我已经接受了", Sayer.Aliya);
            var b3 = CreateBlock(fc);
            b2.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(10);
                fc.ExecuteBlock(b3);
            });
            b3.Say("我的心愿都已了", Sayer.Aliya);
            b3.Say("我找到了真相，看到了我父亲最后的礼物", Sayer.Aliya);
            b3.Say("最后拥有了一段时间的自由", Sayer.Aliya);
            b3.Say("别这么说……", Sayer.Kane);
            b3.Say("很感谢你们出现在我的生命里", Sayer.Aliya);
            b3.Say("Kane，Ryoko，还有你，" + PlayerName, Sayer.Aliya);
            b3.Say("我还有最后一个请求", Sayer.Aliya);
            b3.Say("先不要告诉Ryoko", Sayer.Aliya);
            b3.Say("但……", Sayer.Kane);
            b3.Say("求你了", Sayer.Aliya);
            var b4 = CreateBlock(fc);
            b3.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(0);
                fc.ExecuteBlock(b4);
            });
            b4.Say("好吧……", Sayer.Kane);
            var b5 = CreateBlock(fc);
            b4.DoPlayerChoices(b5, "我们保证");
            b5.Say("谢谢", Sayer.Aliya);
            b5.Say("等等，你们要干什么！", Sayer.Kane);
            b5.Say("怎么了？", Sayer.Aliya);
            b5.Say("我这边出了点事，有人来找我们麻烦了", Sayer.Kane);
            b5.Say("什么叫“我们”？Ryoko在你旁边吗", Sayer.Aliya);
            b5.Say("是的", Sayer.Kane);
            b5.Say("坏了", Sayer.Kane);
            b5.Say("用户已从连接中断开：Kane", Sayer.System);
            b5.Say("情况不太好，我得去找他们", Sayer.Aliya);
            var b6 = CreateBlock(fc);
            var b5_1 = CreateBlock(fc);
            var b5_2 = CreateBlock(fc);
            b5.DoPlayerChoices(new string[] { "但是你现在不能剧烈活动吧", "注意安全" }, new Block[] { b5_1, b5_2 });
            //1
            {
                b5_1.Say("来不及说这些了", Sayer.Aliya);
                b5_1.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }
            //2
            {
                b5_2.Say("我会的", Sayer.Aliya);
                b5_2.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }
            b6.Say("我马上出发", Sayer.Aliya);
            var b7 = CreateBlock(fc);
            b6.DoPlayerChoices(b7, "你应该至少找个防身的东西");
            b7.Say("有道理", Sayer.Aliya);
            b7.Say("就这个吧，两瓶PA化过氧化氢", Sayer.Aliya);
            b7.Say("如果有危险我就把这个泼到对面脸上", Sayer.Aliya);
            b7.Say("我现在出发", Sayer.Aliya);
            b7.Say("他们现在应该在大厅，我估计可以在一分钟内赶过去", Sayer.Aliya);
            b7.Say("希望他们能撑着点", Sayer.Aliya);
            b7.Say("以防万一我先把转录打开", Sayer.Aliya);
            b7.Say("语音转录已启用", Sayer.System);
            b7.Say("但愿他们千万别出事", Sayer.Aliya);
            b7.Say("不管是谁，希望Kane可以应付过来", Sayer.Aliya);
            var b8 = CreateBlock(fc);
            var b7_1 = CreateBlock(fc);
            var b7_2 = CreateBlock(fc);
            b7.DoPlayerChoices(new string[] { "Kane真的可以吗", "Ryoko怎么办" }, new Block[] { b7_1, b7_2 });
            //1
            {
                b7_1.Say("Kane以前还打过群架呢", Sayer.Aliya);
                b7_1.Say("别看他是个文弱书生，他打起架来可是命都不要了的样子", Sayer.Aliya);
                b7_1.InvokeInEnd(() => fc.ExecuteBlock(b8));
            }
            //2
            {
                b7_2.Say("Ryoko确实没什么战斗力", Sayer.Aliya);
                b7_2.Say("但是Kane在她旁边", Sayer.Aliya);
                b7_2.Say("Kane以前还打过群架呢", Sayer.Aliya);
                b7_2.Say("别看他是个文弱书生，他打起架来可是命都不要了的样子", Sayer.Aliya);
                b7_2.Say("Kane应该会保护好Ryoko的", Sayer.Aliya);
                b7_2.InvokeInEnd(() => fc.ExecuteBlock(b8));
            }
            b8.Say("我到了", Sayer.Aliya);
            b8.Say("呃……", Sayer.Aliya);

            //一定要在最后的Block上添加这个以保证正常执行
            b8.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL6_Tragedy1);
        }
    }
}
