using Fungus;
using System;

namespace Aliya_TheRemainingStars.StoryLine.SL5_Patriotism
{
    public class SL5_Patriotism4 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL5_Patriotism5);

        protected override string MusicID() => "休憩";

        protected override string StoryLine(Flowchart fc)
        {
            //创建Block的名字一定要唯一
            Block b1 = CreateBlock(nameof(SL5_Patriotism4), fc);

            b1.Say("你还在吗，" + PlayerName + "？", Sayer.Default);
            var b2 = CreateBlock(fc);
            var b1_1 = CreateBlock(fc);
            var b1_2 = CreateBlock(fc);
            b1.DoPlayerChoices(new string[] { "我在", "不在哦" }, new Block[] { b1_1, b1_2 });
            //1
            {
                b1_1.Say("检查结束了", Sayer.Default);
                b1_1.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            //2
            {
                b1_2.Say("别开玩笑了", Sayer.Default);
                b1_2.Say("检查结束了", Sayer.Default);
                b1_2.InvokeInEnd(() => fc.ExecuteBlock(b2));
            }
            var b3 = CreateBlock(fc);
            b2.DoPlayerChoices(b3, "找到追踪器了吗");
            b3.Say("该说是幸运呢还是不幸呢", Sayer.Default);
            b3.Say("没有任何发现", Sayer.Default);
            b3.Say("哪怕是把整个飞船搜了个底朝天也没有任何可疑的电子设备被发现", Sayer.Default);
            var b4 = CreateBlock(fc);
            b3.DoPlayerChoices(b4, "有没有可能是扫描仪的问题？", "也许追踪器很先进呢？");
            b4.Say("不可能", Sayer.Default);
            b4.Say("哪怕是最优秀的追踪器也会被扫描仪探测到", Sayer.Default);
            b4.Say("即使是一个极小的微型追踪器混在几十米开外的正常设备里也会被发现", Sayer.Default);
            var b5 = CreateBlock(fc);
            var b4_1 = CreateBlock(fc);
            var b4_2 = CreateBlock(fc);
            b4.DoPlayerChoices(new string[] { "没找到也许是个好事？", "这就说明了……" }, new Block[] { b4_1, b4_2 });
            //1
            {
                b4_1.Say("我不这么觉得", Sayer.Default);
                b4_1.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            //2
            {
                b4_2.Say("有其他人作祟", Sayer.Default);
                b4_2.InvokeInEnd(() => fc.ExecuteBlock(b5));
            }
            b5.Say("如果没有任何东西被找到", Sayer.Default);
            b5.Say("那只有一种可能了", Sayer.Default);
            b5.Say("我们内部有奸细", Sayer.Default);
            var b6 = CreateBlock(fc);
            b5.DoPlayerChoices(b6, "情况开始不妙了");
            b6.Say("是的", Sayer.Default);
            b6.Say("Leon虽然还没有指出存在内鬼的可能", Sayer.Default);
            b6.Say("但是我想大多数人都猜到了", Sayer.Default);
            b6.Say("这样下去我们会从内部被瓦解的", Sayer.Default);
            b6.Say("而且我更担心的是", Sayer.Default);
            b6.Say("我们是最被怀疑的", Sayer.Default);
            var b7 = CreateBlock(fc);
            b6.DoPlayerChoices(b7, "为什么这么说", "不会吧……");
            b7.Say("本来从泰瑞逃走就已经很不可能了", Sayer.Default);
            b7.Say("现在我们一整个小队全部团聚", Sayer.Default);
            b7.Say("这也太幸运了吧", Sayer.Default);

            //一定要在最后的Block上添加这个以保证正常执行
            b7.InvokeInEnd(OnStoryLineEnd);

            //必须返回第一个创建的Block的名字
            return nameof(SL5_Patriotism4);
        }
    }
}
