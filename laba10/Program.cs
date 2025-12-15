Console.Write("Введите количество витамина C в 1 грамме продукта (мг): ");
double vitPerGram = double.Parse(Console.ReadLine()!);
Console.Write("Введите массу продукта в граммах: ");
double weight = double.Parse(Console.ReadLine()!);
VitaminCProduct prod = new VitaminCProduct(vitPerGram, weight);
prod.Print();
class VitaminCProduct
{
    private double vitaminPerGram;
    private double weight;    
    public VitaminCProduct(double vitaminPerGram, double weight)
    {
        this.vitaminPerGram = vitaminPerGram;
        this.weight = weight;
    }
    public double GetTotalVitaminC()
    {
        return vitaminPerGram * weight;
    }
    public void Print()
    {
        Console.WriteLine($"Витамина C в 1 г: {vitaminPerGram} мг");
        Console.WriteLine($"Масса продукта: {weight} г");
        Console.WriteLine($"Всего витамина C в продукте: {GetTotalVitaminC():F2} мг");
    }
}