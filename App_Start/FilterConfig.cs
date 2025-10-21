using System.Web;
using System.Web.Mvc;

namespace _24dh112727_MyStrore
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
