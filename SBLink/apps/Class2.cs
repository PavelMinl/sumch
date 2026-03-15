using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace apps
{
    class WordsChanger2
    {
        private FileInfo _fileInfo;

        public WordsChanger2(string fileName)
        {
            if (File.Exists(fileName))
            {
                _fileInfo = new FileInfo(fileName);
            }
            else
            {
                throw new ArgumentException("File not found");
            }

        }
        internal bool Process(Dictionary<string, string> items, bool showPreview)
        {
            Word.Application app = null;
            try
            {
                app = new Word.Application();
                string newFileName = Path.Combine(_fileInfo.DirectoryName, DateTime.Now.ToString("yyyyMMdd HHmmss ") + _fileInfo.Name);
                File.Copy(_fileInfo.FullName, newFileName);

                Object file = newFileName;


                Object missing = Type.Missing;

                app.Documents.Open(file);

                foreach (var item in items)
                {
                    Word.Find find = app.Selection.Find;
                    find.Text = item.Key;
                    find.Replacement.Text = item.Value;

                    Object wrap = Word.WdFindWrap.wdFindContinue;
                    Object replace = Word.WdReplace.wdReplaceAll;

                    find.Execute(FindText: Type.Missing,
                        MatchCase: false,
                        MatchWholeWord: false,
                        MatchWildcards: false,
                         MatchSoundsLike: missing,
                          MatchAllWordForms: false,
                          Forward: true,
                          Wrap: wrap,
                          Format: false,
                          ReplaceWith: missing, Replace: replace);
                }

                app.ActiveDocument.Save();

                if (showPreview)
                {
                    app.Visible = true;
                    app.ActiveDocument.PrintPreview();
                }
                else
                {
                    app.ActiveDocument.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (app != null && !showPreview)
                {
                    app.Quit();
                };

            }
            return false;
        }
    }
}
