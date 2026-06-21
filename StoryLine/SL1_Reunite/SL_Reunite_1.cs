using Fungus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aliya_TheRemainingStars.StoryLine.SL1_Reunite
{
    public class SL_Reunite_1 : StoryLineBase
    {
        protected override Type GetNextStoryLineType() => typeof(SL_Reunite_2);

        protected override string MusicID() => "休憩";

        protected override string StoryLine(Flowchart fc)
        {
            const string SL = nameof(SL_Reunite_1);
            Block b1 = CreateBlock(SL, fc);

            b1.Say("正在重连", Sayer.System);
            b1.Say("警告:时间同步映射器错误，可能的不可忽略的时间误差", Sayer.System);
            b1.Say("正在尝试同步", Sayer.System);
            b1.Say("已建立可靠的连接，同步完成", Sayer.System);

            Block b2 = CreateBlock("r1", fc);
            b1.InvokeInEnd(delegate
            {
                OhNo();
                MessageRecorder.Save();
                fc.ExecuteBlock(b2);
            });

            Block b3 = CreateBlock("r2", fc);
            b2.DoPlayerChoices(new string[] { "Aliya？", "你还好吗？", "发生什么事了？" }, new Block[] { b3, b3, b3 });
            b3.Say("第四十四天，我想……");
            b3.Say("等等");
            b3.Say("这个消息是谁发的？");
            b3.InvokeInEnd(delegate 
            {
                SetHeartRate(INFO.BaseHeartRate + 20);
            });

            Block b4 = CreateBlock("r2", fc);
            b3.DoPlayerChoices(new string[] { "当然是我了", "怎么了？" }, new Block[] { b4, b4 });
            b4.Say("真的是你吗？");
            b4.Say("是我认识的那个" + PlayerName + "吗？");
            b4.InvokeInEnd(delegate
            {
                SetHeartRate(INFO.BaseHeartRate + 30);
            });

            Block b5 = CreateBlock("r3", fc);
            b4.DoPlayerChoices(new string[] { "是", "那不然还能是谁" }, new Block[] { b5, b5 });
            b5.Say("你终于回来了！");
            b5.Say("整整一个半月！");
            b5.Say("你就这么突然杳无音讯了");
            b5.Say("没有任何道别，也没有任何征兆！");
            b5.Say("就这么突然消失了");
            b5.Say("我一直在等你！");


            Block b6_1 = CreateBlock("r4", fc);
            Block b6_2 = CreateBlock("r4", fc);
            Block b7 = CreateBlock("r5", fc);
            b5.DoPlayerChoices(new string[] { "怎么这么多消息", "我失联了多久？" }, new Block[] { b6_1, b6_2 });
            //b6_1
            {
                b6_1.Say("因为整整44天你都没有任何回复！");
                b6_1.Say("我都以为你再也回不来了");
                b6_1.InvokeInEnd(delegate 
                {
                    fc.ExecuteBlock(b7);
                });
            }
            //b6_2
            {
                b6_2.Say("44天！");
                b6_2.Say("整整44天！");
                b6_2.Say("从上次联系到现在已经有44天4小时18分钟了!");
                b6_2.Say("我一直记着呢！");
                b6_2.Say("现在44天4小时19分钟了");
                b6_2.InvokeInEnd(delegate
                {
                    fc.ExecuteBlock(b7);
                });
            }

            b7.Say("这段时间你到底去哪了？");

            Block b8 = CreateBlock("r6", fc);
            b7.DoPlayerChoices(
                new string[] { "其实我也不是很清楚，我这里只过了一会儿", "好像是出了一些连接错误", "貌似是COSMOS的问题，我一直连接不上" },
                new Block[] { b8, b8, b8 });

            b8.Say("这些天我想死你了你知道吗");
            b8.Say("我都以为再也见不到你了……");

            var b9 = CreateBlock("r7_1", fc);
            b8.DoPlayerChoices(new string[] { "好了好了，别难过了，我这不是在这儿吗" }, b9);
            var b10 = CreateBlock("r7_2", fc);
            b9.DoPlayerChoices(new string[] { "我保证我再也不会离开了好吗" }, b10);
            b10.Say("好……");
            b10.Say("……");

            b10.InvokeInEnd(OnStoryLineEnd);
            return SL;
        }

        /// <summary>
        /// 导出剧情上Aliya这一个多月的聊天记录
        /// </summary>
        void OhNo()
        {
            void f(string msg) => ForcedMsgSender.AsyncSendText(msg);

            f(PlayerName + "？你还在吗？我跃迁完成了");
            f("别不理我啊");
            f("好吧，也许现在你在忙");
            f("我一会再联系你");
            f("这都第二天了你怎么还不回消息");
            f("等你看到消息后一定要回我啊");
            f(PlayerName + "？");
            f("已经到第四天了，还没回来吗？");
            f("我好想你");
            f("Kane的伤势已经缓和");
            f("反抗军开始四处收集物资和武器");
            f("泰瑞公司的南翼和东翼开始谈判");
            f("希望他们可以和谈吧");
            f("第五天了，南翼和东翼拒绝合作");
            f("算是彻底决裂了");
            f("反抗军打算与新南翼合作");
            f("按Leon的想法，他应该是打算先击败东翼，然后再夺下南翼，最后控制泰瑞");
            f("我猜是这样");
            f("第八天了，还没回来吗？");
            f("第九天，南翼向东翼宣战，看上去这次战争不可避免了");
            f("这场战役应该会是近近几十年来最惨烈的一次");
            f("第十一天，你知道吗，海獭在海面上睡觉的时候会手牵手防止飘散");
            f("这也是为什么我们的飞船叫海獭号");
            f("曾经的飞船……");
            f("第十二天，泰瑞双方损失损伤惨重，他们同意签署了为期十四天的临时停战协议");
            f("Penny和我又去了另一颗星球搜集了一些必要物资");
            f("也是一个被抛弃的星球");
            f("不过我可以肯定它原本是个很繁华的地方");
            f("第十五天，已经两周了你还是没回来");
            f("我很担心再也见不到你了");
            f("第十九天，幸好Kane还在，要不然我肯定会疯掉的");
            f("第二十二天，我已经做好了你再也回不来的准备");
            f("我会把这个当成日记");
            f("要是你回来了还可以通过这个看看发生了什么");
            f("第二十四天，地球时晚上");
            f("我又失眠了");
            f("翻来覆去睡不着");
            f("我现在很希望你可以陪我聊聊天");
            f("聊什么都行！");
            f("Penny睡得可香了，还在说梦话");
            f("算了");
            f("第二十六天，Leon又进行了一次跃迁");
            f("这次异常仓促，不知道是为什么");
            f("第二十七天，停火协议快要到期了，战火又再度袭来，Leon挑了个安静的地方停泊了飞船");
            f("怪不得他昨天着急忙慌进行跃迁，原来是因为这个啊");
            f("第三十天，已经一个月了");
            f("看来你不可能再回应我的期待了");
            f("而且我能感觉到我活不长了");
            f("虽然我并不拥有前几个克隆体死去的记忆，但我能感受到他们的对死亡的恐惧");
            f("原本我应该已经死在了某个遥远的星球的轨道上");
            f("是你救了我");
            f("还有Kane");
            f("我会铭记你和我的冒险故事");
            f("你永远在我的心里有一席之地");
            f("谢谢你");
            f("第三十三天Leon帮助了南翼袭击东翼的运输队");
            f("他们成功了");
            f("但是Leon受了重伤，看样子是腹部中弹，希望没有伤到要害");
            f("刚刚又跃迁了一次，应该是为了甩掉追兵");
            f("不知道剩余的燃料还够不够用");
            f("第三十六天，我们被派去寻找更多的燃料");
            f("第三十九天，我突然想起了一个很古老的人");
            f("至少对我们来说很古老，也许对于你们那个时代来说不是");
            f("一位通过卡片探索出了世界化学本质的人，门捷列夫");
            f("很难想象这样一个玩卡片的老头子的理论一直使用了1000多年。");
            f("第四十一天，我又想起了贝索尼亚星球主管的女儿");
            f("第四十二天，在反抗军较好的医疗条件下，Kane已经快痊愈了");
            f("即使他的伤还没有好完，他现在依旧坚持要拿出一份燃料输送系统的改进图纸");
            f("不知道他为什么这么拼");
            f("也不知道现在Ryoko怎么样了");
            f("希望他已经成功甩开了泰瑞公司的追捕");
        }
    }
}