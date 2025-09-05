using System;
using System.Collections.ObjectModel;

namespace EstudandoInterfaces
{
    class Program
    {
        static void Main(string[] args)
        {
            IAnimal oswaldo = new Cachorro();
            oswaldo.EmitirSom();
            if (oswaldo is Cachorro)
            {
                (oswaldo as Cachorro).Farejar();
            }
            IQuadrupede rex = new Cachorro();
            //rex.EmitirSom();
            //rex.Farejar();
            Console.WriteLine("rex");
            rex.Andar();

            return;
            IAnimal bolinha = new Cachorro();

            if (bolinha is IQuadrupede)
            {
                (bolinha as IQuadrupede).Andar();
            }

            if (bolinha is Cachorro)
            {
                (bolinha as Cachorro).Farejar();
            }
            Random random = new Random();

            List<IAnimal> animais = new List<IAnimal>();
            for (int i = 0; i < 100; i++)
            {
                int sorteio = random.Next();
                if (sorteio % 2 == 0)
                {
                    animais.Add(new Cachorro());

                }
                else
                {
                    animais.Add(new Macaco());
                }

            }
            foreach (var animal in animais)
            {
                Console.WriteLine("---------------------");
                if (animal is IQuadrupede)
                Console.WriteLine("Este animal é um quadrúpede");

                if (animal is IBipede)
                Console.WriteLine("Este animal é um bípede.");

                if (animal is Cachorro)
                {
                    Console.WriteLine("este animal é um cachorro.");
                    (animal as Cachorro).Farejar();
                }
                if (animal is Macaco)
                {
                    Console.WriteLine("Este animal é um macaco.");
                    (animal as Macaco).Caminhar();
                }


            }

        }

    }

}    
