class Program
{
  static void Main()
  {
    Console.Write("Введи путь к каталогу: ");
    string path = Console.ReadLine();
    
    if (!Directory.Exists(path))
    {
      Directory.CreateDirectory(path);
    }
  
    Console.Write("Введи значение переменной b: ");
    int b = int.Parse(Console.ReadLine());
    Console.Write("Введи значение (цифра) переменной с: ");
    int c = int.Parse(Console.ReadLine());
    
    string resultFilePath;
    
    if (b >= c)
    {
      int result = b + c;
      resultFilePath = Path.Combine(path, "result.txt");
      File.WriteAllText(resultFilePath, result.ToString());
      Console.WriteLine($"Результат операции: {result} в файле {resultFilePath}");
    }
    else
    {
      string subdirectory = Path.Combine(path, "subfolder");
      Directory.CreateDirectory(subdirectory);

      int result = b - c;
      resultFilePath = Path.Combine(subdirectory, "result.txt");
      File.WriteAllText(resultFilePath, result.ToString());
      Console.WriteLine($"Результат операции: {result} в файле {resultFilePath}");
    }
    
    var fileInfo = new FileInfo(resultFilePath);
    Console.WriteLine($"Права на файл: {fileInfo.Attributes}");
  }
}