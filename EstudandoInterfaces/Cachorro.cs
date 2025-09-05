
namespace EstudandoInterfaces
{
    class Cachorro : IAnimal, IQuadrupede
    {
        void IAnimal.Andar()
        {
            Console.WriteLine("O cachorro está andando.");
        }
        void IQuadrupede.Andar() 
        {
            Console.WriteLine("O cachorro está correndo.");
        }


        public void Comer()
        {
            Console.WriteLine("O cachorro está comendo ração.");
        }

        public void Correr()
        {
            Console.WriteLine("O cachorro está correndo com as quatro patas.");
        }
        public void Dormir()
        {
            Console.Write("O cachoro está dormindo no chão");
        }

        public void EmitirSom()
        {
            Console.WriteLine("Au au au!");

        }
        public void Farejar()
        {
            Console.WriteLine("O cachorro está farejando.");
        }
    }
}
