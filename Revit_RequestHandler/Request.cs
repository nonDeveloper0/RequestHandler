using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Revit_RequestHandler
{
    // 요청 ID 열거형
    public enum RequestId
    {
        None = 0,
        SayHello = 1,
        SayGoodbye = 2,
        SayWhy = 3
    }
    public class Request
    {
        // 값을 Int 형태로 저장하면 연동 메커니즘을 사용하는 것이 더 간단해집니다.
        // Storing the value as a plain Int makes using the interlocking mechanism simpler
        private int m_request = (int)RequestId.None;

        // 요청(enum)을 가져오고 상태를 자동으로 초기화(None)
        public RequestId Take()
        {
            // Interlocked.Exchange : 스레드 안전하게 값을 교환
            // m_request 값을 RequestId.None으로 초기화 하고 이전값을 반환
            return (RequestId)Interlocked.Exchange(ref m_request, (int)RequestId.None);
        }
        // 요청(enum)을 등록
        public void Make(RequestId request)
        {
            // Interlocked.Exchange : 스레드 안전하게 값을 교환
            // m_request 값을 request로 설정. 반환값은 무시
            Interlocked.Exchange(ref m_request, (int)request);
        }
    }
}
