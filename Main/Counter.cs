namespace Main;

public class Counter
{
    public int Value { get; set; }
    public Counter()
    {
        Value = 0;
    }
    public Counter(int startValue)
    {
        Value = startValue;
    }
    public void Increase()
    {
        Value++;
    }
    public void Decrease()
    {
        Value--;
    }
    
    public void Increase(int incris)
    {
        if(Value > 0)
        Value++;
    }
    public void Decrease(int decrease)
    {
        if(Value > 0)
        Value--;
    }


}
