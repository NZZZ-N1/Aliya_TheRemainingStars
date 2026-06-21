//#define EXAMPLE

using Fungus;
using System;
using Aliya_TheRemainingStars.StoryLine.SL1_Reunite;
using Aliya_TheRemainingStars.StoryLine.Example;
using EasySaving;

namespace Aliya_TheRemainingStars.StoryLine.SL0
{
    /// <summary>
    /// 余星模组的序章故事线
    /// </summary>
    public class SL_Prologue : StoryLineBase
    {
        protected override Type GetNextStoryLineType() =>
#if !EXAMPLE
            null;
#else
            typeof(SL_Example_1);
#endif

        protected override string StoryLine(Flowchart fc)
        {
            SavingPack pack = new SavingPack();
            pack.Add(kKey_Wait, DateTime.Now);
            DataSaving.Save(pack, kFile_Wait);

#if !EXAMPLE
            //这里是原结尾的部分，预定下次再见面的时候

            const string SL = nameof(SL_Prologue);
            Block b1 = CreateBlock(SL, fc);

            b1.Say("一定!");
            b1.Say("过不了多久我们就会再见的"); 

            var b = CreateBlock("b1", fc);
            
            // 直接在b1区块中添加玩家选择
            FlowchartBuilder.DoPlayerChoices(b1, new string[] {"【开启《彼方的她：余星》】\n" +
            "注：此流程为模组的附加流程，不属于官方剧情"},
            new Block[] {b});
            
            b.Say("[正在连接...]");
            b.Say("[连接失败]错误原因:未知");
            b.Say("[正在尝试重连...]");
            b.Say("[连接失败]错误原因:未知");
            b.Say("[正在尝试重连...]");
            b.Say("[连接失败]错误原因:时间同步映射器断开连接");
            b.Say("[正在尝试重连...]");
            b.Say("[连接失败]错误原因:连接出错");

            // 在b区块结束后执行提示信息
            b.InvokeInEnd(() =>
            {
                ForcedMsgSender.AsyncSendText("[提示]请重启COSMOS以尝试重新连接至时间同步映射器", EMessageSource.System);
                MyFlowchartLoader.Save(typeof(SL_Reunite_1));
                OnStoryLineEnd();
            });

            return SL;
#else
            const string SL = nameof(SL_Prologue); 
            Block b = CreateBlock(SL, fc);
            b.Say("Loading Example...");
            b.InvokeInEnd(() =>
            {
                OnStoryLineEnd();
            });
            return SL;
#endif
        }
    }
}