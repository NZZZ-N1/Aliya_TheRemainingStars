using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL4_NewHope
{
    public class SL4_NewHope2 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL4_NewHope3);

        protected override string MusicID() => "沙滩";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL4_NewHope2), fc);

            b1.Say("嘿，Ryoko，你在船上待的那几天有翻过这里边的东西吗", Sayer.Aliya);
            b1.Say("只有一部分，我只找了食品栏", Sayer.Ryoko);
            b1.Say("而且全是零食，吃多了会长胖的那种", Sayer.Ryoko);
            b1.Say("好吧~", Sayer.Aliya);
            b1.Say("等等，这是什么", Sayer.Aliya);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "你找到什么了？", "我能看看吗？");
            b2.Say("稍等，我拍张照", Sayer.Aliya);
            b2.Say("文件传输失败，错误原因：不稳定的连接拒绝了FTPSE", Sayer.System);
            b2.Say("奇怪，不会真的不能传输照片吧", Sayer.Aliya);
            b2.Say("文件传输失败，错误原因：不稳定的连接拒绝了FTPSE", Sayer.System);
            b2.Say("错误原因应该很明显了吧", Sayer.Kane);
            b2.Say("FTP Secure Enhanced这个小东西只允许在连接稳定的时候使用", Sayer.Kane);
            b2.Say("听不懂诶", Sayer.Aliya);
            b2.Say("所以你可以修复吗", Sayer.Aliya);
            b2.Say("我可以试试，但是有永久断连的风险", Sayer.Kane);
            b2.Say("那还是算了", Sayer.Aliya);
            b2.Say("我刚搜了资料库，这东西没有任何信息", Sayer.Ryoko);
            b2.Say("我先把这东西送到工程部逆向一下", Sayer.Kane);
            b2.Say("看来就剩咱仨了", Sayer.Aliya);
            b2.Say("什么叫咱仨？有个人可没法来帮忙呢", Sayer.Ryoko);
            var b3 = CreateBlock(fc);
            var b2_1 = CreateBlock(fc);
            var b2_2 = CreateBlock(fc);
            b2.DoPlayerChoices(new string[] { "我也不是那样没用啦……", "你好严厉啊船长" }, new Block[] { b2_1, b2_2 });
            //1
            {
                b2_1.Say("至少还有个人可以陪我们聊天啦", Sayer.Aliya);
                b2_1.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            //2
            {
                b2_2.Say("那必须的", Sayer.Ryoko);
                b2_2.Say("是前船长……", Sayer.Aliya);
                b2_2.Say("那也是船长！", Sayer.Ryoko);
                b2_2.InvokeInEnd(() => fc.ExecuteBlock(b3));
            }
            b3.Say("看看我找到了什么", Sayer.Aliya);
            b3.Say("一个玩具小熊！", Sayer.Aliya);
            b3.Say("等等！那是我的！", Sayer.Ryoko);
            b3.Say("别抢啊，我还没仔细端详一下呢", Sayer.Aliya);
            var b4 = CreateBlock(fc);
            var b3_1 = CreateBlock(fc);
            var b3_2 = CreateBlock(fc);
            var b3_3 = CreateBlock(fc);
            b3.DoPlayerChoices(new string[] { "很有个性的喜好", "船长也是个小孩子呢", "这个小熊是哪来的？" }, new Block[] { b3_1, b3_2, b3_3 });
            //1
            {
                b3_1.Say("又不是什么见不得人的事", Sayer.Ryoko);
                b3_1.Say("那你还着急来抢", Sayer.Aliya);
                b3_1.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //2
            {
                b3_2.Say("才不是呢！", Sayer.Ryoko);
                b3_2.Say("身高上说是的", Sayer.Aliya);
                b3_2.Say("不要再拿我的身高开玩笑了！", Sayer.Ryoko);
                b3_2.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //3
            {
                b3_3.Say("应该是出发前带的", Sayer.Aliya);
                b3_3.Say("像护身符一样", Sayer.Aliya);
                b3_3.Say("知道了就别说啊", Sayer.Ryoko);
                b3_3.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            b4.Say("说到这个，船上的植物舱是怎么来的", Sayer.Aliya);
            b4.Say("计划开始前准备室我顺手带了点植物胶囊把大厅改造了一下", Sayer.Ryoko);
            b4.Say("改得像模像样的嘛", Sayer.Aliya);
            var b5 = CreateBlock(fc);
            b4.DoPlayerChoices(b5, "顺手？少女好力气", "真的是顺手带的吗？");
            b5.Say("用悬浮机拿的啊", Sayer.Ryoko);
            b5.Say("又不是什么难事", Sayer.Ryoko);

            //一定要在最后的Block上添加这个以保证正常执行
            b5.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL4_NewHope2);
        }
    }
}
