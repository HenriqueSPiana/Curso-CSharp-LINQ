using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Linq.Modelos;
namespace Linq.Filtros;

internal class LinqFilter
{


    public static void FiltrarGenerosMusicais(List<Musica> musicas)
    {
        var generosMusicais = musicas.Select(generos => generos.Genero).Distinct().ToList();

        foreach (var genero in generosMusicais)
        {
            Console.WriteLine($"- {genero}");
        }
    }

    public static void FiltrarArtistaPorGenero(List<Musica> musicas, string genero)
    {

        string generoMinusculo = genero.ToLower();
        var artistasMusicais = musicas.Where(musica => musica.Genero!.Contains(generoMinusculo)).
            Select(musica => musica.Artista).Distinct().ToList();

        Console.WriteLine($"Exibindo os artistas por genero musical >>>>> {generoMinusculo}");
        foreach (var artista in artistasMusicais)
        {
            Console.WriteLine($"Artista - {artista}");
        }
    }


    public static void FiltrarMusicaArtista(List<Musica> musicas, string artista)
    {
        string artistaMinusculo = artista.ToLower();


        var musicasArtista = musicas.Where(musica => musica.Artista!.ToLower().Contains(artistaMinusculo)).
            Select(musica => musica.Nome).Distinct().ToList();

        Console.WriteLine($"Exibindo as musicas do artista  >>>>> {artistaMinusculo}");
        foreach (var musica in musicasArtista)
        {
            Console.WriteLine($"Musica - {musica}");
        }




    }



    public static void FiltrarMusicaAno(List<Musica> musicas, string ano)
    {
        var musicasAno = musicas.Where(musicas => musicas.Ano!.Equals(ano))
            .Select(musicas => musicas.Nome).Distinct().ToList();


        Console.WriteLine($"Exibindo as musicas do ano  >>>>> {ano}");

        foreach (var m in musicasAno)
        {
            Console.WriteLine($"Musica - {m}");
        }
    }


    public static void FiltrarMusicaTonalidade(List<Musica> musicas, string tonalidade)
    {
        var musicasTom = musicas.Where(musicas => musicas.Tonalidade.Equals(tonalidade.ToUpper()))
            .Select(musicas => musicas.Nome).Distinct().ToList();


        foreach (var m in musicasTom)
        {
            Console.WriteLine($"Musica - {m} com tonalidade {tonalidade}");
        }
    }
}



