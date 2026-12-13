using System.Collections.Generic;
using System.Linq;
using BManagedWeb.bsrv;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BManagedWeb.Pages.Client
{
    public class PortalModel : PageModel
    {
        private readonly Service1Client _srv = new Service1Client();

        public string Username { get; set; }
        public List<Invoice> Invoices { get; set; } = new();

        public IActionResult OnGet()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Client") return RedirectToPage("/Login");
            int id = HttpContext.Session.GetInt32("UserId") ?? 0;
            Username = HttpContext.Session.GetString("Username") ?? "";
            try
            {
                // TODO(audit): User IDs (Users table) are NOT the same as Customer IDs
                // (Customers table). Passing the User's session id as a customerId will
                // return an empty list unless the ids happen to coincide in the seed data.
                // The correct approach is: look up the Customer record whose [email]
                // matches the logged-in Client's email, then call GetInvoicesByCustomer
                // with that Customer.Id. This requires a new service operation
                // (e.g. GetCustomerByEmail) and touches Service1/IService1/CustomerDB —
                // left for a targeted feature branch to stay within audit scope.
                var list = _srv.GetInvoicesByCustomer(id);
                if (list != null) Invoices = list.OrderByDescending(i => i.IssueDate).ToList();
            }
            catch { }
            return Page();
        }
    }
}
