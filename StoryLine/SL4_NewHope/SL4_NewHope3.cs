using Aliya_TheRemainingStars.StoryLine.SL5_Patriotism;
using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL4_NewHope
{
    public class SL4_NewHope3 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL5_Patriotism1);

        protected override string MusicID() => "沙滩";

        protected override uint GetWaitingTimeForNextFlowchart() => 60 * 2 + 41;

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL4_NewHope3), fc);

            b1.Say("我回来了", Sayer.Kane);
            b1.Say("这么快？情况怎么样", Sayer.Aliya);
            b1.Say("工程部说这是个几百年前的存储工具，好像叫U盘", Sayer.Kane);
            b1.Say("但是生产于近几年", Sayer.Kane);
            b1.Say("编码格式什么的与现在完全相同", Sayer.Kane);
            b1.Say("但是使用了很强的加密，想破解得等上两个月了", Sayer.Kane);
            var b2 = CreateBlock(fc);
            b1.DoPlayerChoices(b2, "不过U盘是我们这个时代的东西哦", "U盘其实已经有一千年的历史喽");
            b2.Say("那我们这是考古学？", Sayer.Aliya);
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "我居然成了被考古的对象了吗");
            b3.Say("其实你那个时候的信息记录也挺完整了", Sayer.Aliya);
            b3.Say("需要考古的东西没那么多", Sayer.Aliya);
            var b4 = CreateBlock(fc);
            var b3_1 = CreateBlock(fc);
            var b3_2 = CreateBlock(fc);
            b3.DoPlayerChoices(new string[] { "话说一千年后的计算机算力还不能做到破解加密吗", "这个东西可以存多少数据？" }, new Block[] { b3_1, b3_2 });
            //1
            {
                b3_1.Say("那要多强？五秒算尽科学计数法都难以表示的可能密钥？", Sayer.Kane);
                b3_1.Say("计算机相比它刚出生时算力已经翻了很多倍了", Sayer.Kane);
                b3_1.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            //2
            {
                b3_2.Say("挺小的，对于办公人员也就刚好够用的水平吧", Sayer.Kane);
                b3_2.InvokeInEnd(() => fc.ExecuteBlock(b4));
            }
            b4.Say("对了", Sayer.Kane);
            b4.Say("这里边的东西我们只能根据元数据查询到这是个医疗领域的数据盘", Sayer.Kane);
            b4.Say("不过我们还不清楚里边到底是什么", Sayer.Kane);
            b4.Say("也许是某个公司的新项目吧", Sayer.Aliya);
            b4.Say("说不定哪天解开了我们可以用呢", Sayer.Aliya);
            b4.Say("看起来我插不上话了", Sayer.Ryoko);
            b4.Say("比较你是地质学家嘛", Sayer.Aliya);
            b4.Say("你不也是植物学的吗", Sayer.Ryoko);
            b4.Say("另外，为什么这个叫U盘的东西会在这里", Sayer.Ryoko);
            b4.Say("我准备货船的时候没找到它诶", Sayer.Ryoko);
            b4.Say("你话题转化可真够快的", Sayer.Kane);
            b4.Say("说不定是谁遗漏的吧", Sayer.Kane);
            b4.Say("总不能是某个人提前知道你会困在我们附近的轨道上然后提前放的吧？", Sayer.Kane);
            b4.Say("毕竟现在认得U盘的人可能都没有四位数", Sayer.Kane);
            b4.Say("我已经把它上传到服务器了，这样可以偷点算力破拆一下", Sayer.Kane);
            b4.Say("等等，警报怎么响了？", Sayer.Ryoko);
            var b5 = CreateBlock(fc);
            b4.InvokeInEnd(delegate
            {
                MusicController.ChangeBGMusic("追逐");
                SetHeartRateRelatively(20);
                fc.ExecuteBlock(b5);
            });
            b5.Say("看窗外！", Sayer.Kane);
            b5.Say("糟了，是泰瑞的追兵", Sayer.Aliya);
            b5.Say("即将紧急跃迁，请做好准备", Sayer.Default, true);
            b5.Say("我们该马上走了，待会我再向你解……", Sayer.Aliya);
            b5.Say("连接断开", Sayer.System);

            //一定要在最后的Block上添加这个以保证正常执行
            b5.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL4_NewHope3);
        }
    }
}
