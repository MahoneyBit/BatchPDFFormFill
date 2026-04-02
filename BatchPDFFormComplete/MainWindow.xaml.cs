using Microsoft.Win32;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Windows;
using YamlDotNet.Serialization;

namespace BatchPDFFormComplete
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void FolderSelect_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog folderDialog = new();
            if (folderDialog.ShowDialog() == true)
            {
                String folderName = folderDialog.FolderName;
                formDirectory.Text = folderName;
                string[] fileList = Directory.GetFiles(folderName, "*.yaml");
                filesFound.Text = fileList.Length.ToString();
                Debug.WriteLine("Directory Chosen");
            }

            
        }
        private void Complete_Click(object sender, RoutedEventArgs e)
        {
            string[] fileList = Directory.GetFiles(formDirectory.Text, "*.yaml");

            foreach (string configFile in fileList)
            {

                Dictionary<string, Dictionary<string, string>> formData = new Dictionary<string, Dictionary<string, string>>();
                formData = ReadYAMLFile(configFile);
                Debug.WriteLine("Reading " + configFile);
                PDFFormFill formDefs = new PDFFormFill(formData["Configuration"]["baseForm"], formData);
            }
        }

        private Dictionary<string, Dictionary<string, string>> ReadYAMLFile(string yamlPath)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using StreamReader basereader = File.OpenText(yamlPath);
            Deserializer deserializer = new Deserializer();
            Dictionary<string, Dictionary<string, string>> yamlData = deserializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(basereader);

            return yamlData;
        }
        public static List<string> StringToLines(string text, int maxLineLength)
        {
            List<string> lines = new List<string>();

            List<string> words = text.Split().ToList();
            string newLine = string.Empty;

            while (words.Count > 0)
            {
                if (newLine.Length == 0 || (newLine.Length + words.First().Length) <= maxLineLength)
                {
                    newLine = $"{newLine} {words.First()}";
                    words.RemoveAt(0);
                }

                if (newLine.Length != 0)
                {
                    if (words?.Any() != true)
                    {
                        lines.Add(newLine);
                        newLine = string.Empty;
                    }
                    else if ((newLine.Length + words.First().Length) > maxLineLength)
                    {
                        lines.Add(newLine);
                        newLine = string.Empty;
                    }
                }
            }

            return lines;
        }
        public class PDFFillField
        {
            public string source;
            public string type;
            public int page;
            public int x;
            public int y;
            public int fontSize;
            public Dictionary<string, string>? options;
        }
    }
}