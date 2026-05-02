using Linq.Modelos;
using Linq.exercicios;

using System.Text.Json;
using Linq.Filtros;

using (HttpClient client = new HttpClient())
{

    try
    {
        string resposta = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        Console.WriteLine(resposta);
        var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;
        musicas[0].Exibir();
        LinqFilter.FiltrarMusicaTonalidade(musicas, "C");
        // LinqFilter.FiltrarGenerosMusicais(musicas);
        // LinqOrder.ExibirListaArtistasOrdenados(musicas);
        //LinqFilter.FiltrarArtistaPorGenero(musicas, "Rock");
        // LinqFilter.FiltrarMusicaArtista(musicas, "Michel Teló");
        // LinqFilter.FiltrarMusicaArtista(musicas, "u2");
        // LinqFilter.FiltrarMusicaAno(musicas, "2014");

        // MusicasPreferidas mscPreferida = new("joao");
        // mscPreferida.AdicionarMusicasFavorita(musicas[0]);
        // mscPreferida.AdicionarMusicasFavorita(musicas[2]);
        // mscPreferida.AdicionarMusicasFavorita(musicas[55]);
        // mscPreferida.AdicionarMusicasFavorita(musicas[88]);
        // mscPreferida.AdicionarMusicasFavorita(musicas[96]);
        // mscPreferida.AdicionarMusicasFavorita(musicas[231]);
        // mscPreferida.AdicionarMusicasFavorita(musicas[555]);

        // mscPreferida.ExbirMusicasFavoritas();

        // mscPreferida.GerarArquivoJson();

    }
    catch (Exception ex)
    {
        Console.WriteLine($"Temos um probleminha {ex}");
    }
}
