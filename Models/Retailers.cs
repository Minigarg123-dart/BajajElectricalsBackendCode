namespace BajajElectricals.Models
{
    public class Retailer
    {     
       public int Id { get; set; }
       public string RetailerName { get; set; }
       public string City { get; set; }
       public string Zone { get; set; }
       public string State { get; set; }
       public string Pincode { get; set; }
       public string IndustryCategory { get; set; }
       public string SubmittedBy { get; set; }
       public DateTime CreatedAt { get; set; }
       public DateTime? UpdatedAt { get; set; }

    }
}
