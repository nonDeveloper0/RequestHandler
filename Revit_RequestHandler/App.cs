#region Namespaces
using System;
using System.Reflection;
using System.Collections.Generic;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Windows.Media.Imaging;

#endregion

namespace Revit_RequestHandler
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication a)
        {
            string thisAssemblyPath = Assembly.GetExecutingAssembly().Location;

            // Create Tab
            string tabName = "RequestHandler";
            a.CreateRibbonTab(tabName);

            // Create Panel
            string firstPanelName = "Handle";
            RibbonPanel firstPanel = a.CreateRibbonPanel(tabName, firstPanelName);

            // Create Button
            string firstButtonText = "TEST";
            PushButtonData firstButtonData = new PushButtonData(firstButtonText, firstButtonText, thisAssemblyPath, "Revit_RequestHandler.Command");
            PushButton firstPushButton = firstPanel.AddItem(firstButtonData) as PushButton;

            // Set Icon
            //Uri uriImage = new Uri("pack://application:,,,/Revit_RequestHandler;component/Resources/RequestHandler_32x32.png");
            //BitmapImage largeImage = new BitmapImage(uriImage);
            //firstPushButton.LargeImage = largeImage;

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication a)
        {
            return Result.Succeeded;
        }
    }
}
