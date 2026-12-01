using System;

// ISP: two small interfaces, one job each
public interface IPrinter { void Print(string doc); }
public interface IScanner { void Scan(string doc); }

public class BasicPrinter : IPrinter
{
    public void Print(string doc)
    {
        Console.WriteLine("Printing " + doc);
    }
}

public class PhotoCopier : IPrinter, IScanner
{
    public void Print(string doc)
    {
        Console.WriteLine("Copier printing " + doc);
    }

    public void Scan(string doc)
    {
        Console.WriteLine("Copier scanning " + doc);
    }
}

// DIP: the services get an interface through the constructor, no "new" inside
public class PrintShop
{
    private IPrinter printer;

    public PrintShop(IPrinter printer)
    {
        this.printer = printer;
    }

    public void PrintHomework(string doc)
    {
        printer.Print(doc);
    }
}

public class ScanDesk
{
    private IScanner scanner;

    public ScanDesk(IScanner scanner)
    {
        this.scanner = scanner;
    }

    public void ScanId(string doc)
    {
        scanner.Scan(doc);
    }
}

class Program
{
    static void Main(string[] args)
    {
        BasicPrinter basic = new BasicPrinter();
        PhotoCopier copier = new PhotoCopier();

        PrintShop shop1 = new PrintShop(basic);
        PrintShop shop2 = new PrintShop(copier);
        ScanDesk desk = new ScanDesk(copier);

        shop1.PrintHomework("Homework.pdf");
        shop2.PrintHomework("Report.pdf");
        desk.ScanId("ID card");

        // ScanDesk bad = new ScanDesk(basic);
        // compile error: BasicPrinter is not an IScanner
    }
}
