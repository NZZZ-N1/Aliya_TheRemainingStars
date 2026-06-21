using Aliya_TheRemainingStars.StoryLine.SL4_NewHope;
using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL5_Patriotism
{
    /// <summary>
    /// 不知道为什么多出来了一个
    /// </summary>
    [Obsolete]
    public class SL5_Patriotism3 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL5_Patriotism4);

        protected override string MusicID() => "休憩";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL5_Patriotism2), fc);

            b1.Say("Leon开始讲话了", Sayer.Default);
            b1.Say("我现在把转录打开", Sayer.Default);
            b1.Say("语音转录已启用", Sayer.System);
            b1.Say("感谢大家放下手中的事前来", Sayer.Leon, true);
            b1.Say("正如大家所知，我们刚刚进行了一次紧急跃迁", Sayer.Leon, true);
            b1.Say("如果有人不清楚原因，我现在统一进行解释", Sayer.Leon, true);
            b1.Say("泰瑞东翼的追兵找到了我们的藏身点", Sayer.Leon, true);
            b1.Say("幸亏观察员Kara的敬业，我们得以迅速逃离", Sayer.Leon, true);
            b1.Say("但我知道大家对此感到疑惑", Sayer.Leon, true);
            b1.Say("为什么我们没有留下任何痕迹但他们仍然找到了我们", Sayer.Leon, true);
            b1.Say("我们怀疑飞船上存在追踪器", Sayer.Leon, true);
            b1.Say("所以我们将使用扫描仪对此进行排查", Sayer.Leon, true);
            b1.Say("请大家在十分钟内关闭身上所有电子设备", Sayer.Leon, true);
            b1.Say("搜查将在十五分钟后开始", Sayer.Leon, true);
            b1.Say("检查大约持续两小时", Sayer.Leon, true);
            b1.Say("请大家配合", Sayer.Leon, true);
            b1.Say("感谢大家的理解", Sayer.Leon, true);
            b1.Say("语音转录已关闭", Sayer.System);
            b1.Say("你听到了吗", Sayer.Default);
            b1.Say("看来我们得断连一会儿了", Sayer.Default);
            b1.Say("不过Leon认真的样子好好笑哦", Sayer.Default);
            var b2 = CreateBlock(fc);
            var b1_1 = CreateBlock(fc);
            var b1_2 = CreateBlock(fc);
            b1.DoPlayerChoices(new string[] { "你的关注点怎么这么奇怪呢", "跟我印象中的Leon不太一样呢" }, new Block[] { b1_1, b1_2 });
            //1
            {
                b1_1.Say("只是很在意而已", Sayer.Default);
                b1_1.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            //2
            {
                b1_2.Say("你居然对他有印象吗", Sayer.Default);
                b1_2.Say("不可思议呢", Sayer.Default);
                b1_2.Say("你都没跟他说过话吧", Sayer.Default);
                b1_2.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            b2.Say("他们过来了，看来我该走一会儿了", Sayer.Default);
            b2.Say("等搜查结束我会马上联系你的", Sayer.Default);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "那待会儿见");
            b3.Say("一会儿见", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b3.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL5_Patriotism2);
        }
    }
}
