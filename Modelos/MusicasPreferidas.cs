using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Linq.Modelos;

internal class MusicasPreferidas
{
    public string? Nome { get; set; }
    public List<Musica>? ListaDeMusicasFavoritas { get; }

    public MusicasPreferidas(string nome)
    {
        Nome = nome;
        ListaDeMusicasFavoritas = new List<Musica>();
    }


    public void AdicionarMusicasFavorita(Musica musica)
    {
        ListaDeMusicasFavoritas?.Add(musica);
    }


    public void ExbirMusicasFavoritas()
    {
        Console.WriteLine($"Lista de musicas favoritass");
        foreach (Musica m in ListaDeMusicasFavoritas!)
        {
            Console.WriteLine($"Musica {m.Nome} do artista {m.Artista}");

        }
    }


    public void GerarArquivoJson()
    {
        string nomeDoArquivo = $"musica-Preferida-{Nome}";

        string json = JsonSerializer.Serialize(new
        {
            nome = Nome,
            musicas = ListaDeMusicasFavoritas
        });

        File.WriteAllText(nomeDoArquivo, json);

        Console.WriteLine($"Json com o nome de {nomeDoArquivo} salvo com sucesso {Path.GetFullPath(nomeDoArquivo)}");

    }
}
