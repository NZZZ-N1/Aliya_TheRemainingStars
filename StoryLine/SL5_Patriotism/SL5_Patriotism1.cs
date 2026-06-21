using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL5_Patriotism
{
    public class SL5_Patriotism1 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL5_Patriotism2);

        protected override string MusicID() => "金唱片";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL5_Patriotism1), fc);

            b1.Say("我回来了", Sayer.Default);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "你还好吗", "追兵甩开了吗");
            b2.Say("幸好站岗的人发现得早", Sayer.Default);
            b2.Say("他们还没来得及引力捕获我们就逃走了", Sayer.Default);
            b2.Say("也算不幸中的万幸了", Sayer.Default);
            b2.Say("Kane被安排检查飞船系统了", Sayer.Default);
            b2.Say("Ryoko和Kane一起", Sayer.Default);
            b2.Say("我暂时没事，所以待在宿舍里", Sayer.Default);
            b2.Say("Penny也不在", Sayer.Default);
            b2.Say("看来又剩我孤单一人了", Sayer.Default);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "这不是还有我嘛，别伤心了");
            b3.Say("谢谢你", Sayer.Default);
            b3.Say("不过我很想知道他们是怎么找到我们的", Sayer.Default);
            var b4 = CreateBlock(fc);
            var b3_1 = CreateBlock(fc);
            var b3_2 = CreateBlock(fc);
            var b3_3 = CreateBlock(fc);
            b3.DoPlayerChoices(new string[] { "有追踪器吗？", "难道是出了内鬼？", "也许这只是个巧合，别神经兮兮了" }, new Block[] { b3_1, b3_2, b3_3 });
            //1
            {
                b3_1.Say("不排除有这个可能", Sayer.Default);
                b3_1.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //2
            {
                b3_2.Say("有可能，但我不希望是这样", Sayer.Default);
                b3_2.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //3
            {
                b3_3.Say("但愿是吧", Sayer.Default);
                b3_3.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            b4.Say("我这里广播响了", Sayer.Default);
            b4.Say("我听一下", Sayer.Default);
            var b5 = CreateBlock(fc);
            b4.DoPlayerChoices(b5, "是什么内容？");
            b5.Say("Leon让非常所有二级及以下的人员到大厅集合", Sayer.Default);
            var b6 = CreateBlock(fc);
            b5.DoPlayerChoices(b6, "听起来不像是好事情", "感觉事态很严重啊");
            b6.Say("希望别", Sayer.Default);
            b6.Say("我现在出发去大厅", Sayer.Default);
            b6.Say("这还是我第一次遇见这么正式的集合呢", Sayer.Default);
            var b7 = CreateBlock(fc);
            var b6_1 = CreateBlock(fc);
            var b6_2 = CreateBlock(fc);
            b6.DoPlayerChoices(new string[] { "你紧张吗", "怎么感觉你这么兴奋呢" }, new Block[] { b6_1, b6_2 });
            //1
            {
                b6_1.Say("当然！", Sayer.Default);
                b6_1.InvokeInEnd(() => fc.ExecuteBlock(b7));
            }
            //2
            {
                b6_2.Say("其实更多的是焦虑吧", Sayer.Default);
                b6_2.InvokeInEnd(() => fc.ExecuteBlock(b7));
            }
            b7.Say("毕竟刚刚经历了这么危险的事", Sayer.Default);
            b7.Say("现在又马上集合", Sayer.Default);
            b7.Say("肯定不是什么喜事", Sayer.Default);
            b7.Say("总不能是战前动员吧", Sayer.Default);
            b7.Say("或者安抚情绪", Sayer.Default);
            b7.Say("Leon可不是那种人", Sayer.Default);
            b7.Say("……", Sayer.Default);
            b7.Say("我总有种不好的预感", Sayer.Default);
            b7.Say("好了，我们到了", Sayer.Default);
            b7.Say("人好多，都挤满了", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b7.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL5_Patriotism1);
        }
    }
}
