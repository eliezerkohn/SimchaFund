using SimchaFund.Data;

namespace SimchaFund.Web.Models
{
    public class HomeViewModel
    {
        public List<Simcha> simchas {  get; set; }
        public int TotalPeople { get; set; }
    }
}
