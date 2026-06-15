namespace espacioMP3;

public class Id3v1Tag
{
    public string titulo { get; set; }
    public string artista { get; set; }
    public string album { get; set; }
    public string anio { get; set; } 
    public string comentario { get; set; }
    public byte genero { get; set; }

    public Id3v1Tag(string elTitulo, string elArtista, string elAlbum, string elAnio, string elComent, byte elGenero)
    {
        titulo = elTitulo;
        artista = elArtista;
        album = elAlbum;
        anio = elAnio;
        comentario = elComent;
        genero = elGenero;
    }
}