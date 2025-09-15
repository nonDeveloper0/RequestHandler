using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Revit_RequestHandler
{
    // 실제 작업을 수행하는 핸들러 역할
    public class RequestHandler : IExternalEventHandler
    {
        // MainWindow와 RequestHandler가 같은 Request 인스턴스를 공유해야하는데 지금 다른 Request 사용
        // Fields
        private Request m_request = new Request();

        // Properties
        public Request Request  // 프로퍼티 (읽기 전용)-
        {
            get { return m_request; }
        }

        // A method to identify this External Event Handler
        public string GetName()
        {
            return "Request Handler";
        }

        // 
        public void Execute(UIApplication uiapp)
        {
            try
            {
                switch (Request.Take())
                {
                    case RequestId.None:
                        break;
                    case RequestId.SayHello:
                        {
                            TaskDialog.Show("Hello", "Hello from Revit Request Handler");
                            break;
                        }
                    case RequestId.SayGoodbye:
                        {
                            TaskDialog.Show("Goodbye", "Goodbye from Revit Request Handler");
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", ex.Message);
            }
        }
    }
}