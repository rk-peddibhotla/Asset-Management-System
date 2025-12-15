using API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : ControllerBase
    {
        
        public AssetController(Context context, EmailService emailService, JwtService jwtService)
        {
            Context = context;
            EmailService = emailService;
            JwtService = jwtService;
        }

        public Context Context { get; }

        public EmailService EmailService { get; }

        public JwtService JwtService { get; }

        [HttpPost("Register")]
        public ActionResult Register(User user)
        {
            user.AccountStatus = AccountStatus.UNAPPROVED;
            user.UserType = UserType.STUDENT;
            user.CreatedOn = DateTime.Now;

            Context.Users.Add(user);
            Context.SaveChanges();

            const string subject = "Account Created";
            var body = $"""
                <html>
                    <body style="font-family: Arial, sans-serif; color:#333; line-height:1.6;">
                        <div style="max-width:600px; margin:auto; padding:20px; border:1px solid #ddd; border-radius:8px;">
      
                            <h2 style="color:#007bff;">Welcome to Asset Management System!</h2>

                            <p>Hi {user.FullName},</p>

                            <p>
                                Thank you for creating an account. Your registration has been received and is currently 
                                <strong>pending admin approval</strong>.
                            </p>

                            <p>
                                Once your account is approved, you will receive another email notification and will be able 
                                to log in and start using the system.
                            </p>

                            <p>If you didn’t request this account, you can safely ignore this email.</p>

                            <br/>

                            <p>Regards,<br/>
                            Asset Management System Team</p>

                        </div>
                    </body>
                </html>
             """;

            EmailService.SendEmail(user.Email, subject, body);

            return Ok(@"Thank you for registering. Your account has been sent for approval. Once it is approved, you will get an email.");
        }

        [HttpGet("Login")]
        public ActionResult Login(string email, string password)
        {
            if(Context.Users.Any(u => u.Email.Equals(email) && u.Password.Equals(password)))
            {
                var user = Context.Users.Single(user => user.Email.Equals(email) && user.Password.Equals(password));

                if(user.AccountStatus == AccountStatus.UNAPPROVED)
                {
                    return Ok("unapproved");
                }

                return Ok(JwtService.GenerateToken(user));
            }
            return Ok("not found");
        }

        [Authorize]
        [HttpGet("GetAssets")]
        public ActionResult GetAssets()
        {
            if (Context.Assets.Any())
            {
                return Ok(Context.Assets.Include(a => a.AssetCategory).ToList());
            }
            return NotFound();
        }

        [Authorize]
        [HttpPost("OrderAsset")]
        public ActionResult OrderAsset(int userId, int assetId)
        {
            var canOrder = Context.Orders.Count(o => o.UserId == userId && !o.Returned) < 3;

            if (canOrder)
            {
                Context.Orders.Add(new()
                {
                    UserId = userId,
                    AssetId = assetId,
                    OrderDate = DateTime.Now,
                    ReturnDate = null,
                    Returned = false,
                    FinePaid = 0
                });

                var asset = Context.Assets.Find(assetId);
                if (asset is not  null)
                {
                    asset.Ordered = true;
                }

                Context.SaveChanges();
                return Ok("ordered");
            }
            return Ok("cannot order");
        }

        [Authorize]
        [HttpGet("GetOrdersOfUser")]
        public ActionResult GetOrdersOfUser(int userId)
        {
            var orders = Context.Orders
                .Include(o => o.Asset)
                .Include(o => o.User)
                .Where(o => o.UserId == userId)
                .ToList();
            if (orders.Any())
            {
                return Ok(orders);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost("AddCategory")]
        [Authorize]
        public ActionResult AddCategory(AssetCategory assetCategory)
        {
            var exists = Context.AssetCategories.Any(ac => ac.Category == assetCategory.Category && ac.SubCategory == assetCategory.SubCategory);
            if (exists)
            {
                return Ok("cannot insert");
            }
            else
            {
                Context.AssetCategories.Add(assetCategory);
                Context.SaveChanges();
                return Ok("INSERTED");
            }
        }


        [Authorize]
        [HttpGet("GetCategories")] 
        public ActionResult GetCategories()
        {
            var categories = Context.AssetCategories.ToList();
            if (categories.Any())
            {
                return Ok(categories);
            }
            return NotFound();
        }


        [Authorize]
        [HttpPost("AddAsset")]
        public ActionResult AddAsset(Asset asset)
        {
            asset.AssetCategory = null;
            Context.Assets.Add(asset);
            Context.SaveChanges();
            return Ok("inserted");
        }


        [Authorize]
        [HttpDelete("DeleteAsset")]
        public ActionResult DeleteAsset(int id)
        {
            var exists = Context.Assets.Any(a => a.Id == id);
            if (exists)
            {
                var asset = Context.Assets.Find(id);
                Context.Assets.Remove(asset!);
                Context.SaveChanges();
                return Ok("deleted");
            }
            return NotFound();
        }


        [HttpGet("ReturnAsset")]
        public ActionResult ReturnAsset(int userId, int assetId, int fine)
        {
            var order = Context.Orders.FirstOrDefault(o => o.UserId == userId && o.AssetId == assetId && !o.Returned);
            if (order == null)
            {
                return Ok("not returned");
            }
            order.Returned = true;
            order.ReturnDate = DateTime.Now;
            order.FinePaid = fine;

            var asset = Context.Assets.FirstOrDefault(a => a.Id == order.AssetId);

            if (asset != null)
            {
                asset.Ordered = false;
            }

            Context.SaveChanges();

            return Ok("returned");
        }


        [Authorize]
        [HttpGet("GetUsers")]
        public ActionResult GetUsers()
        {
            return Ok(Context.Users.ToList());
        }


        [Authorize]
        [HttpGet("ApproveRequest")]
        public ActionResult ApproveRequest(int userId)
        {
            var user = Context.Users.Find(userId);
            
            if (user is not null)
            {
                if(user.AccountStatus == AccountStatus.UNAPPROVED)
                {
                    user.AccountStatus = AccountStatus.ACTIVE;
                    Context.SaveChanges();

                    EmailService.SendEmail(user.Email, "Account Approved", $"""
                        <html>
                            <body style="font-family: Arial, sans-serif; color:#333; line-height:1.6;">
                                <div style="max-width:600px; margin:auto; padding:20px; border:1px solid #ddd; border-radius:8px;">

                                    <h2 style="color:#007bff;">Welcome to Asset Management System!</h2>

                                    <p>Hi {user.FullName},</p>

                                    <p> Your account <stong>has been approved</strong> by admin.</p>
                                    <p> Now you can login to your account. <
                                    /p>

                                    <br>
                                    <p>Regards,<br/>
                                    Asset Management System Team</p>
                                </div>
                            </body>
                        </html>
                     """);

                    return Ok("approved");
                }
            }
            return Ok("not approved");
        }


        [Authorize]
        [HttpGet("GetOrders")]
        public ActionResult GetOrders()
        {
            var orders = Context.Orders.Include(o => o.User).Include(o => o.Asset).ToList();
            if (orders.Any())
            {
                return Ok(orders);
            }
            else
            {
                return NotFound();
            }
        }


        [Authorize]
        [HttpGet("SendEmailForPendingReturns")]
        public ActionResult SendEmailForPendingReturns()
        {
            var orders = Context.Orders
                .Include(o => o.Asset)
                .Include(o => o.User)
                .Where(o => !o.Returned)
                .ToList();

            var emailsWithFine = orders.Where(o => DateTime.Now > o.OrderDate.AddDays(10)).ToList();
            emailsWithFine.ForEach(x => x.FinePaid = (DateTime.Now - x.OrderDate.AddDays(10)).Days * 50);

            Context.SaveChanges();

            var firstFineEmails = emailsWithFine.Where(x => x.FinePaid == 50).ToList();
            firstFineEmails.ForEach(x =>
            {
                var body = $"""
                <html>
                    <body>
                        <h2>Hi, {x.User?.FullName}</h2>
                        <h4>Yesterday was your last day to return Asset: "{x.Asset?.Name}".</h4>
                        <h4>From today, every day a fine of $50 will be added for this asset.</h4>
                        <h4>Please return it as soon as possible.</h4>
                        <h4>If your fine exceeds $500, your accoun will be blocked.</h4>
                        <h4>Thanks</h4>
                    </body>
                </html>
                """;

                EmailService.SendEmail(x.User!.Email, "Return OverDue", body);
            });

            var regularFineEmails = emailsWithFine.Where(x => x.FinePaid > 50 && x.FinePaid <= 500).ToList();
            regularFineEmails.ForEach(x =>
            {
                var regularFineEmailsBody = $"""
                <html>
                    <body>
                        <h2>Hi, {x.User.FullName}</h2>
                        <h4>You have {x.FinePaid}USD fine on Asset: "{x.Asset?.Name}"</h4>
                        <h4>Please pay it as soon as possible.</h4>
                        <h4>Thanks</h4>
                    </body>
                </html>
                """;

                EmailService.SendEmail(x.User?.Email!, "Fine To Pay", regularFineEmailsBody);
            });

            var overdueFineEmails = emailsWithFine.Where(x => x.FinePaid > 500).ToList();
            overdueFineEmails.ForEach(x =>
            {
                var overdueFineEmailsBody = $"""
                <html>
                    <body>
                        <h2>Hi, {x.User?.FullName}</h2>
                        <h4>You have {x.FinePaid}USD fine on Asset: "{x.Asset?.Name}"</h4>
                        <h4>Your account is BLOCKED.</h4>
                        <h4>Please pay is as soon as possible to UNBLOCK your account. </h4>
                        <h4>Thanks</h4>
                    </body>
                </html>
                """;
                EmailService.SendEmail(x.User?.Email!, "Fine Overdue", overdueFineEmailsBody);
            });

            return Ok("sent");
        }

    }
}
