using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL2_UnexpectedVisitor
{
    public class SL_UnexpectedVisitor5 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_UnexpectedVisitor6);

        protected override string MusicID() => "沙滩";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_UnexpectedVisitor5), fc);

            b1.Say(new (string, Sayer)[]
            {
                ("好了，我到达目的地了", Sayer.Aliya),
                ("哇哦……", Sayer.Aliya),
                ("这看上去有些…………", Sayer.Aliya),
                ("是啊，我隔着屏幕都感受到了", Sayer.Kane),
            });

            var b2_1 = CreateBlock(fc);
            var b3 = CreateBlock(fc);
            b1.DoPlayerChoices(new string[] { "我能想象到了", "可是我看不到" }, new Block[] { b2_1, b3 });

            //1
            {
                b2_1.Say("那你想象力可真够丰富的", Sayer.Kane);
                b2_1.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }

            b3.Say(new (string, Sayer)[]
            {
                ("那我来描述一下吧", Sayer.Aliya),
                ("整个飞船的船尾貌似是因为撞击而整个裂开", Sayer.Aliya),
                ("中间的引擎室甚至被直接击穿了", Sayer.Aliya),
                ("不过船头和部分船身依然是完好的", Sayer.Aliya),
            });

            //一定要在最后的Block上添加这个以保证正常执行
            b3.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_UnexpectedVisitor5);
        }
    }
}