# PDF Password Remover Utility

This is a simple command-line utility written in C# (.NET 9) that removes the password from a protected PDF file using the iText 7 library. The tool prompts for the PDF location, file name, and password, then creates a decrypted copy of the PDF in the same folder.

## Features

- Removes password protection from PDF files.
- Simple interactive command-line interface.
- Outputs a new PDF with `_without_password` appended to the file name.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- The following NuGet packages:
  - `itext7`
  - `itext7.bouncy-castle-adapter`

## Installation

1. **Clone the repository** (if applicable) or copy the source files to a folder. by running: dotnet clone https://github.com/manishi2V/PdfPasswordRemover.git
2. **Restore dependencies** by running: dotnet restore
3. **Build the project**: by running: dotnet build


## Usage

1. Run the utility:
2. Follow the prompts:
   - Enter the full path to the folder containing the PDF.
   - Enter the PDF file name (with `.pdf` extension).
   - Enter the password for the PDF.

3. If successful, a new file named `<original_name>_without_password.pdf` will be created in the same folder.

## Example

- Enter the full path to the folder containing the PDF: C:\Users\YourName\Documents 
- Enter the PDF file name (with .pdf extension): secret.pdf 
- Enter the password for the PDF: mypassword
- PDF successfully decrypted and saved to: C:\Users\YourName\Documents\secret_without_password.pdf


## Error Handling

- **Incorrect password:**  
  Displays: `Error: The password provided is incorrect.`
- **File not found:**  
  Displays: `Error: The file at '<path>' was not found.`
- **Other errors:**  
  Displays the error message.

## Troubleshooting

- Ensure the PDF file path and name are correct.
- Make sure the password is correct.
- Verify that both `itext7` and `itext7.bouncy-castle-adapter` packages are installed.
- The utility requires .NET 9 or later.

## License

This project is for educational and personal use. Check the [iText license](https://itextpdf.com/en/products/itext-7/itext-7-jump-start-tutorial) for commercial usage restrictions.
