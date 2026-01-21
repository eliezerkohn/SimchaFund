using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SimchaFund.Data;
using SimchaFund.Web.Models;

namespace SimchaFund.Web.Controllers
{
    public class HomeController : Controller
    {
      
        public IActionResult Index()
        {
            SqlManager sqlManager = new SqlManager();

            HomeViewModel vm = new HomeViewModel();

            vm.simchas = sqlManager.GetAllSimchas();

            vm.TotalPeople = sqlManager.GetTotalContributorsCount();

            return View(vm);
        }

        [HttpPost]
        public IActionResult NewSimcha(Simcha simcha)
        {
            SqlManager sqlManager = new SqlManager();

            sqlManager.AddSimcha(simcha);

            return Redirect("/home/index");
        }

        public IActionResult Contributions(int simchaId, string simchaName)
        {
            SqlManager sqlManager = new SqlManager();

            ContributorsForSimchaViewModel cfs = new ContributorsForSimchaViewModel();

            cfs.Contributors = sqlManager.GetContributorsForSimcha(simchaId);
            cfs.SimchaName = simchaName;
            cfs.SimchaId = simchaId;

            return View(cfs);
        }

        public IActionResult Contributors()
        {
            SqlManager sqlManager = new SqlManager();

            ContributorsViewModel cvm = new ContributorsViewModel();

            cvm.contributors = sqlManager.GetContributors();

            return View(cvm);
        }
        [HttpPost]
        public IActionResult AddContributor(Contributor contributor)
        {
            SqlManager sqlManager = new SqlManager();

            sqlManager.AddContributor(contributor);

            return Redirect("/Home/contributors");
        }

        [HttpPost]
        public IActionResult updatecontributions(int simchaID, List<Contribution> contributors)
        {
            SqlManager sqlManager = new SqlManager();

            sqlManager.UpdateContributions(simchaID, contributors);

            return Redirect("/Home/Index");
        }

        [HttpPost]
        public IActionResult EditContributor(Contributor contributor)
        {
            SqlManager sqlManager = new SqlManager();

            sqlManager.UpdateContributor(contributor);

            return Redirect("/Home/Contributors");
        }


        [HttpPost]
        public IActionResult AddDeposit(int contributorId, decimal amount)
        {
            SqlManager sqlManager = new SqlManager();

            sqlManager.AddDeposit(contributorId, amount);

            return Redirect("/Home/Contributors");
        }

        public IActionResult ContributorHistory(int contributorId, string contributorName)
        {
            SqlManager sqlManager = new SqlManager();

            ContributorHistoryViewModel chvm = new ContributorHistoryViewModel();

            chvm.Actions = sqlManager.GetContributorHistory(contributorId);

            chvm.Balance = chvm.Actions.Sum(a => a.Amount);

            chvm.ContributorName = contributorName;

            return View(chvm);
        }
    }
}
