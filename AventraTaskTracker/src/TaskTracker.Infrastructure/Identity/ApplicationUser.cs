using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string? DisplayName { get; set; }
    }
}
