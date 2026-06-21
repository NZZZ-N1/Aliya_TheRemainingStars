using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL3_FamilyAgain
{
    public class SL3_FamilyAgain1 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL3_FamilyAgain2);

        protected override string MusicID() => "沙滩";

        protected override uint GetWaitingTimeForNextFlowchart() => 42;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL3_FamilyAgain1), fc);

            b1.Say(PlayerName + "，我回来了", Sayer.Default);
            var b2 = CreateBlock(fc);
            var b1_1 = CreateBlock(fc);
            var b1_2 = CreateBlock(fc);
            b1.DoPlayerChoices(new string[] { "终于回来了", "情况如何" }, new Block[] { b1_1, b1_2 });
            //1
            {
                b1_1.Say("我也没离开多久嘛", Sayer.Default);
                b1_1.Say("那我简单讲讲刚刚发生了什么吧", Sayer.Default);
                b1_1.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            //2
            {
                b1_1.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            b2.Say("Kane见到Ryoko后非常激动", Sayer.Default);
            b2.Say("跟在频道里完全不一样", Sayer.Default);
            b2.Say("我看他的表情跟要哭了一样", Sayer.Default);
            b2.Say("就差抱上去了", Sayer.Default);
            b2.Say("刚刚Ryoko参观反抗军基地去了", Sayer.Default);
            b2.Say("这也算是难得的二人时光了", Sayer.Default);
            b2.Say("Ryoko可以算得上是传奇角色了", Sayer.Default);
            b2.Say("她独自一人带着一整个战斗编队飞向了无人深空", Sayer.Default);
            b2.Say("然后甩开了所有追兵逃到了这里", Sayer.Default);
            b2.Say("Leon对我们三人组全部逃离非常惊讶", Sayer.Default);
            b2.Say("感觉又要引发一些舆情了", Sayer.Default);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "他们现在人呢");
            b3.Say("现在他们估计在清理从飞船上带回来的东西", Sayer.Default);
            b3.Say("对了，跟你说个秘密，你可千万别告诉别人哦", Sayer.Default);
            var b4 = CreateBlock(fc);
            b3.DoPlayerChoices(b4, "是什么？", "我保证不告诉别人");
            b4.Say("Kane其实是个很纯情的男孩哦", Sayer.Default);
            b4.Say("而且Ryoko貌似早就知道这个了", Sayer.Default);
            var b5 = CreateBlock(fc);
            var b4_1 = CreateBlock(fc);
            var b4_2 = CreateBlock(fc);
            b4.DoPlayerChoices(new string[] { "原来Kane是这样的人吗，完全看不出来啊", "其实我并不是很意外" }, new Block[] { b4_1, b4_2 });
            //1
            {
                b4_1.Say("不能以貌取人嘛", Sayer.Default);
                b4_1.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            //2
            {
                b4_2.Say("居然不震惊吗", Sayer.Default);
                b4_2.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            b5.Say("自从从泰瑞逃走之后生活改变了好多", Sayer.Default);
            b5.Say("至少是在向好的方向发展吧", Sayer.Default);
            b5.Say("也许……", Sayer.Default);
            var b6 = CreateBlock(fc);
            b5.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(25);
                fc.ExecuteBlock(b6);
            });
            b6.Say("咳咳咳……", Sayer.Default);
            var b7 = CreateBlock(fc);
            var b6_1 = CreateBlock(fc);
            var b6_2 = CreateBlock(fc);
            b6.DoPlayerChoices(new string[] { "你还好吗？", "听上去不太妙" }, new Block[] { b6_1, b6_2 });
            //1
            {
                b6_1.Say("我还好", Sayer.Default);
                b6_1.InvokeInEnd(() => fc.ExecuteBlock(b7));
            }
            //2
            {
                b6_2.Say("不不不，我很好", Sayer.Default);
                b6_2.InvokeInEnd(() => fc.ExecuteBlock(b7));
            }
            b7.Say("咳咳咳咳", Sayer.Default);
            b7.Say("我只是……", Sayer.Default);
            b7.Say("需要休息一会", Sayer.Default);
            b7.Say("咳咳", Sayer.Default);
            b7.Say("等我一会……", Sayer.Default);
            var b8 = CreateBlock(fc);
            b7.InvokeInEnd(delegate
            {
                SetHeartRateRelatively(0);
                fc.ExecuteBlock(b8);
            });

            //一定要在最后的Block上添加这个以保证正常执行
            b8.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL3_FamilyAgain1);
        }
    }
}
