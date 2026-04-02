using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using YamlDotNet.Serialization;

namespace BatchPDFFormComplete
{
    class PDFFormFill
    {
        private PdfDocument baseDocument;
        private Dictionary<string, string> fieldDefs;
        private List<XGraphics> pages;
        XFont font = new XFont("Arial", 12);

        public PDFFormFill(string blankPDFLocation, Dictionary<string, string> fieldDefinitions)
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            baseDocument = PdfReader.Open(blankPDFLocation, PdfDocumentOpenMode.Modify);
            fieldDefs = fieldDefinitions;
            foreach (PdfPage item in baseDocument.Pages)
            {
                pages.Add(XGraphics.FromPdfPage(item));
            }
        }

        public void AddText(string text, int pageNum, int x, int y, int fontSize) {
            pages[pageNum-1].DrawString(text, font, XBrushes.Black, new XPoint(x, y));
        }

        public void SaveAndClosePDF(string savepath, string filename)
        {
            baseDocument.Save($"{savepath}\\{filename}.pdf");
            baseDocument.Close();
        }
    }
}