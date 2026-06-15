using System;
using System.IO;
using System.Text;
using espacioMP3;

//parte de ingresar y leer
Console.WriteLine("Ingresá la ruta completa del archivo MP3");
string? ruta;

do
{
    ruta = Console.ReadLine();
    if (!File.Exists(ruta))
    {
        Console.WriteLine("El archivo no existe. Revisá la ruta.");
    }
    
} while (!File.Exists(ruta));

FileStream archivoMP3 = new FileStream(ruta,FileMode.Open);

archivoMP3.Seek(-128, SeekOrigin.End);

byte[] buffer = new byte[128];

archivoMP3.Read(buffer, 0, 128); 

archivoMP3.Close();

string tituloLeido = System.Text.Encoding.Default.GetString(buffer, 3, 30);
string artistaLeido = System.Text.Encoding.Default.GetString(buffer, 33, 30);
string albumLeido = System.Text.Encoding.Default.GetString(buffer, 63, 30);
string anioLeido = System.Text.Encoding.Default.GetString(buffer, 93, 4);
string comentarioLeido = System.Text.Encoding.Default.GetString(buffer, 97, 30);
byte generoLeido = buffer[127];

//parte de instanciar
Id3v1Tag miTag = new Id3v1Tag(tituloLeido, artistaLeido, albumLeido, anioLeido, comentarioLeido, generoLeido);

//parte de mostrar
Console.WriteLine("--- Datos del MP3 ---");
Console.WriteLine("Título: " + miTag.titulo);
Console.WriteLine("Artista: " + miTag.artista);
Console.WriteLine("Álbum: " + miTag.album);
Console.WriteLine("Año: " + miTag.anio);