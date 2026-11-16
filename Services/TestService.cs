using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Services;

public class TestService (IServiceProvider serviceProvider)
{
    public async Task RunAllTestsAsync()
    {
        Console.WriteLine("============== Running all tests ==============");


        Console.WriteLine("============== Tests completed ================");
    }

}
