using System.IO;
using Xunit;

namespace TechMoveWebApp.Tests
{
    public class FileValidationTests
    {
        [Fact]
        public void FileUpload_WithExeExtension_ShouldFailValidation()
        {
            // Arrange
            string maliciousFileName = "virus_script.exe";

            // Act Extract the extension and check against business rule
            string extension = Path.GetExtension(maliciousFileName).ToLower();
            bool isAllowedFileType = extension == ".pdf";

            // Assert isAllowedFileType to be FALSE
            Assert.False(isAllowedFileType, "The system should reject non-PDF files.");
        }

        [Fact]
        public void FileUpload_WithPdfExtension_ShouldPassValidation()
        {
            // Arrange
            string validFileName = "signed_contract.pdf";

            // Act
            string extension = Path.GetExtension(validFileName).ToLower();
            bool isAllowedFileType = extension == ".pdf";

            // Assert isAllowedFileType to be TRUE
            Assert.True(isAllowedFileType, "The system should accept PDF files.");
        }
        [Fact]
        public void FileUpload_WithUppercasePdf_ShouldPassValidation()
        {
            string fileName = "contract.PDF";

            string extension = Path.GetExtension(fileName).ToLower();

            Assert.True(extension == ".pdf");
        }
        [Fact]
        public void FileUpload_WithNullFileName_ShouldFailValidation()
        {
            string fileName = null;

            string extension = fileName == null ? "" : Path.GetExtension(fileName).ToLower();

            bool allowed = extension == ".pdf";

            Assert.False(allowed);
        }
        [Fact]
        public void FileUpload_WithoutExtension_ShouldFailValidation()
        {
            string fileName = "contractfile";

            string extension = Path.GetExtension(fileName).ToLower();

            Assert.False(extension == ".pdf");
        }
    }
}