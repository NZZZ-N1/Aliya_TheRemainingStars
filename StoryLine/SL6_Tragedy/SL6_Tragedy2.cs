using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL6_Tragedy
{
    public class SL6_Tragedy2 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL6_Tragedy3);

        protected override string MusicID() => "休憩";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL6_Tragedy2), fc);

            b1.Say("看起来Kane一个人撂翻了两个壮汉", Sayer.Aliya);
            b1.Say("他好像拿着旁边的水管把那两个人打得不轻", Sayer.Aliya);
            b1.Say("还有两个人在跟他对峙", Sayer.Aliya);
            b1.Say("Ryoko呢", Sayer.Aliya);
            b1.Say("喂！你们两个！放开他！", Sayer.Aliya);
            b1.Say("哦？内鬼三人组都到齐了啊", Sayer.Bitch, true);
            b1.Say("我说了我们不是内鬼！", Sayer.Kane, true);
            b1.Say("哪能有这么巧的事？", Sayer.Bitch, true);
            b1.Say("说了那是巧合！", Sayer.Kane, true);
            b1.Say("快滚，要不然别怪我们不客气！", Sayer.Aliya);
            b1.Say("就你一个柔弱女子？别开玩笑了", Sayer.Bitch, true);
            b1.Say("你要向我们的兄弟道歉！", Sayer.Bitch, true);
            b1.Say("凭什么？你们先来惹的麻烦，这是你们应得的", Sayer.Kane, true);
            b1.Say("你还挺猖狂，看我怎么收拾你", Sayer.Bitch, true);
            b1.Say("离他远点！", Sayer.Aliya);
            b1.Say("吃我一招！", Sayer.Aliya);
            b1.Say("啊啊啊！我的眼睛！", Sayer.Bitch, true);
            b1.Say("你们在干什么？！", Sayer.Leon, true);
            b1.Say("我们马上走，马上走", Sayer.Bitch, true);
            b1.Say("发生什么了？", Sayer.Leon, true);
            b1.Say("他们凭空污蔑我们是泰瑞安插的间谍，还对我们动手动脚", Sayer.Kane, true);
            b1.Say("就躺地上这几位？", Sayer.Leon, true);
            b1.Say("还有两个跑了", Sayer.Kane, true);
            b1.Say("你把这二位爷放倒了？想不到你一个工程师打架这么在行", Sayer.Leon, true);
            b1.Say("Ashley、Corner，你们把地上这二位爷送到医务室", Sayer.Leon, true);
            b1.Say("你们俩，还有那边躲着的矮个子，跟我来", Sayer.Leon, true);
            b1.Say("好。", Sayer.Aliya);
            b1.Say("看起来我们这边要忙活一下了", Sayer.Aliya);

            //一定要在最后的Block上添加这个以保证正常执行
            b1.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL6_Tragedy2);
        }
    }
}
