using Aliya_TheRemainingStars.StoryLine.Example;
using Fungus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aliya_TheRemainingStars.StoryLine.SL2_UnexpectedVisitor
{
    public class SL_UnexpectedVisitor1 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_UnexpectedVisitor2);

        protected override string MusicID() => "沙滩";

        protected override uint GetWaitingTimeForNextFlowchart() => 0;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_UnexpectedVisitor1), fc);

            b1.Say("美好的一天从早饭开始！");
            b1.Say("虽说这里的食品供给很一般，但总是好过公司发的低价预制品");

            var b2_1 = CreateBlock("", fc);
            var b2_2 = CreateBlock("", fc);
            var b2_3 = CreateBlock("", fc);
            var b3 = CreateBlock("", fc);
            b1.DoPlayerChoices(
                new string[] { "看起来你精气神好了不少", "终于起床了？", "你这小馋猫" },
                new Block[] { b2_1, b2_2, b2_3 });

            //b2_1
            {
                b2_1.Say("人总是要乐观的嘛");
                b2_1.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }

            //b2_2
            {
                b2_2.Say("我也没睡多久吧");
                b2_2.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }

            //b2_3
            {
                b2_3.Say("人是铁饭是钢嘛");

                var b2_3_1 = CreateBlock("", fc);
                b2_3.DoPlayerChoices(new string[] { "这段名言居然流传了千年之久吗" }, b2_3_1);

                b2_3_1.Say("那看来它挺出名的了");
                b2_3_1.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }

            b3.Say("我这里可以算是大晴天了");
            b3.Say("我现在在反抗军的飞船上，正在这颗星球的静止轨道上");
            b3.Say("这个位置跟地球有点像，而且很偏远，一般人都找不到这里");
            b3.Say("以及，今天我被委任了一个小任务");

            var b4 = CreateBlock("", fc);
            b3.DoPlayerChoices(b4, "看起来你今天挺忙的", "上头又委派了什么？");

            b4.Say("我们现在所在的轨道上发现了一艘严重损坏的飞船");
            b4.Say("看样子是因为撞击被困在轨道上了");
            b4.Say("这两天的观察都显示其是被遗弃的运输船");
            b4.Say("我和Penny要尝试登陆并搜索，看看能不能找到什么有用的东西");

            var b5_1 = CreateBlock("", fc);
            var b5_2 = CreateBlock("", fc);
            var b5_3 = CreateBlock("", fc);
            var b6 = CreateBlock("", fc);
            b4.DoPlayerChoices(
                new string[] { "听上去是个挺轻松的活", "感觉很危险", "总觉得不是个好主意" },
                new Block[] { b5_1, b5_2, b5_3 });

            //1
            {
                b5_1.Say("这确实", "毕竟就是简单的搜索任务而已");
                b5_1.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }

            //2
            {
                b5_2.Say("这能有什么危险的", "总不能碰着太空怪物吧");
                b5_2.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }

            //3
            {
                b5_3.Say("但这是上头的命令，咱也没办法啊");
                b5_3.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }

            b6.Say("顺带一提");

            //一定要在最后的Block上添加这个以保证正常执行
            b6.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_UnexpectedVisitor1);
        }
    }
}