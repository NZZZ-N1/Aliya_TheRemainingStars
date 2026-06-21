using Fungus;
using System;
using System.Collections.Generic;

namespace Aliya_TheRemainingStars.StoryLine.Example
{
    internal class SL_Example_2 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => null;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b = CreateBlock(nameof(SL_Example_2), fc);

            b.Say("hello world again!");

            //一定要在最后的Block上添加这个以保证正常执行
            b.InvokeInEnd(OnStoryLineEnd);

            return nameof(SL_Example_2);
        }
    }
}