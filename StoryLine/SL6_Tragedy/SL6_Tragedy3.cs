using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL6_Tragedy
{
    public class SL6_Tragedy3 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL6_Tragedy4);

        protected override string MusicID() => "休憩";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL6_Tragedy3), fc);

            b1.Say("我知道你们现在是被怀疑的重点对象", Sayer.Leon, true);
            b1.Say("很抱歉我没法帮你们解决", Sayer.Leon, true);
            b1.Say("以及，Kane，有个人托我把这个给你", Sayer.Leon, true);
            b1.Say("这是什么？", Sayer.Kane, true);
            b1.Say("看起来某个不希望和你见面的人有事情要告诉你", Sayer.Leon, true);
            b1.Say("这是信封吗？", Sayer.Ryoko, true);
            b1.Say("好古老的东西", Sayer.Ryoko, true);
            b1.Say("还没人拆封过，封口完整", Sayer.Leon, true);
            b1.Say("里面应该是很重要的信息", Sayer.Leon, true);
            b1.Say("这是谁给的？", Sayer.Kane, true);
            b1.Say("一个叫EnzeraLeo的人，你认识吗？", Sayer.Leon, true);
            b1.Say("不认识", Sayer.Kane, true);
            b1.Say("好吧，我还有事情要忙，先走一步", Sayer.Leon, true);
            b1.Say("好的，谢谢你帮忙解围", Sayer.Aliya);
            b1.Say("Leon走了", Sayer.Aliya);
            b1.Say("这里面是什么？", Sayer.Ryoko);
            b1.Say("我看看", Sayer.Kane);
            b1.Say("你拆信的手法好娴熟", Sayer.Ryoko);
            b1.Say("以前拆过一些，应该是很久以前了", Sayer.Kane);
            b1.Say("上面写了什么？", Sayer.Ryoko);
            b1.Say("“亲爱的Kane”", Sayer.Kane);
            b1.Say("全是嘘寒问暖的", Sayer.Kane);
            b1.Say("我看看他想说什么", Sayer.Kane);
            b1.Say("这是……", Sayer.Kane);
            b1.Say("“我知道你想要什么，这是加密U盘的密钥”", Sayer.Kane);
            b1.Say("我先扫描记录一下", Sayer.Kane);
            b1.Say("7E89A23B71490437AA024E4FADD5B497FDFF1A8EA6FF12F6FB65AF2720B59CCF", Sayer.Kane);
            b1.Say("A374C60258FF4876B374A26A71490437AA024E4FADD5B497FDFF1A8EA6FF12F6", Sayer.Kane);
            b1.Say("92AE31A79FEEB2A3770A8A65DA156D24EE2A093277530142F5502320F8429037", Sayer.Kane);
            b1.Say("4D92199549E0F2EF009B4160F3582E5528A11A45017F3EF835B2FF0795FB84BB", Sayer.Kane);
            b1.Say("这是……AES？", Sayer.Kane);
            b1.Say("为什么他会知道这个", Sayer.Kane);
            b1.Say("难道他就是真正的内鬼？", Sayer.Aliya);
            b1.Say("但是这说不通，为什么他要把密钥给我们？", Sayer.Kane);
            b1.Say("也许解开那个U盘可以知道", Sayer.Aliya);
            b1.Say("怎么关灯了！？", Sayer.Ryoko);
            b1.Say("应急电源打开了", Sayer.Kane);
            b1.Say("貌似主电力被切断了", Sayer.Kane);
            b1.Say("广播让我们回到各自宿舍", Sayer.Aliya);
            b1.Say("好吧，保持频道畅通", Sayer.Kane);
            b1.Say("我们先回宿舍", Sayer.Kane);

            //一定要在最后的Block上添加这个以保证正常执行
            b1.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL6_Tragedy3);
        }
    }
}
