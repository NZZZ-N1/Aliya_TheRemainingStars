using Aliya_TheRemainingStars.StoryLine.SL4_NewHope;
using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL3_FamilyAgain
{
    public class SL3_FamilyAgain3 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL4_NewHope1);

        protected override string MusicID() => "八音盒";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 60 * 14 + 125;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL3_FamilyAgain3), fc);

            b1.Say("按照反抗军现在的技术", Sayer.Default);
            b1.Say("他们可以在我死后提取我的记忆然后再克隆一个我", Sayer.Default);
            b1.Say("新的我会继续和你的故事", Sayer.Default);
            b1.Say("只是现在的我再也见不到那时候了", Sayer.Default);
            var b2 = CreateBlock(fc);
            var b1_1 = CreateBlock(fc);
            var b1_2 = CreateBlock(fc);
            b1.DoPlayerChoices(new string[] { "不，你是唯一的", "好吧" }, new Block[] { b1_1, b1_2 });
            //1
            {
                var b1_1_1 = CreateBlock(fc);
                b1_1.DoPlayerChoices(b1_1_1, "即使你的克隆体拥有你的记忆，那也不是现在的你");
                var b1_1_2 = CreateBlock(fc);
                b1_1_1.DoPlayerChoices(b1_1_2, "现在的你是独一无二的");
                b1_1_2.Say("真的吗", Sayer.Default);
                b1_1_2.Say("谢谢你……", Sayer.Default);
                b1_1_2.Say("我感觉好些了", Sayer.Default);
                b1_1_2.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            //2
            {
                b1_2.Say("开心点嘛", Sayer.Default);
                b1_2.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            b2.Say("其实", Sayer.Default);
            b2.Say("我想独自静静", Sayer.Default);
            b2.Say("只是自己一个人待会儿", Sayer.Default);
            b2.Say("总之，我只能把你鸽在一边儿了", Sayer.Default);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "没事的，你去吧");
            b3.Say("谢谢你", Sayer.Default);
            b3.Say("那我们明天见？", Sayer.Default);
            var b4 = CreateBlock(fc);
            b3.DoPlayerChoices(b4, "明天见");
            b4.Say("明天见", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b4.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL3_FamilyAgain3);
        }
    }
}
