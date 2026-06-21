using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL4_NewHope
{
    public class SL4_NewHope1 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL4_NewHope2);

        protected override string MusicID() => "沙滩";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL4_NewHope1), fc);

            b1.Say(PlayerName + "？你还在吗", Sayer.Default);
            var b2 = CreateBlock(fc);
            var b1_1 = CreateBlock(fc);
            var b1_2 = CreateBlock(fc);
            b1.DoPlayerChoices(new string[] { "在呢", "怎么了" }, new Block[] { b1_1, b1_2 });
            //1
            {
                b1_1.Say("那就好", Sayer.Default);
                b1_1.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            //2
            {
                b1_2.Say("没什么，只是怕你又一个月不回消息", Sayer.Default);
                b1_2.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            b2.Say("昨天打捞队把船上所有东西都找出来了", Sayer.Default);
            b2.Say("所以上头又让我们把找到东西整理一下", Sayer.Default);
            b2.Say("因为他们买不起自动分拣机", Sayer.Default);
            b2.Say("什么叫我们？", Sayer.Kane);
            b2.Say("原本我的任务只是升级仓库的自动管理系统的", Sayer.Kane);
            b2.Say("帮帮忙嘛", Sayer.Aliya);
            var b3 = CreateBlock(fc);
            var b2_1 = CreateBlock(fc);
            var b2_2 = CreateBlock(fc);
            b2.DoPlayerChoices(new string[] { "这应该不是什么难事吧", "人多力量大嘛" }, new Block[] { b2_1, b2_2 });
            //1
            {
                b2_1.Say("确实不是什么难事", Sayer.Aliya);
                b2_1.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            //2
            {
                b2_2.Say("确实", Sayer.Aliya);
                b2_2.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            b3.Say("你叫" + PlayerName + "对吧？", Sayer.Ryoko);
            var b4 = CreateBlock(fc);
            var b3_1 = CreateBlock(fc);
            b3.DoPlayerChoices(new string[] { "是啊，怎么了？", "有什么问题吗" }, new Block[] { b3_1, b3_1 });
            //1
            {
                b3_1.Say("你就是那个来自一千年前的古人？", Sayer.Ryoko);
                b3_1.Say("这话怎么听着这么耳熟呢", Sayer.Aliya);
                b3_1.Say("呃……有吗", Sayer.Kane);
                var b3_i = CreateBlock(fc);
                b3_1.DoPlayerChoices(b3_i, "我有那么显老吗");
                b3_i.Say("你可是在我们一前年前啊", Sayer.Ryoko);
                b3_i.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            b4.Say("所以你真的来自一千年前？", Sayer.Ryoko);
            var b5 = CreateBlock(fc);
            var b4_1 = CreateBlock(fc);
            var b4_2 = CreateBlock(fc);
            var b4_3 = CreateBlock(fc);
            b4.DoPlayerChoices(new string[] { "还能有假", "你要不信那我也没办法", "我甚至还没在地球轨道上看过地球呢" }, new Block[] { b4_1, b4_2, b4_3 });
            //1
            {
                b4_1.Say("真的吗", Sayer.Ryoko);
                b4_1.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            //2
            {
                b4_2.Say("我持怀疑态度", Sayer.Ryoko);
                b4_2.Say("但Aliya说是就是吧", Sayer.Ryoko);
                b4_2.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            //3
            {
                b4_3.Say("其实现在也有许多人没上过太空呢", Sayer.Ryoko);
                b4_3.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            b5.Say("好吧", Sayer.Ryoko);
            b5.Say("总之", Sayer.Ryoko);
            b5.Say("初次见面，我是海獭号船长Ryoko，请多指教！", Sayer.Ryoko);
            var b6 = CreateBlock(fc);
            var b5_1 = CreateBlock(fc);
            var b5_2 = CreateBlock(fc);
            b5.DoPlayerChoices(new string[] { "我是" + PlayerName + "，请多指教", "是，船长！我叫" + PlayerName }, new Block[] { b5_1, b5_2 });
            //1
            {
                b5_1.Say("其实是前船长啦", Sayer.Aliya);
                b5_1.Say("那也是你们的船长！", Sayer.Ryoko);
                b5_1.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }
            //2
            {
                b5_2.Say("你认真的样子好好笑", Sayer.Aliya);
                b5_2.Say("才没有啦！", Sayer.Ryoko);
                b5_2.InvokeInEnd(() => fc.ExecuteBlock(b6));
            }
            b6.Say("对了", Sayer.Ryoko);
            b6.Say("为什么我们只隔了十几米，但还是要待在这个频道里", Sayer.Ryoko);
            b6.Say("这个距离随便喊一声都能听到吧", Sayer.Ryoko);
            b6.Say("为什么不用我们专用的DCF频道呢", Sayer.Ryoko);
            b6.Say("因为" + PlayerName + "只能在这个频道啊", Sayer.Aliya);
            b6.Say("而且我已经喊不动了", Sayer.Aliya);
            b6.Say("你不舒服吗", Sayer.Ryoko);
            b6.Say("呃……只是有点感冒啦", Sayer.Aliya);
            b6.Say("这个地方应该有药品吧，记得按时吃药啊", Sayer.Ryoko);
            b6.Say("没事的，过几天就好了", Sayer.Aliya);
            b6.Say("……", Sayer.Kane);
            b6.Say("好吧，那我也只能祝你早日康复了", Sayer.Ryoko);

            //一定要在最后的Block上添加这个以保证正常执行
            b6.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL4_NewHope1);
        }
    }
}
