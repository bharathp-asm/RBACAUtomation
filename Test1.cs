using System.Diagnostics;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace RBACAUtomation
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void ClickStartButton()
        {
            var process = Process.Start(
                @"C:\Project\Apex Builds\Debug-0601\net8.0-windows8.0\UI.exe");

            Assert.IsNotNull(process);
            Thread.Sleep(5000); // wait for UI to load

            using (var app = Application.Attach(process))
            using (var automation = new UIA3Automation())
            {
                var mainWindow = app.GetMainWindow(automation);
                Assert.IsNotNull(mainWindow);

                mainWindow.Focus();
                Thread.Sleep(500);

                Button startButton = null;

                // Wait until Start button appears
                for (int i = 0; i < 20; i++)
                {
                    startButton = mainWindow
                        .FindAllDescendants()
                        .FirstOrDefault(e => e.Properties.AutomationId == "btnStart")
                        ?.AsButton();

                    if (startButton != null)
                        break;

                    Thread.Sleep(500);
                }

                Assert.IsNotNull(startButton, "Start button not found");

                startButton.Click();   // ✅ CLICK START
            }
        }
    }
}
