using SimchaFund.Data;

namespace SimchaFund.Web.Models
{
    public class ContributorsForSimchaViewModel
    {
        public int SimchaId { get; set; }
        public string SimchaName { get; set; }
        public List<Contributor> Contributors { get; set; }
    }

}
