using ClassExample;
public class Program
{
    public static void Main()
    {
        User player = new User();
        Shop shop = new Shop();
        shop.Enter(player);
    }
}

/*
 * The "using ClassExample;" is how we connect to other files. 
 * In this case I wrapped all the classes in the same namespace in this case "ClassExample"
 * So I only need to add this one using statement. 
 * In the class itself you will notice that it is wrapped in a namespace
 * The namespace wrapper doesn't do anything except organize/link files together.
 * 
 * I like that your main is small like this, that is good!
 * To help traverse multifiles, hold Ctrl then hover over class or method and you can drill into it
 * or right click and peek or goto
 * 
 * In a class it is typically ordered: variables, constructors, methods.
 * 
 * If you want to learn something next. I suggest class interhitance.
 */