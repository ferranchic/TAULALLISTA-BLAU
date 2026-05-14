using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace TaulaLlista
{
    public class TaulaLlista<T>:  ICollection<T>
    {
        private T[] dades;
        private int nElem;
        private bool readOnly=false;
        const int MIDAPERDEFECTE = 10;


        public TaulaLlista(int mida)
        {
            dades = new T[mida];
            nElem = 0;
        }
        public TaulaLlista():this(MIDAPERDEFECTE)
        {

        }
        /// <summary>
        /// rep un array no null ple d'elements i l'assigna a 
        /// l'atribut dades de la taulallista
        /// </summary>
        /// <param name="dades"></param>
        public TaulaLlista(T[] dades,bool nomesLectura=false)
        {
            this.dades = dades;
            this.nElem=dades.Length;
            this.IsReadOnly = nomesLectura;
        }
        /// <summary>
        /// Afegeix el valor a la següent posició lliure de l'array
        /// i incrementa el nombre d'elements
        /// Però abans de fer-ho comprova si l'array està ple.
        /// Si està ple, abans duplica la capacitat de l'array´.
        /// </summary>
        /// <param name="valor"></param>
        private void Afegeix(T valor)
        {
            if (ArrayPle) DuplicaCapacitat();

            this.dades[nElem]=valor;
            this.nElem++;
        }
        private bool ArrayPle
        {
            get { return this.nElem == dades.Length;   }
        }

        public int Count => throw new NotImplementedException();

        public bool IsReadOnly
        { get { return readOnly; } 
          private set { readOnly = value; } 
        }

        /// <summary>
        /// 1er)Crea un array temporal del doble de Length que dades
        /// 2n) Copia totes les dades de l'array dades a l'array temporal
        /// 3r) Fem que l'array dades apunti a l'array temporal
        /// </summary>
        private void DuplicaCapacitat()
        {   //1er)
            T[]dadesTmp = new T[dades.Length*2];
            //2n)
            for (int index = 0; index < dades.Length; index++)
            {
                dadesTmp[index] = dades[index];
            }
            //3r
            dades = dadesTmp;
        }
        /// <summary>
        /// Afegeix un a un els elements que rep
        /// </summary>
        /// <param name="elements">Taula que conté els elements a afegir</param>
        public void AfegeixRang(T[] elements)
        {
            throw new NotImplementedException();
        }
        // <summary>
        /// Insereix un element en una posició determinada
        /// Generem exception si l'index és negatiu o bé si l'index és major que nElem
        /// </summary>
        /// <param name="element">Element a afegir</param>
        /// <param name="index">Posició on ha de ser inserit</param>
        public void Insereix(T element, int index)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Elimina tots els elements de la TaulaLlista
        /// </summary>
        public void Buida()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// fa una cerca dins l'array dades per saber si element està dins l'array
        /// </summary>
        /// <param name="element">element a cercar</param>
        /// <returns>true si hi apareix i false si no hi és</returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool Conte(T element)
        {   //Pista --> es pot fer en una SOLA LINIA USANT EL IndexDe
            throw new NotImplementedException();
        }

        /// <summary>
        /// Retorna la posició de la primera aparició d'un element (-1 si no hi és)
        /// </summary>
        /// <param name="element">Element a cercar</param>
        /// <returns>Posició de la seva primera aparició</returns>
        public int IndexDe(T element)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Retorna la posició de la darrera aparició d'un element (-1 si no hi és)
        /// </summary>
        /// <param name="element">Element a cercar</param>
        /// <returns>Posició de la seva darrera aparició</returns>
        public int UltimIndexDe(T element)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Elimina l'element d'una determinada posició de la TaulaLlista
        /// </summary>
        /// <param name="posicio">Posició a eliminar</param>
        public void EliminaA(int posicio)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Elimina la primera aparició d'un element a la TaulaLlista
        /// </summary>
        /// <param name="element">Element a eliminar</param>
        public void Elimina(T element)
        {
        }

        /// <summary>
        /// Retorna una taula amb tots els elements de la TaulaLlista
        /// </summary>
        /// <returns>Taula d'elements</returns>
        public T[] ToArray()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Retorna una cadena amb el contingut de la TaulaLlista
        /// </summary>
        /// <returns>Cadena amb el contingut de la TaulaLlista en format
        /// [ dades[0].ToString() , dades[1].ToString() , dades[2].ToString() ,...,dades[nElem-1].ToString() ]
        /// </returns>
        public override string ToString()
        {
            throw new NotImplementedException();
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            for (int i = 0; i < nElem; i++)
                yield return dades[i];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
          
        }

        public void Add(T item)
        {
            if (this.IsReadOnly)
                 throw new NotSupportedException("NO POTS AFEGIR ELEMENTS PQ LA TAULALLISTA ÉS DE NOMÉS LECTURA");
            Afegeix(item);
        }

        public void Clear()   // Buida
        {
            throw new NotImplementedException();
        }

        public bool Contains(T item)   // Conte
        {
            throw new NotImplementedException();
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        public bool Remove(T item)   //Elimina
        {
            throw new NotImplementedException();
        }
    }
    
    }
