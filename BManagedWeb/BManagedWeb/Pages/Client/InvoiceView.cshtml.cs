using System.Collections.Generic;
using System.Linq;
using BManagedWeb.bsrv;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BManagedWeb.Pages.Client
{
    public class InvoiceViewModel : PageModel
    {
        private readonly Service1Client _srv = new Service1Client();
        public Invoice Invoice { get; set; }
        public List<InvoiceLine> Lines { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Client") return RedirectToPage("/Login");
            // TODO(audit): IDOR — GetInvoiceById fetches any invoice without checking
            // that it belongs to this Client. Any authenticated Client can read any
            // invoice by guessing the id query-parameter. The fix requires resolving
            // the Client user → Customer mapping first (see Portal.cshtml.cs TODO).
            // Once that mapping is in place, replace GetInvoiceById(id) with a check
            // that invoice.CustomerId == the client's resolved Customer.Id, or add a
            // GetInvoiceByIdForCustomer guard in the service layer.
            Invoice = _srv.GetInvoiceById(id);
            if (Invoice != null) Lines = (_srv.GetInvoiceLines(id) ?? new InvoiceLine[0]).ToList();
            return Page();
        }
    }
}
