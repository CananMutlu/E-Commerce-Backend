namespace Domain
{
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public float Price { get; set; }
        public int Rate { get; set; }
        public  int CommentCount  { get; set; }
        

        public int Stock { get; set; }
        public List<Category> Categories { get; set; } = [];

    }
}
