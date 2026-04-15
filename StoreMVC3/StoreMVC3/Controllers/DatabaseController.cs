using Microsoft.AspNetCore.Mvc;

namespace StoreMVC3.Controllers
{
    public class DatabaseController : Controller
    {
        public IActionResult Set(string db)
        {
            HttpContext.Session.SetString("Database", db);

            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}