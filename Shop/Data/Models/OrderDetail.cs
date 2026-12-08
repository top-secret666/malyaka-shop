namespace Shop.Data.Models
{
    public class OrderDetail
    {
        public int id { get; set; }
        public int orderID { get; set; }
        public int PainterID { get; set; }
        /// <summary>Unit price at the moment of purchase.</summary>
        public uint price { get; set; }
        /// <summary>Number of units in this line (default 1 for legacy rows).</summary>
        public int quantity { get; set; } = 1;
        public virtual Painter painter { get; set; }
        public virtual Order order { get; set; }
    }
}
