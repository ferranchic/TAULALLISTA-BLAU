using System.Collections;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace TaulaLlista
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TaulaLlista<int> t2 = new TaulaLlista<int>();
            
            for (int i = 0; i < 1000; i++) t2.Afegeix(i);

            Console.WriteLine(t2.Average());
            Console.WriteLine(t2.Skip(10).Take(5).Average());
            int[] unsQuants = t2.Skip(10).Take(5).ToArray();

            TaulaLlista<string> tNoms = new TaulaLlista<string>(2);
            Console.Write("ENTRA UN NOM, i ENTRA . PER ACABAR-->");
            string nom = Console.ReadLine();
            while (nom!=".")
            {
                tNoms.Afegeix(nom);
                Console.Write("ENTRA UN NOM, i ENTRA . PER ACABAR-->");
                nom = Console.ReadLine();
            }
            foreach (string valor in tNoms)
            {
                Console.WriteLine(valor);
            }

            List<string> llistaOrdenada= tNoms.OrderBy(x => x).ToList();
            Console.WriteLine("LLISTA ORDENADA");
            foreach (string valor in llistaOrdenada) Console.WriteLine(valor);
            Console.ReadKey();
            bool trobat=false;
            IEnumerator<string> enumerador = ((IEnumerable<string>)tNoms).GetEnumerator();
            while (enumerador.MoveNext() && !trobat)
            {
                Console.WriteLine(enumerador.Current);
                if (enumerador.Current =="FERRAN") trobat = true;
            }
            if (enumerador.MoveNext()) Console.WriteLine(enumerador.Current);
            else enumerador.Reset();
            if (enumerador.MoveNext()) Console.WriteLine(enumerador.Current);
            else enumerador.Reset();
            enumerador.MoveNext();
            Console.WriteLine(enumerador.Current);


            List<string> llista = new List<string>();
            llista.Add("FERRAN");llista.Add("NOUSSAIBA");llista.Add("DANI");
            foreach (string valor in llista)
            {
                Console.Write(valor);
            }



        } 
    }
}
