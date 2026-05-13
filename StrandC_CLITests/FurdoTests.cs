using Microsoft.VisualStudio.TestTools.UnitTesting;
using StrandC_CLI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrandC_CLI.Tests
{
    [TestClass()]
    public class FurdoTests
    {
        [TestMethod()]
        public void TelepulesTest()
        {
            Furdo alany = new Furdo("Gyulai Várfürdő", "5700 Gyula, Várfürdő u. 1.", 6000, 36);
            string eredmeny = alany.Telepules();
            Assert.AreEqual(eredmeny, "Gyula");
        }
        [TestMethod()]
        public void TelepsTest2() 
        {
            Furdo alany = new Furdo("Gyulai Várfürdő", "5700 Gyula Várfürdő u. 1.", 6000, 36);
            string eredmeny = alany.Telepules();
            Assert.AreNotEqual(eredmeny, "Gyula");
        }
    }
}