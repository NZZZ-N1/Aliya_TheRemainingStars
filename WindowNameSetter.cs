using Aliya_TheRemainingStars.StoryLine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Aliya_TheRemainingStars
{
    public class WindowNameSetter : MonoBehaviour
    {
        [DllImport("user32.dll", EntryPoint = "SetWindowText")]
        private static extern bool SetWindowText(System.IntPtr hwnd, string lpString);

        [DllImport("user32.dll", EntryPoint = "FindWindow")]
        private static extern System.IntPtr FindWindow(string lpClassName, string lpWindowName);

        public IEnumerator Start()
        {
            for (; ; )
            {
                System.IntPtr hwnd = FindWindow(null, Application.productName);
                SetWindowText(hwnd, "COSMOS: Project The Remaining Stars");

                yield return new WaitForSeconds(1.5f);
            }
        }
    }
}