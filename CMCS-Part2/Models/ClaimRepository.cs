using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CMCS_Part2.Models
{
    public class ClaimRepository
    {
        private static ClaimRepository _instance;
        private static readonly object _lock = new object();
        private readonly List<Claim> _claims = new();

        private ClaimRepository() { }

        public static ClaimRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ClaimRepository();
                        }
                    }
                }
                return _instance;
            }
        }

        public void AddClaim(Claim claim) => _claims.Add(claim);

        public IEnumerable<Claim> GetAll() => _claims;

        public Claim? GetById(int id) => _claims.FirstOrDefault(c => c.ClaimID == id);

        public void ApproveClaim(int id)
        {
            var claim = GetById(id);
            if (claim != null) claim.Status = "Approved";
        }

        public void RejectClaim(int id)
        {
            var claim = GetById(id);
            if (claim != null) claim.Status = "Rejected";
        }
    }
}

