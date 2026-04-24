namespace BajajElectricals.Models
{
    public class RetailerEvaluation
    {
        public int Id { get; set; }
        public int RetailerId { get; set; }

        public string PrimaryOrientation { get; set; }
        public string SecondaryOrientation { get; set; }
        public string StoreFormat { get; set; }
        public string DisplayStructure { get; set; }
        public string CustomerType { get; set; }
        public string SellingBehavior { get; set; }
        public string StoreSizeBand { get; set; }
        public string BrandPresence { get; set; }
        public string CategoryDepth { get; set; }
        public string CatchmentPower { get; set; }

        public string FmrData { get; set; } // JSON

        public DateTime UpdatedAt { get; set; }

        public Retailer Retailer { get; set; }

        public string FinalEnvironmentCluster { get; set; }
        public decimal? BajajPotential { get; set; }
        public string BajajPotentialTier { get; set; }

        public decimal? FmrScore { get; set; }
        public string FmrBand { get; set; }
        public string OpportunityType { get; set; }
    }
}
