using System.IO;

Console.WriteLine("Ingrese el path que desea analizar");
string? path;

do
{
    path = Console.ReadLine();
    if (!Directory.Exists(path))
    {
        Console.WriteLine("No existe el directorio que se ingreso, ingrese uno valido.");
    }
    
} while (!Directory.Exists(path));

string [] directorios = Directory.GetDirectories(path); //directory GetDirectories crea un arreglo de strings
string [] archivos = Directory.GetFiles(path); //directory GetFiles crea un arreglo de strings

Console.WriteLine("Carpetas:");

foreach (string directorio in directorios)
{   Console.WriteLine();
    Console.WriteLine(directorio);
}

Console.WriteLine("Archivos:");

foreach(string archivo in archivos)
{   Console.WriteLine();
    Console.WriteLine(archivo);
    //uso fileinfo que es una class
    FileInfo fileInfo = new FileInfo(archivo);
    //guardo el peso del archivo
    double bytes = fileInfo.Length;
    //para pasar de bytes a kilobytes, divido en 1024
    double kilobytes = bytes / 1024.0;
    Console.WriteLine("Peso: " + kilobytes + " KB");
}

//Parte de crear archivo csv
string rutaReporte = Path.Combine(path, "reporte_archivos.csv");

List<string> lineas = new List<string>(); //necesito crear lista para ir guardando lineas de texto en el csv

lineas.Add("Nombre del Archivo,Tamaño (KB),Fecha de Última Modificación"); //hago el encabezado
File.WriteAllLines(rutaReporte,lineas);

//para ir agregando en el csv
foreach (string archivo in archivos)
{
    FileInfo infoArchivo = new FileInfo(archivo);

    double tamanioKB = infoArchivo.Length / 1024.0;

    lineas.Add($"{infoArchivo.Name},{tamanioKB:F2},{infoArchivo.LastWriteTime}");
}
File.WriteAllLines(rutaReporte,lineas);