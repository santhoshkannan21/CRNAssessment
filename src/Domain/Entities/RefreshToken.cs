using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public string JwtId { get; set; } = string.Empty;
        public string UserIdentifier { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public DateTime ExpiresOn { get; set; }
        public bool IsUsed { get; set; }
        public bool IsRevoked { get; set; }

        // Evaluation rule
        public bool IsActive => !IsUsed && !IsRevoked && DateTime.UtcNow < ExpiresOn;
    }
}
