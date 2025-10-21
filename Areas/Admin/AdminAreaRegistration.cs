using System.Web.Mvc;

namespace _24dh112727_MyStrore.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get { return "Admin"; }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Admin_default",
                "Admin/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "_24dh112727_MyStrore.Areas.Admin.Controllers" } // ✅ THÊM NÀY
            );
        }
    }
}
