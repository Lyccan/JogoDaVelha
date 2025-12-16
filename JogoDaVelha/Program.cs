namespace JogoDaVelha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Jogo jogo = new Jogo();
                jogo.Iniciar();
            }
        }
    }
}