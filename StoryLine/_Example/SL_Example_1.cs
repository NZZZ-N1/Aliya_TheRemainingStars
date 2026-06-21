using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.Example
{
    internal class SL_Example_1 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_Example_2);

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_Example_1), fc);



            //一定要在最后的Block上添加这个以保证正常执行
            ((Block)null).InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_Example_1);
        }
    }

    internal class AbandonedExample : StoryLineBase
    {
        protected override Type GetNextStoryLineType()
        {
            throw new NotImplementedException();
        }

        protected override string StoryLine(Flowchart fc)
        {
            throw new NotImplementedException();
        }

        internal void f()
        {
            var fc = new Flowchart();
            var b1 = (Block)null;

            b1.Say("msg", Sayer.Aliya, true);
            var b2 = CreateBlock(fc);
            b1.InvokeInEnd(delegate
            {
                //do
                fc.ExecuteBlock(b2);
            });

            var b3_1 = CreateBlock(fc);
            var b3_2 = CreateBlock(fc);
            var b4 = CreateBlock(fc);
            b2.DoPlayerChoices(new string[] { "1", "2" }, new Block[] { b3_1, b3_2 });
            //1
            {
                b3_1.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //2
            {
                b3_2.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
        }
    }
}