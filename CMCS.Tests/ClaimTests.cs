using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMCS_Part2.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CMCS.Tests
{
    [TestClass]
    public class ClaimTests
    {
        [TestMethod]
        public void CalculateTotalAmount_ShouldWork()
        {
            var claim = new Claim { HoursWorked = 10, HourlyRate = 100m };
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(1000m, claim.TotalAmount);
        }

        [TestMethod]
        public void AddClaim_ShouldIncreaseCount()
        {
            var repo = new ClaimRepository();
            repo.AddClaim(new Claim { ClaimID = 1 });
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(1, repo.GetAll().Count());
        }
    }
}
