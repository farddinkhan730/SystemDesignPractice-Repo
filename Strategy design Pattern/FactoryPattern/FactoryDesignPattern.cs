
interface Vehicle
{
    public void printVehicleType();
}

class TwoWheeler : Vehicle
{
    public void printVehicleType()
    {
        Console.WriteLine("This is a Two Wheeler");
    }
}

class FourWheeler : Vehicle
{
    public void printVehicleType()
    {
        Console.WriteLine("This is a Four Wheeler");
    }
}

interface VehicleFactory
{
    public Vehicle createVehicle();
}

class twoWheelerFactory : VehicleFactory
{
    public Vehicle createVehicle()
    {
        return new TwoWheeler();
    }
}

class fourWheelerFactory : VehicleFactory
{
    public Vehicle createVehicle()
    {
        return new FourWheeler();
    }
}

class client
{
    public readonly Vehicle pVehicle;

    public client(vehicleFactory factory)
    {
        pvehicle = factory.createVehicle();
    }

    public Vehicle getVehicle()
    {
        return pVehicle;
    }

}

public class FactoryDesignPattern
{
    public static void Main(string[] args)
    {
        vehicleFactory factory = new twoWheelerFactory();
        client c = new client(factory);
        c.getVehicle().printVehicleType();

        factory = new fourWheelerFactory();
        c = new client(factory);
        c.getVehicle().printVehicleType();
        
    }
}