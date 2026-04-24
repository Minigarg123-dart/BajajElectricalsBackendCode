namespace BajajElectricals.DTO
{
    public class RetailerSearchDto
    {
        public int Id { get; set; }
        public string RetailerName { get; set; }
        public string City { get; set; }
        public string Zone { get; set; }
        public string State { get; set; }
        public string SubmittedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal? FmrScore { get; set; }
        public string FmrBand { get; set; }
        public string FinalEnvironmentCluster { get; set; }
        public decimal? BajajPotential { get; set; }
        public string OpportunityType { get; set; }
    }
}
