namespace taskk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FactoryName object = new FactoryName();
            object.Model();
            object.Color();
            object.DriveTime();
            object.AverageSpeed();
            object.GetInfo();
            object.ToString();
            object.DefineNatureHarmness();


        }
    }

    abstract class FactoryName
    {
        public abstract void Model();
        public void Color()
        {

        }
    }
    class FactoryName : FactoryName
    {
    public override void Model()
        {

        }
    }
}
