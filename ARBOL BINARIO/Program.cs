/*14. Árbol binario de búsqueda (20 puntos)
 
--------------------------------------------------------------
               instrucciones:
--------------------------------------------------------------
Desarrolla un programa de consola en C# que permita:
- Insertar números enteros sin duplicados.
- Buscar un valor e informar si existe.
- Mostrar los recorridos preorden, inorden y postorden.
- Contar y mostrar el total de nodos.
- Utilizar métodos separados para insertar, buscar y recorrer.

----------------------------------------------------------------
Explicación del funcionamiento
----------------------------------------------------------------
El programa utiliza un árbol binario de búsqueda (ABB), en el que cada nodo contiene un 
número entero y puede tener como máximo dos hijos.

Se aplican las siguientes reglas:
- Los números menores se almacenan a la izquierda.
- Los números mayores se almacenan a la derecha.
- Los números repetidos no se insertan.
El usuario podrá realizar todas las operaciones desde un menú principal.

-----------------------------------------------------------------
Explicación de los métodos utilizados
-----------------------------------------------------------------
Método	Función
Insertar()	Agrega números al árbol sin duplicarlos.
Buscar()	Comprueba si un número existe.
Preorden()	Visita raíz, izquierda y derecha.
Inorden()	Visita izquierda, raíz y derecha.
Postorden()	Visita izquierda, derecha y raíz.
ContarNodos()	Calcula la cantidad total de nodos.

Importante: Los métodos recursivos auxiliares permiten visitar todos los nodos del árbol siguiendo el orden correspondiente.


 */


using System;

class Nodo
{
    public int Dato;
    public Nodo Izquierdo;
    public Nodo Derecho;

    public Nodo(int dato)
    {
        Dato = dato;
        Izquierdo = null;
        Derecho = null;
    }
}

class ArbolBinarioBusqueda
{
    private Nodo raiz;

    // INSERTAR UN NUMERO SIN PERMITIR DUPLICADOS
    public bool Insertar(int valor)
    {
        if (raiz == null)
        {
            raiz = new Nodo(valor);
            return true;
        }

        Nodo actual = raiz;

        while (true)
        {
            if (valor == actual.Dato)
            {
                return false;
            }
            else if (valor < actual.Dato)
            {
                if (actual.Izquierdo == null)
                {
                    actual.Izquierdo = new Nodo(valor);
                    return true;
                }

                actual = actual.Izquierdo;
            }
            else
            {
                if (actual.Derecho == null)
                {
                    actual.Derecho = new Nodo(valor);
                    return true;
                }

                actual = actual.Derecho;
            }
        }
    }

    // BUSCAR UN VALOR EN EL ARBOL
    public bool Buscar(int valor)
    {
        Nodo actual = raiz;

        while (actual != null)
        {
            if (valor == actual.Dato)
            {
                return true;
            }
            else if (valor < actual.Dato)
            {
                actual = actual.Izquierdo;
            }
            else
            {
                actual = actual.Derecho;
            }
        }

        return false;
    }

    // RECORRIDO PREORDEN: RAIZ, IZQUIERDA, DERECHA
    public void Preorden()
    {
        Console.Write("Preorden: ");
        PreordenRecursivo(raiz);
        Console.WriteLine();
    }

    private void PreordenRecursivo(Nodo nodo)
    {
        if (nodo != null)
        {
            Console.Write(nodo.Dato + " ");
            PreordenRecursivo(nodo.Izquierdo);
            PreordenRecursivo(nodo.Derecho);
        }
    }

    // RECORRIDO INORDEN: IZQUIERDA, RAIZ, DERECHA
    public void Inorden()
    {
        Console.Write("Inorden: ");
        InordenRecursivo(raiz);
        Console.WriteLine();
    }

    private void InordenRecursivo(Nodo nodo)
    {
        if (nodo != null)
        {
            InordenRecursivo(nodo.Izquierdo);
            Console.Write(nodo.Dato + " ");
            InordenRecursivo(nodo.Derecho);
        }
    }

    // RECORRIDO POSTORDEN: IZQUIERDA, DERECHA, RAIZ
    public void Postorden()
    {
        Console.Write("Postorden: ");
        PostordenRecursivo(raiz);
        Console.WriteLine();
    }

    private void PostordenRecursivo(Nodo nodo)
    {
        if (nodo != null)
        {
            PostordenRecursivo(nodo.Izquierdo);
            PostordenRecursivo(nodo.Derecho);
            Console.Write(nodo.Dato + " ");
        }
    }

    // CONTAR EL TOTAL DE NODOS
    public int ContarNodos()
    {
        return ContarRecursivo(raiz);
    }

    private int ContarRecursivo(Nodo nodo)
    {
        if (nodo == null)
        {
            return 0;
        }

        return 1 +
            ContarRecursivo(nodo.Izquierdo) +
            ContarRecursivo(nodo.Derecho);
    }
}

class Program
{
    static void Main()
    {
        ArbolBinarioBusqueda arbol = new ArbolBinarioBusqueda();
        int opcion;

        do
        {
            Console.WriteLine("\n===== ARBOL BINARIO DE BUSQUEDA =====");
            Console.WriteLine("1. Insertar numero");
            Console.WriteLine("2. Buscar numero");
            Console.WriteLine("3. Mostrar recorrido preorden");
            Console.WriteLine("4. Mostrar recorrido inorden");
            Console.WriteLine("5. Mostrar recorrido postorden");
            Console.WriteLine("6. Contar total de nodos");
            Console.WriteLine("7. Salir");
            Console.Write("Selecciona una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: ingresa una opcion valida.");
                opcion = 0;
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingresa el numero: ");

                    if (int.TryParse(Console.ReadLine(), out int numero))
                    {
                        if (arbol.Insertar(numero))
                        {
                            Console.WriteLine("Numero insertado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("El numero ya existe. No se permiten duplicados.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Error: debes ingresar un numero entero.");
                    }
                    break;

                case 2:
                    Console.Write("Ingresa el numero que deseas buscar: ");

                    if (int.TryParse(Console.ReadLine(), out int buscar))
                    {
                        if (arbol.Buscar(buscar))
                        {
                            Console.WriteLine("El numero SI existe en el arbol.");
                        }
                        else
                        {
                            Console.WriteLine("El numero NO existe en el arbol.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Error: ingresa un numero entero.");
                    }
                    break;

                case 3:
                    arbol.Preorden();
                    break;

                case 4:
                    arbol.Inorden();
                    break;

                case 5:
                    arbol.Postorden();
                    break;

                case 6:
                    Console.WriteLine(
                        "Total de nodos: " + arbol.ContarNodos());
                    break;

                case 7:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

        } while (opcion != 7);
    }
}
