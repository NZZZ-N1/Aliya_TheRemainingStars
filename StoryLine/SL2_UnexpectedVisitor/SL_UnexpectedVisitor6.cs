using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL2_UnexpectedVisitor
{
    public class SL_UnexpectedVisitor6 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_UnexpectedVisitor7);

        protected override string MusicID() => "沙滩";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL_UnexpectedVisitor6), fc);

            b1.Say("这个状况看起来和海獭号很像唉", Sayer.Aliya);
            b1.Say("原来你说的海獭号遭受的剧烈损伤有这么剧烈啊", Sayer.Kane);
            b1.Say("不过被撞成这个样子还能停留在星球轨道上也算是幸运了", Sayer.Kane);
            b1.Say("我到船尾了", Sayer.Aliya);
            b1.Say("我准备从船尾进入", Sayer.Aliya);
            b1.Say("然后一直走到船头，看看能不能找到什么东西", Sayer.Aliya);
            b1.Say("话说这艘船看着好眼熟啊", Sayer.Aliya);
            b1.Say("你不觉得吗，Kane", Sayer.Aliya);
            b1.Say("我没印象", Sayer.Kane);
            b1.Say("好了，我到船内部了", Sayer.Aliya);
            b1.Say("这里是货仓", Sayer.Aliya);
            b1.Say("东西好杂啊，好像什么都有", Sayer.Aliya);
            b1.Say("这边是一堆各种规格电池", Sayer.Aliya);
            b1.Say("还有输电器", Sayer.Aliya);
            b1.Say("但是基本全都被撞坏了", Sayer.Aliya);
            b1.Say("我们好像不缺电池这种东西", Sayer.Kane);
            b1.Say("那我进入下一个舱室了", Sayer.Aliya);
            b1.Say("这边是植物舱", Sayer.Aliya);
            b1.Say("很可疑", Sayer.Kane);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "为什么这么说", "怎么了？");
            b2.Say("泰瑞公司的标准里没有植物舱和运输货仓同时存在的运输船", Sayer.Kane);
            b2.Say("你这都记得啊", Sayer.Aliya);
            b2.Say("只是随便看看记录表，然后就背下来了", Sayer.Aliya);
            b2.Say("哇呜，前往下一个舱室的门被上锁了", Sayer.Aliya);
            b2.Say("电力供应还在吗", Sayer.Kane);
            b2.Say("我检查一下", Sayer.Aliya);
            b2.Say("应急电源自动启用了，貌似电力供应还在", Sayer.Aliya);
            b2.Say("把我接入，我来尝试开门", Sayer.Kane);
            var b3 = CreateBlock(fc);
            var b2_1 = CreateBlock(fc);
            var b2_2 = CreateBlock(fc);
            b2.DoPlayerChoices(new string[] { "这不是泰瑞公司的船吗，按理来说你们应该有权限才对啊", "交给Kane吧，他应该很擅长这个" }, new Block[] { b2_1, b2_2 });
            //1
            {
                b2_1.Say("对哦，我试试看我能不能解锁", Sayer.Aliya);
                b2_1.Say("真的可以诶！", Sayer.Aliya);
                b2_1.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            //2
            {
                b2_2.Say("好的", Sayer.Aliya);
                b2_2.Say("Kane，你应该在这个局域网里了", Sayer.Aliya);
                b2_2.Say("我现在试试开门指令", Sayer.Kane);
                b2_2.Say("好了，现在应该可以了", Sayer.Kane);
                b2_2.Say("门开了！", Sayer.Aliya);
                b2_2.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            b3.Say("现在我进去看看里面有什么东西", Sayer.Aliya);

            //一定要在最后的Block上添加这个以保证正常执行
            b3.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL_UnexpectedVisitor6);
        }
    }
}
