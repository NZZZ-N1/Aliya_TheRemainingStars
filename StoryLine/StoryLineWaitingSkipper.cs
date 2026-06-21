using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Aliya_TheRemainingStars.StoryLine
{
    public class StoryLineWaitingSkipper : MonoBehaviour
    {
        public static bool Skip = false;

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightAlt))
            {
                //QLog.Log("已按跳过等待键", LogLevel.Info);
                Skip = true;
            }
        }
    }
}