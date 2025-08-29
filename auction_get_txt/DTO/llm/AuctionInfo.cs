namespace auction_get_txt.DTO.llm
{
    public class AuctionInfo
    {
        public decimal BasePrice { get; set; }
        public string AuctionDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string AuctionPlatform { get; set; }
    }
}
