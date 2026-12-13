class Product
{
    private string _productName;
    private int _id;
    private decimal _priceperunit;
    private int _quantity;

    public Product(string productName, int id, decimal priceperunit, int quantity)
    {
        _productName = productName;
        _id = id;
        _priceperunit = priceperunit;
        _quantity = quantity;
    }

    public decimal GetTotalCost()
    {
        return _priceperunit * _quantity;
    }

    public string GetProductName()
    {
        return _productName;
    }

    public int GetId()
    {
        return _id;
    }
}