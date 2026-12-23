// Question 2: Document Generator

// You are developing a document-generation application.

// It supports three document formats:
// - PDF
// - Word
// - Excel
// Each document should have: Generate and save methods.
// Additional interview question:

// Suppose tomorrow we introduce PowerPoint document generation. Which classes will you create, and which existing classes will you modify?


interface IDocument
{
    public void Generate();
    public void Save();
}

class PDFDocument : IDocument
{
    public void Generate()
    {
        console.writeLine("Generating PDF Document...");
    }
    public void Save()
    {
        console.writeLine("Saving PDF Document...");
    }
}

class WordDocument : IDocument
{
    public void Generate()
    {
        console.writeLine("Generating Word Document...");
    }
    public void Save()
    {
        console.writeLine("Saving Word Document...");
    }
}

class ExcelDocument : IDocument
{
    public void Generate()
    {
        console.writeLine("Generating Excel Document...");
    }
    public void Save()
    {
        console.writeLine("Saving Excel Document...");
    }
}
class PowerPointDocument : IDocument
{
    public void Generate()
    {
        console.writeLine("Generating PowerPoint Document...");
    }
    public void Save()
    {
        console.writeLine("Saving PowerPoint Document...");
    }
}

interface IDocumentFactory
{
    public IDocument CreateDocument();
}


class PDFDocumentFactory : IDocumentFactory
{
    public IDocument CreateDocument()
    {
        return new PDFDocument();
    }
}


class WordDocumentFactory : IDocumentFactory
{
    public IDocument CreateDocument()
    {
        return new WordDocument();
    }
}

class ExcelDocumentFactory : IDocumentFactory
{
    public IDocument CreateDocument()
    {
        return new ExcelDocument();
    }
}
class PowerPointDocumentFactory : IDocumentFactory
{
    public IDocument CreateDocument()
    {
        return new PowerPointDocument();
    }
}

class DocumentClient
{
    private readonly IDocument _document;

    public DocumentClient(IDocumentFactory factory)
    {
        _document = factory.CreateDocument();
    }

    public void GenerateAndSaveDocument()
    {
        _document.Generate();
        _document.Save();
    }
}
public class DocumentGeneration
{
   public static void Main(string[] args)
    {
        IDocumentFactory pdfFactory = new PDFDocumentFactory();
        DocumentClient pdfClient = new DocumentClient(pdfFactory);
        pdfClient.GenerateAndSaveDocument();

        IDocumentFactory wordFactory = new WordDocumentFactory();
        DocumentClient wordClient = new DocumentClient(wordFactory);
        wordClient.GenerateAndSaveDocument();

        IDocumentFactory excelFactory = new ExcelDocumentFactory();
        DocumentClient excelClient = new DocumentClient(excelFactory);
        excelClient.GenerateAndSaveDocument();

        IDocumentFactory powerPointFactory = new PowerPointDocumentFactory();
        DocumentClient powerPointClient = new DocumentClient(powerPointFactory);
        powerPointClient.GenerateAndSaveDocument();
    }
}