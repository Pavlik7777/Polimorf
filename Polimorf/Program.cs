//Лабораторная работа №11
//Полиморфизм
//Базовый уровень. Вариант 18
Console.Write("Введите фамилию солдата:");
string second = Console.ReadLine()!;
Console.Write("Введите рост солдата :");
int growth = int.Parse(Console.ReadLine()!);
Console.Write("Введите вес солдата:");
int weight = int.Parse(Console.ReadLine()!);
Soldat soldat1 = new Soldat(second, growth, weight);
Console.WriteLine(soldat1);
Console.Write("Введите образование:1-высшее, 2-среднее, 3-начальное");
int education = int.Parse(Console.ReadLine()!);
SoldatBil soldat2 = new SoldatBil(second, growth, weight, education);
Console.WriteLine(soldat2);
class Soldat
{
    private string? secondName;
    private int growth;
    private int weight;
    public Soldat(string? _secondName, int _growth, int _weight)
    {
        this.secondName = _secondName;
        this.growth = _growth;
        this.weight = _weight;
    }
    public string? SecondName
    {
        get { return this.secondName; }
        set { this.secondName = value; }
    }
    public int Growth
    {
        get { return this.growth; }
        set { if(value>0) this.growth = value; }
    }
    public int Weight
    {
        get { return this.weight; }
        set { if(value>0) this.weight = value; }
    }
    public virtual double Quality()
    {
        return growth*weight;
    }
    public override string? ToString()
    {
        return $"Солдат с фамилией {secondName}, с ростом {growth}, с весом {weight}, Q = {Quality()}";
    }
}
class SoldatBil : Soldat
{
    private int education;

    public SoldatBil(string? _secondName, int _growth, int _weight, int _education) : base(_secondName, _growth, _weight)
    {
        this.education = _education;
    }
    public int Education
    {
        get { return this.education; }
        set { this.education = value; }
    }
    public override double Quality()
    {
        if(education == 1) 
            return 2 * base.Quality();
        else if(education == 2) 
            return 0.5 * base.Quality();
        else 
            return base.Quality();
    }
    public override string? ToString()
    {
        return $"Солдат с фамилией {SecondName}, с ростом {Growth}, с весом {Weight}, Q = {Quality()}";
    }
}