using Aliya_TheRemainingStars.StoryLine.Example;
using Fungus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aliya_TheRemainingStars.StoryLine.SL2_UnexpectedVisitor
{
    public class SL_UnexpectedVisitor4 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_UnexpectedVisitor5);

        protected override string MusicID() => "沙滩";

        protected override uint GetWaitingTimeForNextFlowchart() => 32;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_UnexpectedVisitor4), fc);

            b1.Say(new (string, Sayer)[]
            {
                ("好了，我到目的地了", Sayer.Aliya),
                ("等等，这是……", Sayer.Aliya),
            });

            var b2 = CreateBlock(fc);
            b1.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(30);
                fc.ExecuteBlock(b2);
            });

            var b3 = CreateBlock(fc);
            var b3_4 = CreateBlock(fc);
            b2.DoPlayerChoices(
                new string[] { "怎么了！你的心率好高", "发生什么了？", "有危险吗！？", "怎么了？！" },
                new Block[] { b3_4, b3, b3, b3 });

            //extra
            {
                b3_4.Say(PlayerName + "！你怎么还在看我的心率！快关了！", Sayer.Aliya);
                b3_4.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }

            b3.Say(new (string, Sayer)[]
            {
                ("我来解释吧", Sayer.Kane),
                ("那是泰瑞公司的运输船", Sayer.Kane),
            });

            var b4 = CreateBlock(fc);
            b3.InvokeInEnd(() =>
            {
                SetHeartRateRelatively(0);
                fc.ExecuteBlock(b4);
            });

            b4.Say(new (string, Sayer)[]
            {
                ("但是按理来说它不应该出现在这里", Sayer.Kane),
                ("毕竟这里太偏远了", Sayer.Kane),
                ("也就是说有一种可能性——我们已经暴露了", Sayer.Aliya),
                ("不过只是一种可能", Sayer.Kane),
                ("这艘船已经被撞成这样了，可能只是刚好搁浅在这儿了", Sayer.Kane),
                ("我现在通知Leon，看看他有什么计划", Sayer.Kane),
                ("在此之前我们最好离这艘船远点", Sayer.Kane),
            });

            var b5_1 = CreateBlock(fc);
            var b5_2 = CreateBlock(fc);
            var b6 = CreateBlock(fc);
            b4.DoPlayerChoices(
                new string[] { "说的也是，撤退吧", "要上去看看吗"},
                new Block[] { b5_1, b5_2 }
                );

            //1
            {
                b5_1.Say("这确实是目前最正确的选择", Sayer.Kane);
                b5_1.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }

            //2
            {
                b5_1.Say("并不推荐，有点太冒险了", Sayer.Kane);
                b5_2.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }

            b6.Say(new (string, Sayer)[]
            {
                ("不行，我得上去看看", Sayer.Aliya),
                ("但是这太危险了！", Sayer.Kane),
                ("相信我好吗", Sayer.Aliya),
                ("我有一种预感，是命运把我们引到这里来的", Sayer.Aliya),
                ("反正我也……", Sayer.Aliya),
            });
            b6.Say("语音转录已启用", Sayer.System);
            b6.Say("你确定吗？", Sayer.Penny, true);
            b6.Say("我很确定", Sayer.Aliya, true);
            b6.Say("好吧，我准备登录了", Sayer.Penny, true);
            b6.Say("千万注意安全……", Sayer.Kane);

            var b7 = CreateBlock(fc);
            b6.DoPlayerChoices(b7, "好吧，我陪你", "注意安全");

            b7.Say("多谢", Sayer.Aliya);
            b7.Say("我现在尝试登陆，一会儿就回来", Sayer.Aliya);

            //一定要在最后的Block上添加这个以保证正常执行
            b7.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_UnexpectedVisitor4);
        }
    }
}