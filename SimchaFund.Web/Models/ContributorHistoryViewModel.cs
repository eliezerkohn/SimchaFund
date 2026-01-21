using SimchaFund.Data;

namespace SimchaFund.Web.Models
{
    public class ContributorHistoryViewModel
    {
        public List<Actions> Actions { get; set; }
        public decimal Balance { get; set; }
        public string ContributorName { get; set; }
    }
}
