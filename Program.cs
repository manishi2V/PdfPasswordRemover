using iText.Kernel.Pdf;
using System;
using System.IO;

Console.Write("Enter the full path to the folder containing the PDF: ");
string folderPath = Console.ReadLine()?.Trim() ?? "";

Console.Write("Enter the PDF file name (with .pdf extension): ");
string fileName = Console.ReadLine()?.Trim() ?? "";

Console.Write("Enter the password for the PDF: ");
string password = Console.ReadLine() ?? "";

// Combine folder and file name to get the input path
string inputPdfPath = Path.Combine(folderPath, fileName);

// Generate output file name with "_without_password.pdf" postfix
string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
string outputFileName = $"{fileNameWithoutExt}_without_password.pdf";
string outputPdfPath = Path.Combine(folderPath, outputFileName);

try
{
    var readerProperties = new ReaderProperties().SetPassword(System.Text.Encoding.Default.GetBytes(password));
    var pdfReader = new PdfReader(inputPdfPath, readerProperties);
    var pdfWriter = new PdfWriter(outputPdfPath);

    using (var pdfDocument = new PdfDocument(pdfReader, pdfWriter))
    {
        Console.WriteLine($"PDF successfully decrypted and saved to: {outputPdfPath}");
    }
}
catch (iText.Kernel.Exceptions.BadPasswordException)
{
    Console.WriteLine("Error: The password provided is incorrect.");
}
catch (FileNotFoundException)
{
    Console.WriteLine($"Error: The file at '{inputPdfPath}' was not found.");
}
catch (Exception ex)
{
    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
}
