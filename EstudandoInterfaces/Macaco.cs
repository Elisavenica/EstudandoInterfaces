namespace EstudandoInterfaces
{
    class Macaco : IAnimal, IBipede
    {
        public void Andar()
        {
             
        }
        public void Caminhar()
        {
            Console.WriteLine("O macaco está caminhando.");
        }

        public void Comer()
        {
            Console.WriteLine("O macaco está comendo banana.");
        }

        public void Dormir()
        {
            Console.WriteLine("O macaco está dormindo na árvore.");
        }

        public void EmitirSom()
        {
            Console.WriteLine("uh uh ah ha ha");
        }
    }
}
