namespace auction_get_txt.DTO.llm
{
    public class AuctionNotice
    {
        public string Type { get; set; }
        public CaseInfo CaseInfo { get; set; }
        public OwnerInfo OwnerInfo { get; set; }
        public List<PropertyInfo> PropertyInfo { get; set; }
        public AuctionInfo AuctionInfo { get; set; }
    }
}
