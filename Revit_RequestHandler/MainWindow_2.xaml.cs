using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Revit_RequestHandler
{
    /// <summary>
    /// Interaction logic for MainWindow_2.xaml
    /// </summary>
    public partial class MainWindow_2 : Window
    {
        private RequestHandler m_Handler;
        private ExternalEvent m_ExEvent;

        public MainWindow_2(ExternalEvent exEvent, RequestHandler handler)
        {
            InitializeComponent();
            m_Handler = handler;
            m_ExEvent = exEvent;
        }

        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            MakeRequest(RequestId.SayHello);
        }
        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            MakeRequest(RequestId.SayGoodbye);
        }
        private void MakeRequest(RequestId request)
        {
            m_Handler.Request.Make(request);
            m_ExEvent.Raise();
        }
    }
}
