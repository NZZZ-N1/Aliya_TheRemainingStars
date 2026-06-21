using Aliya_TheRemainingStars.StoryLine.Example;
using Aliya_TheRemainingStars.StoryLine.SL2_UnexpectedVisitor;
using Fungus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aliya_TheRemainingStars.StoryLine.SL1_Reunite
{
    public class SL_Reunite_2 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_UnexpectedVisitor1);

        protected override string MusicID() => "休憩";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 60 * 9 + 60 * 32;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock("R0", fc);

            b1.Say("对了");
            b1.Say("需要我简单解释一下这些天发生了些什么吗？");
            var b2_1 = CreateBlock("R1", fc);
            var b2_2 = CreateBlock("R1", fc);
            b1.DoPlayerChoices(
                new string[] { "那我洗耳恭听", "不必了，我翻翻这些聊天记录，看着挺详细的" }
                , new Block[] { b2_1, b2_2 });

            var b3 = CreateBlock("R2", fc);

            //b2_1
            {
                b2_1.Say("简单来说就是");
                b2_1.Say("你还记得之前被Leon打包脑袋的南翼主管吧");
                b2_1.Say("新南翼主管一口咬定是东翼的人搞的鬼");
                b2_1.Say("但是东翼绝对不可能承认");
                b2_1.Say("所以东南两翼爆发了激烈的冲突");
                b2_1.Say("已经变成一场星际战争了");
                b2_1.Say("局势混乱不堪");
                b2_1.Say("实际上双方都在以战争的名义掠夺利益");
                b2_1.Say("Leon也受伤了");
                b2_1.Say("目前来说是这样的");
                b2_1.InvokeInEnd(delegate
                {
                    fc.ExecuteBlock(b3);
                });
            }

            //b2_2
            {
                b2_2.Say("好吧");
                b2_2.Say("等等！");
                b2_2.Say("有的话的是随便说的，你看到忘了就好！");
                b2_2.Say("等你看完了告诉我");
                b2_2.DoPlayerChoices(new string[] { "我准备好了" }, b3);
            }

            b3.Say("好的");
            b3.Say("……");
            b3.Say("你没有什么想说的吗");

            var b4 = CreateBlock("R4", fc);
            b3.DoPlayerChoices(new string[] { "没有……", "……" }, b4);

            b4.Say("好吧……");
            b4.Say("那个");
            b4.Say("我要睡觉去了");
            b4.Say("我感觉我有很多话想对你说，但是我实在不知道说什么了");
            b4.Say("那就明天见好了！");

            var b5 = CreateBlock("R5", fc);
            b4.DoPlayerChoices(new string[] { "明天见", "但是我这里是白天耶" }, b5);
            b5.Say("……");

            //一定要在最后的Block上添加这个以保证正常执行
            b5.InvokeInEnd(OnStoryLineEnd);

            return "R0";
        }
    }
}