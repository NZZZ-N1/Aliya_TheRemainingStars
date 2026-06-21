using Fungus;
using OverallTK.Generic;
using System;
using UnityEngine;

namespace Aliya_TheRemainingStars
{
    public sealed class ForcedMsgSender
    {
        public static ForcedMsgSender Instance { get; private set; } = null;
        static MessageMgr msgMgr => SingletonMono<MessageMgr>.GetInstance();

        public ForcedMsgSender()
        {
            Instance = this;
        }

        public static async void AsyncSendText(string msg, EMessageSource messageSource = EMessageSource.Aliya)
        {
            MessageData textMessage = new MessageData
            {
                messageType = EMessageType.Text,
                text = msg,
                messageSource = messageSource,
                sendTime = DateTime.Now,
            };

            await msgMgr.OrderSendMessage(textMessage, autoScrollToEnd: true, isNewMsg: true, autoSave: true);
        }

        //public static async void AsyncSendImage(Sprite sprite, EMessageSource messageSource = EMessageSource.Aliya)
        //{
        //    throw new NotImplementedException();

        //    if (sprite == null)
        //    {
        //        QLog.Log("Null sprite", LogType.Error);
        //        return;
        //    }

        //    MessageData imageMessage = new MessageData
        //    {
        //        messageType = EMessageType.Image,
        //        sprite = sprite,
        //        spriteId = "imageId", // 图片资源ID
        //        messageSource = messageSource,
        //        sendTime = DateTime.Now
        //    };
        //    await msgMgr.OrderSendMessage(imageMessage, autoScrollToEnd: true, isNewMsg: true, autoSave: true);
        //}
    }
}