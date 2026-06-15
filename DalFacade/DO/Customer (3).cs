namespace DO
{
    public record Customer(int id, string name, string adrees, string phone)
    {
        // Parameterless constructor for serializers or to create an empty instance
        public Customer() : this(0, "", "", "") { }
    }
}