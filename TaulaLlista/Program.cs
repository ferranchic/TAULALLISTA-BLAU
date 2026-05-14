using System.Collections;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace TaulaLlista
{
    internal class Program
    {
        static void Main(string[] args)
        {


            int[] tt = { 1, 2, 3, 4, 5, 6, 7 };
            TaulaLlista<int> tNomesLectura = new TaulaLlista<int>(tt,true);
            TaulaLlista<int> tLecturaEscriptura = new TaulaLlista<int>(tt);
            
            tLecturaEscriptura.Add(8);
            tNomesLectura.Add(8);

            //int nValorsAMostrar = 3;
            //int valorsMostrats = 0;
            //IEnumerator enumT = t.GetEnumerator();
            //while (enumT.MoveNext() && valorsMostrats < nValorsAMostrar)
            //{ Console.WriteLine(enumT.Current);
            //    valorsMostrats++;
            //}


            //enumT.Reset();
            //while (enumT.MoveNext()) Console.WriteLine(enumT.Current);

            TaulaLlista<int> t2 = new TaulaLlista<int>();
            
            for (int i = 0; i < 1000; i++) t2.Afegeix(i+1);
          //  Console.WriteLine(t2[20]);

            int[] t = new int[1000];
            for (int i=0;i<1000; i++ )  t[i] = i+1;
            Console.WriteLine(t.Length);
            Console.WriteLine(t[20]);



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
            foreach (string valor in tNoms)
            {
                Console.WriteLine(valor);
            }

            IEnumerator<string> enumeradorDeNoms= ((IEnumerable<string>)tNoms).GetEnumerator();
            while (enumeradorDeNoms.MoveNext())
            {
                Console.WriteLine(enumeradorDeNoms.Current);    
            }
            //enumeradorDeNoms.Reset();

            while (enumeradorDeNoms.MoveNext())
            {
                Console.WriteLine(enumeradorDeNoms.Current);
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
