using BManagedWeb.bsrv;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BManagedWeb.Pages
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly Service1Client _srv = new Service1Client();

        [BindProperty] public string Username { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Username))
            { Message = "Enter a username."; return Page(); }
            try
            {
                if (!_srv.CheckUserExist(Username))
                { Message = "User not found."; IsSuccess = false; return Page(); }

                int uid = _srv.GetUserId(Username);
                var user = _srv.GetUserById(uid);
                if (user == null)
                { Message = "User not found."; IsSuccess = false; return Page(); }

                // Notify only the Owner of the company this user belongs to —
                // not every Owner on the server (which leaked the request
                // across tenants).
                int? ownerId = user.Role == "Owner" ? (int?)user.Id : user.OwnerId;
                if (!ownerId.HasValue || ownerId.Value <= 0)
                { Message = "No company Owner is linked to this account. Ask an admin."; IsSuccess = false; return Page(); }

                _srv.SendNotification(new Notification
                {
                    UserId = ownerId.Value,
                    Title = "Password reset request",
                    Message = $"User '{user.Username}' ({user.Role}) asked for a password reset. " +
                              "Open Manage Users > Reset PW to issue a temporary password.",
                    NotificationType = "ResetRequest",
                    IsRead = false,
                    CreatedAt = System.DateTime.Now,
                });
                // Do not reveal the temporary password in this response — an
                // attacker who submits a forgot-password for a known username
                // should not learn what credential to try next.
                Message = "Your company's Owner has been notified and will reset your password. " +
                          "Log in with the temporary password they give you, then change it in Settings.";
                IsSuccess = true;
            }
            catch (System.Exception ex) { Message = ex.Message; IsSuccess = false; }
            return Page();
        }
    }
}
