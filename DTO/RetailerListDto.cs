namespace BajajElectricals.DTO
{
    public class RetailerListDto
    {
        public int Id { get; set; }
        public string RetailerName { get; set; }
        public string City { get; set; }
        public string Zone { get; set; }
        public string State { get; set; }
        public decimal? FmrScore { get; set; }
        public string FmrBand { get; set; }
        public string FinalEnvironmentCluster { get; set; }
        public decimal? BajajPotential { get; set; }
        public string OpportunityType { get; set; }
        public DateTime CreatedAt { get; set; }
        public string SubmittedBy { get; set; }

        // 🔴 ADD THESE (CRITICAL)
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

        public string EnvironmentFamily { get; set; }
        public string FormatArchetype { get; set; }
        public string   EngagementMode { get; set; }
        //public string RuleSource { get; set; }

        public string BajajPotentialTier { get; set; }

        // Optional but useful
        public decimal? BajajOverallPotential { get; set; }
    }
}
