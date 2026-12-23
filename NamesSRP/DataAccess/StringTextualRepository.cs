using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NamesSRP.DataAccess;

class StringTextualRepository
{
    private static readonly string Separator = Environment.NewLine;
    public List<string> Read(string filePath)
    {
        var fileContents = File.ReadAllText(filePath);
        return fileContents.Split(Environment.NewLine).ToList();
    }
    

    public void Write(string filePath, List<string> strings) =>
        File.WriteAllText(filePath, string.Join(Environment.NewLine, strings));
}