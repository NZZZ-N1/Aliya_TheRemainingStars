using Aliya_TheRemainingStars.StoryLine.Example;
using Fungus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aliya_TheRemainingStars.StoryLine.SL2_UnexpectedVisitor
{
    public class SL_UnexpectedVisitor3 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_UnexpectedVisitor4);

        protected override string MusicID() => "沙滩";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 4 - 12;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_UnexpectedVisitor3), fc);

            b1.Say("我准备好了，就等你了，" + PlayerName, Sayer.Aliya);

            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "我准备好了");
            b2.Say("那我们出发！", Sayer.Aliya);
            b2.Say("你怎么这么高兴，这可是个累活啊", Sayer.Kane);
            b2.Say("毕竟这可是这么久以来第一次又跟你一起出任务啊", Sayer.Aliya);
            b2.Say(new string[]
            {
                "好吧",
                "不过我最后再补充一下",
                "Penny会在目标飞船旁边等候",
                "快去快回，注意安全",
                "我会通过视频传输指导你的"
            }, Sayer.Kane);

            var b3_1 = CreateBlock(fc);
            var b3_2 = CreateBlock(fc);
            var b4 = CreateBlock(fc);
            b2.DoPlayerChoices(new string[] { "注意安全", "为什么我不能看到视频传输" }, new Block[] { b3_1, b3_2});
            //1
            {
                b3_1.Say("当然！", Sayer.Aliya);
                b3_1.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //2
            {
                b3_2.Say(new string[]
                {
                    "因为你本来就是突然串上COSMOS频道的",
                    "但是COSMOS从设计之初就没有考虑过要搭载视频流式传输的功能",
                    "而且就现在这个连接质量……",
                    "能保持通讯都算个奇迹了，连传图片都要出问题"
                }, Sayer.Kane);
                b3_2.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }

            b4.Say("咳咳咳…………", Sayer.Aliya);
            
            var b5 = CreateBlock(fc);
            b4.DoPlayerChoices(new string[] { "你还好吧" }, b5);

            b5.Say(new (string, Sayer)[] 
            {
                ("我还好", Sayer.Aliya),
                ("没问题的", Sayer.Aliya),
                ("……", Sayer.Kane),
                ("我先保持一会通讯静默", Sayer.Aliya),
                ("等我到达目的地后会发消息的", Sayer.Aliya),
                ("大概三分钟吧", Sayer.Aliya),
                ("也许更长一点", Sayer.Aliya),
            });

            //一定要在最后的Block上添加这个以保证正常执行
            b5.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_UnexpectedVisitor3);
        }
    }
}