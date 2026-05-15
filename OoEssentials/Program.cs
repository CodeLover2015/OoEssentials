// See https://aka.ms/new-console-template for more information
Run();

static void Run()
{
    BaseClass bc = new BaseClass(); 
    DerivedClass dc = new DerivedClass();
    BaseClass bcdc = new DerivedClass(); 
    // The following two calls do what you would expect. They call
    // the methods that are defined in BaseClass.
    bc.Method1();
    bc.Method2();
    //output:
    //BaseClass-Method 1
    //BaseClass-Method 2
  // The following two calls do what you would expect. They call
  // the methods that are defined in DerivedClass
  dc.Method1();
  dc.Method2();
 // The following two calls produce different results, depending
 // on whether override(method1) or new(method2) is used.
 bcdc.Method1();
 bcdc.Method2();
}



class BaseClass
{
    public virtual void Method1()
    {
        Console.WriteLine("BaseClass-Method1");   
    }

    public virtual void Method2()
    {   
        Console.WriteLine("BaseClass-Method2");
    }

}

class DerivedClass: BaseClass
{
    public override void Method1()
    {
        Console.WriteLine("DerivedClass-Method1");
    }

    public new void Method2()
    {
        Console.WriteLine("DerivedClass-Method2");
    }
}