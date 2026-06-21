using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL3_FamilyAgain
{
    public class SL3_FamilyAgain2 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL3_FamilyAgain3);

        protected override string MusicID() => "八音盒";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL3_FamilyAgain2), fc);

            b1.Say("我回来了", Sayer.Default);
            b1.Say("我感觉好多了", Sayer.Default);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "真的吗", "我不是很相信诶");
            b2.Say("真的！", Sayer.Default);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "告诉我实情好吗");
            var b4 = CreateBlock(fc);
            b3.DoPlayerChoices(b4, "我是你值得信赖的人");
            var b5 = CreateBlock(fc);
            b4.DoPlayerChoices(b5, "我会保守秘密并和你一起解决问题的");
            var b6 = CreateBlock(fc);
            b5.DoPlayerChoices(b6, "相信我，好吗？");
            b6.Say("……", Sayer.Default);
            b6.Say("真的吗……", Sayer.Default);
            b6.Say("好吧", Sayer.Default);
            b6.Say("其实", Sayer.Default);
            b6.Say("我感觉我很不好……", Sayer.Default);
            var b7 = CreateBlock(fc);
            b6.DoPlayerChoices(b7, "为什么这么说", "怎么了？");
            b7.Say("原本以为作为一个克隆体我至少还有几年", Sayer.Default);
            b7.Say("最短也应该有一年", Sayer.Default);
            b7.Say("但实际上，我也许只有两个月了，或者更长", Sayer.Default);
            b7.Say("或者", Sayer.Default);
            b7.Say("更短……", Sayer.Default);
            b7.Say("克隆体早衰的问题。", Sayer.Default);
            b7.Say("只是我不知道为什么这次会这么快", Sayer.Default);
            b7.Say("肺部应该比我预想的更快衰竭了", Sayer.Default);
            b7.Say("Kane他估计已经猜到了", Sayer.Default);
            b7.Say("Ryoko暂时还不知道", Sayer.Default);
            b7.Say("我希望你能向她保守秘密", Sayer.Default);
            var b8 = CreateBlock(fc);
            b7.DoPlayerChoices(b8, "好的，我会的");
            b8.Say("谢谢", Sayer.Default);
            var b9 = CreateBlock(fc);
            b8.DoPlayerChoices(b9, "一千年以后的医学仍然不能治愈这种问题吗", "真的没有办法了吗");
            b9.Say("在我的认知里，没有……", Sayer.Default);
            b9.Say("能治愈基因缺陷型克隆早衰的治疗方案没有进展", Sayer.Default);
            b9.Say("因为没有盈利空间", Sayer.Default);
            b9.Say("其实是有无基因缺陷的克隆体的，但是成本会很高", Sayer.Default);
            b9.Say("他们才不在意我们的死活，他们只关心这么做会少多少蛋糕", Sayer.Default);
            b9.Say("很遗憾我并不是无基因缺陷型的克隆体……", Sayer.Default);
            var b10 = CreateBlock(fc);
            b9.DoPlayerChoices(b10, "很抱歉我帮不到你……", "……");
            b10.Say("别灰心嘛", Sayer.Default);
            b10.Say("至少Kane和Ryoko还健康，他们还有很多冒险", Sayer.Default);
            b10.Say("只是我没有机会再参与了", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b10.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL3_FamilyAgain2);
        }
    }
}
